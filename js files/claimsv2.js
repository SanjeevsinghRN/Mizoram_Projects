        function TriggerFileUploadClick(id)
        {
            $("#"+id).click();
        }
        function TriggerGridFileUploadClick(id)
        {
            $("#"+id).click();
        }   
        function SingleRadiobtnSelect(ControlId,rdbtn)
        {
            $("#" + $("#" + ControlId)[0].id + ' input[type="radio"]').removeAttr('checked');
            $(rdbtn).attr('checked', true);
            //$('#'+$("#"+ControlId)[0].id+' input[id="'+rdbtn.id+'"]').attr('checked','checked');
        }
       
         function ToFixedDecimal(obj,size)
        {
            if(obj.value!="")
                obj.value= Number(obj.value).toFixed(size);
        }
         function DisableTotalAmount()
        {
    
            if($("#Txt_BillRate").val()!="")
            {
                $("#txt_BillAmount").attr("disabled", "disabled");
            }
            else
            {
                $("#txt_BillAmount").removeAttr("disabled");
            }
        }   
 ForceDecimalNumericRules = function(obj,evt) {
            //alert($(obj).attr('MaxLength'));
            var keyCode = (evt.which) ? evt.which : (window.event) ? window.event.keyCode : -1;            
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8) || (keyCode == 46) || (keyCode == -1) ) {
                returnValue = true;
                var str = obj.value;
                if(!(/(\.)\1/.test(str)))
                {                    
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
                else        
                {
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

        function AllowOnlyNumber(obj)
        {
            obj.value = obj.value.replace(/[^0-9\.]/g,'');       
        }

function SetReCalculate()
{
    $("#hdn_reCalculate").val("1");
}

 // datepart: 'y', 'm', 'w', 'd', 'h', 'n', 's'
Date.dateDiff = function(datepart, fromdate, todate) {	
  datepart = datepart.toLowerCase();	
  var diff = todate - fromdate;	
  var divideBy = { w:604800000, 
                   d:86400000, 
                   h:3600000, 
                   n:60000, 
                   s:1000 };	
  
  return Math.floor( diff/divideBy[datepart]);
}

function ApplyDisablecss()
{
    $(function() {
    //Apply css class for all input control where attribute is disabled.
    $('input[disabled="disabled"]').each(function() {
        $(this).addClass("disablecss");
        $(this).css("cursor","text");
        $(this).css("border","1px solid #D2CAA6");
        if($(this).hasClass("watermarked"))
        {
            $(this).val("");
        }
    });
    
    //Apply css class for all anchor control where attribute is disabled.
    $('a[disabled="disabled"]').each(function() {
        $(this).addClass("disablecss");
        $(this).css("cursor","text");   
        $(this).css("text-decoration","none");
        $(this).css("color","gray");   
    });
    
    
    //Apply css class for all select control where attribute is disabled.
    $('select[disabled="disabled"]').each(function() 
    {
        $(this).addClass("disablecss");
        $(this).css("border","1px solid #D2CAA6");
    });
    
     //Apply css class for all textarea control where attribute is disabled.
    $('textarea[disabled="disabled"]').each(function() 
    {
        $(this).addClass("disablecss");
    });    
   

    });
    
    }
    function GetPreviousClaimV() {
        var Msg = '';
        var flag = false;
        if (document.getElementById("txtMemberID").value.trim() == '' ||
         document.getElementById("txtMemberID").value.trim() == 'Enter Member ID') {
            $find('BhtxtMemberID').set_WatermarkText('Enter Member ID');
            flag = true;
            Msg = Msg + ' Member ID,';
        }
        if (document.getElementById("txt_Claimadmission").value.trim() == '') {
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


    function AssignToPopupStatus() {
        var Hid = document.getElementById("HDNPopupStatus").id;
        $('#' + Hid).val('1');
    }

    function ShowProgress_SearchDisease() {
        if ($('#ddlPayerList').val() == '0') {
            alert('Please Select The Payer.');
            return false;
        }
        if (document.getElementById("txtsearch2").value.trim() == '' ||
                 document.getElementById("txtsearch2").value.trim() == 'Enter Code/Name') {
            document.getElementById("lbltxtsearch2Error").innerHTML = 'Enter Search Keyword.';
            $('#Descandsese').hide();
            $find('Bhtxtsearch2').set_WatermarkText('Enter Code/Name');
            return false;
        }
        else if (document.getElementById("txtsearch2").value.trim().length < 3) {
            document.getElementById("lbltxtsearch2Error").innerHTML = 'Enter at least 3 characters.';
            $('#Descandsese').hide();
            $find('Bhtxtsearch2').set_WatermarkText('Enter Code/Name');
            return false;
        }
        $('#DivSearch_Disease').show();
        AssignToPopupStatus();
        return true;
    }

    function ShowProgress_SearchProCedure() {
        if ($('#ddlPayerList').val() == '0') {
            alert('Please Select The Payer.');
            return false;
        }
        if (document.getElementById("txtsearch3").value.trim() == '' ||
                 document.getElementById("txtsearch3").value.trim() == 'Enter Code/Name') {
            document.getElementById("lbltxtSearchProError").innerHTML = 'Enter Search Keyword.';
            $('#GridView14').hide();
            $find('Bhtxtsearch3').set_WatermarkText('Enter Code/Name');
            return false;
        }
        else if (document.getElementById("txtsearch3").value.trim().length < 3) {
            document.getElementById("lbltxtSearchProError").innerHTML = 'Enter at least 3 characters.';
            $('#GridView14').hide();
            $find('Bhtxtsearch3').set_WatermarkText('Enter Code/Name');
            return false;
        }
        $('#DivSearchPro').show();
        AssignToPopupStatus();
        return true;
    }

    function ShowProgress_Update() {
        $('#DivProgress_Update').show();
    }


    function PreRowno(sender, crl) {
        var Divid = sender.id.replace('rdSelectpreauth', crl);
        var Divid1 = sender.id.replace('rdSelectpreauth', 'preauthStatus');
        var grid = document.getElementById("Grdpreauth");
        var Hid = document.getElementById("hdnpreauthgridrowid").id;
        $('#' + Hid).val($("#" + Divid).text().trim());
        $("#hdnPreauthStatus").val($("#" + Divid1).text().trim());
    }
    function ReferDocRowno(sender, crl) {
        var Divid = sender.id.replace('rdSelectReferdoc', crl);
        var grid = document.getElementById("grdReferDoc");
        var Hid = document.getElementById("hdnDocrowid").id;
        $('#' + Hid).val($("#" + Divid).text().trim());
    }

    function AutoSelectPrimarytariff() {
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

    function TglRow(ctl) {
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

    function TglRowByName(ctl) {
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
    function ExpandCollapse(obj, linkid) {
        $("#" + obj).toggle();
        if ($("#" + obj).is(':visible')) {
            $("#" + linkid).text("-");
        }
        else {
            $("#" + linkid).text("+");
        }
        if ($("#hdn_useraction").val() == "")
            $("#hdn_useraction").val(obj + "," + linkid);
        else
            $("#hdn_useraction").val($("#hdn_useraction").val() + "|" + obj + "," + linkid);
    }
    function showPrdName(Id) {
        alert($("#" + Id).text());
    }
    function ExpandCollapseList(obj, linkid) {
        $("#" + obj).toggle();
        if ($("#" + obj).is(':visible')) {
            $("#" + linkid).text("-");
        }
        else {
            $("#" + linkid).text("+");
        }
    }
    function updateUserAction() {
        if ($("#hdn_useraction").val() != "") {
            var splitstr = $("#hdn_useraction").val().split('|');
            for (var i = 0; i < splitstr.length; i++) {
                var ids = splitstr[i].split(',');
                ExpandCollapseList(ids[0], ids[1]);
            }
        }
    }

    function ZoomOut() {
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

    function OnApprovedChange(hdnid) {
        $('#' + hdnid).val("1");
    }
    function ShowGridDivs(objID, sender) {
        if (document.getElementById(sender).title == "Expand All") {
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
        return false;
    }

    function Toggle_Click() {
        if ($("#hdnToggleFlag").val() == 1) {
            $("#hdnToggleFlag").val("2");
        }
        else {
            $("#hdnToggleFlag").val("1");
        }
        return true;
    }

    function btnTariffDet_close_OnClick() {
        if ($("#hdn_zoom").val() == "1") {
            ZoomOut();
        }
        return true;
    }

    function textCounter(field, countfield, maxlimit, evt) {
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
        //  else
        //  {
        //    countfield.value = maxlimit - field.value.length;
        //  }
    }
    function MultibleDocFileSelected() {
        $("#btn_MultiDocUpload_Onchange").click();
    }
    function ActionTabClick() {        
        if ($("#lblHistoryID").text().indexOf('History')>-1) {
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

    function TriggerFileUploadClick(id) {

        $("#" + id).click();
    }


    function DisablePharmacyTotalAmount() {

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
    function DisablePharmacyRateandUnit() {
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

    function UnCheckAllCheckboxes(ControlId) {
        $("#" + $("#" + ControlId)[0].id + ' input[type="checkbox"]').removeAttr('checked');
    }
    function UnSelectAllRadio(ControlId) {
        $("#" + $("#" + ControlId)[0].id + ' input[type="radio"]').removeAttr('checked');
    }

    document.write(getCalendarStyles());
    var calDateOfBirth = new Calendar_V2("divDateOfBirth");
    calDateOfBirth.setReturnFunction("txtDateOfBirth_Change");
    var AdmissionDateCal = new Calendar_V2("divAdmissionDateCal");
    AdmissionDateCal.setReturnFunction("ClaimadmissionDate_Change");
    var BillDateCal = new Calendar_V2("DivBillDateCal");
    var DeliveryDateCal = new Calendar_V2("divDeliveryDateCal");
    var DischargeDateCal = new Calendar_V2("divDischargeDateCal");
    var EDDCal = new Calendar_V2("divEDDCal");
    var dateofinjurycal = new Calendar_V2("caldiv_dateofinjury");
    var Surgerycal = new Calendar_V2("divSurgery");
    var LMPCal = new Calendar_V2("divLMP");
    DischargeDateCal.setReturnFunction("ClaimDischargeDate_Change");
    var cal_dos_pri = new Calendar_V2("divSurgery_pri");
    var cal_dos_sec = new Calendar_V2("divSurgery_sec");
    var cal_tariff3 = new Calendar_V2("tariff3_divSurgerycal");
    var cal_tariff4 = new Calendar_V2("tariff4_divSurgerycal");
    var cal_tariff5 = new Calendar_V2("tariff5_divSurgerycal");
    var cal_tariff6 = new Calendar_V2("tariff6_divSurgerycal");
    var cal_tariff7 = new Calendar_V2("tariff7_divSurgerycal");
    var cal_tariff8 = new Calendar_V2("tariff8_divSurgerycal");
    var cal_tariff9 = new Calendar_V2("tariff9_divSurgerycal");
    var cal_tariff10 = new Calendar_V2("tariff10_divSurgerycal");
    cal_dos_pri.setReturnFunction("primarysurgerydate_Change");
    cal_dos_sec.setReturnFunction("secondarysurgerydate_Change");
    var calimg_dateofinjury = new Calendar_V2("caldiv_dateofinjury");
    var billitemDateCal = new Calendar_V2("divbillitemDateCal");
    var PharmacyItemCal = new Calendar_V2("caldiv_PharmacyItem");

    function primarysurgerydate_Change(year, month, day) {
        var surgerydate = new Date(year, month - 1, day, 0, 0, 0);
        document.getElementById('txtSurgeryDate_pri').value = formatDate(surgerydate, 'dd/MM/yyyy');
        $("#hdn_reCalculate").val("1");
        $("#hdn_reBucketing").val("1");
        return false;
    }

    function secondarysurgerydate_Change(year, month, day) {
        var surgerydate = new Date(year, month - 1, day, 0, 0, 0);
        document.getElementById('txtSurgeryDate_sec').value = formatDate(surgerydate, 'dd/MM/yyyy');
        $("#hdn_reCalculate").val("1");
        return false;
    }

    function SelectAdmissionDate() {
        cal6x.select(document.getElementById('txt_Claimadmission'), 'a5', 'dd/MM/yyyy');
        return false
    }
    function ClaimDischargeDate_Change(year, month, day) {
        var dischargeDate = new Date(year, month - 1, day, 0, 0, 0);
        document.getElementById('txt_ClaimDischarge').value = formatDate(dischargeDate, 'dd/MM/yyyy');
        $("#hdn_reCalculate").val("1");
        $("#hdn_reBucketing").val("1");
    }


    function ClaimadmissionDate_Change(year, month, day) {
        var admissionDate = new Date(year, month - 1, day, 0, 0, 0);
        document.getElementById('txt_Claimadmission').value = formatDate(admissionDate, 'dd/MM/yyyy');
        $("#hdn_reCalculate").val("1");
        $("#hdn_reBucketing").val("1");
        return false;
    }
    function aDateOfBirth_Click() {
        calDateOfBirth.select(document.getElementById('txtDateOfBirth'), 'aDateOfBirth', 'dd/MM/yyyy');
        return false;
    }

    function txtDateOfBirth_Change(year, month, day) {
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

    function CompareAdmissionDateofBirth(dob, admission) {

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
    function SelectAllCheckboxes(ControlId, chekbox) {
        if (chekbox.checked) {
            $("#" + $("#" + ControlId)[0].id + ' input[type="checkbox"]').attr('checked', 'checked');
        }
        else {
            $("#" + $("#" + ControlId)[0].id + ' input[type="checkbox"]').removeAttr('checked');
        }
    }
    function SelecAllprint(ControlId, chekbox, hdn, f) {
        var len = 0; 
        if (chekbox.checked) {
            $("#" + $("#" + ControlId)[0].id).find('tr').each(function (row) {
                if ($(this).find("input:hidden[id$='" + hdn + "']").val() != ''
                  && $(this).find("input:hidden[id$='" + hdn + "']").val() != null
                   && !$(this).find("input[type='checkbox']").prop('disabled')) {
                    $(this).find("input[type='checkbox']").attr('checked', 'checked');
                    len = len + 1;
                }
            });
        }
        else {
            $("#" + $("#" + ControlId)[0].id + ' input[type="checkbox"]').removeAttr('checked');
        }
    }
    function Uncheckbox(ControlId, chekbox, chk, hdn, f) {
        if (!chekbox.checked) {
            var cid = $("#" + ControlId)[0].id + '_ctl01_chkAllB';
            $("#" + cid).attr("checked", false);
        }
    }
    function CalculateAge() {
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

    function CheckText() {
        var b = document.getElementById("txt_Tariff");
        var a = document.getElementById("TabContainer_Hospitalization_TabPanel_Diagnosis_Details_Button30");
        if (b.value.length <= 0) {
            a.disabled = false;
        }
        else {
            a.disabled = true;
        }
    }

    function diseasepanel() {
        $find('DescandDesease1').show();
        var pnlPopup = $get('DescandDesease1');
        var x = 350;
        var y = document.body.scrollHeight;
        Sys.UI.DomElement.setLocation(pnlPopup, x, 500);


        return false;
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

    function ConfirmRemoveDisease() {
        if (confirm("Do you want to remove it?")) {
            var gridpro = document.getElementById("GridViewProcdure");
            var girdDisease = document.getElementById("GridView5");
            var Pflag = false;
            var Dflag = false;
            if (gridpro.rows.length > 1 || girdDisease.rows.length > 1) {
                //Procedure
                $("#GridViewProcdure input[id*='chkSelect']:checkbox").each(function (index) {
                    if ($(this).is(':checked')) {
                        Pflag = true;
                        return false;
                    }
                    else {
                        Pflag = false;
                    }
                });

                //Disease
                $("#GridView5 input[id*='chkSelect']:checkbox").each(function (index) {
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


    function closedisease() {

        $find('DescandDesease1').hide();
    }
    function SetAge(dateString) {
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
        $find('txtWatermarkYear').set_Text('Year(s)');
        $("#txtAge_Year").val(yearAge);
        $find('txtWatermarkMonth').set_Text('Month(s)');
        $("#txtAge_Month").val(monthAge);
        $find('txtWatermarkDay').set_Text('Day(s)');
        $("#txtAge_Day").val(dateAge);
    }



    

    function isValidDate(sText) {
        var reDate = /(?:0[1-9]|[12][0-9]|3[01])\/(?:0[1-9]|1[0-2])\/(?:19|20\d{2})/;
        return reDate.test(sText);
    }

    
    function Exit_ConfirmMsg() {
        if (confirm("Changes made in the claim form will be lost. Do you wish to proceed?")) {
            return true;
        }
        else {
            return false;
        }
        return false;
    }


    function txt_Tariff_Onchange() {
        //document.getElementById('hdntariffcode').value = 0;      
        var text = document.getElementById('txt_Tariff').value;
        if (text.length == 0) {
            $("#hidebutton").click();
        }
        else {
            $("#btnTariffSelect").click();
        }
    }

    function txt_sec_Tariff_Onchange() {       
        if (document.getElementById('txt_Tariff_sec').value == "") {
            document.getElementById('HdnProviderTariffCode_Sec').value = 0;
            $("#btnTariffSelect_Sec").click();
        }
    }

    function SearchBlur() {
      
    }

    //define Decimal numeric restriction  
    function visiblediv(divid, tabid) {
        $("div[name='tab']").each(function () { $("#" + this.id).removeClass($("#" + this.id).attr("type") + "_active").addClass($("#" + this.id).attr("type")); })
        $("#" + tabid.id).removeClass($("#" + tabid.id).attr("type")).addClass($("#" + tabid.id).attr("type") + "_active");
        $("div[name='leftpane']").hide();
        $("#" + divid).fadeIn();
    }

    function calculate() {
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

    function btnPreauthAdd_OnClientClick() {
        var grid = document.getElementById("Grdpreauth");
        var Rno = parseInt(document.getElementById("hdnpreauthgridrowid").value);
        var strAuthNo = $(grid.rows[Rno].cells[1]).text();
        $find("txtWatermarkExtender_AuthNo").set_Text(" ");
        $("#txtAuthNo").val(strAuthNo);
        OnSelect_PreAuth(document.getElementById("hdnPreauthStatus").value);
    }

    function OnSelect_PreAuth(preauthStatus) {
        if (preauthStatus == "EMERGENCY" || preauthStatus == "ENHANCE" || preauthStatus == "ENHANCE" || preauthStatus == "INFO SUBMITTED"
            || preauthStatus == "RECONSIDER" || preauthStatus == "SUBMITTED") {
            var r = confirm("Payer has not responded to your earlier request. Earlier request will get cancelled if you proceed. Do you wish to continue?");
            if (r == true) {
                document.getElementById("hdnCancelPreauth_Status").value = 1;
                var btnAuthNo = document.getElementById('btnAuthNo');
                $("#divprogress").show();
                btnAuthNo.click();
            }
            else {
                $find("txtWatermarkExtender_AuthNo").set_Text(" ");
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
        }
    }



   

    function OnPatientCityChanged(obj) {
        PageMethods.IsCityExists($(obj).val(), onSucess_PatientCityChanged, onError_PatientCityChanged)
    }

    function onSucess_PatientCityChanged(result) {
        if (!result) {
            $("#hdnCityId").val('0');
            $("#txt_pat_state").val('');
        }
        else {
            if ($("#txt_pat_state").val() == '') {
                PageMethods.GetState($("#hdnCityId").val(), onSucess_GetPatState, onError_GetPatState);
            }
        }
    }

    function onError_PatientCityChanged(result) {

    }

   

    function onSucess_GetPatState(result) {
        $("#txt_pat_state").val(result.toUpperCase());
    }

    function onError_GetPatState(result) {
        alert("Failed to get state.");
    }

    

    function onSucess_GetPriMemState(result) {
        $("#txtPrimaryMemberState").val(result.toUpperCase());
    }
    

    function btnSelect_Click() {
        var corpName = $("#hdnCorporateName").val();
        var corpId = $("#hdnCorporateId").val();
        if (corpName != "") {
            corpName = corpName.replace('&amp;', '&');
            $find('txtWatermarkCorporate').set_Text('Enter Corporate');
            $("#txtCorporate").val(corpName);
        }
    }

    function ShowValidateSummary() {
        if ($("#hdn_reCalculate").val() == "1") {
            $('#divprogress').show();
            var btnClaimValidation = document.getElementById('btnClaimValidation');
            $("#btnClaimValidation").click();
        }
    }
    function ValidateBillItem() {
        if ($("#hdn_reBucketing").val() == "1") {
            //$('#divprogress').show();
            $("#btnMedicalBillItemValidation").click();
        }
    }

    function ValidateDocName() {
        if (document.getElementById("txtAdditionalDoc").value == "") {
            alert("Enter Document Name");
            return false;
        }
    }
    function isNumberKey(sender, evt) {
        var txt = sender.value;
        var dotcontainer = txt.split('.');
        var charCode = (evt.which) ? evt.which : event.keyCode;
        if (!(dotcontainer.length == 1 && charCode == 46) && charCode > 31 && (charCode < 48 || charCode > 57))
            return false;

        return true;


    }

    function ClearItem(obj) {
        if (document.getElementById('Hid_ItemName').value != obj.value) {
            document.getElementById('Hid_Itemid').value = "0";
            obj.value = "";
        }
    }

    function CopyPatientDetails(chkPaitent) {
        if (chkPaitent.checked) {
            document.getElementById("txtPrimaryMemberFirstName").attr = "val";

            document.getElementById("txtPrimaryMemberFirstName").value = document.getElementById("txtPatientFirstName").value;
        }
    }
    function ValidateAttachmentFile(id) {
        $("#" + id).click();
    }

    function ValidateFile(id) {
        $("#" + id).click();
    }

    function AssignMandatoryCSS(ctrls, ctrlMandatory) {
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
    function EnableDisableNMI(ctrls, ctrlNMIEditable) {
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

    function pageLoad(sender, eventArgs) {
        EnableDisableNMI($("#hdnctrls").val(), $("#hdnctrlNMIValues").val());
        PageMethods.set_path('ClaimSubmit_V2_1.aspx');
    }


    function btnCorporateSearch_Click() {
        $('#frmCorporateLookup').attr("src", "ClaimSubmit_CorporateLookup.aspx?ClientID=TabPanel_MemberInfo");
    }

    function showModalPopUp() {
        openModal('../Claims/CourierDetail.aspx', '1100px', '920px');
    }
    //Bug id 4029
    function PrintPatientBillPopUp() {
        openModal('../Claims/PrintPatientBill.aspx', '1100px', '920px');
    }
    //end bug id 4029
    function validatecompare() {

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

    function CallTimeChanger(type) {
        $("#hdn_reCalculate").val("1");
        $("#hdn_reBucketing").val("1");
        $("#Hdn_RefetchClaimData").val("1");
    }

    function Claimtypeadmission_Click() {
        if ($("#hdn_Is_CGHS").val() == "1") {
            SetReCalculate();
        }

        if ($('select[id$=ddlGender]').val() == 1) //Female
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
            $("#txtEDD").val('');
            $('select[id$=ddlDeliveryMode]').val('0');
            $("#txtP").val('');
            $("#txtL").val('');
            $("#txtA").val('');
            $("#txtLMP").val('');
            $("#txt_ClaimGravidastatus").val('');
        }
        else if ($('select[id$=ddlGender]').val() == 2)//Male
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

    function Show24HrsAlert() {
        if ($("#DDL_Claimtypeadmission").val() != 3) // Non-DayCare
        {
            var ATimeSplit = $("#txtAdmissionTime").val().replace("AM", "").replace("PM", "").split(':');
            if ($("#txt_Claimadmission").val() != "" && $("#txt_ClaimDischarge").val() != "") {
                var Adate = parseDate($("#txt_Claimadmission").val(), "d/M/y");
                Adate.setHours(ATimeSplit[0], ATimeSplit[1], "00");
                var DTimeSplit = $("#Txt_Admission_DischargeTime").val().replace("AM", "").replace("PM", "").split(':');
                var Ddate = parseDate($("#txt_ClaimDischarge").val(), "d/M/y");
                Ddate.setHours(DTimeSplit[0], DTimeSplit[1], "00");
                if (Date.dateDiff('h', Adate, Ddate) < 24) {
                    alert("The hospitalization duration is less than 24 hours.");
                }
            }
        }
    }

    function SRCAL() {
        $("#hdn_reCalculated_flag").val("1");
    }

    function SetReCalculate() {
        $("#hdn_reCalculate").val("1");
        $("#hdn_reCalculated_flag").val("1");
        $("#hdn_compute_Click").val("0");
    }

    function SetReBucketing() {
        $("#hdn_reBucketing").val("1");
    }


    function SetPreAuthLetEnable() {
        var btntype = document.getElementById('imgSignatureUpload');
        var Claim_No = document.getElementById('hdn_ClaimNo').value;
        var hdn_isPayer = $("#hdn_isPayer").val();
        if (hdn_isPayer == "1") {
            if ($("#ddlClaimStatusAction").val() == "10" || $("#ddlClaimStatusAction").val() == "3") {
                $("#ImgApprovalAttachment").attr("onclick", "TriggerFileUploadClick('Fileupload_ApprovalAttachment');");
                $("#ImgApprovalAttachment").attr("style", "color:blue;cursor:pointer;font-weight: normal;text-decoration: underline;");
            }
            else {
                $("#ImgApprovalAttachment").removeAttr("onclick");
                $("#ImgApprovalAttachment").attr("style", "color:gray;cursor:text;font-weight: normal;");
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
    }

    function CheckMobileNoLength(obj, len) {
        if (obj.value != '' && obj.value.length != len) {
            alert("Invalid Mobile Number.");
        }
    }

    function CheckRemoveConfirm(isClear) {
        if (isClear) {
            var result = confirm("Are you sure to clear all the Bill Items?");
            if (result == 0)
                return false;
        }
        else {
            var ItemsCheckBoxSelector = '#GridViewDetailedBillItem input[id*="chkSelectB"]:checkbox';
            var AdditionalItemsSelector = '#GV_AddtionalBillItems input[id*="chkSelectB"]:checkbox';
            var ExclusionItemSelector = '#GV_ExclusionItem input[id*="chkSelectB"]:checkbox';
            var UnMappedItemsSelector = '#GV_UnMappedItems input[id*="chkSelectB"]:checkbox';
            if ($(ItemsCheckBoxSelector).filter(":checked").length === 0 && $(AdditionalItemsSelector).filter(":checked").length === 0 &&
                $(ExclusionItemSelector).filter(":checked").length === 0 && $(UnMappedItemsSelector).filter(":checked").length === 0) {
                alert("Please select atleast an item to remove.");
                return false;
            }
            else {
                var result = confirm("Are you sure to remove the selected Bill Items?");
                if (result == 0)
                    return false;
            }
        }
        $('#divprogress').show();

    }



    function CheckRemovePharmacyConfirm(isClear) {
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

    function CheckConfirm() {
        var radiolist = document.getElementById("rblOverAppen");
        var a = $('#rblOverAppen input[type=radio]:checked').val();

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


    function CheckPharmacyConfirm() {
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

    function OnMedicalBillUpload(obj) {
        if (obj.value.length > 25) {
            $('#sp_alcoholreportfilename1').html('File Name: <span title=\'' + obj.value + '\' class=\'fc_green\'>' + obj.value.substr(0, 25) + '&hellip;</span>');
        }
        else {
            $('#sp_alcoholreportfilename1').html('File Name: <span class=\'fc_green\'>' + obj.value + '</span>');
        }
    }

    function OnPharmacyBillUpload(obj) {
        if (obj.value.length > 15) {
            $('#sp_alcoholreportfilename2').html('File Name: <span title=\'' + obj.value + '\' class=\'fc_green\'>' + obj.value.substr(0, 15) + '&hellip;</span>');
        }
        else {
            $('#sp_alcoholreportfilename2').html('File Name: <span class=\'fc_green\'>' + obj.value + '</span>');
        }
    }

    function OnAdditionalMandDocu(obj) {
        if (obj.value.length > 50) {
            $('#lbl_AddFileName').html('File Name: <span title=\'' + obj.value + '\' class=\'fc_green\'>' + obj.value.substr(0, 49) + '&hellip;</span>');
        }
        else {
            $('#lbl_AddFileName').html('File Name: <span class=\'fc_green\'>' + obj.value + '</span>');
        }
    }


    function EnableDisablePED(obj, ctrl1, ctrl2, ctrl3) {

        var selectedValue = $('#' + obj.id + ' input[type=radio]:checked').val();
        if (selectedValue == "3") {
            $("#" + ctrl1).val('');
            $("#" + ctrl1).attr("disabled", true);
            $("#" + ctrl2).val('');
            $("#" + ctrl2).attr("disabled", true);
            $("#" + ctrl2).css('background-color', "#f4f4f4");
            $("#" + ctrl3).val('');
            $("#" + ctrl3).attr("disabled", true);
            $("#" + ctrl3).css('background-color', "#f4f4f4");

        }
        else {
            $("#" + ctrl1).removeClass("disablecss");
            $("#" + ctrl1).attr("disabled", false);
            $("#" + ctrl2).removeClass("disablecss");
            $("#" + ctrl2).css('background-color', "white");
            $("#" + ctrl2).attr("disabled", false);
            $("#" + ctrl3).removeClass("disablecss");
            $("#" + ctrl3).attr("disabled", false);
            $("#" + ctrl3).css('background-color', "white");

        }
    }

    function txtPatientAmountValue_change(obj) {
        if (parseInt($(obj).val()) > 0) {
            $("#chkCoPayInclude").removeAttr("disabled");            
        }
        else {
            $("#chkCoPayInclude").attr("checked", false);
            $("#chkCoPayInclude").attr("disabled", "disabled");            
        }
        CalculateHospClaimedAmt();
    }

    function CalculateHospClaimedAmt() {
        if ($("#ddlClaimStatusAction").val() == "9" || $("#ddlClaimStatusAction").val() == "13") {
            var txtBillAmount = $("#txtBillAmount").val();
            var patientPaidAmt = $("#txtPatientAmountValue").val();
            if (patientPaidAmt != "" && parseInt(patientPaidAmt) <= 0) {
                alert("Are you sure that the patient paid amount is ZERO?");
                patientPaidAmt = 0;
            }
            else if (patientPaidAmt == "")
            {
                patientPaidAmt = 0;
            }
            if (txtBillAmount == "") {
                txtBillAmount = 0;
            }
            var hospClaimedAmt = parseFloat(txtBillAmount) - parseFloat(patientPaidAmt);
            if (hospClaimedAmt < 0) {
                hospClaimedAmt = 0;
            }
            $("#txtHclaimedAmt").val(hospClaimedAmt.toFixed(2));
        }
    }

    function rdoCopaymentType_onclick(rdoCopaymentType) {
        if ($(rdoCopaymentType).attr("disabled") == null || $(rdoCopaymentType).attr("disabled") != "disabled") {
            $('#divprogress').show();
        }
    }
    function ModalValidate(url) {

        window.open(url, "mywindow", "menubar=0,resizable=0,width=895,height=575");

    }
    function ZoomOutProductPolicy() {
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

    function openModal(url, width, height) {

        var args;

        if (width == '' || width == null) { width = 450; }

        if (height == '' || height == null) { height = 350; }

        var winSettings = "center:yes;resizable:no;dialogHeight:" + height + "px;dialogWidth:" + width + "px;scroll:no;status:no"


        var args = window.showModalDialog(url, args, winSettings);

        args.parent.focus();
        //open1();



    }

    function openWindow() {
        alert("calling");
        //window.open("Claims_History.aspx");
    }

    function OnPatientSignUpload() {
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


    function OnDoctorSignUpload() {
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

    function OnHospitalSealUpload() {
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

    function ConfirmSignCancelPopUp() {
        $('#sp_patientsign').html(' <span class=\'fc_green\'></span>');
        $('#sp_hospseal').html('<span class=\'fc_green\'></span>');
        $('#sp_doctorsign').html('<span class=\'fc_green\'></span>');
    }

    function AssignClaimAmtHeader(txtClaimedAmt) {
        if ($('#ctl00_ContentPlaceHolder1_TabContainer_MemberInfo_TabPanel_MemberInfo_ddlPayerList').val() != '0') {
            $("#hdr_lblClaimedAmt").text(txtClaimedAmt.value);
        }
    }

    function CheckPayer() {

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

    function OnRdbCalimPedReasonChange() {
        var type = "";
        var rdbcontrol = $("#Rdo_CalimPedReason").find("input[type='radio']");
        var txtcntrl = document.getElementById("txt_ClaimPedDetail");
        if ($(rdbcontrol).attr('checked') == "checked") {
            type = $(rdbcontrol).attr('value');
        }
        if (type == "1") {
            txtcntrl.disabled = false;
            txtcntrl.value = "";
            $(txtcntrl).removeClass("disablecss");
        }
        else {
            txtcntrl.disabled = true;
            txtcntrl.value = "";
            $(txtcntrl).addClass("disablecss");
        }
    }

    function OnRdbClaimIsInjuryChange() {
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

    function EnableHClaimedAmt() {
        if ($("#ddlClaimStatusAction option:selected").val() == 9 || $("#ddlClaimStatusAction option:selected").val() == 13) {
            $("#divHClaimedAmt").show();
        }
        else {
            if ($("#hdn_isPayer").val() != "1") {
                $("#divHClaimedAmt").hide();
            }
        }
    }

    function ShowStatusAlert(ddlClaimStatus)
    {
        if ($("#hdnIsHistory_View").val() == "0") {
            var blnIfPdSubmited = true;
            $("#ddlClaimStatusAction option").each(function (index) {
                if ($(this).val() == "2") {
                    blnIfPdSubmited = false;
                    return;
                }
            });
            if (!blnIfPdSubmited && $("#ddlClaimStatusAction").val() == '9') {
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