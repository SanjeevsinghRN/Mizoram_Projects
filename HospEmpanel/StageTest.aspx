<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StageTest.aspx.cs" Inherits="HospEmpanel_StageTest" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Entity Empanellment Management </title>
    <link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
    <link type="text/css" href="../jquery-ui-1.8.16.custom.css" rel="stylesheet" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>

    <script src="../jquery-1.6.2.min.js" type="text/javascript"></script>
    <script src="../jquery-ui-1.8.16.custom.min.js" type="text/javascript"></script>
    <style>
        .form-label,
        .gridView tr td,
        .form-control,
        .form-select,
        .btn {
            font-size: 0.9rem !important;
        }

        a {
            color: #8B58C1;
            text-decoration: none;
        }

        .gridView tbody tr th {
            color: #8B58C1;
        }

        .form-header {
            background: transparent linear-gradient(98deg, #6d4fb3 0%, #165FC7 100%) 0% 0% no-repeat padding-box;
            padding: 15px;
            color: white;
            border-radius: 8px;
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 30px;
        }

            .form-header h6 {
                margin: 0;
                font-weight: 700;
                font-size: 1rem;
            }
    </style>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(datepicker);
            datepicker();
        });
        function datepicker() {
            $("input[type=text][id*=TxtEffectiveDate]").datepicker({ dateFormat: 'dd/mm/yy' });
        }
    </script>

    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>

    <script type="text/javascript" language="javascript" id="Script1">
        var cal1x = new CalendarPopup("testdiv1");
    </script>

    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 450;
            var y = 500;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>

    <script type="text/javascript" language="javascript">
        function NumValidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
                returnValue = true;
            if (navigator.appName.indexOf('Microsoft') != -1)
                window.event.returnValue = returnValue;
            return returnValue;
        }
    </script>

    <script type="text/javascript">
        function Validate() {
            var rb = document.getElementById("<%=RadioButtonList2.ClientID%>");
            var radio = rb.getElementsByTagName("input");
            var isChecked = false;
            for (var i = 0; i < radio.length; i++) {
                if (radio[i].checked) {
                    isChecked = true;
                    break;
                }
            }
            if (!isChecked) {
                alert("Please select an option Society/ NGO/Trust/PWD/DDWAO!");
            }

            return isChecked;

            var rb3 = document.getElementById("<%=RadioButtonList3.ClientID%>");
            var radio3 = rb3.getElementsByTagName("input");
            var isChecked3 = false;
            for (var i = 0; i < radio3.length; i++) {
                if (radio3[i].checked3) {
                    isChecked3 = true;
                    break;
                }
            }
            if (!isChecked3) {
                alert("Please select an option Centre should be recommended by Department of Rehabilitation!");
            }

            return isChecked3;

            var rb4 = document.getElementById("<%=RadioButtonList4.ClientID%>");
            var radio4 = rb4.getElementsByTagName("input");
            var isChecked4 = false;
            for (var i = 0; i < radio4.length; i++) {
                if (radio4[i].checked4) {
                    isChecked4 = true;
                    break;
                }
            }
            if (!isChecked4) {
                alert("Please select an option Minimum 5 years’ experience in specific domain of rehabilitation!");
            }

            return isChecked4;

            var rb5 = document.getElementById("<%=RadioButtonList5.ClientID%>");
            var radio5 = rb5.getElementsByTagName("input");
            var isChecked5 = false;
            for (var i = 0; i < radio5.length; i++) {
                if (radio5[i].checked5) {
                    isChecked5 = true;
                    break;
                }
            }
            if (!isChecked5) {
                alert("Please select an option Society registration/renewal 80G/12A!");
            }

            return isChecked5;

            var rb9 = document.getElementById("<%=RadioButtonList9.ClientID%>");
            var radio9 = rb9.getElementsByTagName("input");
            var isChecked9 = false;
            for (var i = 0; i < radio9.length; i++) {
                if (radio9[i].checked9) {
                    isChecked9 = true;
                    break;
                }
            }
            if (!isChecked9) {
                alert("Please select an option List of beneficiaries");
            }

            return isChecked9;

            var rb10 = document.getElementById("<%=RadioButtonList6.ClientID%>");
            var radio10 = rb10.getElementsByTagName("input");
            var isChecked10 = false;
            for (var i = 0; i < radio10.length; i++) {
                if (radio10[i].checked10) {
                    isChecked10 = true;
                    break;
                }
            }
            if (!isChecked10) {
                alert("Please select an option Annual report");
            }

            return isChecked10;

            var rb11 = document.getElementById("<%=RadioButtonList7.ClientID%>");
            var radio11 = rb11.getElementsByTagName("input");
            var isChecked11 = false;
            for (var i = 0; i < radio11.length; i++) {
                if (radio11[i].checked11) {
                    isChecked11 = true;
                    break;
                }
            }
            if (!isChecked11) {
                alert("Please select an option Annual report");
            }

            return isChecked11;

            var rb12 = document.getElementById("<%=RadioButtonList13.ClientID%>");
            var radio12 = rb12.getElementsByTagName("input");
            var isChecked12 = false;
            for (var i = 0; i < radio12.length; i++) {
                if (radio12[i].checked12) {
                    isChecked12 = true;
                    break;
                }
            }
            if (!isChecked12) {
                alert("Please select an option Annual report");
            }

            return isChecked12;

            var rb13 = document.getElementById("<%=RadioButtonList10.ClientID%>");
            var radio13 = rb13.getElementsByTagName("input");
            var isChecked13 = false;
            for (var i = 0; i < radio13.length; i++) {
                if (radio13[i].checked13) {
                    isChecked13 = true;
                    break;
                }
            }
            if (!isChecked13) {
                alert("Please select an option Annual report");
            }

            return isChecked13;
        }
    </script>
    <script type="text/javascript">
        function ValidationRehab() {
            // Eligibility Checks
            if (!isRadioSelected("RadioButtonList2")) {
                alert("Please select Society/ NGO/Trust/PWD/DDWAO.");
                focusElement("RadioButtonList2");
                return false;
            }

            if (getSelectedValue("RadioButtonList2") === "Y" && !isFileUploaded("fileupload1", "lblfileupload1", "fileupload1")) {
                alert("Please upload Society/ NGO/Trust/PWD/DDWAO file.");
                focusElement("fileupload1");
                return false;
            }

            if (!isRadioSelected("RadioButtonList3")) {
                alert("Please select if centre is recommended by Department of Rehabilitation.");
                focusElement("RadioButtonList3");
                return false;
            }

            if (getSelectedValue("RadioButtonList3") === "Y" && !isFileUploaded("fileupload2", "lblfileupload2", "fileupload2")) {
                alert("Please upload recommendation file from Department of Rehabilitation.");
                focusElement("fileupload2");
                return false;
            }

            if (!isRadioSelected("RadioButtonList4")) {
                alert("Please select Minimum 5 years’ experience in specific domain of rehabilitation.");
                focusElement("RadioButtonList4");
                return false;
            }

            if (getSelectedValue("RadioButtonList4") === "Y" && !isFileUploaded("fileupload3", "lblfileupload3", "fileupload3")) {
                alert("Please upload experience certificate (minimum 5 years).");
                focusElement("fileupload3");
                return false;
            }

            debugger
            const rbl5 = document.querySelector('input[name="RadioButtonList5"]:checked');
            if (!rbl5) {
                alert("Please select whether Society registration/renewal 80G/12A file is applicable.");
                focusElement("RadioButtonList5");
                return false;
            }
            if (rbl5.value === "Y") {
                const file4 = document.getElementById("fileupload4");
                const label4 = document.getElementById("lblfileupload4");
                const session4 = document.getElementById("session_fileupload4");
                if (!file4.files.length && (!label4 || !label4.innerText.trim()) && (!session4 || !session4.value.trim())) {
                    alert("Please upload Society registration/renewal 80G/12A file.");
                    file4.focus();
                    return false;
                }
            }

            const rbl9 = document.querySelector('input[name="RadioButtonList9"]:checked');
            if (!rbl9) {
                alert("Please select list of Beneficiaries.");
                focusElement("RadioButtonList9");
                return false;
            }
            if (rbl9.value === "Y") {
                const file5 = document.getElementById("fileupload5");
                const label5 = document.getElementById("lblfileupload5");
                const session5 = document.getElementById("session_fileupload5");
                if (!file5.files.length && (!label5 || !label5.innerText.trim()) && (!session5 || !session5.value.trim())) {
                    alert("Please upload list of beneficiaries.");
                    file5.focus();
                    return false;
                }
            }

            const rbl6 = document.querySelector('input[name="RadioButtonList6"]:checked');
            if (!rbl6) {
                alert("Please select annual report.");
                focusElement("RadioButtonList6");
                return false;
            }
            if (rbl6.value === "Y") {
                const file6 = document.getElementById("fileupload6");
                const label6 = document.getElementById("lblfileupload6");
                const session6 = document.getElementById("session_fileupload6");
                if (!file6.files.length && (!label6 || !label6.innerText.trim()) && (!session6 || !session6.value.trim())) {
                    alert("Please upload annual report.");
                    file6.focus();
                    return false;
                }
            }

            const rbl7 = document.querySelector('input[name="RadioButtonList7"]:checked');
            if (!rbl7) {
                alert("Please select Infrastructure details.");
                focusElement("RadioButtonList7");
                return false;
            }
            if (rbl7.value === "Y") {
                const file7 = document.getElementById("fileupload7");
                const label7 = document.getElementById("lblfileupload7");
                const session7 = document.getElementById("session_fileupload7");
                if (!file7.files.length && (!label7 || !label7.innerText.trim()) && (!session7 || !session7.value.trim())) {
                    alert("Please upload infrastructure details.");
                    file7.focus();
                    return false;
                }
            }

            const rbl13 = document.querySelector('input[name="RadioButtonList13"]:checked');
            if (!rbl13) {
                alert("Please select staff/professionals details.");
                focusElement("RadioButtonList13");
                return false;
            }
            if (rbl13.value === "Y") {
                const file8 = document.getElementById("fileupload8");
                const label8 = document.getElementById("lblfileupload8");
                const session8 = document.getElementById("session_fileupload8");
                if (!file8.files.length && (!label8 || !label8.innerText.trim()) && (!session8 || !session8.value.trim())) {
                    alert("Please upload staff/professionals details.");
                    file8.focus();
                    return false;
                }
            }

            // Infrastructure Requirements
            const infraList = [
                { id: "RadioButtonList10", msg: "Please select Entry, Reception and Waiting Area." },
                { id: "RadioButtonList11", msg: "Please select Accessibility and Toilet Facilities." },
                { id: "RadioButtonList12", msg: "Please select Therapy Room availability." },
                { id: "RadioButtonList14", msg: "Please select Vocational Training Area." },
                { id: "RadioButtonList15", msg: "Please select Staff Room availability." },
                { id: "RadioButtonList16", msg: "Please select Counseling Room availability." },
                { id: "RadioButtonList17", msg: "Please select Sensory Integration Setup." },
                { id: "RadioButtonList18", msg: "Please select Mobility Aids Facility." },
                { id: "RadioButtonList19", msg: "Please select Drinking Water Facility." },
                { id: "RadioButtonList20", msg: "Please select Power Backup Facility." },
                { id: "RadioButtonList21", msg: "Please select CCTV Surveillance Facility." },
                { id: "RadioButtonList22", msg: "Please select Internet Facility." },
                { id: "RadioButtonList23", msg: "Please select Fire Safety Compliance." },
                { id: "RadioButtonList24", msg: "Please select Library/Resource Material." },
                { id: "RadioButtonList25", msg: "Please select Recreational Area." },
                { id: "RadioButtonList26", msg: "Please select First Aid Room." },
                { id: "RadioButtonList27", msg: "Please select Emergency Exit Signage." },
                { id: "RadioButtonList28", msg: "Please select Cleanliness & Hygiene." }
            ];

            for (let i = 0; i < infraList.length; i++) {
                if (!isRadioSelected(infraList[i].id)) {
                    alert(infraList[i].msg);
                    focusElement(infraList[i].id);
                    return false;
                }
            }

            return true;
        }

        // Utility functions
        function isRadioSelected(radioListId) {
            const radios = document.getElementsByName(radioListId);
            return Array.from(radios).some(r => r.checked);
        }

        function getSelectedValue(radioListId) {
            const radios = document.getElementsByName(radioListId);
            const selected = Array.from(radios).find(r => r.checked);
            return selected ? selected.value : "";
        }

        function isFileUploaded(inputId, labelId, sessionKey) {
            const fileInput = document.getElementById(inputId);
            const label = document.getElementById(labelId);
            // Assuming some hidden input or session simulation for client side
            const sessionValue = document.getElementById("session_" + sessionKey)?.value;
            return fileInput?.value || label?.innerText || sessionValue;
        }

        function focusElement(elementId) {
            const el = document.getElementById(elementId);
            if (el) el.focus();
        }
     
    </script>


</head>

<body
    ondragstart="return false"
    draggable="false"
    onload="if(top.location!=document.location && typeof parent.resizeCaller === 'function'){ parent.resizeCaller(); }"
    onunload="window.history.forward(1);">
<form id="form1" runat="server" enctype="multipart/form-data">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </ajaxToolkit:ToolkitScriptManager>
        <%--<div style="width: 100%; text-align: center;">
            <img alt="" height="50px" src="http://cmchistn.com/img/logo.jpg" id="hconlogo1" />
        </div>--%>

        <%--<div id="accordion1"><div class="card"><div class="card-header"><a data-bs-toggle="collapse" href="#collapse1">Hospital/Provider Empanelment Request</div>
        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>--%>
        <%--<table style="width: 100%;visibility:hidden;" >
            <div class="row">
                <td class="contentbold" style="width: 25%">Payer<sup style="color: red">*</sup></div>
                <td style="width: 25%">
                    <asp:TextBox ID="txtPayerName" runat="server" Width="98%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server"
                        TargetControlID="txtPayerName" WatermarkText="Enter Payer Name" WatermarkCssClass="watermarked" />
                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" runat="server" MinimumPrefixLength="3"
                        ServiceMethod="GetCompletionListTPA" ServicePath="~/PPN/TPA/UI/TPAAutoComplete.asmx"
                        OnClientItemSelected="TpaSelected" TargetControlID="txtPayerName">
                    </ajaxToolkit:AutoCompleteExtender>
                    <input type="hidden" runat="server" id="HidPayerCode" />
                    <input type="hidden" runat="server" id="HidPayer" />
                    <input type="hidden" runat="server" id="HidEtityCheck" />

                </div>
                <td class="contentbold" style="width: 25%">Payer Scheme<sup style="color: red">*</sup></div>
                <td style="width: 25%">
                    <asp:TextBox ID="TxtPayerScheme" runat="server" Width="98%" onkeyup="SetContextKey();"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                        TargetControlID="TxtPayerScheme" WatermarkText="Enter Payer Scheme Name" WatermarkCssClass="watermarked" />
                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" MinimumPrefixLength="3"
                        ServiceMethod="GetPayerSchemeCode" ServicePath="AutoPayerSchemeCode.asmx" OnClientItemSelected="PayerSchemeCode" OnClientItemOver="PayerSchemeCode"
                        UseContextKey="true" TargetControlID="TxtPayerScheme" BehaviorID="PackageBehavior1"
                        EnableCaching="false">
                    </ajaxToolkit:AutoCompleteExtender>
                    <input type="hidden" runat="server" id="hidpayerscheme" />
                </div>
            </div>
            <div class="row">
                <td class="contentbold" style="width: 25%">Hospital/Provider Entity Name<sup style="color: red">*</sup></div>
                <div class="col-sm-3">
                    <asp:TextBox ID="TxtEntityname" runat="server" MaxLength="50" Width="98%"></asp:TextBox>
                </div>
                <div class="col-sm-3">Hospital/Provider Ownership
                </div>
                <div class="col-sm-3">
                    <asp:DropDownList ID="DdlProvOwnership" runat="server" CssClass="content" Width="98%">
                        <asp:ListItem Value="00">Corporate</asp:ListItem>
                        <asp:ListItem Value="01">Government</asp:ListItem>
                        <asp:ListItem Value="02">Semi-Government</asp:ListItem>
                        <asp:ListItem Value="03">Trust</asp:ListItem>
                        <asp:ListItem Value="04">Proprietary</asp:ListItem>
                        <asp:ListItem Value="05">Charitable Trust</asp:ListItem>
                        <asp:ListItem Value="06">Private Limited</asp:ListItem>
                        <asp:ListItem Value="07">Public Limited</asp:ListItem>
                        <asp:ListItem Value="08">Leased</asp:ListItem>
                        <asp:ListItem Value="09">Partnership</asp:ListItem>
                        <asp:ListItem Value="11">Private Public Partnership</asp:ListItem>
                        <asp:ListItem Value="10">Others</asp:ListItem>

                    </asp:DropDownList>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-3">Hospital Speciality<sup style="color: red">*</sup></div>
                <div class="col-sm-3">
                    <asp:DropDownList ID="DdlHospitalSpeciality" runat="server" CssClass="content" Width="98%"></asp:DropDownList>
                </div>
                <div class="col-sm-3">Hospital/Diagnostic Center/Autism Treating Center<sup style="color: red">*</sup></div>
                <div class="col-sm-3">
                    <asp:DropDownList ID="DdlHospitaltype" runat="server" CssClass="content" Width="98%" OnSelectedIndexChanged="DdlHospitaltype_SelectedIndexChanged"  >
                        <asp:ListItem Value="H">HOSPITAL</asp:ListItem>
                        <asp:ListItem Value="D">DIAGNOSTIC CENTER</asp:ListItem>
                        <asp:ListItem Value="A">AUTISM TREATING CENTER</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-3">Address (Site, Street, Area)<sup style="color: red">*</sup></div>
                <div class="col-sm-3">
                    <asp:TextBox ID="TxtAddress" runat="server" Width="98%" MaxLength="100" Rows="3" Columns="20" TextMode="MultiLine"></asp:TextBox></div>
                <div class="col-sm-3">Hospital Type<sup style="color: red">*</sup></div>
                <div class="col-sm-3">
                    <asp:DropDownList ID="ddlHospSubType" runat="server" CssClass="content" Width="98%">
                        <asp:ListItem Value="0">Select</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-3">City/Location<sup style="color: red">*</sup></div>
                <div class="col-sm-3">
                    <asp:TextBox ID="TxtCity" runat="server" MaxLength="50" Width="98%" onkeyup="SetMasterContextKey();"></asp:TextBox>
                    <ajaxToolkit:AutoCompleteExtender ID="ACBTaluk" BehaviorID="ACBTaluk" UseContextKey="true"
                        runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx"
                        TargetControlID="TxtCity" OnClientItemSelected="TalukAutoSelected">
                    </ajaxToolkit:AutoCompleteExtender>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="TxtCity"
                        WatermarkText="Enter City Name" WatermarkCssClass="watermarked" />
                </div>
                <div class="col-sm-3">Pincode<sup style="color: red">*</sup></div>
                <div class="col-sm-3">
                    <asp:TextBox ID="Txtpincode" runat="server" MaxLength="6" Width="98%" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox></div>
            </div>
            <div class="row">
                <div class="col-sm-3">State<sup style="color: red">*</sup></div>
                <div class="col-sm-3">
                    <asp:DropDownList ID="ddlState" runat="server" CssClass="content" Width="98%" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"  ></asp:DropDownList></div>
                <div class="col-sm-3">Landmark</div>
                <div class="col-sm-3">
                    <asp:TextBox ID="TxtLandmark" runat="server" MaxLength="200" Width="98%"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-3">District<sup style="color: red">*</sup></div>
                <div class="col-sm-3">
                    <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="content" Width="98%"></asp:DropDownList></div>
                <div class="col-sm-3">Country</div>
                <div class="col-sm-3">
                    <asp:TextBox ID="Txtcountry" runat="server" MaxLength="50" Width="98%" Text="INDIA" Enabled="false"></asp:TextBox></div>
            </div>
            <div class="row">
                <div class="col-sm-3">Telephone<sup style="color: red">*</sup></div>
                <div class="col-sm-3">
                    <asp:TextBox ID="TxtEntityphone" runat="server" MaxLength="15" Width="98%" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox></div>
                <div class="col-sm-3">Mobile</div>
                <div class="col-sm-3">
                    <asp:TextBox ID="TxtEntitymobile" runat="server" MaxLength="10" Width="98%" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox></div>
            </div>
            <div class="row">
                <div class="col-sm-3">Fax</div>
                <div class="col-sm-3">
                    <asp:TextBox ID="TxtEntityfax" runat="server" MaxLength="15" Width="98%" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox></div>
                <div class="col-sm-3">Email<sup style="color: red">*</sup></div>
                <div class="col-sm-3">
                    <asp:TextBox ID="TxtEntityemail" runat="server" MaxLength="50" Width="98%"></asp:TextBox></div>
            </div>
            <div class="row">
                <div class="col-sm-3">Alternate Contact No.</div>
                <div class="col-sm-3">
                    <asp:TextBox ID="TxtAltContactno" runat="server" MaxLength="15" Width="98%" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox></div>
                <div class="col-sm-3">Alternate Email Id</div>
                <div class="col-sm-3">
                    <asp:TextBox ID="TxtAltEmail" runat="server" MaxLength="50" Width="98%"></asp:TextBox></div>
            </div>
            <div class="row">
                <div class="col-sm-3">Alternate Communication Address</div>
                <td colspan="3">
                    <asp:TextBox ID="TxtAltAddress" runat="server" MaxLength="100" Width="98%" Rows="3" Columns="20" TextMode="MultiLine"></asp:TextBox></div>
            </div>
            <div class="row">
                <div class="col-sm-3">Web Address</div>
                <div class="col-sm-3">
                    <asp:TextBox ID="TxtWeb" runat="server" Width="98%" MaxLength="100"></asp:TextBox></div>
                <div class="col-sm-3">NABH/GOI Standard</div>
                <div class="col-sm-3">
                    <asp:RadioButtonList CssClass="form-check small" ID="optNABH_GOI_Standard" runat="server" RepeatDirection="Horizontal" Enabled="False">
                        <asp:ListItem  Value="Y">Yes</asp:ListItem>
                        <asp:ListItem Value="N">No</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
            </div>
        --%>
        <div id="divmessage" runat="server" style="width: 100%">
            <%--<a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>--%>
            <asp:Label ID="lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
            <asp:HiddenField ID="hidBasicInfo" runat="server"></asp:HiddenField>
        </div>
        <div class="form-header" id="myHeader">
            <div class="text-start">
                <span id="refno" runat="server" style="font-size: 15px; font-weight: bold;"></span>
            </div>
            <div class="flex-grow-1 text-center">
                <h6 class="mb-0">Health Care Provider Empanelment Request</h6>
            </div>
        </div>

        <%--<div class="container-fluid">
            <div id="accordion_head">
                <div class="card">--%>
        <div class="card-header">
            <a data-bs-toggle="collapse" href="#collapse_head">Rehabilitation</a>
        </div>
        <div id="collapse_head" class="collapse show" data-bs-parent="#accordion_head">
            <div class="card-body">
                <asp:UpdatePanel ID="Upl_Reha" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div id="Div1" runat="server">
                            <div class="row" style="padding-left: 20px; padding-top: -5px !important;">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Rehabilitation Therapy Eligibility</label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                        <asp:ListItem Value="N">No</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                        </div>

                        <div id="accordion1">
                            <%--<div class="card">--%>
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse1">Rehabilitation Therapy</a>
                            </div>
                            <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                                <div class="card-body">
                                    <div id="Rbt" runat="server">
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Society/ NGO/Trust/PWD/DDWAO <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <%--<asp:TextBox ID="TextBox1" runat="server" MaxLength="15" Width="98%"></asp:TextBox>--%>
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList2" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <asp:FileUpload CssClass="form-control" ID="fileupload1" runat="server" />
                                                <asp:Label ID="lbl_fileupload1" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:LinkButton Style="display: block;" CssClass="btn-link small" ID="lblfileupload1" runat="server" OnClick="LnkFile1_Click"></asp:LinkButton>
                                            </div>
                                            <%-- <div class="col-sm-3">Reg No</div>
                    <div class="col-sm-3">
                        <%--<asp:TextBox ID="TextBox2" runat="server" MaxLength="50" Width="98%"></asp:TextBox>
                        <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList8" runat="server" RepeatDirection="Horizontal"   >
                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                        <asp:ListItem  Value="N">No</asp:ListItem>
                    </asp:RadioButtonList>
                    </div>--%>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Centre should be recommended by Department of Rehabilitation <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <%--<asp:TextBox ID="TextBox3" runat="server" MaxLength="15" Width="98%"></asp:TextBox>--%>
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList3" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <asp:FileUpload CssClass="form-control" ID="fileupload2" runat="server" />
                                                <asp:Label ID="lbl_fileupload2" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:LinkButton Style="display: block;" CssClass="btn-link small" ID="lblfileupload2" runat="server" OnClick="LnkFile1_Click"></asp:LinkButton>

                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Minimum 5 years’ experience in specific domain of rehabilitation <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <%--<asp:TextBox ID="TextBox4" runat="server" MaxLength="50" Width="98%"></asp:TextBox>--%>
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList4" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <asp:FileUpload CssClass="form-control" ID="fileupload3" runat="server" />
                                                <asp:Label ID="lbl_fileupload3" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:LinkButton Style="display: block;" CssClass="btn-link small" ID="lblfileupload3" runat="server" OnClick="LnkFile1_Click"></asp:LinkButton>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>
                        <div id="accordion2">
                            <%--<div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse2">Documents For Eligibility</a></div>
                            <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                                <div class="card-body">
                                    <div id="RbtDoc" runat="server">
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Society registration/renewal 80G/12A <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList5" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <asp:FileUpload CssClass="form-control" ID="fileupload4" runat="server" />
                                                <asp:Label ID="lbl_fileupload4" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:LinkButton Style="display: block;" CssClass="btn-link small" ID="lblfileupload4" runat="server" OnClick="LnkFile1_Click"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">List of beneficiaries <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <%--<asp:TextBox ID="TextBox6" runat="server" MaxLength="50" Width="98%"></asp:TextBox>--%>
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList9" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <asp:FileUpload CssClass="form-control" ID="fileupload5" runat="server" />
                                                <asp:Label ID="lbl_fileupload5" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:LinkButton Style="display: block;" CssClass="btn-link small" ID="lblfileupload5" runat="server" OnClick="LnkFile1_Click"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Annual report <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList6" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <asp:FileUpload CssClass="form-control" ID="fileupload6" runat="server" />
                                                <asp:Label ID="lbl_fileupload6" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:LinkButton Style="display: block;" CssClass="btn-link small" ID="lblfileupload6" runat="server" OnClick="LnkFile1_Click"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Details of infrastructure <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList7" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <asp:FileUpload CssClass="form-control" ID="fileupload7" runat="server" />
                                                <asp:Label ID="lbl_fileupload7" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:LinkButton Style="display: block;" CssClass="btn-link small" ID="lblfileupload7" runat="server" OnClick="LnkFile1_Click"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Details of staff / professionals <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList13" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <asp:FileUpload CssClass="form-control" ID="fileupload8" runat="server" />
                                                <asp:Label ID="lbl_fileupload8" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:LinkButton Style="display: block;" CssClass="btn-link small" ID="lblfileupload8" runat="server" OnClick="LnkFile1_Click"></asp:LinkButton>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>


                        <div id="accordion3">
                            <%-- <div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse3">Infrastructure Requirement</a></div>
                            <div id="collapse3" class="collapse show" data-bs-parent="#accordion3">
                                <div class="card-body">
                                    <div id="RbtInfra" runat="server">
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Entry, Reception and Waiting area <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList10" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>

                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Separate Therapy areas for each therapy offered <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList11" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Psychological Assessment Area <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList12" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Age-appropriate Chairs for seating <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList14" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Child friendly environment including paints on the walls, motif, curtains <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList15" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Cupboards for storage for each room <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList16" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Display boards in each room <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList17" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Flooring with padded mattress <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList18" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Gender Specific and User-friendly toilets <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList19" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Height and Weight scales <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList20" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Play Area <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList21" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Racks for material in each room <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList22" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Ramp (disabled friendly) <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList23" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Signages and Displays <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList24" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Speaker System <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList25" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Water Dispenser <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList26" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Fire Safety Equipment and valid certificate <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList27" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Recent Fire safety training certificate (within last 6 months) <span style="color: red;">*</span></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList28" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                            <%-- </div>--%>
                        </div>
                        <div id="accordion4">
                            <%-- <div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse4">Rehabilitation Staff</a></div>
                            <div id="collapse4" class="collapse show" data-bs-parent="#accordion4">
                                <div class="card-body">
                                    <div id="RbtStaff" runat="server">

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">MD( PMR ) for Centres treating Neuromuscular disorders</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList29" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Physiotherapists</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList30" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Occupational therapists</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList31" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Speech and Language pathologist</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList32" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Special educators</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList33" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Vocational trainers</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList34" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Medical Doctor (Tie up / Panel)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList35" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Paediatrician ( Tie up / Panel)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList36" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Neurologist (Tie up / Panel) for Neuromuscular disorders</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList37" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>
                        <div id="accordion5">
                            <%--<div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse5">Other staff</a></div>
                            <div id="collapse5" class="collapse show" data-bs-parent="#accordion5">
                                <div class="card-body">
                                    <div id="RbtOthStaf" runat="server">

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Unit Head / Director</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList38" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Social worker</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList39" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Clerical Staff</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList40" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Housekeeping and Cleaning Staff</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList41" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Security</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList42" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                            <%-- </div>--%>
                        </div>
                        <div id="accordion6">
                            <%-- <div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse6">Occupational Therapy</a></div>
                            <div id="collapse6" class="collapse show" data-bs-parent="#accordion6">
                                <div class="card-body">
                                    <div id="RbtOccTher" runat="server">

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Therapy ball 75cm, 65cm, 45cm</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList43" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Therapy mats- 6ft x3ft</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList44" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Bolster 2ft  long 8 or 10 inch dimeter</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList45" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Small roll- 13 inch long, Diameter-3 inch</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList46" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Prone Wedge - 14 X 31 X 17  & 10 X 26 X 17</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList47" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Balance Board</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList48" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Kaye-Walker (height-48-64 cm)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList49" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Trampoline</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList50" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Bolster Swing</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList51" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Wooden Benches with cushion and Rexene cover</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList52" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Splints (Ankle Foot Orthosis)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList53" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Special chairs with cut-out tray (Tailor made according to need of the child)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList54" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Cut-out floor table & Floor Seat</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList55" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Small rattles</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList56" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Squeaky toys</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList57" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Puja bell (clapper bell)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList58" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Soft toy</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList59" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Thera-putty</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList60" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Peg board Mushroom peg & Weighted Peg</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList61" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Ball Pool with balls of different sizes</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList62" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Gaiters</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList63" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Thick handle spoon – straight and bent</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList64" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Plastic spoon with long handle (for babies)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList65" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Plastic glass with rim cut on one side</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList66" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stainless steel plates with high rim</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList67" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Spouted cups</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList68" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Led light reflector</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList69" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Balance beam</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList70" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Rowing machine</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList71" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Dexterity tripod</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList72" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Shoulder wheel</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList73" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Sanding Unit - Inclined, Horizontal and Vertical</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList74" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Cerebral Palsy Chair</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList75" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Corner chair</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList76" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Multi-activity workstation</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList77" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">ADL board (Buttoning-Unbuttoning board)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList78" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">ADL board (latch, lock and key board)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList79" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Gym kit box</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList80" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Grip exerciser</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList81" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Pyramids</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList82" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Pronator-supinator device (wall mounted)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList83" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Rope and pulley</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList84" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Ankle exercise (unilateral)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList85" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Medicine ball</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList86" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Postural training mirror (with frame)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList87" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Foot rocker board</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList88" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Wrist roller</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList89" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>
                        <div id="accordion7">
                            <%--<div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse7">Physiotherapy</a></div>
                            <div id="collapse7" class="collapse show" data-bs-parent="#accordion7">
                                <div class="card-body">
                                    <div id="RbtPhy" runat="server">

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Physiotherapy mat</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList90" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Weighted blanket - 48”*24” with 2 kg weight</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList91" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Weighted jacket - small with 2 kg weight</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList92" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Small roll- 13 inch long, Diameter-3 inch</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList93" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Activity fun gym</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList94" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Vestibular swing system</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList95" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Squatting table</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList96" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Standing table/slander</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList97" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">tripod &v dexterity</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList98" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Walkers & Walking aids</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList99" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Parallel bar with mirror</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList100" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Cerebral palsy chair</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList101" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Standing frame</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList102" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Floor sitter</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList103" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Paraffin wax bath</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList104" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">IR/UVR Lamp</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList105" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">
                                                Weighted Cuffs/dumbbells
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList106" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Mobilisation/stabilising belt</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList107" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Ladder & Overhead pulley</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList108" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Reciprocal pulley</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList109" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Static cycle</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList110" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Continuous passive motion machine</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList111" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Marine wheel</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList112" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Basic equipment for balance (wobble board , disc etc.)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList113" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Basic exercise equipment</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList114" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Shoulder exercise unit & Shoulder Wheel – Magnetic /LCD</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList115" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Wrist and hand exercise unit</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList116" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">
                                                Supinator and pronator exerciser
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList117" runat="server" RepeatDirection="Horizontal" Height="26px">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Ankle exerciser</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList118" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Electrical muscle stimulator LCD/Duel Channel</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList119" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Quadriceps exercise table</label>
                                            </div>
                                            <div class="col-sm-4">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList120" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-2">
                                                <label for="" class="form-label small">Sand bag</label>
                                            </div>
                                            <div class="col-sm-4">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList121" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Hot and cold therapy equipment</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList122" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Standing and sitting whirlpool</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList123" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Chiropractic devices for trigger point therapies</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList124" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Shortwave Diathermy-Continuous</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList125" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Motorized intermittent cervical & Lumber traction unit</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList126" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Moist heat unit (Hydroculator)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList127" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Interferential Therapy Unit - LCD</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList128" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Laser Therapy – 200mw /2 Probes</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList129" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Ultrasound Unit – 1 & 3 MHz/LCD</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList130" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Contrast Bath</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList131" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>
                        <div id="accordion8">
                            <%--<div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse8">Speech Therapy</a></div>
                            <div id="collapse8" class="collapse show" data-bs-parent="#accordion8">
                                <div class="card-body">
                                    <div id="RbtSpeech" runat="server">

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Speech and Language Assessment Tools</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList132" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Speech (software) for assessment and progress monitoring</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList133" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Speech therapy rooms  with two way mirror</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList134" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">
                                                    Room should have adequate space to<br />
                                                    accommodate therapist child and  parent.</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList135" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Room should be soundproof</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList136" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">
                                                    Sound proof voice lab Wi-Fi consisting instruments:<br />
                                                    Yes/No Multidimensional voice profile (MDVP)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList137" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">VAGHMI or any other voice analysis and therapy modules</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList138" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Systematic analysis of language transcript (records of previously treated children)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList139" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Spirometery</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList140" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Nasometry</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList141" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Electro-glottograph</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList142" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Pitch pipes</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList143" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Speech therapy Dual Mirror</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList144" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Laryngeal Thermal tactile stimulation swallowing therapy mirror</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList145" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Audio recorder</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList146" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Video recorder</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList147" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">
                                                    Toys essential for conditioning
                        <br />
                                                    (e.g. Stacking rings Stacking Cups Building blocks)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList148" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Tongue depressor</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList149" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Mirror (hand and wall)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList150" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Torch</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList151" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">
                                                    Flash cards (Fruits, vegetables, animals,<br />
                                                    common objects, action cards, vehicles, self-help skills,
                        <br />
                                                    good habits, body parts, Numbers, Shapes, Colours, etc.)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList152" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">
                                                    Picture charts (Baby animals, Birds, Insects, Safety, My family,<br />
                                                    Rhymes, Colours, People at work, World of flags, Flowers, etc.)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList153" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Toy materials (animals, fruits, vegetables, vehicles, etc.)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList154" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Sound-making Toys.</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList155" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Finger puppets</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList156" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Drawing and Story books</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList157" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Pretend Play kit (Kitchen set/ doctor-set, etc.)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList158" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>
                        <div id="accordion9">
                            <%--<div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse9">Special Education</a></div>
                            <div id="collapse9" class="collapse show" data-bs-parent="#accordion9">
                                <div class="card-body">
                                    <div id="RbtSplEdu" runat="server">

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Pinspot and Mirror Ball Bundle</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList159" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">LED Mirror Ball</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList160" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Fire ball –mounted on the roof</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList161" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Sound Activated Light</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList162" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">LED Bubble Tube</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList163" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Optic fibres</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList164" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Blue LED Lights</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList165" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Blue LED light chain -150 bulb</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList166" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Bubble Tube</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList167" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Rotating Drum</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList168" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">LED Bubble Tube</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList169" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Chime Frame and Beater</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList170" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Mirror Chime bout</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList171" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Bolster swing</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList172" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Platform swing</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList173" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Tyre tube swing</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList8" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Rope ladder swing</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList174" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Rhythmic Rocker</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList175" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Balance boards</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList176" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Ball Pool</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList177" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Tunnel</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList178" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Bean bags including white ones</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList179" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Real size animal toys</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList180" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Simple puzzle</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList181" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Building blocks</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList182" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Charts & Flash Cards</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList183" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Good-habits flash card</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList184" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Early memory games</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList185" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Story-telling flash card</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList186" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>
                        <div id="accordion10">
                            <%--<div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse10">Sensory Integration</a></div>
                            <div id="collapse10" class="collapse show" data-bs-parent="#accordion10">
                                <div class="card-body">
                                    <div id="RbtSenInt" runat="server">

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Sensory Integration</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList187" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Floor with Tactile stimulation - sensory path</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList188" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Walls mounted with different materials for Feel</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList189" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Materials for Sound integration (sensory) different sounds</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList190" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Smell Sensory integration - Artificial Garden with diffusers & other materials for various smells</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList191" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Visual Sensory integration - High Contrast Images on walls</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList192" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Interactive touch and feel box</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList193" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Sensory motor toy set</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList194" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Brush and touch stimulation</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList195" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Scooter board</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList196" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Coloured bead and cords for threading</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList197" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Adaptive stools and benches</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList198" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Dancing Lights</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList199" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Radium Stickers</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList200" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Vibrating Body Massager</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList201" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Visual Stimulation toys</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList202" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Inter-locking mat</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList203" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>
                        <div id="accordion11">
                            <%-- <div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse11">Neurological Conditioning CP</a></div>
                            <div id="collapse11" class="collapse show" data-bs-parent="#accordion11">
                                <div class="card-body">
                                    <div id="RbtNeucon" runat="server">

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Treatment of the equipment</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList205" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Prone Wedge</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList206" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Bolster</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList207" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Standing Frame</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList208" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Prone Crawlier</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList209" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Reciprocal Walker</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList210" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Parallel bar (Small Size)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList211" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Elbow Crutches (Large)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList212" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Elbow Crutches (Small)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList204" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Bean Bag</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList213" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">ADL Training Board Dummy Electric</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList214" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">ADL Training Board Diff. Doors</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList215" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">ADL Training: Board — Mech. Activities</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList216" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Dressing Frames (Set)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList217" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Door Latch Frame Set</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList218" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Cloth Clips</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList219" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Dummies for Dressing Skills, Combing activities</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList220" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Garment with different size buttons</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList221" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Toys to train shoe lacing</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList222" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Rocker bottom knife</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList223" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Swivel spoon, adapted handles with utensils (detachable)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList224" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Pen holder</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList225" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Reachers</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList226" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Plate Guard</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList227" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Adaptive & Assistive Devices kit</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList228" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Peg Boards</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList229" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Pop Beads</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList230" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Clay Dough</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList231" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Little Bigger Blocks</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList232" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Coin Box (Hundi)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList233" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Soft Ball</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList234" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Hand Exerciser</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList235" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Coordination Electronic Board</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList236" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Magnetic Peg Board</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList237" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Little Bigger Blocks (For Improving Mass Grasp)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList238" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Continuous Passive Movement (U/ E) (CPM)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList239" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Checker Board—Arm & Shoulder</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList240" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Finger Extension Remedial Board</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList241" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Sand And Water Table</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList242" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Balls (Basket & Volley Ball)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList243" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>


                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Theraband</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList244" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Wooden board with 50 holes and 20 rust free galvanized rods</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList245" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Durable foam—board Number cards and symbols cards</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList246" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Specially designed beads in 6 colours (large size and small size)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList247" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Educational water proof colour chart of surroundings etc</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList248" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Flash card holder (New Design)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList249" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">
                                                    Education Pictures card and work card kits<br />
                                                    (7 water proof pictures cards & foam board matching world card in each kit) like for transport, playtime, round me</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList250" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Clock face stamps on teakwood base small, medium, large oval</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList251" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stamps on vegetables on specially designed colour base</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList252" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stamps of fruits on special base</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList253" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stamps on wild animals on special</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList254" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stamps on domestic animals on special base</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList255" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stamps on transport on special base</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList256" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Wooden number strip (1—100) and display folder</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList257" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Education wooden number cards for numbers (1—100), symbols etc</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList258" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Day birdie (A puzzle to learn the days of the week)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList259" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Grown plant (to learn parts of the plant and how they grow)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList260" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Handprints (to learn Nos. 1 to 5 and 6 to 10)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList261" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Footprints (to learn Nos. 11 to 20)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList262" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Odd and even duck (to introduce odd and even nos. 1- 10)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList263" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Lacing kit (3 shapes with eyelets and laces for motor control)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList264" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Daily living adaptation kit</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList265" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Footsteps (20 shapes with eyelets and laces for motor control)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList266" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Festivals a story sequence puzzle (Christmas, Diwali, etc)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList267" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Seasons (round the year) kit</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList268" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>
                        <div id="accordion12">
                            <%--<div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse12">Intellectual Disabilities</a></div>
                            <div id="collapse12" class="collapse show" data-bs-parent="#accordion12">
                                <div class="card-body">
                                    <div id="RbtIntellDis" runat="server">

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Wooden Board with 59 holes and 20 rust free galvanized rods</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList269" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Specially designed beads in 6 colour (In large size and small size)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList270" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Educational water proof colour chart of surroundings.</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList271" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">1 Flash card holder (new design)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList272" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Educational picture card and work card kits</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList273" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Clock face stamps on teakwood base—small, medium, large, oval</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList274" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stamps on vegetable on specially designed colour base</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList275" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stamps on fruits on special base</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList276" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stamps on wild animals on special base</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList277" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stamps on domestic animals on special base</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList278" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stamps on transport on special base</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList279" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Wooden number strips (1—100) and display folder</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList280" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Educational wooden number cards for numbers (1—100), symbols etc</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList281" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Day birdie (A puzzle to learn the days of the week)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList282" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Grown plant (to learn parts of the plant and how they grow)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList283" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Handprints (to learn Nos. 1 to 5 and 6 to 10)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList284" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Footprints (to learn Nos. 11 to 20)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList285" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Odd and even duck (to introduce odd and even nos. 1- 10)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList286" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Lacing kit (3 shapes with eyelets and laces for motor control)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList287" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Footsteps (20 shapes with eyelets and laces for motor control)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList288" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Festivals a story sequence puzzle (Christmas, Diwali, etc.)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList289" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">
                                                What we wear
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList290" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">25 Picture cards of clothes</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList291" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">25 word cards of clothes</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList292" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">25 word cards of helping words</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList293" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">
                                                    Daily living adaptation kit
                        <br />
                                                    (Samples of 22 items of daily living adapted to suit the requirements of the mentally challenged)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList294" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Modiﬁed chairs (Positive and negative)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList295" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Flip charts, Vehicles, Numbers, Vegetables, Animals</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList296" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Word book vegetables, fruits, Numbers, Animals</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList297" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Manual for preparation of stimulation material for infants and toddlers</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList298" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stickers</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList299" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Graded Tables with graded stools</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList300" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Geometric Shapes</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList301" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Teaching Learning Material (TLM)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList302" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Computer Assisted Instruction (CAI)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList303" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Grade level Assessment Device (GLAD)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList304" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Vocation Assessment Device (GLAD)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList305" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Functional Assessment checklist for Programing (FACP)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList306" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Malin’s Intelligence Scale For Indian Children (MISIC)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList307" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Developmental Screening Test (BKT)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList308" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Vineland Social Maturity Scale (VSMS)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList309" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Indian Scale For Assessment of Autism (ISSA)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList310" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Childhood Autism Rating Scale (CARS)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList311" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%-- </div>--%>
                        </div>
                        <div id="accordion13">
                            <%--<div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse13">Play Area</a></div>
                            <div id="collapse13" class="collapse show" data-bs-parent="#accordion13">
                                <div class="card-body">
                                    <div id="RbtPlay" runat="server">

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Play Area Outdoor</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList312" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Swings</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList313" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Slides</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList314" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">See Saw</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList315" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Tunnel</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList316" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Tricycle</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList317" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Other toys as per  needs</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList318" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Play Area Indoor</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList319" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Wall Mounted - Games</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList320" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Wall mounted - colours</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList321" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Wall mounted - Textures</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList322" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Abacus</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList323" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Different Sounds for multisensory stimulation</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList324" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Ball pool</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList325" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Crawler</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList326" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Standing frame</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList327" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Floor sitter</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList328" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Kids tricycle</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList329" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Magic /Kinetic Sand</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList330" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Inter-locking mats</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList331" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Skittles</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList332" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Face Masks</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList333" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>
                        <div id="accordion14">
                            <%-- <div class="card">--%>
                            <div class="card-header"><a data-bs-toggle="collapse" href="#collapse14">CMCHIS Empanelled Centre Specific Requirements</a></div>
                            <div id="collapse14" class="collapse show" data-bs-parent="#accordion14">
                                <div class="card-body">
                                    <div id="RbtCMCHISReq" runat="server">

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Desk for Insurance Co-ordinator in Reception</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList334" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Computer with internet connectivity</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList335" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Scanner</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList336" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Biometric Device for Beneficiary identification</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList337" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Stationary</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList338" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Building Plan Approval</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList339" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Pollution Control Board Certificate</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList340" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Lift License( If applicable)</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList341" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-4">
                                                <label for="" class="form-label small">Other Statutory Licenses</label>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:RadioButtonList CssClass="form-check small" ID="RadioButtonList342" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                    <asp:ListItem Value="N">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>


                                    </div>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>

                        <%--<table  style="width: 100%;visibility:hidden">
            <div class="row">
                <td colspan="4">
                    <table width="100%">
                        <div class="row">
                            <td class="contentbold" style="text-align: center">MD/CEO Name<sup style="color: red">*</sup></div>
                            <div class="col-sm-3">MD/CEO Department<sup style="color: red">*</sup> </div>
                            <div class="col-sm-3">MD/CEO Mobile<sup style="color: red">*</sup></div>
                            <div class="col-sm-3">MD/CEO Email<sup style="color: red">*</sup></div>
                            <div class="col-sm-3">MD/CEO Fax</div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <asp:DropDownList ID="ddlMD_CEO" runat="server" CssClass="content" Width="30%">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="MD">MD</asp:ListItem>
                                    <asp:ListItem Value="CEO">CEO</asp:ListItem>
                                </asp:DropDownList>
                                <asp:TextBox ID="TxtMDName" runat="server" MaxLength="100" Width="65%"></asp:TextBox></div>
                            <div class="col-sm-3">
                                <asp:TextBox ID="txtMDDept" runat="server" MaxLength="15" Width="98%"></asp:TextBox></div>
                            <div class="col-sm-3">
                                <asp:TextBox ID="TxtMobileMD" runat="server" MaxLength="10" Width="98%" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox></div>
                            <div class="col-sm-3">
                                <asp:TextBox ID="TxtMDEmail" runat="server" MaxLength="100" Width="98%"></asp:TextBox></div>
                            <div class="col-sm-3">
                                <asp:TextBox ID="TxtMDFax" runat="server" MaxLength="15" Width="98%" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox></div>
                        </div>
                    
                </div>


            </div>


            <div class="row">
                <td colspan="4">
                    <table style="width: 100%" class="content">
                        <div class="row">
                            <div class="col-sm-3">
                                <asp:GridView CssClass="content" ID="GV_Employee" runat="server" Width="100%" AutoGenerateColumns="False"
                                    AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_Employee_RowDeleting">
                                    <Columns>
                                        <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />
                                        <asp:TemplateField HeaderText="Designation">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlEmpDesignation" runat="server" AppendDataBoundItems="true">
                                                    <asp:ListItem Value="-1">Select Designation</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Department">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpDept" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Name">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpName" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Mobile">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpMobile" runat="server" MaxLength="10" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Email">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpEmail" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fax">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpFax" runat="server" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterStyle HorizontalAlign="Right" />
                                            <FooterTemplate>
                                                <asp:Button ID="btnAddRow" runat="server" Text="Add New Row" OnClick="btnAddRow_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField ShowDeleteButton="True" />
                                    </Columns>
                                    <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                    <AlternatingRowStyle BackColor="GhostWhite" />
                                </asp:GridView>
                            </div>
                        </div>
                    

                </div>
            </div>

            <div class="row">
                <td colspan="4">
                    <asp:Button ID="BtnSaveDemographic" runat="server" Text="Save & Next" CssClass="formbutton" OnClick="BtnSaveDemographic_Click" />
                    &nbsp;<asp:Label ID="Lbldemographic" runat="server" CssClass="bluecontentbold"></asp:Label>
                    <asp:HiddenField ID="hidBasicInfo" runat="server"></asp:HiddenField>
                </div>
            </div>
                        --%>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="RadioButtonList1" EventName="SelectedIndexChanged" />
                        <asp:PostBackTrigger ControlID="BtnBack" />
                        <asp:PostBackTrigger ControlID="BtnSave" />
                        <asp:PostBackTrigger ControlID="lblfileupload1" />
                        <asp:PostBackTrigger ControlID="lblfileupload2" />
                        <asp:PostBackTrigger ControlID="lblfileupload3" />
                        <asp:PostBackTrigger ControlID="lblfileupload4" />
                        <asp:PostBackTrigger ControlID="lblfileupload5" />
                        <asp:PostBackTrigger ControlID="lblfileupload6" />
                        <asp:PostBackTrigger ControlID="lblfileupload7" />
                        <asp:PostBackTrigger ControlID="lblfileupload8" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
            <%--</div>
                </div>
            </div>--%>
            <br />
            <div class="row">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="BtnBack" runat="server" Text="Back" CssClass="btn btn-primary btn-sm" OnClick="BtnBack_Click" OnClientClick="onUpdating()" />
                    <asp:Button ID="BtnSave" runat="server" Text="Save & Next" CssClass="btn btn-primary btn-sm" OnClick="BtnSave_Click" OnClientClick="return ValidationRehab();" />
                </div>
            </div>
            <br />
        </div>

        <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
            <div class="modal-fullscreen">
                <div class="d-flex justify-content-center align-items-center vh-100">
                    <div class="container-wrapper ">
                        <div class="body">
                            <span style="color: white;">Loading...</span>
                            <br />
                            <img src="../imagesNew/ajax2.gif" height="25" width="25" alt="" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="Up1_toolkot" runat="server" TargetControlID="Upl_Reha">
            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
        <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>

    </form>
</body>
</html>
