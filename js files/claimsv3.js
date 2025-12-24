var MONTH_NAMES = new Array('January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December', 'Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec');
var DAY_NAMES = new Array('Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat');

$.extend({
    clientID: function (id) {
        return $("[id$='" + id + "']");
    }
});

function clickUploadCtrl(id) {
    try {
        $('#' + $.clientID(id).attr('id') + ' [type="file"]').click();
        return false;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function displayCompletedmsg() {
    $("#divprogress").hide();
    $("#btnupcmp").click();
}

function displayCompletedmsg_adddoc() {
    $("#divprogress").hide();
    $("#btnAddtionalDoc_cmp").click();
}

//function scroll_up_Expand_Collapse() {
//    if ($('#divpastillness').css('display') == 'block') {

//        var percentageToScroll = 89;
//        var percentage = percentageToScroll / 100;
//        var height = $(document).height() - $(window).height();
//        var scrollAmount = height * percentage;
//        console.log('scrollAmount: ' + scrollAmount);
//        jQuery("html, body").animate({
//            scrollTop: scrollAmount
//        }, 900);
//    }
//    else {

//    }


//}



function PayerResponseLetter_complete() {
    $("#divprogress").hide();
    $("#btn_UploadPayerResponseLetter").click();
}

function BillUpload_complete() {
    var radiolist = document.getElementById("rblOverAppen");
    var a = $('#rblOverAppen input[type=radio]:checked').val();
    if (a == 0) {
        var result = confirm("Are you sure to APPEND the Bill Items");
        if (result == 0) {
            $("#divprogress").hide();
            return false;
        }
        else {
            $("#hdn_btnBillUpload").click();
        }
    }
    if (a == 1) {
        var result = confirm("Are you sure to OVERWRITE the Bill Items");
        if (result == 0) {
            $("#divprogress").hide();
            return false;
        }
        else {
            $("#hdn_btnBillUpload").click();
        }
    }
}

function displayUploadStart() {
    $("#divprogress").show();
}

function displayUploadError() {
    alert("Upload Failed");
}

function TriggerFileUploadClick(id) {
    try {
        $("#" + id).click();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function TriggerGridFileUploadClick(id) {
    try {
        $("#" + id).click();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function SingleRadiobtnSelect(ControlId, rdbtn) {
    try {
        $("#" + $.clientID(ControlId).attr('id') + ' input[type="radio"]').removeAttr('checked');
        $(rdbtn).attr('checked', true);
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function ToFixedDecimal(obj, size) {
    try {
        if (obj.value != "")
            obj.value = Number(obj.value).toFixed(size);
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function DisableTotalAmount() {
    try {
        if ($("#Txt_BillRate").val() != "") {
            $("#txt_BillAmount").attr("disabled", "disabled");
        }
        else {
            $("#txt_BillAmount").removeAttr("disabled");
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
ForceDecimalNumericRules = function (obj, evt) {
    //alert($(obj).attr('MaxLength'));
    var keyCode = (evt.which) ? evt.which : (window.event) ? window.event.keyCode : -1;
    var returnValue = false;
    if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8) || (keyCode == 46) || (keyCode == -1)) {
        returnValue = true;
        var str = obj.value;
        if (!(/(\.)\1/.test(str))) {
            var str1 = ".";
            if (str.indexOf(str1) > -1) {
                if (obj.value.substring(str.indexOf(str1), obj.value.length - 1).length > 1) {
                    //obj.value = Number(obj.value).toFixed(2);
                    if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 110) || (keyCode == 46)) {
                        evt.preventDefault();
                        returnValue = false;
                    }
                }
            } else {
                if (str.length > 5) {
                    //obj.value = obj.value.substring(0, obj.value.length - 1);
                    if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 110)) {
                        evt.preventDefault();
                        returnValue = false;
                    }
                }
            }
        }
        else {
            evt.preventDefault();
            returnValue = false;
        }
    }
    return returnValue;
}

chekcRepeat = function (str) {
    var repeats = /(\.)\1/;
    return repeats.test(str)
}

function AllowOnlyNumber(obj) {
    try {
        obj.value = obj.value.replace(/[^0-9\.]/g, '');
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function SetReCalculate() {
    try {
        $("#hdn_reCalculate").val("1");
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

// datepart: 'y', 'm', 'w', 'd', 'h', 'n', 's'
Date.dateDiff = function (datepart, fromdate, todate) {
    datepart = datepart.toLowerCase();
    var diff = todate - fromdate;
    var divideBy = {
        w: 604800000,
        d: 86400000,
        h: 3600000,
        n: 60000,
        s: 1000
    };

    return Math.floor(diff / divideBy[datepart]);
}

function ApplyDisablecss() {
    try {
        $(function () {
            //Apply css class for all input control where attribute is disabled.
            $('input[disabled="disabled"]').each(function () {
                $(this).addClass("disablecss");
                $(this).css("cursor", "text");
                //$(this).css("border", "1px solid #D2CAA6");
            });

            //Apply css class for all anchor control where attribute is disabled.
            $('a[disabled="disabled"]').each(function () {
                $(this).addClass("disablecss");
                $(this).css("cursor", "text");
                $(this).css("text-decoration", "none");
                $(this).css("color", "gray");
            });


            //Apply css class for all select control where attribute is disabled.
            $('select[disabled="disabled"]').each(function () {
                $(this).addClass("disablecss");
                //$(this).css("border", "1px solid #D2CAA6");
            });

            //Apply css class for all textarea control where attribute is disabled.
            $('textarea[disabled="disabled"]').each(function () {
                $(this).addClass("disablecss");
            });


        });
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function GetPreviousClaimV() {
    try {
        var Msg = '';
        var flag = false;
        if (document.getElementById("txtMemberID").value.trim() == '' ||
         document.getElementById("txtMemberID").value.trim() == 'Enter Member ID') {
            flag = true;
            Msg = Msg + ' Member ID,';
        }
        if ($.clientID("txt_Claimadmission").val().trim() == '') {
            Msg = Msg + ' Admission Date';
            flag = true;
        }
        if (document.getElementById("txtClaimNo_PD").value.trim() != '') {
            if ($("#Hdn_RefetchClaimData").val() != '1') {
                return false;
            }
        }
        if (flag) {
            document.getElementById("lblgeterrormsg").innerHTML = Msg + ' cannot be empty.';
            return false;
        }
        $('#DivProgress_Procedure_Disease').show();
        return true;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}


function AssignToPopupStatus() {
    try {
        var Hid = document.getElementById("HDNPopupStatus").id;
        $('#' + Hid).val('1');
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function ShowProgress_SearchDisease() {
    try {
        if ($('#ddlPayerList').val() == '0') {
            alert('Please Select The Payer.');
            return false;
        }
        if (document.getElementById("txtsearch2").value.trim() == '' ||
                 document.getElementById("txtsearch2").value.trim() == 'Enter Code/Name') {
            document.getElementById("lbltxtsearch2Error").innerHTML = 'Enter Search Keyword.';
            $('#Descandsese').hide();
            return false;
        }
        else if (document.getElementById("txtsearch2").value.trim().length < 3) {
            document.getElementById("lbltxtsearch2Error").innerHTML = 'Enter at least 3 characters.';
            $('#Descandsese').hide();
            return false;
        }
        $('#DivSearch_Disease').show();
        AssignToPopupStatus();
        return true;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}

function ShowProgress_SearchProCedure() {
    try {
        if ($('#ddlPayerList').val() == '0') {
            alert('Please Select The Payer.');
            return false;
        }
        if (document.getElementById("txtsearch3").value.trim() == '' ||
                 document.getElementById("txtsearch3").value.trim() == 'Enter Code/Name') {
            document.getElementById("lbltxtSearchProError").innerHTML = 'Enter Search Keyword.';
            $('#GridView14').hide();
            return false;
        }
        else if (document.getElementById("txtsearch3").value.trim().length < 3) {
            document.getElementById("lbltxtSearchProError").innerHTML = 'Enter at least 3 characters.';
            $('#GridView14').hide();
            return false;
        }
        $('#DivSearchPro').show();
        AssignToPopupStatus();
        return true;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}

function ShowProgress_Update() {
    $('#divprogress').show();
}


function PreRowno(sender, crl) {
    try {
        var Divid = sender.id.replace('rdSelectpreauth', crl);
        var Divid1 = sender.id.replace('rdSelectpreauth', 'preauthStatus');
        var grid = document.getElementById("Grdpreauth");
        var Hid = document.getElementById("hdnpreauthgridrowid").id;
        $('#' + Hid).val($("#" + Divid).text().trim());
        $("#hdnPreauthStatus").val($("#" + Divid1).text().trim());
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function ReferDocRowno(sender, crl) {
    try {
        var Divid = sender.id.replace('rdSelectReferdoc', crl);
        var grid = document.getElementById("grdReferDoc");
        var Hid = document.getElementById("hdnDocrowid").id;
        $('#' + Hid).val($("#" + Divid).text().trim());
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function AutoSelectPrimarytariff() {
    try {
        if ($("#ddlProcedureCat").val() == $("#ddlProcedureCat_sec").val()) {
            $("#div_rdprimary").attr("style", "width:20%;display:block;");
            $("#div_rdSec").attr("style", "width:10%;display:block;");
            $("#lbl_primary_tariff").attr("style", "display:block");
        }
        else {
            $("#div_rdprimary").attr("style", "width:20%;display:none;");
            $("#div_rdSec").attr("style", "width:10%;display:none;");
            $("#lbl_primary_tariff").attr("style", "display:none");
        }

        if ($("#ddlProcedureCat").val() == "500") {
            $("#rdPrimaryTariff").attr('checked', 'checked');
        }
        else if ($("#ddlProcedureCat_sec").val() == "500") {
            $("#rdSecTariff").attr('checked', 'checked');
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function TglRow(ctl) {
    try {
        var row = ctl.parentNode.parentNode;
        if ($(ctl).text() == "+")
            $(ctl).text('-');
        else
            $(ctl).text('+');
        var id = row.getAttribute('Id');
        var type = row.getAttribute('type');
        $("[ParentId='" + id + "']").each(function () {
            if ($(this).css('display') == "none") {
                $(this).show();
            }
            else {
                if (type == "Category") {
                    $(this).find("a").text('+');
                }
                $(this).hide();
            }
            var rowId = $(this).attr('Id');
            $("[ParentId='" + rowId + "']").each(function () {
                if ($(this).attr('style.display') == "none") {
                    $(this).show();
                }
                else {
                    $(this).hide();
                }
            });
        });
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function TglRowByName(ctl) {
    try {
        var row = ctl.parentNode.parentNode;
        var id = row.getAttribute('Id');
        var type = row.getAttribute('type');
        $("[ParentId='" + id + "']").each(function () {
            if ($(this).css('display') == "none") {
                $(this).show();
            }
            else {
                $(this).hide();
            }
            var rowId = $(this).attr('Id');
            $("[ParentId='" + rowId + "']").each(function () {
                if ($(this).attr('style.display') == "none") {
                    $(this).show();
                }
                else {
                    $(this).hide();
                }
            });
        });
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function ExpandCollapse(obj, linkid) {
    try {
        $('#hdnExpandAll').val('1');
        $("#" + obj).toggle();
        if ($("#" + obj).is(':visible')) {
            $("#" + linkid).text("-");
            //  scroll_up_Expand_Collapse();
        }
        else {
            $("#" + linkid).text("+");
        }
        if ($("#hdn_useraction").val() == "")
            $("#hdn_useraction").val(obj + "," + linkid);
        else
            $("#hdn_useraction").val($("#hdn_useraction").val() + "|" + obj + "," + linkid);
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function showPrdName(Id) {
    try {
        alert($("#" + Id).text());
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function ExpandCollapseList(obj, linkid) {
    try {
        $("#" + obj).toggle();
        if ($("#" + obj).is(':visible')) {
            $("#" + linkid).text("-");
        }
        else {
            $("#" + linkid).text("+");
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function updateUserAction() {
    try {
        if ($("#hdn_useraction").val() != "") {
            var splitstr = $("#hdn_useraction").val().split('|');
            for (var i = 0; i < splitstr.length; i++) {
                var ids = splitstr[i].split(',');
                ExpandCollapseList(ids[0], ids[1]);
            }
        }
    }
    catch (err) {
        alert("claimsv3.js - updateUserAction Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function ZoomOut() {
    try {
        $("#tdPageOutput").toggleClass("ZoomOut");
        if ($("#divgridValidation").hasClass("divgridValidation")) {
            $("#divgridValidation").removeClass("divgridValidation bc_hgray").css({ "width": "100%", "height": "310px" });
            $("#divGridviewHeader").css({ "width": "1097px" });
            $("#divValSummary").css({ "width": "1097px" });
            $("#divBorder").css({ "width": "1097px" });
            $("#divValidationGrid").css({ "width": "783px" });
            $("#GV_V").css({ "width": "1080px" });
            $("#GV_Header").css({ "width": "1080px" });
            $("#imgZoom").attr("src", "../Images_V2/prototype/zoom_in.png");
            $("#hdn_zoom").val("0");
        }
        else {
            $("#divgridValidation").addClass("divgridValidation bc_hgray").css({ "width": "100%", "height": ($(document).height() - 130) });
            $("#divValidationGrid").css({ "width": "100%" });
            $("#divGridviewHeader").css({ "width": "100%" });
            $("#divValSummary").css({ "width": "100%" });
            $("#divBorder").css({ "width": "100%" });
            $("#GV_V").css({ "width": ($(document).width() - 20) });
            $("#GV_Header").css({ "width": ($(document).width() - 20) });
            $("#imgZoom").attr("src", "../Images_V2/prototype/zoom_out.png");
            $("#hdn_zoom").val("1");
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function OnApprovedChange(hdnid) {
    try {
        $('#' + hdnid).val("1");
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function ToggleGridDisplay(objID, sender) {
    if ($('#hdnExpandAll').val() == "1") {
        $("#" + sender).attr('title', 'Collapse All');
        $("#" + sender).attr('src', '../Images_V2/collapseall.png');
        $("#" + objID + " div[name='value']").show();
        $("#" + objID + " a ").text("-");
    }
    else {
        $("#" + sender).attr('title', 'Expand All');
        $("#" + sender).attr('src', '../Images_V2/expandall.png');
        $("#" + objID + " div[name='value']").hide();
        $("#" + objID + " a ").text("+");
    }
}
function ShowGridDivs(objID, sender) {
    try {
        if (document.getElementById(sender).title == "Expand All") {
            $('#hdnExpandAll').val('1');
            $("#" + sender).attr('title', 'Collapse All');
            $("#" + sender).attr('src', '../Images_V2/collapseall.png');
            $("#" + objID + " div[name='value']").show();
            $("#" + objID + " a ").text("-");
        }
        else {
            $('#hdnExpandAll').val('0');
            $("#" + sender).attr('title', 'Expand All');
            $("#" + sender).attr('src', '../Images_V2/expandall.png');
            $("#" + objID + " div[name='value']").hide();
            $("#" + objID + " a ").text("+");
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
    return false;
}

function Toggle_Click() {
    try {
        if ($("#hdnToggleFlag").val() == 1) {
            $("#hdnToggleFlag").val("2");
        }
        else {
            $("#hdnToggleFlag").val("1");
        }
        return true;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}

function btnTariffDet_close_OnClick() {
    try {
        if ($("#hdn_zoom").val() == "1") {
            ZoomOut();
        }
        return true;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}

function textCounter(field, countfield, maxlimit, evt) {
    try {
        if (field.value.length > maxlimit) {
            //allowed key backspace,delete,left arrow,top arrow,bottom arrow,right arrow,home,end,ctrl+A
            if (evt.keyCode == 8 || evt.keyCode == 46 || evt.keyCode == 37 || evt.keyCode == 38 || evt.keyCode == 39 || evt.keyCode == 40 || evt.keyCode == 35 || evt.keyCode == 36 || (evt.keyCode == 0 && evt.ctrlKey == 1)) {
                return true;
            }
            else {
                evt.preventDefault();
                return false;
            }
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function MultibleDocFileSelected() {
    try {
        $("#btn_MultiDocUpload_Onchange").click();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function ActionTabClick() {
    try {
        if ($("#lblHistoryID").text().indexOf('History') > -1) {
            return;
        }
        if ($("#hdn_compute_Click").val() == "0" && $("#hdnEntityType").val() != "HS") {
            if ($("#hdn_isPayer").val() == 1 && ($("#hdn_claimStatus").val() == 2 || $("#hdn_claimStatus").val() == 6 ||
            $("#hdn_claimStatus").val() == 4 || $("#hdn_claimStatus").val() == 3 ||
            $("#hdn_claimStatus").val() == 9 || $("#hdn_claimStatus").val() == 13 ||
            $("#hdn_claimStatus").val() == 11 || $("#hdn_claimStatus").val() == 10)) {
                alert("Please visit validation tab and compute to process the claim.");
            }
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function TriggerFileUploadClick(id) {
    try {
        $("#" + id).click();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}


function DisablePharmacyTotalAmount() {
    try {
        if ($("#txt_PharmacyAmount").val() != "") {
            $("#txt_PharmacyTotalAmt").attr("disabled", "disabled");
            var rate = document.getElementById('txt_PharmacyAmount').value;
            var units = document.getElementById('txt_PharmacyUnit').value;
            if (document.getElementById('txt_PharmacyUnit').value > 0) {
                var total = parseFloat(rate) * parseFloat(units);
                if (!isNaN(parseFloat(total)))
                    document.getElementById('txt_PharmacyTotalAmt').value = parseFloat(total).toFixed(2);
                else
                    document.getElementById('txt_PharmacyTotalAmt').value = "";

            }
        }
        else {
            $("#txt_PharmacyTotalAmt").removeAttr("disabled");
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function DisablePharmacyRateandUnit() {
    try {
        if ($("#txt_PharmacyTotalAmt").val() != "") {
            $("#txt_PharmacyAmount").attr("disabled", "disabled");
            $("#txt_PharmacyUnit").attr("disabled", "disabled");
            $("#txt_PharmacyAmount").val("");
            $("#txt_PharmacyUnit").val("");
        }
        else {
            $("#txt_PharmacyAmount").removeAttr("disabled");
            $("#txt_PharmacyUnit").removeAttr("disabled");
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function UnCheckAllCheckboxes(ControlId) {
    try {
        $("#" + $.clientID(ControlId).attr('id') + ' input[type="checkbox"]').removeAttr('checked');
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function UnSelectAllRadio(ControlId) {
    try {
        $("#" + $.clientID(ControlId).attr('id') + ' input[type="radio"]').removeAttr('checked');
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function LZ(x) { return (x < 0 || x > 9 ? "" : "0") + x }
// ------------------------------------------------------------------
// formatDate (date_object, format)
// Returns a date in the output format specified.
// The format string uses the same abbreviations as in getDateFromFormat()
// ------------------------------------------------------------------
function formatDate(date, format) {
    format = format + "";
    var result = "";
    var i_format = 0;
    var c = "";
    var token = "";
    var y = date.getYear() + "";
    var M = date.getMonth() + 1;
    var d = date.getDate();
    var E = date.getDay();
    var H = date.getHours();
    var m = date.getMinutes();
    var s = date.getSeconds();
    var yyyy, yy, MMM, MM, dd, hh, h, mm, ss, ampm, HH, H, KK, K, kk, k;
    // Convert real date parts into formatted versions
    var value = new Object();
    if (y.length < 4) { y = "" + (y - 0 + 1900); }
    value["y"] = "" + y;
    value["yyyy"] = y;
    value["yy"] = y.substring(2, 4);
    value["M"] = M;
    value["MM"] = LZ(M);
    value["MMM"] = MONTH_NAMES[M - 1];
    value["NNN"] = MONTH_NAMES[M + 11];
    value["d"] = d;
    value["dd"] = LZ(d);
    value["E"] = DAY_NAMES[E + 7];
    value["EE"] = DAY_NAMES[E];
    value["H"] = H;
    value["HH"] = LZ(H);
    if (H == 0) { value["h"] = 12; }
    else if (H > 12) { value["h"] = H - 12; }
    else { value["h"] = H; }
    value["hh"] = LZ(value["h"]);
    if (H > 11) { value["K"] = H - 12; } else { value["K"] = H; }
    value["k"] = H + 1;
    value["KK"] = LZ(value["K"]);
    value["kk"] = LZ(value["k"]);
    if (H > 11) { value["a"] = "PM"; }
    else { value["a"] = "AM"; }
    value["m"] = m;
    value["mm"] = LZ(m);
    value["s"] = s;
    value["ss"] = LZ(s);
    while (i_format < format.length) {
        c = format.charAt(i_format);
        token = "";
        while ((format.charAt(i_format) == c) && (i_format < format.length)) {
            token += format.charAt(i_format++);
        }
        if (value[token] != null) { result = result + value[token]; }
        else { result = result + token; }
    }
    return result;
}
function primarysurgerydate_Change(year, month, day) {
    try {
        var surgerydate = new Date(year, month - 1, day, 0, 0, 0);
        document.getElementById('txtSurgeryDate_pri').value = formatDate(surgerydate, 'dd/MM/yyyy');
        $("#hdn_reCalculate").val("1");
        $("#hdn_reBucketing").val("1");
        return false;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}

function secondarysurgerydate_Change(year, month, day) {
    try {
        var surgerydate = new Date(year, month - 1, day, 0, 0, 0);
        document.getElementById('txtSurgeryDate_sec').value = formatDate(surgerydate, 'dd/MM/yyyy');
        $("#hdn_reCalculate").val("1");
        return false;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}

function SelectAdmissionDate() {
    try {
        cal6x.select(document.getElementById('txt_Claimadmission'), 'a5', 'dd/MM/yyyy');
        return false
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}
function ClaimDischargeDate_Change(year, month, day) {
    try {
        var dischargeDate = new Date(year, month - 1, day, 0, 0, 0);
        document.getElementById('txt_ClaimDischarge').value = formatDate(dischargeDate, 'dd/MM/yyyy');
        $("#hdn_reCalculate").val("1");
        $("#hdn_reBucketing").val("1");
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}


function ClaimadmissionDate_Change(year, month, day) {
    try {
        var admissionDate = new Date(year, month - 1, day, 0, 0, 0);
        document.getElementById('txt_Claimadmission').value = formatDate(admissionDate, 'dd/MM/yyyy');
        $("#hdn_reCalculate").val("1");
        $("#hdn_reBucketing").val("1");
        return false;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}
function aDateOfBirth_Click() {
    try {
        calDateOfBirth.select(document.getElementById('txtDateOfBirth'), 'aDateOfBirth', 'dd/MM/yyyy');
        return false;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function txtDateOfBirth_Change(year, month, day) {
    try {
        var birthDate = new Date(year, month - 1, day, 0, 0, 0);
        var selectedDate = formatDate(birthDate, 'dd/MM/yyyy');
        var dateofAdmission = document.getElementById('txt_Claimadmission').value;
        calDateOfBirth.hideCalendar();
        if (dateofAdmission == "") {
            var i = CompareDates(year, month, day);
            if (i == 1) {
                document.getElementById('txtDateOfBirth').value = formatDate(birthDate, 'dd/MM/yyyy');
                //Calculate Age
                SetAge(birthDate);
            }
            else {
                alert("Date of Birth Must Be Less Than Today's Date");
            }
        }
        else {

            if (CompareAdmissionDateofBirth(selectedDate, dateofAdmission) == 1) {
                document.getElementById('txtDateOfBirth').value = formatDate(birthDate, 'dd/MM/yyyy');
                SetAge(birthDate);
            }
            else {

                alert('Date of Birth Must Be Less Than Date of Admission');
            }
        }
        return false;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}

function CompareAdmissionDateofBirth(dob, admission) {
    try {
        var flag = 0;
        var dateofbirth = dob.split("/");
        var admissiondate = admission.split("/");
        if (admissiondate[2] > dateofbirth[2])
            flag = 1;
        else if (admissiondate[2] == dateofbirth[2] && admissiondate[1] > dateofbirth[1])
            flag = 1;
        else if (admissiondate[2] == dateofbirth[2] && admissiondate[1] == dateofbirth[1] && admissiondate[0] >= dateofbirth[0])
            flag = 1;
        else
            flag = 0;
        return flag;
    }
    catch (err) {
        alert("claimsv3.js - CompareAdmissionDateofBirth Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}
function SelectAllCheckboxes(ControlId, chekbox) {
    try {
        if (chekbox.checked) {
            $("#" + $.clientID(ControlId).attr('id') + ' input[type="checkbox"]').attr('checked', 'checked');
        }
        else {
            $("#" + $.clientID(ControlId).attr('id') + ' input[type="checkbox"]').removeAttr('checked');
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function SelecAllprint(ControlId, chekbox, hdn, f) {
    try {
        var len = 0;
        if (chekbox.checked) {
            $("#" + $.clientID(ControlId).attr('id')).find('tr').each(function (row) {
                if ($(this).find("input:hidden[id$='" + hdn + "']").val() != ''
                  && $(this).find("input:hidden[id$='" + hdn + "']").val() != null
                   && !$(this).find("input[type='checkbox']").prop('disabled')) {
                    $(this).find("input[type='checkbox']").attr('checked', 'checked');
                    len = len + 1;
                }
            });
        }
        else {
            $("#" + $.clientID(ControlId).attr('id') + ' input[type="checkbox"]').removeAttr('checked');
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function Uncheckbox(ControlId, chekbox, chk, hdn, f) {
    try {
        if (!chekbox.checked) {
            var cid = $.clientID(ControlId).attr('id') + '_ctl01_chkAllB';
            $("#" + cid).attr("checked", false);
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function CalculateAge() {
    try {
        var changeBirth = document.getElementById('txtDateOfBirth').value;
        var birthDate = getDateFromFormat(document.getElementById('txtDateOfBirth').value, 'dd/MM/yyyy');
        if (birthDate != 0) {
            if (isValidDate(changeBirth)) {
                var parts = changeBirth.split('/');
                var flag = CompareDates(parts[2], parts[1], parts[0]);
                if (flag == 1) {
                    var date = new Date(birthDate);
                    SetAge(date);
                }
                else {
                    alert('Your Date of Birth Must Be Less Than Todays Date');
                    document.getElementById('txtAge_Year').value = '';
                    document.getElementById('txtAge_Month').value = '';
                    document.getElementById('txtAge_Day').value = '';
                    document.getElementById('txtDateOfBirth').value = '';
                }
            }


        }
        else {

            document.getElementById('txtAge_Year').value = '';
            document.getElementById('txtAge_Month').value = '';
            document.getElementById('txtAge_Day').value = '';
            document.getElementById('txtDateOfBirth').value = '';
        }
    }
    catch (err) {
        alert("claimsv3.js - CalculateAge Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
// ------------------------------------------------------------------
// getDateFromFormat( date_string , format_string )
//
// This function takes a date string and a format string. It matches
// If the date string matches the format string, it returns the 
// getTime() of the date. If it does not match, it returns 0.
// ------------------------------------------------------------------
function getDateFromFormat(val, format) {
    val = val + "";
    format = format + "";
    var i_val = 0;
    var i_format = 0;
    var c = "";
    var token = "";
    var token2 = "";
    var x, y;
    var now = new Date();
    var year = now.getYear();
    var month = now.getMonth() + 1;
    var date = 1;
    var hh = now.getHours();
    var mm = now.getMinutes();
    var ss = now.getSeconds();
    var ampm = "";

    while (i_format < format.length) {
        // Get next token from format string
        c = format.charAt(i_format);
        token = "";
        while ((format.charAt(i_format) == c) && (i_format < format.length)) {
            token += format.charAt(i_format++);
        }
        // Extract contents of value based on format token
        if (token == "yyyy" || token == "yy" || token == "y") {
            if (token == "yyyy") { x = 4; y = 4; }
            if (token == "yy") { x = 2; y = 2; }
            if (token == "y") { x = 2; y = 4; }
            year = _getInt(val, i_val, x, y);
            if (year == null) { return 0; }
            i_val += year.length;
            if (year.length == 2) {
                if (year > 70) { year = 1900 + (year - 0); }
                else { year = 2000 + (year - 0); }
            }
        }
        else if (token == "MMM" || token == "NNN") {
            month = 0;
            for (var i = 0; i < MONTH_NAMES.length; i++) {
                var month_name = MONTH_NAMES[i];
                if (val.substring(i_val, i_val + month_name.length).toLowerCase() == month_name.toLowerCase()) {
                    if (token == "MMM" || (token == "NNN" && i > 11)) {
                        month = i + 1;
                        if (month > 12) { month -= 12; }
                        i_val += month_name.length;
                        break;
                    }
                }
            }
            if ((month < 1) || (month > 12)) { return 0; }
        }
        else if (token == "EE" || token == "E") {
            for (var i = 0; i < DAY_NAMES.length; i++) {
                var day_name = DAY_NAMES[i];
                if (val.substring(i_val, i_val + day_name.length).toLowerCase() == day_name.toLowerCase()) {
                    i_val += day_name.length;
                    break;
                }
            }
        }
        else if (token == "MM" || token == "M") {
            month = _getInt(val, i_val, token.length, 2);
            if (month == null || (month < 1) || (month > 12)) { return 0; }
            i_val += month.length;
        }
        else if (token == "dd" || token == "d") {
            date = _getInt(val, i_val, token.length, 2);
            if (date == null || (date < 1) || (date > 31)) { return 0; }
            i_val += date.length;
        }
        else if (token == "hh" || token == "h") {
            hh = _getInt(val, i_val, token.length, 2);
            if (hh == null || (hh < 1) || (hh > 12)) { return 0; }
            i_val += hh.length;
        }
        else if (token == "HH" || token == "H") {
            hh = _getInt(val, i_val, token.length, 2);
            if (hh == null || (hh < 0) || (hh > 23)) { return 0; }
            i_val += hh.length;
        }
        else if (token == "KK" || token == "K") {
            hh = _getInt(val, i_val, token.length, 2);
            if (hh == null || (hh < 0) || (hh > 11)) { return 0; }
            i_val += hh.length;
        }
        else if (token == "kk" || token == "k") {
            hh = _getInt(val, i_val, token.length, 2);
            if (hh == null || (hh < 1) || (hh > 24)) { return 0; }
            i_val += hh.length; hh--;
        }
        else if (token == "mm" || token == "m") {
            mm = _getInt(val, i_val, token.length, 2);
            if (mm == null || (mm < 0) || (mm > 59)) { return 0; }
            i_val += mm.length;
        }
        else if (token == "ss" || token == "s") {
            ss = _getInt(val, i_val, token.length, 2);
            if (ss == null || (ss < 0) || (ss > 59)) { return 0; }
            i_val += ss.length;
        }
        else if (token == "a") {
            if (val.substring(i_val, i_val + 2).toLowerCase() == "am") { ampm = "AM"; }
            else if (val.substring(i_val, i_val + 2).toLowerCase() == "pm") { ampm = "PM"; }
            else { return 0; }
            i_val += 2;
        }
        else {
            if (val.substring(i_val, i_val + token.length) != token) { return 0; }
            else { i_val += token.length; }
        }
    }
    // If there are any trailing characters left in the value, it doesn't match
    if (i_val != val.length) { return 0; }
    // Is date valid for month?
    if (month == 2) {
        // Check for leap year
        if (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)) { // leap year
            if (date > 29) { return 0; }
        }
        else { if (date > 28) { return 0; } }
    }
    if ((month == 4) || (month == 6) || (month == 9) || (month == 11)) {
        if (date > 30) { return 0; }
    }
    // Correct hours value
    if (hh < 12 && ampm == "PM") { hh = hh - 0 + 12; }
    else if (hh > 11 && ampm == "AM") { hh -= 12; }
    var newdate = new Date(year, month - 1, date, hh, mm, ss);
    return newdate.getTime();
}

// ------------------------------------------------------------------
// Utility functions for parsing in getDateFromFormat()
// ------------------------------------------------------------------
function _isInteger(val) {
    var digits = "1234567890";
    for (var i = 0; i < val.length; i++) {
        if (digits.indexOf(val.charAt(i)) == -1) { return false; }
    }
    return true;
}
function _getInt(str, i, minlength, maxlength) {
    for (var x = maxlength; x >= minlength; x--) {
        var token = str.substring(i, i + x);
        if (token.length < minlength) { return null; }
        if (_isInteger(token)) { return token; }
    }
    return null;
}

function CheckText() {
    try {
        var b = document.getElementById("txt_Tariff");
        var a = document.getElementById("TabContainer_Hospitalization_TabPanel_Diagnosis_Details_Button30");
        if (b.value.length <= 0) {
            a.disabled = false;
        }
        else {
            a.disabled = true;
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function diseasepanel() {
    try {
        $find('DescandDesease1').show();
        var pnlPopup = $get('DescandDesease1');
        var x = 350;
        var y = document.body.scrollHeight;
        Sys.UI.DomElement.setLocation(pnlPopup, x, 500);
        return false;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}

function validate_checkbox(rdo) {
    try {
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
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function ConfirmRemoveDisease() {
    try {
        if (confirm("Do you want to remove it?")) {
            var gridpro = document.getElementById($.clientID("GridViewProcdure").attr('id'));
            var girdDisease = document.getElementById($.clientID("GridView5").attr('id'));
            var Pflag = false;
            var Dflag = false;
            if (gridpro != null && (gridpro.rows.length > 1 || girdDisease.rows.length > 1)) {
                //Procedure
                $("#" + $.clientID("GridViewProcdure").attr('id') + " input[id*='chkSelect']:checkbox").each(function (index) {
                    if ($(this).is(':checked')) {
                        Pflag = true;
                        return false;
                    }
                    else {
                        Pflag = false;
                    }
                });

                //Disease
                $("#" + $.clientID("GridView5").attr('id') + " input[id*='chkSelect']:checkbox").each(function (index) {
                    if ($(this).is(':checked')) {
                        Dflag = true;
                        return false;
                    }
                    else {
                        Dflag = false;
                    }
                });
            }
            else {
                alert('No items are available to remove.');
                return false;
            }
        }
        else {
            UnCheckAllCheckboxes('GridViewProcdure');
            UnCheckAllCheckboxes('GridView5');
            return false;
        }
        if (Pflag || Dflag) {
            $('#DivProgress_Procedure_Disease').show();
            return true;
        }
        else {
            alert('Select some items.');
            return false;
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}


function closedisease() {
    try {
        $find('DescandDesease1').hide();
        return false;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function SetAge(dateString) {
    try {
        var now = new Date();
        var today = new Date(now.getYear(), now.getMonth(), now.getDate());

        var yearNow = now.getYear();
        var monthNow = now.getMonth();
        var dateNow = now.getDate();

        var yearDob = dateString.getYear();
        var monthDob = dateString.getMonth();
        var dateDob = dateString.getDate();

        yearAge = yearNow - yearDob;

        if (monthNow >= monthDob)
            var monthAge = monthNow - monthDob;
        else {
            yearAge--;
            var monthAge = 12 + monthNow - monthDob;
        }

        if (dateNow >= dateDob)
            var dateAge = dateNow - dateDob;
        else {
            monthAge--;
            var dateAge = 31 + dateNow - dateDob;

            if (monthAge < 0) {
                monthAge = 11;
                yearAge--;
            }
        }
        if (yearAge < 0) {
            yearAge = 0;
        }

        $("#txtAge_Year").val(yearAge);
        $("#txtAge_Month").val(monthAge);
        $("#txtAge_Day").val(dateAge);
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function isValidDate(sText) {
    try {
        var reDate = /(?:0[1-9]|[12][0-9]|3[01])\/(?:0[1-9]|1[0-2])\/(?:19|20\d{2})/;
        return reDate.test(sText);
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}


function Exit_ConfirmMsg() {
    try {
        if (confirm("Changes made in the claim form will be lost. Do you wish to proceed?")) {
            return true;
        }
        else {
            return false;
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}


function txt_Tariff_Onchange(from) {
    try {
        //document.getElementById('hdntariffcode').value = 0;   
        if (from == "div") {
            var text = document.getElementById('txt_Tariff').value;
            if (text.length == 0) {
                $("#hidebutton").click();
            }
            else {
                $("#btnTariffSelect").click();
            }
        }

        if (from == "main") {
            var text = document.getElementById('txttariffmain').value;
            if (text.length == 0) {
                $("#hidebutton").click();
            }
            else {
                $("#btnTariffSelect").click();
            }
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

//function txt_sec_Tariff_Onchange() {
//    try {
//        if (document.getElementById('txt_Tariff_sec').value == "") {
//            $("#hdnremovetariffid").val(document.getElementById('hdntariffcode_sec').value);
//            document.getElementById('HdnProviderTariffCode_Sec').value = 0;
//            $("#btnTariffSelect_Sec").click();
//            $("#btnremovetariff").click();
//        }
//    }
//    catch (err) {
//        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n" );
//    }
//}

function SearchBlur() {

}

//define Decimal numeric restriction  
function visiblediv(divid, tabid) {
    try {
        $("div[name='tab']").each(function () { $("#" + this.id).removeClass($("#" + this.id).attr("type") + "_active").addClass($("#" + this.id).attr("type")); })
        $("#" + tabid.id).removeClass($("#" + tabid.id).attr("type")).addClass($("#" + tabid.id).attr("type") + "_active");
        $("div[name='leftpane']").hide();
        $("#" + divid).fadeIn();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function calculate() {
    try {
        var rate = document.getElementById('txt_BillRate').value;
        var units = document.getElementById('txt_BillUnits').value;
        if (document.getElementById('txt_BillUnits').value > 0) {
            var total = parseFloat(rate) * parseFloat(units);
            if (!isNaN(parseFloat(total)))
                document.getElementById('txt_BillAmount').value = parseFloat(total).toFixed(2);
            else
                document.getElementById('txt_BillAmount').value = "";

        }
        else {
            if (rate == "" || units == "") {
                document.getElementById('txt_BillAmount').value = "";
            }
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function btnPreauthAdd_OnClientClick() {
    try {
        var grid = document.getElementById("Grdpreauth");

        var Rno = parseInt(document.getElementById("hdnpreauthgridrowid").value);
        if (grid != null) {
            var strAuthNo = $(grid.rows[Rno].cells[1]).text();
            $("#txtAuthNo").val(strAuthNo);
            OnSelect_PreAuth(document.getElementById("hdnPreauthStatus").value);
            return false;
        }
        else {
            alert("Pre-auth number not selected.");
            return false;
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false
    }
}

function OnSelect_PreAuth(preauthStatus) {
    try {
        if (preauthStatus == "EMERGENCY" || preauthStatus == "ENHANCE" || preauthStatus == "ENHANCE" || preauthStatus == "INFO SUBMITTED"
            || preauthStatus == "RECONSIDER" || preauthStatus == "SUBMITTED") {
            var r = confirm("Payer has not responded to your earlier request. Earlier request will get cancelled if you proceed. Do you wish to continue?");
            if (r == true) {
                document.getElementById("hdnCancelPreauth_Status").value = 1;
                var btnAuthNo = document.getElementById('btnAuthNo');
                $("#divprogress").show();
                btnAuthNo.click();
                return false;
            }
            else {
                $("#txtAuthNo").val("");
                document.getElementById("hdnCancelPreauth_Status").value = 0;
                var btnAuthNo = document.getElementById('btnAuthNo');
                $("#divprogress").show();
                btnAuthNo.click();
                return false;
            }
        }
        else {
            document.getElementById("hdnCancelPreauth_Status").value = 0;
            var btnAuthNo = document.getElementById('btnAuthNo');
            $("#divprogress").show();
            btnAuthNo.click();
            return false;
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function OnPatientCityChanged(obj) {
    try {
        PageMethods.IsCityExists($(obj).val(), onSucess_PatientCityChanged, onError_PatientCityChanged)
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function onSucess_PatientCityChanged(result) {
    try {
        if (!result) {
            $("#hdnCityId").val('0');
            $("#txt_pat_state").val('');
            $("#CGHStxt_pat_state").val('');
        }
        else {
            if ($("#txt_pat_state").val() == '' || $("#CGHStxt_pat_state").val() == '') {
                PageMethods.GetState($("#hdnCityId").val(), onSucess_GetPatState, onError_GetPatState);
            }
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function onError_PatientCityChanged(result) {

}



function onSucess_GetPatState(result) {
    try {
        $("#txt_pat_state").val(result.toUpperCase());
        $("#CGHStxt_pat_state").val(result.toUpperCase());
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function onError_GetPatState(result) {
    alert("Failed to get state.");
}



function onSucess_GetPriMemState(result) {
    try {
        $("#txtPrimaryMemberState").val(result.toUpperCase());
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}


function btnSelect_Click() {
    try {

        var corpName = $("#hdnCorporateName").val();
        var corpId = $("#hdnCorporateId").val();
        if (corpName != "") {
            corpName = corpName.replace('&amp;', '&');
            $.clientID("txtCorporate").val(corpName);
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function ShowValidateSummary() {
    try {
        if ($("#hdn_reCalculate").val() == "1") {
            $('#divTabulation').hide();
            var btnClaimValidation = document.getElementById('btnClaimValidation');
            $("#btnClaimValidation").click();
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function ValidateBillItem() {
    try {
        if ($("#hdn_reBucketing").val() == "1") {
            $.clientID("btnMedicalBillItemValidation").click();
            //$("#btnMedicalBillItemValidation").click();
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function ValidateDocName() {
    try {
        if (document.getElementById("txtAdditionalDoc").value == "") {
            alert("Enter Document Name");
            return false;
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}
function isNumberKey(sender, evt) {
    try {
        var txt = sender.value;
        var dotcontainer = txt.split('.');
        var charCode = (evt.which) ? evt.which : event.keyCode;
        if (!(dotcontainer.length == 1 && charCode == 46) && charCode > 31 && (charCode < 48 || charCode > 57)) {
            return false;
        }
        else {
            return true;
        }
    }
    catch (err) {
        alert("claimsv3.js - isNumberKey Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}

function ClearItem(obj) {
    try {
        if (document.getElementById('Hid_ItemName').value != obj.value) {
            document.getElementById('Hid_Itemid').value = "0";
            obj.value = "";
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function CopyPatientDetails(chkPaitent) {
    try {
        if (chkPaitent.checked) {
            document.getElementById("txtPrimaryMemberFirstName").attr = "val";

            document.getElementById("txtPrimaryMemberFirstName").value = document.getElementById("txtPatientFirstName").value;
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function ValidateAttachmentFile(id) {
    try {
        $("#" + id).click();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function ValidateFile(id) {
    try {
        $("#" + id).click();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function AssignMandatoryCSS(ctrls, ctrlMandatory) {
    try {
        if (ctrls != "" && ctrlMandatory != "") {

            var ctrl = ctrls.split(',');
            var mandatory = ctrlMandatory.split(',');
            for (var i = 0; i < ctrl.length; i++) {
                if (mandatory[i] == "1")
                    $("#" + ctrl[i]).css('border', "solid 1px red");
                else
                    $("#" + ctrl[i]).css('border', "solid 1px #d2caa6");
            }
        }
    }
    catch (err) {
        alert("claimsv3.js - AssignMandatoryCSS Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function EnableDisableNMI(ctrls, ctrlNMIEditable) {
    try {
        if (ctrls != "" && ctrlNMIEditable != "") {
            var ctrl = ctrls.split(',');
            var mandatory = ctrlNMIEditable.split(',');
            for (var i = 0; i < ctrl.length; i++) {
                if (mandatory[i] == "1") {
                    if (ctrl[i] == "txtCorporate") {
                        $("#btnCorporateSearch").attr("disabled", false);
                    }
                    if (ctrl[i] == "txt_RegistrationNo") {
                        $("#ImgPhysician").attr("disabled", false);
                    }

                    if (ctrl[i] == "txt_Claimadmission") {
                        $("#txtAdmissionTime").attr("disabled", false);
                    }

                    if (ctrl[i] == "txt_ClaimDischarge") {
                        $("#Txt_Admission_DischargeTime").attr("disabled", false);
                    }
                    $("#" + ctrl[i]).attr("disabled", false);
                }
                else {
                    if (ctrl[i] == "txtCorporate") {
                        $("#btnCorporateSearch").attr("disabled", true);
                    }
                    if (ctrl[i] == "txt_RegistrationNo") {
                        $("#ImgPhysician").attr("disabled", true);
                    }
                    if (ctrl[i] == "txt_Claimadmission") {
                        $("#txtAdmissionTime").attr("disabled", true);
                    }

                    if (ctrl[i] == "txt_ClaimDischarge") {
                        $("#Txt_Admission_DischargeTime").attr("disabled", true);
                    }
                    $("#" + ctrl[i]).attr("disabled", true);

                }
            }
        }
    }
    catch (err) {
        alert("claimsv3.js - EnableDisableNMI Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}



function btnCorporateSearch_Click() {
    try {
        $('#frmCorporateLookup').attr("src", "ClaimSubmit_CorporateLookup.aspx?ClientID=TabPanel_MemberInfo");
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function showModalPopUp() {
    try {
        openModal('../Claims/CourierDetail.aspx', '1100px', '920px');
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
//Bug id 4029
function PrintPatientBillPopUp() {
    try {
        openModal('../Claims/PrintPatientBill.aspx', '1100px', '920px');
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
//end bug id 4029
function validatecompare() {
    try {
        var gridView = document.getElementById('GV_ClaimsHistory');

        var count = 0;
        $("#hdnHisCount").val('1');
        if (gridView != null) {
            for (var j = 1; j < gridView.rows.length; j++) {
                var inputs1 = gridView.rows[j].getElementsByTagName('input')[0];
                if (inputs1.checked == true) {
                    count++;
                }
            }
            if (count < 2) {
                $("#hdnHisCount").val('0');
                alert('please select atleast two items to compare');
                return false;
            }
            else if (count > 2) {
                $("#hdnHisCount").val('0');
                alert('You can select only two items to compare');
                return false;
            }
        }
        else
            return false;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
        return false;
    }
}

function CallTimeChanger(type) {
    try {
        $("#hdn_reCalculate").val("1");
        $("#hdn_reBucketing").val("1");
        $("#Hdn_RefetchClaimData").val("1");
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function showmaternity() {
    if ($("select[id$=DDL_Claimtypeadmission]").val() != 4) //Female
    {
        $("#txt_Claimsdateofdelivery").attr('disabled', true);
        $("#txt_ClaimGravidastatus").attr('disabled', true);
        $("#ddlDeliveryMode").attr('disabled', true);
        $("#txtLMP").attr('disabled', true);
        $("#txtEDD").attr('disabled', true);
        $("#txtP").attr('disabled', true);
        $("#txtL").attr('disabled', true);
        $("#txtA").attr('disabled', true);
    }
}
function Claimtypeadmission_Click() {
    try {
        if ($("#hdn_Is_CGHS").val() == "1") {
            SetReCalculate();
        }

        if ($('select[id$=ddlGender]').val() == 1 && $("select[id$=DDL_Claimtypeadmission]").val() == 4) //Female
        {
            $("#txt_Claimsdateofdelivery").attr('disabled', false);
            $("#txt_ClaimGravidastatus").attr('disabled', false);
            $("#ddlDeliveryMode").attr('disabled', false);
            $("#txtLMP").attr('disabled', false);
            $("#txtEDD").attr('disabled', false);
            $("#txtP").attr('disabled', false);
            $("#txtL").attr('disabled', false);
            $("#txtA").attr('disabled', false);
            $("#txt_Claimsdateofdelivery").val('');
           // $("#txtEDD").val('');
           // $('select[id$=ddlDeliveryMode]').val('0');
          //  $("#txtP").val('');  Bug ID - 7936
           // $("#txtL").val('');
           // $("#txtA").val('');
            //$("#txtLMP").val('');
           // $("#txt_ClaimGravidastatus").val('');
        }
        else//Male
        {
            $("#txt_Claimsdateofdelivery").attr('disabled', true);
            $("#txt_ClaimGravidastatus").attr('disabled', true);
            $("#ddlDeliveryMode").attr('disabled', true);
            $("#txtLMP").attr('disabled', true);
            $("#txtEDD").attr('disabled', true);
            $("#txtP").attr('disabled', true);
            $("#txtL").attr('disabled', true);
            $("#txtA").attr('disabled', true);
        }

        if ($("select[id$=DDL_Claimtypeadmission]").val() == 5) {
            $("#divAccident").show();
        }
        else {
            $("#divAccident").hide();
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function Show24HrsAlert() {
    try {
        if ($("#DDL_Claimtypeadmission").val() != 3) // Non-DayCare
        {
            var ATimeSplit = $("#txtAdmissionTime").val().replace("AM", "").replace("PM", "").split(':');
            if ($.clientID("txt_Claimadmission").val() != "" && $.clientID("txt_ClaimDischarge").val() != "") {
                var Adate = parseDate($.clientID("txt_Claimadmission").val(), "d/M/y");
                Adate.setHours(ATimeSplit[0], ATimeSplit[1], "00");
                var DTimeSplit = $("#Txt_Admission_DischargeTime").val().replace("AM", "").replace("PM", "").split(':');
                var Ddate = parseDate($.clientID("txt_ClaimDischarge").val(), "d/M/y");
                Ddate.setHours(DTimeSplit[0], DTimeSplit[1], "00");
                if (Date.dateDiff('h', Adate, Ddate) < 24) {
                    alert("The hospitalization duration is less than 24 hours.");
                }
            }
        }
    }
    catch (err) {
        alert("claimsv3.js - Show24HrsAlert Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function SRCAL() {
    try {
        $("#hdn_reCalculated_flag").val("1");
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function SetReCalculate() {
    try {
        $("#hdn_reCalculate").val("1");
        $("#hdn_reCalculated_flag").val("1");
        $("#hdn_compute_Click").val("0");
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function SetReBucketing() {
    try {
        $("#hdn_reBucketing").val("1");
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}


function SetPreAuthLetEnable() {
    try {
        var btntype = document.getElementById('imgSignatureUpload');
        var Claim_No = document.getElementById('hdn_ClaimNo').value;
        var hdn_isPayer = $("#hdn_isPayer").val();
        if (hdn_isPayer == "1") {

            if ($("#ddlClaimStatusAction").val() == "10" || $("#ddlClaimStatusAction").val() == "3") {
                $("#btn_payerResponseLetter").removeAttr("disabled");
                $("#btn_payerResponseLetter").attr("onclick", "javascript:return clickUploadCtrl('AsyncPRespLetter');");
            }
            else {
                $("#btn_payerResponseLetter").attr("disabled", "disabled");
                $("#ApprovalAttachMentRemarks").text("");
            }
        }
        if (Claim_No != "0") {
            if ($("#ddlClaimStatusAction").val() == "1") {
                if (btntype != null) {
                    btntype.style.visibility = "visible";
                }
            }
            if ($("#ddlClaimStatusAction").val() != "1") {

                if (btntype != null) {
                    btntype.style.visibility = "hidden";
                }
            }
        }
        else {
            if (btntype != null) {
                btntype.style.visibility = "visible";
            }
        }
        //try {
        //    var isdual = $("#hidisDualEntity").val();
        //    if(isdual == "1")
        //    {
        //        var status = $("#ddlClaimStatusAction").val();
        //        if (status != "SELECT") {
        //            if (status == "2" || status == "6" || status == "9" || status == "13" || status == "7" || status == "14") {
        //                $("#divPayer").attr("style", "display:none;");
        //            }
        //            else {
        //                $("#divPayer").attr("style", "display:block;");
        //            }
        //        }
        //        else {
        //            $("#divPayer").attr("style", "display:block;");
        //        }
        //    }
        //} catch (e) {

        //}

    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function SetPreAuthLetEnable_Payer() {
    try {
        var btntype = document.getElementById('imgSignatureUpload');
        var Claim_No = document.getElementById('hdn_ClaimNo').value;
        var hdn_isPayer = $("#hdn_isPayer").val();
        if (hdn_isPayer == "1") {

            if ($("#ddlClaimStatusAction_new").val() == "10" || $("#ddlClaimStatusAction_new").val() == "3" || $("#ddlClaimStatusAction_new").val() == "11" || $("#ddlClaimStatusAction_new").val() == "12" || $("#ddlClaimStatusAction_new").val() == "44" || $("#ddlClaimStatusAction_new").val() == "5" || $("#ddlClaimStatusAction_new").val() == "43" || $("#ddlClaimStatusAction_new").val() == "4" || $("#ddlClaimStatusAction_new").val() == "13") {
                $("#btn_payerResponseLetter").removeAttr("disabled");
                $("#btn_payerResponseLetter").attr("onclick", "javascript:return clickUploadCtrl('AsyncPRespLetter');");
            }
            else {
                $("#btn_payerResponseLetter").attr("disabled", "disabled");
                $("#ApprovalAttachMentRemarks").text("");
            }
        }
        if (Claim_No != "0") {
            if ($("#ddlClaimStatusAction_new").val() == "1") {
                if (btntype != null) {
                    btntype.style.visibility = "visible";
                }
            }
            if ($("#ddlClaimStatusAction_new").val() != "1") {

                if (btntype != null) {
                    btntype.style.visibility = "hidden";
                }
            }
        }
        else {
            if (btntype != null) {
                btntype.style.visibility = "visible";
            }
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function CheckMobileNoLength(obj, len) {
    try {
        if (obj.value != '' && obj.value.length != len) {
            alert("Invalid Mobile Number.");
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function CheckRemoveConfirm(isClear) {
    try {
        var rbn = $('#RbnPackageBillItem');
        if (isClear) {
            if (!rbn.is(":hidden") && $('#RbnPackageBillItem input[type=radio]:checked').val() == 2) {
                var result = confirm("Are you sure to clear all the Package?");
                if (result == 0)
                    return false;
            }
            else
            {
                var result = confirm("Are you sure to clear all the Bill Items?");
                if (result == 0)
                    return false;
            }
        }
        else {
            var ItemsCheckBoxSelector = '#' + $.clientID("GridViewDetailedBillItem").attr('id') + ' input[id*="chkSelectB"]:checkbox';
            var AdditionalItemsSelector = '#' + $.clientID("GV_AddtionalBillItems").attr('id') + ' input[id*="chkSelectB"]:checkbox';
            var ExclusionItemSelector = '#' + $.clientID("GV_ExclusionItem").attr('id') + ' input[id*="chkSelectB"]:checkbox';
            var UnMappedItemsSelector = '#' + $.clientID("GV_UnMappedItems").attr('id') + ' input[id*="chkSelectB"]:checkbox';
            if ($(ItemsCheckBoxSelector).filter(":checked").length === 0 && $(AdditionalItemsSelector).filter(":checked").length === 0 &&
                $(ExclusionItemSelector).filter(":checked").length === 0 && $(UnMappedItemsSelector).filter(":checked").length === 0) {
                if (!rbn.is(":hidden"))
                    alert("Please select a package to remove.");
                else
                    alert("Please select atleast an item to remove.");
                return false;
            }
            else {
               
                if (!rbn.is(":hidden") && $('#RbnPackageBillItem input[type=radio]:checked').val() == 2) {
                       var result = confirm("Are you sure to remove the selected Package?");
                        if (result == 0)
                            return false;
                }
                else {
                    var result = confirm("Are you sure to remove the selected Bill Items?");
                    if (result == 0)
                        return false;
                }
            }
        }
        $('#divprogress').show();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}



function CheckRemovePharmacyConfirm(isClear) {
    try {
        if (isClear) {
            var result = confirm("Are you sure to clear all the Pharmacy Items?");
            if (result == 0)
                return false;
        }
        else {
            var ItemsCheckBoxSelector = '#GridViewPharmacybill input[id*="chkSelectB"]:checkbox';
            if ($(ItemsCheckBoxSelector).filter(":checked").length === 0) {
                alert("Please select atleast an item to remove.");
                return false;
            }
            else {
                var result = confirm("Are you sure to remove the selected Pharmacy Items?");
                if (result == 0)
                    return false;
            }
        }
        $('#divprogress').show();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");

    }
}

function CheckConfirm() {
    try {
        clickUploadCtrl("Async_BillUpload");
        return false;
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}


function CheckPharmacyConfirm() {
    try {
        var radiolist = document.getElementById("rblOverAppenPharmacy");
        var a = $('#rblOverAppenPharmacy input[type=radio]:checked').val();

        if (a == 0) {
            var result = confirm("Are you sure to APPEND the Bill Items");
            if (result == 0)
                return false;
        }
        if (a == 1) {
            var result = confirm("Are you sure to OVERWRITE the Bill Items");
            if (result == 0)
                return false;
        }
        $('#divprogress').show();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function OnMedicalBillUpload(obj) {
    try {
        if (obj.value.length > 25) {
            $('#sp_alcoholreportfilename1').html('File Name: <span title=\'' + obj.value + '\' class=\'fc_green\'>' + obj.value.substr(0, 25) + '&hellip;</span>');
        }
        else {
            $('#sp_alcoholreportfilename1').html('File Name: <span class=\'fc_green\'>' + obj.value + '</span>');
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function OnPharmacyBillUpload(obj) {
    try {
        if (obj.value.length > 15) {
            $('#sp_alcoholreportfilename2').html('File Name: <span title=\'' + obj.value + '\' class=\'fc_green\'>' + obj.value.substr(0, 15) + '&hellip;</span>');
        }
        else {
            $('#sp_alcoholreportfilename2').html('File Name: <span class=\'fc_green\'>' + obj.value + '</span>');
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function OnAdditionalMandDocu(obj) {
    try {
        if (obj.value.length > 50) {
            $('#lbl_AddFileName').html('File Name: <span title=\'' + obj.value + '\' class=\'fc_green\'>' + obj.value.substr(0, 49) + '&hellip;</span>');
        }
        else {
            $('#lbl_AddFileName').html('File Name: <span class=\'fc_green\'>' + obj.value + '</span>');
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}


function EnableDisablePED(obj, ctrl1, ctrl2, ctrl3) {
    try {
        var selectedValue = $('#' + obj.id + ' input[type=radio]:checked').val();
        if (selectedValue == "3") {
            $("#" + ctrl1).val('');
            $("#" + ctrl1).attr("disabled", true);
            $("#" + ctrl2).find('option:first').prop('selected', 'selected');
            $("#" + ctrl2).attr("disabled", true);
            //$("#" + ctrl2).css('background-color', "#f4f4f4");
            $("#" + ctrl3).val('');
            $("#" + ctrl3).attr("disabled", true);
            //$("#" + ctrl3).css('background-color', "#f4f4f4");

        }
        else {
            // $("#" + ctrl1).removeClass("disablecss");
            $("#" + ctrl1).attr("disabled", false);
            //$("#" + ctrl2).removeClass("disablecss");
            //$("#" + ctrl2).css('background-color', "white");
            $("#" + ctrl2).attr("disabled", false);
            //$("#" + ctrl3).removeClass("disablecss");
            $("#" + ctrl3).attr("disabled", false);
            //$("#" + ctrl3).css('background-color', "white");
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function txtPatientAmountValue_change(obj) {
    try {
        if (parseInt($(obj).val()) > 0) {
            $("#chkCoPayInclude").removeAttr("disabled");
        }
        else {
            $("#chkCoPayInclude").attr("checked", false);
            $("#chkCoPayInclude").attr("disabled", "disabled");
        }
        CalculateHospClaimedAmt();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function UncheckOtherillnesss() {
    try {
        if ($("#ch_Nonofthese").is(':checked')) {
            $("#ch_alcohol").attr('checked', false).attr('disabled', 'disabled');
            $("#ch_hiv").attr('checked', false).attr('disabled', 'disabled');
            $("#ch_Infertility").attr('checked', false).attr('disabled', 'disabled');
            $("#ch_cosmeticsurgery").attr('checked', false).attr('disabled', 'disabled');
            $("#ch_CongenitalExtDisease").attr('checked', false).attr('disabled', 'disabled');
            $("#ch_ISPInjury").attr('checked', false).attr('disabled', 'disabled');
            $("#ch_pregnancyRelated").attr('checked', false).attr('disabled', 'disabled');
        }
        else {
            $("#ch_alcohol").removeAttr("disabled");
            $("#ch_hiv").removeAttr("disabled");
            $("#ch_Infertility").removeAttr("disabled");
            $("#ch_cosmeticsurgery").removeAttr("disabled");
            $("#ch_CongenitalExtDisease").removeAttr("disabled");
            $("#ch_ISPInjury").removeAttr("disabled");
            $("#ch_pregnancyRelated").removeAttr("disabled");
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function ModalValidate(url) {
    try {
        window.open(url, "mywindow", "menubar=0,resizable=0,width=895,height=575");
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function ZoomOutProductPolicy() {
    try {
        $("#divppvalidation").toggleClass("ZoomOutPP");
        if ($("#divppvalidation").hasClass("divgridPPValidation")) {
            $("#divppvalidation").removeClass("divgridPPValidation bc_hgray").css({ "width": "100%", "height": "400px" });
            $("#divScroll").removeClass("divgridPPValidation bc_hgray").css({ "width": "100%", "height": "400px" });
        }
        else {
            $("#divppvalidation").addClass("divgridPPValidation bc_hgray").css({ "width": "100%", "height": $(document).height() });
            $("#divScroll").addClass("divgridPPValidation bc_hgray").css({ "width": "100%", "height": $(document).height() });
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function openModal(url, width, height) {
    try {
        var args;

        if (width == '' || width == null) { width = 450; }

        if (height == '' || height == null) { height = 350; }

        var winSettings = "center:yes;resizable:no;dialogHeight:" + height + "px;dialogWidth:" + width + "px;scroll:no;status:no"


        var args = window.showModalDialog(url, args, winSettings);

        args.parent.focus();
        //open1();
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function openWindow() {
    alert("calling");
    //window.open("Claims_History.aspx");
}

function OnPatientSignUpload() {
    try {
        var control = document.getElementById('flPatientSigUpload');
        var clientID = $('[id$=' + 'sp_patientsign' + ']')[0].id;

        var regexpr = /(.JPG|.JPEG|.TIFF|.TIF|.PNG|.BMP|.jpeg|.jpg|.tiff|.tif|.png|.bmp)$/;

        if (control.value.length > 3) {
            if (control.value.search(regexpr) == -1) {
                alert("Only jpg,png,bmp and tiff File Format is Allowed");
                return false;
            }
        }

        if (control.value.length > 25) {
            $('#' + clientID).html('File Name: <span title=\'' + control.value + '\' class=\'fc_green\'>' + control.value.substr(0, 25) + '&hellip;</span>');
        }
        else {
            $('#' + clientID).html('File Name: <span class=\'fc_green\'>' + control.value + '</span>');
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}


function OnDoctorSignUpload() {
    try {
        var control = document.getElementById('flDoctorSigUpload');
        var clientID = $('[id$=' + 'sp_doctorsign' + ']')[0].id;
        var regexpr = /(.JPG|.JPEG|.TIFF|.TIF|.PNG|.BMP|.jpeg|.jpg|.tiff|.tif|.png|.bmp)$/;

        if (control.value.length > 3) {
            if (control.value.search(regexpr) == -1) {
                alert("Only jpg,png,bmp and tiff File Format is Allowed");
                return false;
            }
        }
        if (control.value.length > 25) {
            $('#' + clientID).html('File Name: <span title=\'' + control.value + '\' class=\'fc_green\'>' + control.value.substr(0, 25) + '&hellip;</span>');
        }
        else {
            $('#' + clientID).html('File Name: <span class=\'fc_green\'>' + control.value + '</span>');
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function OnHospitalSealUpload() {
    try {
        var control = document.getElementById('flHospsealUpload');
        var clientID = $('[id$=' + 'sp_hospseal' + ']')[0].id;
        var regexpr = /(.JPG|.JPEG|.TIFF|.TIF|.PNG|.BMP|.jpeg|.jpg|.tiff|.tif|.png|.bmp)$/;

        if (control.value.length > 3) {
            if (control.value.search(regexpr) == -1) {
                alert("Only jpg,png,bmp and tiff File Format is Allowed");
                return false;
            }
        }
        if (control.value.length > 25) {
            $('#' + clientID).html('File Name: <span title=\'' + control.value + '\' class=\'fc_green\'>' + control.value.substr(0, 25) + '&hellip;</span>');
        }
        else {
            $('#' + clientID).html('File Name: <span class=\'fc_green\'>' + control.value + '</span>');
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function ConfirmSignCancelPopUp() {
    try {
        $('#sp_patientsign').html(' <span class=\'fc_green\'></span>');
        $('#sp_hospseal').html('<span class=\'fc_green\'></span>');
        $('#sp_doctorsign').html('<span class=\'fc_green\'></span>');
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function AssignClaimAmtHeader(txtClaimedAmt) {
    try {
        if ($('#ctl00_ContentPlaceHolder1_TabContainer_MemberInfo_TabPanel_MemberInfo_ddlPayerList').val() != '0') {
            $("#hdr_lblClaimedAmt").text(txtClaimedAmt.value);
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function CheckPayer() {
    try {
        if (!$("#imgUploadStar").is('[disabled=disabled]')) {
            var hdnSTAROldEntityCode = $("#hdnSTAROldEntityCode").val();
            var hdnOldEntityCode = $("#hdnOldEntityCode").val();
            var hdn_isPayer = $("#hdn_isPayer").val();
            if (hdnSTAROldEntityCode == hdnOldEntityCode && hdn_isPayer == "0") {
                var ddlValue = $("#ddlClaimStatusAction").val();

                if (ddlValue == "2" || ddlValue == "6" || ddlValue == "9" || ddlValue == "13" || ddlValue == "8" || ddlValue == "15") {
                    alert('Please upload attachments for STAR.');
                }
                else {
                    return false;
                }
            }
            else {
                return false;
            }
        }
        else {
            return false;
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function OnRdbCalimPedReasonChange() {
    try {
        var type = "";
        var txtcntrl = document.getElementById("txt_ClaimPedDetail");
        if ($("#Rdo_CalimPedReason").attr('checked') == "checked") {
            type = "1";
        }

        if (type == "1") {
            txtcntrl.disabled = false;
            txtcntrl.value = "";
        }
        else {
            txtcntrl.disabled = true;
            txtcntrl.value = "";
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function OnRdbClaimIsInjuryChange() {
    try {
        var type = "";
        var rdbcontrol = $("#Rdo_ClaimIsInjury").find("input[type='radio']");
        var txtcntrl = document.getElementById("Ddl_ClaimInjuryCause");
        if ($(rdbcontrol).attr('checked') == "checked") {
            type = $(rdbcontrol).attr('value');
        }
        if (type == "1") {
            txtcntrl.disabled = false;
            txtcntrl.value = "0";
            $(txtcntrl).removeClass("disablecss");
        }
        else {
            txtcntrl.disabled = true;
            txtcntrl.value = "0";
            $(txtcntrl).addClass("disablecss");
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function EnableHClaimedAmt() {
    try {
        if ($("#ddlClaimStatusAction option:selected").val() == 9 || $("#ddlClaimStatusAction option:selected").val() == 13) {
            $("#divHClaimedAmt").show();
        }
        else {
            if ($("#hdn_isPayer").val() != "1") {
                $("#divHClaimedAmt").hide();
            }
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function EnableHClaimedAmt_new() {
    try {
        if ($("#ddlClaimStatusAction_new option:selected").val() == 9 || $("#ddlClaimStatusAction_new option:selected").val() == 13) {
            $("#divHClaimedAmt").show();
        }
        else {
            if ($("#hdn_isPayer").val() != "1") {
                $("#divHClaimedAmt").hide();
            }
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}


function OnCorporateSelected(source, eventArgs) {

    if (eventArgs.get_value() != "0|Item not exist") {
        $("#hdnCorporateId").val(eventArgs.get_value());
    }
    else {
        $.clientID("txtCorporate").val("");
    }

}

function OnPatientCitySelected(source, eventArgs) {
    if (eventArgs != null) {
        $("#hdnCityId").val(eventArgs.get_value());
        PageMethods.GetState($("#hdnCityId").val(), onSucess_GetPatState, onError_GetPatState);
    }
}

function OnPriMemCitySelected(source, eventArgs) {
    if (eventArgs != null) {
        $("#hdnPriMemCity").val(eventArgs.get_value());
        PageMethods.GetState($("#hdnPriMemCity").val(), onSucess_GetPriMemState, onError_GetPatState);
    }
}

function ItemAutoSelected(source, eventArgs) {
    var txtid = source.get_element().id;
    var itemname = eventArgs.get_text();
    var items = eventArgs.get_value().split('|');
    document.getElementById('Hid_Itemid').value = items[0];
    document.getElementById('Hid_ItemCode').value = items[1];
    document.getElementById('Hid_ItemName').value = itemname;
    if (itemname.length > 0 && itemname != "Item not exist.") {
        document.getElementById(txtid).value = itemname;
    }
    else {
        document.getElementById(txtid).value = "";
    }

    if (items.length > 2) {
        $('#' + 'Hdn_ChargeType').val(items[2]);
    }

    $("#btnBillItemSelect").click();
}

function ItemCPackageSelected(source, eventArgs) {
    try {

        var txtid = source.get_element().id;
        var itemname = eventArgs.get_text();
        var items = eventArgs.get_value().split('|');
        document.getElementById('Hid_CItemid').value = items[0];
        document.getElementById('Hid_CItemCode').value = items[1];
        document.getElementById('Hid_CItemName').value = itemname;
        if (itemname.length > 0 && itemname != "Item not exist.") {
            document.getElementById(txtid).value = itemname;
        }
        else {
            document.getElementById(txtid).value = "";
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }

}

function tarrifSelected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value().split("~");
    $("#hdnMainTariff").val("0");
    if (icdcode.length > 0) {
        document.getElementById('hdntariff1code').value = icdcode[1];
        document.getElementById('HdnProviderTariff1Code').value = icdcode[0];
        $("#txtTariff1_Amt").val(icdcode[2]);
    }
    $("#btnTariffSelect").click();
}

function tarrifSelected_1(source, eventArgs) {
    var $elementID = source.get_element().id;
    $elementTr = $("#" + $elementID).closest("tr");
    $elementTxtRate = $elementTr.find("td input.PutValueInTextBox");
    $elementtxtTariffName = $elementTr.find("td input.txtTariffName");
    var v = eventArgs.get_value().split("~");
    if (v.length > 0) {
        if (CheckDuplicate(v[1])) {
            $elementTr.find('[id$="hdntariff1code_1"]').val(v[1]);
            $elementTr.find('[id$="HdnProviderTariff1Code_1"]').val(v[0]);
            //$elementTr.find('[id$="hdntarifftye_1"]').val(v[3]);
            //$elementTr.find('[id$="hdnmappingid_1"]').val(v[4]);
            $elementTxtRate.val(v[2]);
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

function tarrifMainSelected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value().split("~");
    $("#hdnMainTariff").val("1");
    if (icdcode.length > 0) {
        document.getElementById('hdntariff1code').value = icdcode[1];
        document.getElementById('HdnProviderTariff1Code').value = icdcode[0];
        $("#txtTariff1_Amt").val(icdcode[2]);
    }
    $.clientID("btnMainTariff").click();
}

function sec_tarrifSelected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value().split("~");
    if (icdcode.length > 0) {
        document.getElementById('hdntariffcode_sec').value = icdcode[1];
        document.getElementById('HdnProviderTariffCode_Sec').value = icdcode[0];
        $("#txtTariff2_Amt").val(icdcode[2]);
    }
    $("#btnTariffSelect_Sec").click();
}


function tariff3Selected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value().split("~");
    if (icdcode.length > 0) {
        document.getElementById('hdntariff3code').value = icdcode[1];
        document.getElementById('HdnPtariff3Code').value = icdcode[0];
        $("#txtTariff3_Amt").val(icdcode[2]);
    }
    $("#btntariff3").click();
}

function tariff4Selected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value().split("~");
    if (icdcode.length > 0) {
        document.getElementById('hdntariff4code').value = icdcode[1];
        document.getElementById('HdnPtariff4Code').value = icdcode[0];
        $("#txtTariff4_Amt").val(icdcode[2]);
    }
    $("#btntariff4").click();
}


function tariff5Selected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value().split("~");
    if (icdcode.length > 0) {
        document.getElementById('hdntariff5code').value = icdcode[1];
        document.getElementById('HdnPtariff5Code').value = icdcode[0];
        $("#txtTariff5_Amt").val(icdcode[2]);
    }
    $("#btntariff5").click();
}

function tariff6Selected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value().split("~");
    if (icdcode.length > 0) {
        document.getElementById('hdntariff6code').value = icdcode[1];
        document.getElementById('HdnPtariff6Code').value = icdcode[0];
        $("#txtTariff6_Amt").val(icdcode[2]);
    }
    $("#btntariff6").click();
}

function tariff7Selected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value().split("~");
    if (icdcode.length > 0) {
        document.getElementById('hdntariff7code').value = icdcode[1];
        document.getElementById('HdnPtariff7Code').value = icdcode[0];
        $("#txtTariff7_Amt").val(icdcode[2]);
    }
    $("#btntariff7").click();
}

function tariff8Selected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value().split("~");
    if (icdcode.length > 0) {
        document.getElementById('hdntariff8code').value = icdcode[1];
        document.getElementById('HdnPtariff8Code').value = icdcode[0];
        $("#txtTariff8_Amt").val(icdcode[2]);
    }
    $("#btntariff8").click();
}

function tariff9Selected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value().split("~");
    if (icdcode.length > 0) {
        document.getElementById('hdntariff9code').value = icdcode[1];
        document.getElementById('HdnPtariff9Code').value = icdcode[0];
        $("#txtTariff9_Amt").val(icdcode[2]);
    }
    $("#btntariff9").click();
}


function tariff10Selected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value().split("~");
    if (icdcode.length > 0) {
        document.getElementById('hdntariff10code').value = icdcode[1];
        document.getElementById('HdnPtariff10Code').value = icdcode[0];
        $("#txtTariff10_Amt").val(icdcode[2]);
    }
    $("#btntariff10").click();
}

function physicianelected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value();
    //$("#btngetPhysicianDetails").click();
}

function setTabIndex(index) {
    $.ajax({
        type: "POST",
        url: "ClaimSubmit_V2_1.aspx/SetVisibleTabIndex",
        data: "{tabIndex:" + index + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (msg) {
        }
    });
}

function OnAuthNoSelected(sender, args) {
    var preauthStatus = ''
    if (args === undefined) {
        $("#divprogress").show();
        if ($("#txtAuthNo").val() != '') {
            $.ajax({
                type: "POST",
                url: "ClaimSubmit_V2_1.aspx/GetPreAuthItems",
                data: "{prefixText:'" + $("#txtAuthNo").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var preauthStatus = '';
                    if (msg != '' && msg.length == 1) {
                        var objStatus = JSON.parse(msg);
                        preauthStatus = objStatus.Second.toUpperCase();
                    }
                    OnSelect_PreAuth(preauthStatus);
                }
            });
        }
        else {
            OnSelect_PreAuth('');
        }
    }
    else {
        preauthStatus = args.get_value();
        OnSelect_PreAuth(preauthStatus);
    }

}

function validateDate(ctrl) {
    //var patt = new RegExp(/(^(((0[1-9]|[12][0-8])[/](0[1-9]|1[012]))|((29|30|31)[/](0[13578]|1[02]))|((29|30)[/](0[4,6,9]|11)))[/](19|[2-9][0-9])\d\d$)|(^29[/]02[/](19|[2-9][0-9])(00|04|08|12|16|20|24|28|32|36|40|44|48|52|56|60|64|68|72|76|80|84|88|92|96)$)/);
    var patt = new RegExp(/^\d{2}[./-]\d{2}[./-]\d{4}$/);
    var res = patt.test(ctrl.value);

    if (res == false) {
        ctrl.value = "";
        alert("Invalid Date Format.");
    }
}

function openCourierDetails() {
    $('#IF_CourierDetails').attr("src", "CourierDetail.aspx");
    $(".middleLayer").toggle();
    $(".CourierPopUp").toggle();
}

function CloseCourierDetails() {
    $(".CourierPopUp").hide();
    return false;
}
function parseDate(val) {
    var preferEuro = (arguments.length == 2) ? arguments[1] : false;
    generalFormats = new Array('y-M-d', 'MMM d, y', 'MMM d,y', 'y-MMM-d', 'd-MMM-y', 'MMM d');
    monthFirst = new Array('M/d/y', 'M-d-y', 'M.d.y', 'MMM-d', 'M/d', 'M-d');
    dateFirst = new Array('d/M/y', 'd-M-y', 'd.M.y', 'd-MMM', 'd/M', 'd-M');
    var checkList = new Array('generalFormats', preferEuro ? 'dateFirst' : 'monthFirst', preferEuro ? 'monthFirst' : 'dateFirst');
    var d = null;
    for (var i = 0; i < checkList.length; i++) {
        var l = window[checkList[i]];
        for (var j = 0; j < l.length; j++) {
            d = getDateFromFormat(val, l[j]);
            if (d != 0) { return new Date(d); }
        }
    }
    return null;
}

function CalculateHospClaimedAmt() {
    try {
        if ($("#ddlClaimStatusAction").val() == "9" || $("#ddlClaimStatusAction").val() == "13") {
            var txtBillAmount = $.clientID("txtBillAmount").val();
            var patientPaidAmt = $("#txtPatientAmountValue").val();
            var providerDisc = $("#TxtProviderDisc").val();
            var mouDisc = $("#TxtMouDisc").val();
            var Discamt = parseFloat(providerDisc) + parseFloat(mouDisc)
            if ($("#TxtMouDisc").val()=="") {
                mouDisc = 0;
            }
            if ($("#TxtProviderDisc").val()=="") {
                providerDisc = 0;
            }
            if (patientPaidAmt != "" && parseInt(patientPaidAmt) <= 0) {
                //alert("Are you sure that the patient paid amount is ZERO?");
                patientPaidAmt = 0;
            }
            else if (patientPaidAmt == "") {
                patientPaidAmt = 0;
            }
            if (Discamt >= parseFloat(txtBillAmount)) {
                alert("Are you sure Discount amount greater than bill amt?");
            }
            if (txtBillAmount == "") {
                txtBillAmount = 0;
            }
            var hospClaimedAmt = parseFloat(txtBillAmount) - parseFloat(patientPaidAmt) - parseFloat(providerDisc) - parseFloat(mouDisc);

            if (hospClaimedAmt < 0) {
                hospClaimedAmt = 0;
            }
            $("#txtHclaimedAmt").val(hospClaimedAmt.toFixed(2));

        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function ShowStatusAlert(ddlClaimStatus) {
    try {
        if ($("#hdnIsHistory_View").val() == "0") {
            var blnIfPdSubmited = true;
            $("#ddlClaimStatusAction option").each(function (index) {
                if ($(this).val() == "2") {
                    blnIfPdSubmited = false;
                    return;
                }
            });

            if (!blnIfPdSubmited && $("#ddlClaimStatusAction").val() == '9' && $("#hdnBillStandard").val() != "1" && $("#hidDirectClaimSubmit").val() != "1" && $("#hidDirectClaimsStatus").val() != "1") {
                //if ($("#hidDirectClaimSubmit").val == 0) {
                alert('Select the "PD-Submit" for pre-discharge approval first.');
            }
            if ($("#ddlClaimStatusAction").val() == '9' || $("#ddlClaimStatusAction").val() == '13') {
                CalculateHospClaimedAmt();
            }
            else if ($("#hdn_isPayer").val() != "1") {
                $("#txtHclaimedAmt").val('0');
            }
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function ShowStatusAlert_new(ddlClaimStatus) {
    try {
        if ($("#hdnIsHistory_View").val() == "0") {
            var blnIfPdSubmited = true;
            $("#ddlClaimStatusAction_new option").each(function (index) {
                if ($(this).val() == "2") {
                    blnIfPdSubmited = false;
                    return;
                }
            });
            if (!blnIfPdSubmited && $("#ddlClaimStatusAction").val() == '9' && $("#hdnBillStandard").val() != "1" && $("#hidDirectClaimSubmit").val() != "1") {
                alert('Select the "PD-Submit" for pre-discharge approval first.');
            }
            if ($("#ddlClaimStatusAction_new").val() == '9' || $("#ddlClaimStatusAction_new").val() == '13') {
                CalculateHospClaimedAmt();
            }
            else if ($("#hdn_isPayer").val() != "1") {
                $("#txtHclaimedAmt").val('0');
            }
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function ClickPatientSign() {
    $("#divprogress").hide();
    $("#btnPatientSign").click();
}
function ClickDoctorSign() {
    $("#divprogress").hide();
    $("#btnDoctorSign").click();
}
function ClickHospSealSign() {
    $("#divprogress").hide();
    $("#btnHospitalSeal").click();
}
function SetCghsNameToClaim() {
    $.clientID("txtPatientFirstName").val($.clientID("CGHStxtPatientFirstName").val());
    $.clientID("txtPatientMiddleName").val($.clientID("CGHStxtPatientMiddleName").val());
    $.clientID("txtPatientLastName").val($.clientID("CGHStxtPatientLastName").val());
}
function SetCghsipnumberToClaim() {
    $.clientID("txt_Claimtypeipno").val($.clientID("CGHStxt_Claimtypeipno").val());
}
function SetCghsentitlementToClaim() {
    var i = $.clientID("CGHSddl_entitlement").val();
    $.clientID("ddl_entitlement").val(i).attr('selected', 'selected');
}
function SetCghsdiaToClaim() {
    $.clientID("txt_ClaimPrimaryDiag").val($.clientID("CGHStxt_ClaimPrimaryDiag").val());
}
function SetCghsAdmissiontypeToClaim() {
    var i = $.clientID("CGHSDDL_Claimtypeadmission").val();
    $.clientID("DDL_Claimtypeadmission").val(i).attr('selected', 'selected');
}
function SetCghsBillnoToClaim() {
    $.clientID("txt_BillNumber").val($.clientID("CGHStxt_BillNumber").val());
}
function SetCghsBilldateToClaim() {
    $.clientID("TxtBillDate").val($.clientID("CGHSTxtBillDate").val());
}
function SetCghsDischargeToClaim() {
    $.clientID("txt_ClaimDischarge").val($.clientID("CGHStxt_ClaimDischarge").val());
}
function SetCghsDischargeTimeToClaim() {
    $.clientID("Txt_Admission_DischargeTime").val($.clientID("CGHSTxt_Admission_DischargeTime").val());
}
function SetCghsAdmissionToClaim() {
    $.clientID("txt_Claimadmission").val($.clientID("CGHStxt_Claimadmission").val());
}
function SetCghsAdmissionTimeToClaim() {
    $.clientID("txtAdmissionTime").val($.clientID("CGHStxtAdmissionTime").val());
}

function SetCghsGenderToClaim() {
    var i = $.clientID("CGHSddlGender").val();
    $.clientID("ddlGender").val(i).attr('selected', 'selected');
}
function SetAgeToClaim() {
    $.clientID("txtAge_Year").val($.clientID("CGHStxtAge_Year").val());
    $.clientID("txtAge_Month").val($.clientID("CGHStxtAge_Month").val());
    $.clientID("txtAge_Day").val($.clientID("CGHStxtAge_Day").val());
}
function SetCghsRelationToClaim() {
    var i = $.clientID("CGHSddlRelation").val();
    $.clientID("ddlRelation").val(i).attr('selected', 'selected');
}
function SetAddressToClaim() {
    $.clientID("txtAddress").val($.clientID("CGHStxtAddress").val());
}
function SetPincodeToClaim() {
    $.clientID("txtPostalCode").val($.clientID("CGHStxtPostalCode").val());
}
function SetMobilenoToClaim() {
    $.clientID("txtMobile").val($.clientID("CGHStxtMobile").val());
}
function SetMailToClaim() {
    $.clientID("txtMail").val($.clientID("CGHStxtMail").val());
}
function SetroomtypeToClaim() {
    var i = $.clientID("CGHSddlroomtype").val();
    $.clientID("ddlroomtype").val(i).attr('selected', 'selected');
}
function SetCityToClaim() {
    $.clientID("txtPatientCity").val($.clientID("CGHStxtPatientCity").val());
}

function OnAilmentSelected(source, eventArgs) {
    if (eventArgs.get_value() == "0") {
        $.clientID("txt_ClaimAilment").val("");
    }
}
function OnPreauthFinalDiagSelected(source, eventArgs) {
    if (eventArgs.get_value() == "0") {
        $.clientID("txt_PreauthFinalDiag").val("");
    }
}
function OnPreauthFinalTreatmentSelected(source, eventArgs) {
    if (eventArgs.get_value() == "0") {
        $.clientID("txt_PreauthFinalTreatment").val("");
    }
}
function OnClaimPrimaryDiagSelected(source, eventArgs) {
    var itemname = eventArgs.get_value();
    $.clientID("hdnDiagCode").val(itemname);
    if (eventArgs.get_value() == "0") {
        $.clientID("txt_ClaimPrimaryDiag").val("");
    }
}
function OnClaimPrimaryTreatmentSelected(source, eventArgs) {
    if (eventArgs.get_value() == "0") {
        $.clientID("txt_ClaimPrimaryTreatment").val("");
    }
}
function OnCGHSClaimPrimaryDiagSelected(source, eventArgs) {
    if (eventArgs.get_value() == "0") {
        $.clientID("CGHStxt_ClaimPrimaryDiag").val("");
    }
}

function txt_sec_Tariff_Onchange() {
    try {
        if (document.getElementById('txt_Tariff_sec').value == "") {
            $("#hdntariffrno").val('2');
            $("#hdnremovetariffid").val(document.getElementById('hdntariffcode_sec').value);
            document.getElementById('HdnProviderTariffCode_Sec').value = 0;
            $("#btnTariffSelect_Sec").click();
            $("#btnremovetariff").click();

        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function txt_third_Tariff_Onchange() {
    try {
        if (document.getElementById('txttariff3').value == "") {
            $("#hdntariffrno").val('3');
            $("#hdnremovetariffid").val(document.getElementById('hdntariff3code').value);
            document.getElementById('HdnPtariff3Code').value = 0;
            $("#btntariff3_Click").click();
            $("#btnremovetariff").click();
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}



function txt_fourth_Tariff_Onchange() {
    try {
        if (document.getElementById('txttariff4').value == "") {
            $("#hdntariffrno").val('4');
            $("#hdnremovetariffid").val(document.getElementById('hdntariff4code').value);
            document.getElementById('HdnPtariff4Code').value = 0;
            $("#btntariff4_Click").click();
            $("#btnremovetariff").click();
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}



function txt_fifth_Tariff_Onchange() {
    try {
        if (document.getElementById('txttariff5').value == "") {
            $("#hdntariffrno").val('5');
            $("#hdnremovetariffid").val(document.getElementById('hdntariff5code').value);
            document.getElementById('HdnPtariff5Code').value = 0;
            $("#btntariff5_Click").click();
            $("#btnremovetariff").click();
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}



function txt_sixth_Tariff_Onchange() {
    try {
        if (document.getElementById('txttariff6').value == "") {
            $("#hdntariffrno").val('6');
            $("#hdnremovetariffid").val(document.getElementById('hdntariff6code').value);
            document.getElementById('HdnPtariff6Code').value = 0;
            $("#btntariff6_Click").click();
            $("#btnremovetariff").click();
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}




function txt_seventh_Tariff_Onchange() {
    try {
        if (document.getElementById('txttariff7').value == "") {
            $("#hdntariffrno").val('7');
            $("#hdnremovetariffid").val(document.getElementById('hdntariff7code').value);
            document.getElementById('HdnPtariff7Code').value = 0;
            $("#btntariff7_Click").click();
            $("#btnremovetariff").click();
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}


function txt_eigth_Tariff_Onchange() {
    try {
        if (document.getElementById('txttariff8').value == "") {
            $("#hdntariffrno").val('8');
            $("#hdnremovetariffid").val(document.getElementById('hdntariff8code').value);
            document.getElementById('HdnPtariff8Code').value = 0;
            $("#btntariff8_Click").click();
            $("#btnremovetariff").click();
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}


function txt_nineth_Tariff_Onchange() {
    try {
        if (document.getElementById('txttariff9').value == "") {
            $("#hdntariffrno").val('9');
            $("#hdnremovetariffid").val(document.getElementById('hdntariff9code').value);
            document.getElementById('HdnPtariff9Code').value = 0;
            $("#btntariff9_Click").click();
            $("#btnremovetariff").click();
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}



function txt_tenth_Tariff_Onchange() {
    try {
        if (document.getElementById('txttariff10').value == "") {
            $("#hdntariffrno").val('10');
            $("#hdnremovetariffid").val(document.getElementById('hdntariff10code').value);
            document.getElementById('HdnPtariff10Code').value = 0;
            $("#btntariff10_Click").click();
            $("#btnremovetariff").click();
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function IRDARbnChange()
{
    try {
        if(confirm("Data will lost if you have entered the data.Are you sure  want to continue?"))
        {
            $('#btnrbnPackBillItem').click();
        }
        else
        {
            if ($('#RbnPackageBillItem input[type=radio]:checked').val() == 2)
                ($("[id*=RbnPackageBillItem] label:contains('Summarized Bill')").closest("td").find("input")).attr("checked", "checked");
            else
                ($("[id*=RbnPackageBillItem] label:contains('Package')").closest("td").find("input")).attr("checked", "checked");

        }
    } catch (e) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

//bug id 6615
function Expand_Collapse_Auto(div, textbox, checkbox, grid, li, attachmentFile) {
    var divid = div;
    var expandCollapseliID = li;
    var expandcollapse = false;

    var Attachment_Details = ["global", "tariff", "bill", "addition", "pre-auth"];
    var index;

    if (attachmentFile == "true") {

        if ($('#' + divid + ' .buttonlink').val().length > 0) {
            expandcollapse = true;
        }
    }


    if (!expandcollapse) {
        var lino;
        if (divid == "divAttachmentDetail") {

            if ($("#GV_PreauthDoc tr") != null) {
                if ($("#GV_PreauthDoc tr").length - 1 > 0) {
                    index = 4;
                    expandcollapse = true;
                }
            }
            else if ($get("GV_GlobalDoc") != null) {
                if ($get("GV_GlobalDoc").rows.length - 1 > 0) {
                    expandcollapse = true;
                    index = 0;
                }
            }
            else if ($get("Gv_TariffDoc") != null) {

                if ($get("Gv_TariffDoc").rows.length - 1 > 0) {
                    index = 1;

                    expandcollapse = true;
                }
            }
            else if ($get("GV_BillDoc") != null) {
                if ($get("GV_BillDoc").rows.length - 1 > 0) {

                    index = 2;
                    expandcollapse = true;
                }
            }
            else if ($get("GV_AdditionalDoc") != null) {
                if ($get("GV_AdditionalDoc").rows.length - 1 > 0) {
                    index = 3;
                    expandcollapse = true;
                }

            }

        } else if (divid == "divPreProcedureDisease") {
            if ($('#' + divid + ' .pdctable tr td').length > 0) {
                expandcollapse = true;
            }
        }
        else if (divid == "divprocedure") {
            if ($('#' + divid + ' .GridView tr td').length > 0) {
                expandcollapse = true;
            }
        }
        else {
            if (grid == 'true') {
                if ($('#' + divid + ' table tr td').length > 0) {
                    expandcollapse = true;
                }
            }
        }
    }


    if (!expandcollapse) {
        if (textbox == 'true') {

            $('#' + divid + ' input[type=text]').each(function () {
                if ($(this).val().length > 0) {
                    expandcollapse = true;

                }
            });
        }
    }

    if (!expandcollapse) {
        if (checkbox == 'true') {
            $('#' + divid + ' input[type=checkbox]').each(function () {
                if ($(this).is(":checked")) {
                    expandcollapse = true;

                }
            });
        }
    }

    if (expandcollapse) {
        Expand_Collapse(li);
        expandcollapse = false;
        Show_Grid(Attachment_Details[index]);
    }
}
function Expand_Collapse(li) {
    $('#' + li).find('p.plus').toggle();
    $('#' + li).find('p.minus').toggle();
    $('#' + li).next().toggle();


    jQuery("html, body").animate({
        scrollTop: 0
    }, 900);

}
function Show_Grid(li) {
    $('#uploadtab li').each(function () {

        if ($(this).attr('title') == li) {

            $('#uploadtab a').removeClass('active');
            $('.upsubtab:visible').hide();
            $("#" + $(this).attr('title')).show();
            $(this).find('a').addClass('active');
            return;
        }
    });
}
function PayerPaidLetter_complete() {
    $("#divprogress").hide();
    $("#btn_UploadPayerPaidLetter").click();
}
//bug id 6615



