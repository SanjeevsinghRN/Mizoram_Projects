<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Bank_AC_Data_Payer.aspx.cs" Inherits="Payer_Bank_AC_Data" EnableSessionState="ReadOnly" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="Bank_AC_Data_Payer.aspx.cs" Inherits="Payer_Bank_AC_Data" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Claims Payment Management Platform </title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
        <link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <%--<link type="text/css" href="../Content/Custom.css" rel="stylesheet" />--%>

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>

    <script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 100;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

        function ValidateFields(val) {

            var AccNos = new Array("<%=TxtAcNo.ClientID%>", "<%=TxtAcNo2.ClientID%>", "<%=TxtAcNo3.ClientID%>", "<%=TxtAcNo4.ClientID%>", "<%=TxtAcNo5.ClientID%>");
            var BankPhones = new Array("<%=TxtBankPhone.ClientID%>", "<%=TxtBankPhone2.ClientID%>", "<%=TxtBankPhone3.ClientID%>", "<%=TxtBankPhone4.ClientID%>", "<%=TxtBankPhone5.ClientID%>");
            var IFCCodes = new Array("<%=TxtIFSC.ClientID%>", "<%=TxtIFSC2.ClientID%>", "<%=TxtIFSC3.ClientID%>", "<%=TxtIFSC4.ClientID%>", "<%=TxtIFSC5.ClientID%>");
            var FMMobs = new Array("<%=TxtFMMobile.ClientID%>", "<%=TxtFMMobile2.ClientID%>", "<%=TxtFMMobile3.ClientID%>", "<%=TxtFMMobile4.ClientID%>", "<%=TxtFMMobile5.ClientID%>");
            var BankDdls = new Array("<%=DdlBank.ClientID%>", "<%=DdlBank2.ClientID%>", "<%=DdlBank3.ClientID%>", "<%=DdlBank4.ClientID%>", "<%=DdlBank5.ClientID%>");
            var AccTypes = new Array("<%=DdlAcctype.ClientID%>", "<%=DdlAcctype2.ClientID%>", "<%=DdlAcctype3.ClientID%>", "<%=DdlAcctype4.ClientID%>", "<%=DdlAcctype5.ClientID%>");

            var FMEmail = new Array("<%=TxtFMEmail.ClientID%>", "<%=TxtFMEmail2.ClientID%>", "<%=TxtFMEmail3.ClientID%>", "<%=TxtFMEmail4.ClientID%>", "<%=TxtFMEmail5.ClientID%>");
            var Beneficiery = new Array("<%=TxtBeneficiary.ClientID%>", "<%=TxtBeneficiary2.ClientID%>", "<%=TxtBeneficiary3.ClientID%>", "<%=TxtBeneficiary4.ClientID%>", "<%=TxtBeneficiary5.ClientID%>");
            var BankManager = new Array("<%=TxtBankManager.ClientID%>", "<%=TxtBankManager2.ClientID%>", "<%=TxtBankManager3.ClientID%>", "<%=TxtBankManager4.ClientID%>", "<%=TxtBankManager5.ClientID%>");
            var BankEmail = new Array("<%=TxtBankEmail.ClientID%>", "<%=TxtBankEmail2.ClientID%>", "<%=TxtBankEmail3.ClientID%>", "<%=TxtBankEmail4.ClientID%>", "<%=TxtBankEmail5.ClientID%>");

            if (document.getElementById(BankDdls[val]).value == "0") {
                alert("Please Select Bank");
                document.getElementById(BankDdls[val]).focus();
                return false;
            }
            if (document.getElementById(IFCCodes[val]).value.length < 3) {
                alert("Please Enter IFSC Code");
                document.getElementById(IFCCodes[val]).focus();
                return false;
            }

            if (document.getElementById(IFCCodes[val]).value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById(IFCCodes[val]).value, "IFSC Code")) {
                    return false;
                }
            }

            if (document.getElementById(AccTypes[val]).value == "0") {
                alert("Please Select Account Type");
                document.getElementById(AccTypes[val]).focus();
                return false;
            }
            if (document.getElementById(AccNos[val]).value.length < 3) {
                alert("Please Enter Account No.");
                document.getElementById(AccNos[val]).focus();
                return false;
            }

            if (document.getElementById(Beneficiery[val]).value.length < 3) {
                alert("Please Enter Beneficiary Name");
                document.getElementById(Beneficiery[val]).focus();
                return false;
            }
            if (document.getElementById(Beneficiery[val]).value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById(Beneficiery[val]).value, "Beneficiary Name")) {
                    return false;
                }
            }

            if (document.getElementById(BankManager[val]).value.length < 3) {
                alert("Please Enter Bank Manager");
                document.getElementById(BankManager[val]).focus();
                return false;
            }
            if (document.getElementById(BankManager[val]).value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById(BankManager[val]).value, "Bank Manager")) {
                    return false;
                }
            }

            if (document.getElementById(BankPhones[val]).value.length < 3) {
                alert("Please Enter Bank Manager Contact No");
                document.getElementById(BankPhones[val]).focus();
                return false;
            }
            if (document.getElementById(BankPhones[val]).value.length > 0) {
                if (!isNumeric(document.getElementById(BankPhones[val]).value, "Bank Manager Contact No")) {
                    return false;
                }
            }

            if (document.getElementById(BankEmail[val]).value.length < 3) {
                alert("Please Enter Bank Manager Email");
                document.getElementById(BankEmail[val]).focus();
                return false;
            }
            if (document.getElementById(BankEmail[val]).value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById(BankEmail[val]).value, "Bank Manager Email")) {
                    return false;
                }
            }

            if (document.getElementById(FMMobs[val]).value.length < 3) {
                alert("Please Enter Finance Manager Contact No.");
                document.getElementById(FMMobs[val]).focus();
                return false;
            }
            if (document.getElementById(FMMobs[val]).value.length > 0) {
                if (!isNumeric(document.getElementById(FMMobs[val]).value, "Finance Manager Contact No")) {
                    return false;
                }
            }

            if (document.getElementById(FMEmail[val]).value.length < 3) {
                alert("Please Enter Finance Manager Email Address");
                document.getElementById(FMEmail[val]).focus();
                return false;
            }
            if (document.getElementById(FMEmail[val]).value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById(FMEmail[val]).value, "Finance Manager Email")) {
                    return false;
                }
            }

            if (!echeck(document.getElementById(BankEmail[val]).value)) {
                document.getElementById(BankEmail[val]).focus();
                return false;
            }
            if (!echeck(document.getElementById(FMEmail[val]).value)) {
                document.getElementById(FMEmail[val]).focus();
                return false;
            }
            if (val == 0) {
                var AddEmails = new Array("<%=TxtEmail1.ClientID%>", "<%=TxtEmail2.ClientID%>", "<%=TxtEmail3.ClientID%>", "<%=TxtEmail4.ClientID%>");
                var AddEmailsText = new Array("Senior FM Email", "AGM Finance Email", "GM Finance Email", "Finance Head Email");

                for (i = 0; i < AddEmails.length; i++) {
                    if (document.getElementById(AddEmails[i]).value.length > 1) {
                        if (!echeck(document.getElementById(AddEmails[i]).value)) {
                            document.getElementById(AddEmails[i]).focus();
                            return false;
                        }
                    }
                }

                for (i = 0; i < AddEmails.length; i++) {
                    if (document.getElementById(AddEmails[i]).value.length > 0) {
                        if (!chkSpecialCharsByCntrl(document.getElementById(AddEmails[i]).value, AddEmailsText[i])) {
                            return false;
                        }
                    }
                }
            }

            if (val == 1) {
                var AddEmails = new Array("<%=TxtEmail21.ClientID%>", "<%=TxtEmail22.ClientID%>", "<%=TxtEmail23.ClientID%>", "<%=TxtEmail24.ClientID%>");
                var AddEmailsText = new Array("Senior FM Email", "AGM Finance Email", "GM Finance Email", "Finance Head Email");

                for (i = 0; i < AddEmails.length; i++) {
                    if (document.getElementById(AddEmails[i]).value.length > 1) {
                        if (!echeck(document.getElementById(AddEmails[i]).value)) {
                            document.getElementById(AddEmails[i]).focus();
                            return false;
                        }
                    }
                }

                for (i = 0; i < AddEmails.length; i++) {
                    if (document.getElementById(AddEmails[i]).value.length > 0) {
                        if (!chkSpecialCharsByCntrl(document.getElementById(AddEmails[i]).value, AddEmailsText[i])) {
                            return false;
                        }
                    }
                }
            }

            if (val == 2) {
                var AddEmails = new Array("<%=TxtEmail31.ClientID%>", "<%=TxtEmail32.ClientID%>", "<%=TxtEmail33.ClientID%>", "<%=TxtEmail34.ClientID%>");
                var AddEmailsText = new Array("Senior FM Email", "AGM Finance Email", "GM Finance Email", "Finance Head Email");

                for (i = 0; i < AddEmails.length; i++) {
                    if (document.getElementById(AddEmails[i]).value.length > 1) {
                        if (!echeck(document.getElementById(AddEmails[i]).value)) {
                            document.getElementById(AddEmails[i]).focus();
                            return false;
                        }
                    }
                }

                for (i = 0; i < AddEmails.length; i++) {
                    if (document.getElementById(AddEmails[i]).value.length > 0) {
                        if (!chkSpecialCharsByCntrl(document.getElementById(AddEmails[i]).value, AddEmailsText[i])) {
                            return false;
                        }
                    }
                }
            }

            if (val == 3) {
                var AddEmails = new Array("<%=TxtEmail41.ClientID%>", "<%=TxtEmail42.ClientID%>", "<%=TxtEmail43.ClientID%>", "<%=TxtEmail44.ClientID%>");
                var AddEmailsText = new Array("Senior FM Email", "AGM Finance Email", "GM Finance Email", "Finance Head Email");

                for (i = 0; i < AddEmails.length; i++) {
                    if (document.getElementById(AddEmails[i]).value.length > 1) {
                        if (!echeck(document.getElementById(AddEmails[i]).value)) {
                            document.getElementById(AddEmails[i]).focus();
                            return false;
                        }
                    }
                }

                for (i = 0; i < AddEmails.length; i++) {
                    if (document.getElementById(AddEmails[i]).value.length > 0) {
                        if (!chkSpecialCharsByCntrl(document.getElementById(AddEmails[i]).value, AddEmailsText[i])) {
                            return false;
                        }
                    }
                }
            }

            if (val == 4) {
                var AddEmails = new Array("<%=TxtEmail51.ClientID%>", "<%=TxtEmail52.ClientID%>", "<%=TxtEmail53.ClientID%>", "<%=TxtEmail54.ClientID%>");
                var AddEmailsText = new Array("Senior FM Email", "AGM Finance Email", "GM Finance Email", "Finance Head Email");

                for (i = 0; i < AddEmails.length; i++) {
                    if (document.getElementById(AddEmails[i]).value.length > 1) {
                        if (!echeck(document.getElementById(AddEmails[i]).value)) {
                            document.getElementById(AddEmails[i]).focus();
                            return false;
                        }
                    }
                }

                for (i = 0; i < AddEmails.length; i++) {
                    if (document.getElementById(AddEmails[i]).value.length > 0) {
                        if (!chkSpecialCharsByCntrl(document.getElementById(AddEmails[i]).value, AddEmailsText[i])) {
                            return false;
                        }
                    }
                }
            }

        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <link href="../Content/bootstrap_3.4.1.min.css" rel="stylesheet" />
    <script src="../Scripts/bootstrap_3.4.1.min.js"></script>
    <style type="text/css">
        .container-fluid {
            padding-right: 5px !important;
            padding-left: 5px !important;
        }

        .form-header {
            color: white; /* Change the text color */
            text-decoration: none; /* Remove underline if needed */
            font-weight: 600;
            background-color: #4682b4;
            height: 30px;
            margin-right: 0.3rem !important;
            margin-left: 0.3rem !important;
            padding-TOP: 0.1px !important;
            padding-left: 7px !important;
            border-radius: 5px !important;
        }

        h6 {
            font-size: 14px !important;
        }

        .card {
            box-shadow: 5px 5px 10px #c7c7c7 !important;
        }

        .card-header {
            padding: 0;
            background-color: #6aa7da;
            padding-left: 7px !important;
            border-radius: 5px !important;
        }

            .card-header a {
                color: white; /* Change the text color */
                text-decoration: none; /* Remove underline if needed */
                font-size: 1.3rem !important;
                font-weight: 400;
            }

        .card-body {
            background-color: #F3F3F3;
            height: fit-content;
        }

        .sidebar {
            font-size: 1.4rem !important;
        }

        .btn-group-sm > .btn, .btn-sm {
            padding: 1px 10px !important;
            font-size: 15px !important;
        }

        .form-label {
            font-weight: 500 !important; /* Change font weight */
            padding-top: 5px !important;
            font-family: Verdana !important;
            font-size: 1.3rem !important;
            margin-bottom: 0rem !important;
            /*margin-top: 0.3rem !important;*/
            /* Add any other styles you need */
        }

        .form-control {
            font-family: Verdana !important;
            padding: 0; /* Remove padding */
            padding-left: 8px !important;
            font-size: 1.3rem !important;
            border-radius: 15px !important;
        }

            .form-control:disabled {
                background-color: #DCF0FA;
                opacity: 1;
            }

        .form-select {
            font-family: Verdana !important;
            padding: 0; /* Remove padding */
            padding-left: 8px !important;
            font-size: 1.3rem !important;
            border-radius: 15px !important;
        }

            .form-select option:nth-child(even) {
                background-color: #FFF;
            }

            .form-select option:nth-child(odd) {
                background-color: #DDF1FC;
            }

            .form-select:disabled {
                background-color: #DCF0FA;
                opacity: 1;
            }

            .form-select:focus {
                color: var(--bs-body-color);
                background-color: var(--bs-body-bg);
                border-color: #86b7fe;
                outline: 0;
                box-shadow: 0 0 0 0.075rem rgba(13, 110, 253, 0.25);
            }

        .btn-primary {
            border: none !important;
            border-radius: 15px !important;
            background-color: #3b6d9a;
            font-weight: 400 !important;
            padding-left: 0.3rem !important;
            padding-right: 0.3rem !important;
            font-size: 1.3rem !important;
            min-width: 80px;
        }

            .btn-primary:hover {
                background-color: #4682b4;
            }

        .active > a {
            /*border-radius:40%;*/
            margin: 5px 5px 5px 5px;
            background-color: #3b6d9a !important;
            color: #FFF !important;
        }
    </style>
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="form-header" id="myHeader">
            <h6>Manage Payer Bank Account Details</h6>
        </div>
        <div class="container-fluid">
            <ul id="searchtab" runat="server" class="nav nav-tabs">
                <li class="active"><a data-toggle="tab" href="#menu1">First Bank A/C</a></li>
                <li><a data-toggle="tab" href="#menu2">Second Bank A/C</a></li>
                <li><a data-toggle="tab" href="#menu3">Third Bank A/C</a></li>
                <li><a data-toggle="tab" href="#menu4">Fourth Bank A/C</a></li>
                <li><a data-toggle="tab" href="#menu5">Fifth Bank A/C</a></li>
            </ul>

            <div class="tab-content">
                <div id="menu1" class="tab-pane fade in active">
                    <div id="accordion1">
                        <div class="card">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse1"></a>
                            </div>
                            <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="DdlBank" class="form-label small">Payer Bank Name<sup style="color: red">*</sup></label>
                                            <asp:DropDownList ID="DdlBank" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtIFSC" class="form-label small">IFSC Code<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtIFSC" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="DdlAcctype" class="form-label small">Account Type<sup style="color: red">*</sup></label>
                                            <asp:DropDownList ID="DdlAcctype" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtAcNo" class="form-label small">Account No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtAcNo" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtBeneficiary" class="form-label small">Beneficiary Name<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBeneficiary" runat="server" MaxLength="100" CssClass="form-control small" onblur="return chkSpecialChars('TxtBeneficiary');"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankManager" class="form-label small">Bank Manager<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankManager" runat="server" MaxLength="50" CssClass="form-control small" onblur="return chkSpecialChars('TxtBankManager');"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankPhone" class="form-label small">Bank Manager Contact No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankPhone" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankEmail" class="form-label small">Bank Manager Email<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankEmail" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtFMMobile" class="form-label small">Finance Manager Contact No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtFMMobile" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtFMEmail" class="form-label small">Email Address<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtFMEmail" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail1" class="form-label small">Senior FM Email</label>
                                            <asp:TextBox ID="TxtEmail1" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail2" class="form-label small">AGM Finance Email</label>
                                            <asp:TextBox ID="TxtEmail2" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtEmail3" class="form-label small">GM Finance Email</label>
                                            <asp:TextBox ID="TxtEmail3" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail4" class="form-label small">Finance Head Email</label>
                                            <asp:TextBox ID="TxtEmail4" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Chkh2hM" class="form-label small">Enable Host To Host</label>
                                            <asp:CheckBox ID="Chkh2hM" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="ChkConf" class="form-label small">Individual Payment Confirmation</label>
                                            <asp:CheckBox ID="ChkConf" runat="server" />
                                        </div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header">Eft Information</div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtRecordType" class="form-label small">Record Type</label>
                                            <asp:TextBox ID="TxtRecordType" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCountryCode" class="form-label small">Debit A/C Country Code</label>
                                            <asp:TextBox ID="TxtCountryCode" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCityCode" class="form-label small">Debit A/C City Code</label>
                                            <asp:TextBox ID="TxtCityCode" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCurrency" class="form-label small">Payment Currency</label>
                                            <asp:TextBox ID="TxtCurrency" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3" id="TDzoneGroupControl" runat="server">
                                            <div id="TDzoneGrouptxt" runat="server">Zone Group</div>
                                            <asp:DropDownList ID="DdlZoneGroup" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <asp:Button ID="BtnSaveUpdate" runat="server" Text="Update First Payer Account" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFields(0);" OnClick="BtnSaveUpdate_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="menu2" class="tab-pane fade">
                    <div id="accordion2">
                        <div class="card">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse2"></a>
                            </div>
                            <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="DdlBank2" class="form-label small">Payer Bank Name<sup style="color: red">*</sup></label>
                                            <asp:DropDownList ID="DdlBank2" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtIFSC2" class="form-label small">IFSC Code<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtIFSC2" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="DdlAcctype2" class="form-label small">Account Type<sup style="color: red">*</sup></label>
                                            <asp:DropDownList ID="DdlAcctype2" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtAcNo2" class="form-label small">Account No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtAcNo2" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtBeneficiary2" class="form-label small">Beneficiary Name<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBeneficiary2" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankManager2" class="form-label small">Bank Manager<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankManager2" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankPhone2" class="form-label small">Bank Manager Contact No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankPhone2" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankEmail2" class="form-label small">Bank Manager Email<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankEmail2" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtFMMobile2" class="form-label small">Finance Manager Contact No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtFMMobile2" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtFMEmail2" class="form-label small">Email Address<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtFMEmail2" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail21" class="form-label small">Senior FM Email</label>
                                            <asp:TextBox ID="TxtEmail21" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail22" class="form-label small">AGM Finance Email</label>
                                            <asp:TextBox ID="TxtEmail22" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtEmail23" class="form-label small">GM Finance Email</label>
                                            <asp:TextBox ID="TxtEmail23" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail24" class="form-label small">Finance Head Email</label>
                                            <asp:TextBox ID="TxtEmail24" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Chkh2hM1" class="form-label small">Enable Host To Host</label>
                                            <asp:CheckBox ID="Chkh2hM1" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="chkind1" class="form-label small">Individual Payment Confirmation</label>
                                            <asp:CheckBox ID="chkind1" runat="server" />
                                        </div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header">Eft Information</div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtRecordType1" class="form-label small">Record Type</label>
                                            <asp:TextBox ID="TxtRecordType1" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCountryCode1" class="form-label small">Debit A/C Country Code</label>
                                            <asp:TextBox ID="TxtCountryCode1" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCityCode1" class="form-label small">Debit A/C City Code</label>
                                            <asp:TextBox ID="TxtCityCode1" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCurrency1" class="form-label small">Payment </label>
                                            <asp:TextBox ID="TxtCurrency1" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3" id="TDzoneGroup1Control" runat="server">
                                            <div id="TDzoneGroup1txt" runat="server">Zone Group</div>
                                            <asp:DropDownList ID="DdlZoneGroup1" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-9 mt-auto">
                                            <asp:Button ID="Button1" runat="server" Text="Update Second Account" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFields(1);" OnClick="Button1_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="menu3" class="tab-pane fade">
                    <div id="accordion3">
                        <div class="card">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse3"></a>
                            </div>
                            <div id="collapse3" class="collapse show" data-bs-parent="#accordion3">
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="DdlBank3" class="form-label small">Payer Bank Name<sup style="color: red">*</sup></label>
                                            <asp:DropDownList ID="DdlBank3" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtIFSC3" class="form-label small">IFSC Code<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtIFSC3" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="DdlAcctype3" class="form-label small">Account Type<sup style="color: red">*</sup></label>
                                            <asp:DropDownList ID="DdlAcctype3" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtAcNo3" class="form-label small">Account No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtAcNo3" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtBeneficiary3" class="form-label small">Beneficiary Name<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBeneficiary3" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankManager3" class="form-label small">Bank Manager<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankManager3" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankPhone3" class="form-label small">Bank Manager Contact No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankPhone3" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankEmail3" class="form-label small">Bank Manager Email<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankEmail3" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtFMMobile3" class="form-label small">Finance Manager Contact No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtFMMobile3" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtFMEmail3" class="form-label small">Email Address<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtFMEmail3" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail31" class="form-label small">Senior FM Email</label>
                                            <asp:TextBox ID="TxtEmail31" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail32" class="form-label small">AGM Finance Email</label>
                                            <asp:TextBox ID="TxtEmail32" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtEmail33" class="form-label small">GM Finance Email</label>
                                            <asp:TextBox ID="TxtEmail33" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail34" class="form-label small">Finance Head Email</label>
                                            <asp:TextBox ID="TxtEmail34" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Chkh2hM2" class="form-label small">Host To Host Mapping</label>
                                            <asp:CheckBox ID="Chkh2hM2" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Chkind2" class="form-label small">individual Payment Confirmation</label>
                                            <asp:CheckBox ID="Chkind2" runat="server" />
                                        </div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header">Eft Information</div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtRecordType2" class="form-label small">Record Type</label>
                                            <asp:TextBox ID="TxtRecordType2" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCountryCode2" class="form-label small">Debit A/C Country Code</label>
                                            <asp:TextBox ID="TxtCountryCode2" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCityCode2" class="form-label small">Debit A/C City Code</label>
                                            <asp:TextBox ID="TxtCityCode2" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCurrency2" class="form-label small">Payment Currency</label>
                                            <asp:TextBox ID="TxtCurrency2" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3" id="TDzoneGroup2Control" runat="server">
                                            <div id="TDzoneGroup2txt" runat="server">Zone Group</div>
                                            <asp:DropDownList ID="DdlZoneGroup2" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-9 mt-auto">
                                            <asp:Button ID="Button2" runat="server" Text="Update Third Account" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFields(2);" OnClick="Button2_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="menu4" class="tab-pane fade">
                    <div id="accordion4">
                        <div class="card">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse4"></a>
                            </div>
                            <div id="collapse4" class="collapse show" data-bs-parent="#accordion4">
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="DdlBank4" class="form-label small">Payer Bank Name<sup style="color: red">*</sup></label>
                                            <asp:DropDownList ID="DdlBank4" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtIFSC4" class="form-label small">IFSC Code<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtIFSC4" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="DdlAcctype4" class="form-label small">Account Type<sup style="color: red">*</sup></label>
                                            <asp:DropDownList ID="DdlAcctype4" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtAcNo4" class="form-label small">Account No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtAcNo4" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtBeneficiary4" class="form-label small">Beneficiary Name<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBeneficiary4" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankManager4" class="form-label small">Bank Manager<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankManager4" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankPhone4" class="form-label small">Bank Manager Contact No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankPhone4" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankEmail4" class="form-label small">Bank Manager Email<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankEmail4" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtFMMobile4" class="form-label small">Finance Manager Contact No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtFMMobile4" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtFMEmail4" class="form-label small">Email Address<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtFMEmail4" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail41" class="form-label small">Senior FM Email</label>
                                            <asp:TextBox ID="TxtEmail41" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail42" class="form-label small">AGM Finance Email</label>
                                            <asp:TextBox ID="TxtEmail42" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtEmail43" class="form-label small">GM Finance Email</label>
                                            <asp:TextBox ID="TxtEmail43" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail44" class="form-label small">Finance Head Email</label>
                                            <asp:TextBox ID="TxtEmail44" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Chkh2hM3" class="form-label small">Enable Host To Host</label>
                                            <asp:CheckBox ID="Chkh2hM3" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Chkind3" class="form-label small">Individual Payment Confirmation</label>
                                            <asp:CheckBox ID="Chkind3" runat="server" />
                                        </div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header">Eft Information</div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtRecordType3" class="form-label small">Record Type</label>
                                            <asp:TextBox ID="TxtRecordType3" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCountryCode3" class="form-label small">Debit A/C Country Code</label>
                                            <asp:TextBox ID="TxtCountryCode3" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCityCode3" class="form-label small">Debit A/C City Code</label>
                                            <asp:TextBox ID="TxtCityCode3" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCurrency3" class="form-label small">Payment Currency</label>
                                            <asp:TextBox ID="TxtCurrency3" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3" id="TDzoneGroup3Control" runat="server">
                                            <div id="TDzoneGroup3txt" runat="server">Zone Group</div>
                                            <asp:DropDownList ID="DdlZoneGroup3" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-9 mt-auto">
                                            <asp:Button ID="Button3" runat="server" Text="Update Fourth Account" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFields(3);" OnClick="Button3_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="menu5" class="tab-pane fade">
                    <div id="accordion5">
                        <div class="card">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse5"></a>
                            </div>
                            <div id="collapse5" class="collapse show" data-bs-parent="#accordion5">
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="DdlBank5" class="form-label small">Payer Bank Name<sup style="color: red">*</sup></label>
                                            <asp:DropDownList ID="DdlBank5" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtIFSC5" class="form-label small">IFSC Code<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtIFSC5" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="DdlAcctype5" class="form-label small">Account Type<sup style="color: red">*</sup></label>
                                            <asp:DropDownList ID="DdlAcctype5" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtAcNo5" class="form-label small">Account No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtAcNo5" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtBeneficiary5" class="form-label small">Beneficiary Name<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBeneficiary5" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankManager5" class="form-label small">Bank Manager<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankManager5" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankPhone5" class="form-label small">Bank Manager Contact No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankPhone5" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtBankEmail5" class="form-label small">Bank Manager Email<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtBankEmail5" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtFMMobile5" class="form-label small">Finance Manager Contact No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtFMMobile5" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtFMEmail5" class="form-label small">Email Address<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtFMEmail5" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail51" class="form-label small">Senior FM Email</label>
                                            <asp:TextBox ID="TxtEmail51" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail52" class="form-label small">AGM Finance Email</label>
                                            <asp:TextBox ID="TxtEmail52" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtEmail53" class="form-label small">GM Finance Email</label>
                                            <asp:TextBox ID="TxtEmail53" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtEmail54" class="form-label small">Finance Head Email</label>
                                            <asp:TextBox ID="TxtEmail54" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Chkh2hM4" class="form-label small">Enable Host To Host</label>
                                            <asp:CheckBox ID="Chkh2hM4" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Chkind4" class="form-label small">Individual Payment Confirmation</label>
                                            <asp:CheckBox ID="Chkind4" runat="server" />
                                        </div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header">Eft Information</div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtRecordType4" class="form-label small">Record Type</label>
                                            <asp:TextBox ID="TxtRecordType4" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCountryCode4" class="form-label small">Debit A/C Country Code</label>
                                            <asp:TextBox ID="TxtCountryCode4" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCityCode4" class="form-label small">Debit A/C City Code</label>
                                            <asp:TextBox ID="TxtCityCode4" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtCurrency4" class="form-label small">Payment Currency</label>
                                            <asp:TextBox ID="TxtCurrency4" runat="server" MaxLength="49" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3" id="TDzoneGroup4Control" runat="server">
                                            <div id="TDzoneGroup4txt" runat="server">Zone Group</div>
                                            <asp:DropDownList ID="DdlZoneGroup4" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-9 mt-auto">
                                            <asp:Button ID="Button4" runat="server" Text="Update Fifth Account" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFields(4);" OnClick="Button4_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div style="display: none;">
            <div class="tab-content">
                <div id="searchtab1" runat="server" class="container-fluid tab-pane active">
                    <div class="container-fluid">
                    </div>
                </div>
                <div id="searchtab2" runat="server" class="container-fluid tab-pane fade">
                    <div class="container-fluid">
                    </div>
                </div>
                <div id="searchtab3" runat="server" class="container-fluid tab-pane fade">
                    <div class="container-fluid">
                    </div>
                </div>
                <div id="searchtab4" runat="server" class="container-fluid tab-pane fade">
                    <div class="container-fluid">
                    </div>
                </div>
                <div id="searchtab5" runat="server" class="container-fluid tab-pane fade">
                    <div class="container-fluid">
                    </div>
                </div>
            </div>
            <div class="container-fluid">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="BtnSaveUpdate" />
                        <asp:AsyncPostBackTrigger ControlID="Button1" />
                        <asp:AsyncPostBackTrigger ControlID="Button2" />
                        <asp:AsyncPostBackTrigger ControlID="Button3" />
                        <asp:AsyncPostBackTrigger ControlID="Button4" />
                    </Triggers>
                </asp:UpdatePanel>
                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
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
                        <div class="header">Updating...</div>
                        <div class="body">
                            <img src="../imagesNew/activity.gif" alt="" />
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
        <script type="text/javascript">
            var myprofile = new ddtabcontent("searchtab")
            myprofile.setpersist(false)
            myprofile.setselectedClassTarget("link") //"link" or "linkparent"
            myprofile.init()
        </script>
    </body>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
