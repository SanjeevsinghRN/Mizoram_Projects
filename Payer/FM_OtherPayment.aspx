<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_OtherPayment.aspx.cs" Inherits="Payer_FM_OtherPayment" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>
<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="FM_OtherPayment.aspx.cs" Inherits="Payer_FM_OtherPayment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Online Claims Management Platform </title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.offsetX = -300;
        cal1x.offsetY = -100;
        var today = new Date();
        var thisYear = today.getFullYear();
        var thisMonth = today.getMonth();
        var thisDay = today.getDate();
        var disablemonth = new Date(thisYear, thisMonth, thisDay - 7);
        cal1x.addDisabledDates(null, formatDate(disablemonth, "MM/dd/yyyy"));
    </script>

    <script type="text/javascript" language="javascript">
        function HideTextBoxes() {
            var selectedvalue = document.getElementById("<%=ddltype.ClientID%>").value;
            if (selectedvalue == "IP" || selectedvalue == "OP") {
                DivClamis.style.display = "block";
                DivResettle.style.display = "none";
                document.getElementById("<%=txtRFromDate.ClientID %>").value = "";
                document.getElementById("<%=txtRToDate.ClientID %>").value = "";
            }
            else if (selectedvalue == "RIP" || selectedvalue == "ROP") {
                DivResettle.style.display = "block";
                DivClamis.style.display = "none";
                document.getElementById("<%=Text1.ClientID %>").value = "";
                document.getElementById("<%=txtToDate.ClientID %>").value = "";
            }
        }

        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            var gridView = $get('<%= this.GridEFTData.ClientID %>');
            pnlPopup.style.display = '';
            pnlPopup.style.position = 'fixed';
            var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
            var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);
            var x = gridViewBounds.x;
            var y = gridViewBounds.y + 50;
            Sys.UI.DomElement.setLocation(pnlPopup, 400, 100);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>
    <script language="javascript" type="text/javascript">
        function SelectAllCheckboxes(spanChk) {
            var oItem = spanChk.children;
            var theBox = (spanChk.type == "checkbox") ?
                spanChk : spanChk.children.item[0];
            xState = theBox.checked;
            elm = theBox.form.elements;

            for (i = 0; i < elm.length; i++)
                if (elm[i].type == "checkbox" &&
                    elm[i].id != theBox.id) {
                    if (elm[i].checked != xState)
                        elm[i].click();
                }
        }

        function validate_checkbox(rdo) {
            all = document.getElementsByTagName("input");
            count = 0;
            for (i = 0; i < all.length; i++) {
                if (all[i].type == "checkbox") {
                    if (all[i].checked == true) {
                        count++;
                    }
                }
            }
            if (count > 1) {
                for (i = 0; i < all.length; i++) {
                    if (all[i].type == "checkbox") {
                        all[i].checked = false;
                    }
                }
            }
            if (count != 0) {
                rdo.checked = true;
            }
        }
        var rowindex = 0;

        function Confirmation(btn_name) {
            if (EFTFileSelectedOrNot()) {
                var gridViewId = '<%=GridEFTFile.ClientID%>';
                var gridViewCtl = document.getElementById(gridViewId);
                var eftfile = gridViewCtl.rows[rowindex].cells[2].innerHTML;
                var sched_status = gridViewCtl.rows[rowindex].cells[5].innerHTML;
                document.getElementById('<%=LblEftfile.ClientID%>').innerHTML = eftfile;
                document.getElementById('<%=LblEftFile1.ClientID%>').innerHTML = eftfile;

                if (sched_status == "CANCELLED" || sched_status == "NEFT RETURN") {
                    alert("This Payment is Already Canceled");
                    return false;
                }
                switch (btn_name) {
                    case "confirm":
                        if (sched_status == "PAID") {
                            alert("This Payment is Already PAID");
                            return false;
                        }
                        break;
                    case "cancel":
                        if (sched_status == "PAID") {
                            alert("This EFT File Payment status is PAID... You Cannot Cancel");
                            return false;
                        }
                        break;
                }

                if (btn_name == "confirm") {
                    $find('MPE1').show();
                    return false;
                }
                else if (btn_name == "cancel") {
                    $find('MPE2').show();
                    return false;
                }
            } //if EFT selected
            else {
                return false;
            }

        }

        function EFTFileSelectedOrNot() {
            all = document.getElementsByTagName("input");
            flag = false;
            count = 0;
            for (i = 0; i < all.length; i++) {
                if (all[i].type == "checkbox") {
                    count++;
                    if (all[i].checked == true) {
                        flag = true;
                        break;
                    }
                }
            }
            if (flag) {
                rowindex = count;
                return true;
            }
            else {
                alert("Please Select an EFT File");
                return false;
            }

        }

        function EFTSelectedOrNot() {
            var timeoutid;
            all = document.getElementsByTagName("input");
            flag = false;
            count = 0;
            for (i = 0; i < all.length; i++) {
                if (all[i].type == "checkbox") {
                    count++;
                    if (count != 1) {
                        if (all[i].checked == true) {
                            flag = true;
                            break;
                        }
                    }
                }
            }
            if (flag) {
                document.getElementById('<%=BtnEFT.ClientID%>').style.visibility = 'hidden';
                timeoutid = setTimeout("document.getElementById('<%=BtnEFT.ClientID%>').style.visibility='visible';", 20000);

                return true;
            }
            else {
                alert("Please Select the Claims to Create EFT File !");
                return false;
            }

        }

        function ShowHideButtons(type) {
            var elem = document.getElementById("<%=BtnEFT.ClientID%>");
            var elem1 = document.getElementById("<%=BtnConfirmPay.ClientID%>");
            var elem2 = document.getElementById("<%=BtnCancel.ClientID%>");
            var elem3 = document.getElementById("<%=DdlProvider.ClientID%>");
            var HidIndv = document.getElementById('<%=HidIndv.ClientID %>').value;
            if (type == "onload") {
                elem1.style.display = 'none';
                elem1.style.visibility = 'hidden';
                elem2.style.display = 'none';
                elem2.style.visibility = 'hidden';

            }
            else {
                if (HidIndv != '1') {
                    elem.style.display = 'none';
                    elem.style.visibility = 'hidden';

                    elem3.style.display = 'none';
                    elem3.style.visibility = 'hidden';

                    elem1.style.display = '';
                    elem1.style.visibility = 'visible';

                    elem2.style.display = '';
                    elem2.style.visibility = 'visible';
                }
                else {
                    elem.style.display = 'none';
                    elem.style.visibility = 'hidden';
                    elem1.style.display = 'none';
                    elem1.style.visibility = 'hidden';
                    elem2.style.display = 'none';
                    elem2.style.visibility = 'hidden';
                }
            }
        }

        function Validatesearch() {
            return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
        }

        function PageLoad(type) {
            ShowHideButtons('onload');
            if (top.location != document.location) {
                parent.resizeCaller();
            }
        }

        function validateConfirmPayment() {
            if (document.getElementById('<%=TxtEFTID.ClientID%>').value.length < 3) {
                alert("Please Enter Bank EFT Ref Id ");
                document.getElementById('<%=TxtEFTID.ClientID%>').focus();
                return false;
            }
            if (document.getElementById('<%=txtFromDate.ClientID%>').value.length != 10) {
                alert("Please Enter Online EFT Date Time ");
                document.getElementById('<%=txtFromDate.ClientID%>').focus();
                return false;
            }
            if (isDate1(document.getElementById('<%=txtFromDate.ClientID%>').value) == false) {
                document.getElementById('<%=txtFromDate.ClientID%>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtConfRem.ClientID%>').value.length < 3) {
                alert("Please Enter Confirmation Remarks ");
                document.getElementById('<%=TxtConfRem.ClientID%>').focus();
                return false;
            }
        }

        function validateCancelPayment() {
            if (document.getElementById('<%=TxtCancelremarks.ClientID%>').value.length < 3) {
                alert("Please Enter Cancellation Remarks ");
                document.getElementById('<%=TxtCancelremarks.ClientID%>').focus();
                return false;
            }
        }
        function ValidateMinute() {
            var Min = document.getElementById('<%=TxtMin.ClientID%>').value;
            if (parseInt(Min) > 59) {
                document.getElementById('<%=TxtMin.ClientID%>').value = "59";
            }
        }
        function validateInput(dropdown, eventname) {
            __doPostBack(dropdown, eventname);
        }

        function FinalValidation_Search() {
            var isShowBtnEFT = '<%=ViewState["isShowBtnEFT"]%>';

            //alert(isShowBtnEFT);

            var userName = document.getElementById('<%=txtname.ClientID%>').value;
            var refno = document.getElementById('<%=txtRefNo.ClientID%>').value;
            var urnNo = document.getElementById('<%=txtUrnNo.ClientID%>').value;
            var Provider = document.getElementById('<%=DdlProvider.ClientID%>').value;
            var Zone = document.getElementById('<%=ddlZone.ClientID%>').value;
            var eftFileId = document.getElementById('<%=txtEftFileId.ClientID%>').value;
            var eftFileName = document.getElementById('<%=txtEftFileName.ClientID%>').value;
            var createdBy = document.getElementById('<%=txtCreatedBy.ClientID%>').value;
            var confirmBy = document.getElementById('<%=txtCreatedBy.ClientID%>').value;
            var paymentStatus = document.getElementById('<%=ddlPaymentStatus.ClientID%>').value;
            var DeductionType = document.getElementById('<%=ddlDeductionType.ClientID%>').value;
            var date1 = document.getElementById('Text1').value;
            var date2 = document.getElementById('txtToDate').value;
            var Rdate1 = document.getElementById('txtRFromDate').value;
            var Rdate2 = document.getElementById('txtRToDate').value;
            var array1 = date1.split("/");
            var array2 = date2.split("/");
            var month1 = array1[1];
            var day1 = array1[0];
            var year1 = array1[2];
            var month2 = array2[1];
            var day2 = array2[0];
            var year2 = array2[2];
            var from = new Date(parseInt(year1, 10), parseInt(month1, 10), parseInt(day1, 10));
            var to = new Date(parseInt(year2, 10), parseInt(month2, 10), parseInt(day2, 10));

            var IsValid = false;
            var IsValid1 = false;
            if (isShowBtnEFT.toLowerCase() == "true") {
                if (eftFileId.length > 2) {
                    IsValid = true;
                    IsValid1 = true;
                }
                if (eftFileName.length > 2) {
                    IsValid = true;
                    IsValid1 = true;
                }
                if (createdBy.length > 2) {
                    IsValid = true;
                }
                if (confirmBy.length > 2) {
                    IsValid = true;
                }
                if (paymentStatus != "0") {
                    IsValid = true;
                }
                if (!IsValid) {
                    alert("Please use EFT File ID for searching");
                    return false;
                }
                if (!IsValid1) {
                    if (date1 != "" && date2 != "") {
                        //alert(1);                 
                        var Difference_In_Time = to.getTime() - from.getTime();
                        var Difference_In_Days = Difference_In_Time / (1000 * 3600 * 24);
                        //alert(Difference_In_Days);
                        if (Difference_In_Days > 5) {
                            alert("Please search 5 days data !!");
                            return false;
                        }
                    }
                    else if (Rdate1 != "" && Rdate2 != "") {
                        //alert(1);                 
                        var Difference_In_Time = to.getTime() - from.getTime();
                        var Difference_In_Days = Difference_In_Time / (1000 * 3600 * 24);
                        //alert(Difference_In_Days);
                        if (Difference_In_Days > 5) {
                            alert("Please search 5 days data !!");
                            return false;
                        }
                    }
                    else {
                        alert("Please select date range");
                        return false;
                    }
                }
            }
            else {
                if (userName.length > 2) {
                    IsValid = true;
                    IsValid1 = true;
                }
                if (refno.length > 2) {
                    IsValid = true;
                    IsValid1 = true;
                }
                if (urnNo.length > 2) {
                    IsValid = true;
                    IsValid1 = true;
                }
                if (eftFileId.length > 2) {
                    IsValid = true;
                    IsValid1 = true;
                }
                if (eftFileName.length > 2) {
                    IsValid = true;
                    IsValid1 = true;
                }
                if (createdBy.length > 2) {
                    IsValid = true;
                }
                if (confirmBy.length > 2) {
                    IsValid = true;
                }
                if (Provider != "0") {
                    IsValid = true;
                }
                if (Zone != "0") {
                    IsValid = true;
                }
                if (DeductionType != "0") { IsValid = true; }
                if (paymentStatus != "0") {
                    IsValid = true;
                }
                if (!IsValid) {
                    alert("Please enter search input with minimum 3 characters or Select Zone or Hospital or Payment Status");
                    return false;
                }

                if (refno.Length > 0) {
                    if (!chkSpecialCharsByCntrl(refno.value, "RefNo")) {
                        return false;
                    }
                }

                if (userName.Length > 0) {
                    if (!chkSpecialCharsByCntrl(userName.value, "Name")) {
                        return false;
                    }
                }

                if (urnNo.Length > 0) {
                    if (!chkSpecialCharsByCntrl(urnNo.value, "urnNo")) {
                        return false;
                    }
                }
                if (!IsValid1) {
                    if (date1 != "" && date2 != "") {
                        //alert(1);                 
                        var Difference_In_Time = to.getTime() - from.getTime();
                        var Difference_In_Days = Difference_In_Time / (1000 * 3600 * 24);
                        //alert(Difference_In_Days);
                        if (Difference_In_Days > 5) {
                            alert("Please search 5 days data !!");
                            return false;
                        }
                    }
                    else if (Rdate1 != "" && Rdate2 != "") {
                        //alert(1);                 
                        var Difference_In_Time = to.getTime() - from.getTime();
                        var Difference_In_Days = Difference_In_Time / (1000 * 3600 * 24);
                        //alert(Difference_In_Days);
                        if (Difference_In_Days > 5) {
                            alert("Please search 5 days data !!");
                            return false;
                        }
                    }
                    else {
                        alert("Please select date range");
                        return false;
                    }
                }
            }

            return true;
        }

    </script>

    <script type="text/javascript" language="javascript" id="cal0x">
        var cal0x = new CalendarPopup("Div1");
        var cal10x = new CalendarPopup("Div2");

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="180"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="form-header" id="myHeader">
            <h6>Other Deduction e-Payment Management</h6>
            <input type="hidden" id="pid_hidden" runat="server" />
        </div>
        <div style="width: 100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1">Other Deduction</a>
                            <input type="hidden" id="Hidden2" runat="server" />
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label id="lblRefNo" runat="server" for="txtRefNo" class="form-label small">Ref No.</label>
                                        <input id="txtRefNo" type="text" runat="server" class="form-control small" maxlength="100" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblName" runat="server" for="txtname" class="form-label small">Name</label>
                                        <input id="txtname" type="text" runat="server" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblUrnNo" runat="server" for="txtUrnNo" class="form-label small">URN No.</label>
                                        <input id="txtUrnNo" type="text" runat="server" class="form-control small" maxlength="22" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblEftFileId" runat="server" for="txtEftFileId" class="form-label small">EFT File Id</label>
                                        <input id="txtEftFileId" type="text" runat="server" class="form-control small" maxlength="100" />
                                    </div>
                                </div>
                                <div class="row" style="display: none">
                                    <div class="col-sm-3">
                                        <label id="lblEftFileName" runat="server" for="txtEftFileName" class="form-label small">EFT File Name</label>
                                        <input id="txtEftFileName" type="text" runat="server" class="form-control small" maxlength="100" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblCreatedBy" runat="server" for="txtCreatedBy" class="form-label small">Created By</label>
                                        <input id="txtCreatedBy" type="text" runat="server" class="form-control small" maxlength="100" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblConfirmBy" runat="server" for="txtConfirmBy" class="form-label small">Confirm By</label>
                                        <input id="txtConfirmBy" type="text" runat="server" class="form-control small" maxlength="100" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label id="lblZone" runat="server" for="ddlZone" class="form-label small">Zone</label>
                                        <asp:DropDownList ID="ddlZone" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblProvider" runat="server" for="DdlProvider" class="form-label small">Provider</label>
                                        <asp:DropDownList ID="DdlProvider" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="Label1" runat="server" for="ddlDeductionType" class="form-label small">Deduction Type</label>
                                        <asp:DropDownList ID="ddlDeductionType" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="Label2" runat="server" for="ddlPaymentStatus" class="form-label small">Status</label>
                                        <asp:DropDownList ID="ddlPaymentStatus" runat="server" CssClass="form-select small">
                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                            <asp:ListItem Value="PAID">PAID</asp:ListItem>
                                            <asp:ListItem Value="UNPAID">UNPAID</asp:ListItem>
                                            <asp:ListItem Value="CANCELLED">NEFT RETURN</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Type</label>
                                        <asp:DropDownList ID="ddltype" runat="server" CssClass="form-select small" onchange="HideTextBoxes();">
                                            <asp:ListItem Value="IP">Hospital</asp:ListItem>
                                            <asp:ListItem Value="OP">DC</asp:ListItem>
                                            <asp:ListItem Value="RIP">Resettlement Hospital</asp:ListItem>
                                            <asp:ListItem Value="ROP">Resettlement DC</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div id="DivClamis" runat="server" class="col-sm-6">
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <label for="Text1" class="form-label small">Claims Processed From</label>
                                                <div class="input-group">
                                                    <input id="Text1" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                                    <a id="anchor3x" onclick="cal0x.select(document.getElementById('<%=Text1.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;">
                                                        <img alt="" src="../images/calendar.jpg" /></a>
                                                </div>
                                                <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff"></div>
                                            </div>
                                            <div class="col-sm-6">
                                                <label for="txtToDate" class="form-label small">Claims Processed To</label>
                                                <div class="input-group">
                                                    <input id="txtToDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                                    <a id="anchor2x" onclick="cal0x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                                        <img alt="" src="../images/calendar.jpg" /></a>
                                                </div>
                                            </div>
                                        </div>                                   
                                    </div>
                                    <div class="col-sm-3 mt-auto"><asp:Button ID="btnCashelessSearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="btnCashelessSearch_Click" OnClientClick="return FinalValidation_Search();" /></div>
                                </div>
                                <div class="row">
                                    <div id="DivResettle" runat="server" style="display: none;" class="col-sm-3">
                                        <div class="col-sm-6">
                                            <label for="txtRFromDate" class="form-label small">Resettlement Claims Processed From</label>
                                            <div class="input-group">
                                                <input id="txtRFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                                <a id="anchor4x" onclick="cal10x.select(document.getElementById('<%=txtRFromDate.ClientID%>'),'anchor4x','dd/MM/yyyy'); return false;">
                                                    <img alt="" src="../images/calendar.jpg" /></a>
                                            </div>
                                            <div id="Div2" style="visibility: hidden; position: absolute; background-color: #f8f8ff"></div>
                                        </div>
                                        <div class="col-sm-4">
                                            <label for="txtRToDate" class="form-label small">Resettlement Claims Processed To</label>
                                            <div class="input-group">
                                                <input id="txtRToDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                                <a id="anchor5x" onclick="cal10x.select(document.getElementById('<%=txtRToDate.ClientID%>'),'anchor5x','dd/MM/yyyy'); return false;">
                                                    <img alt="" src="../images/calendar.jpg" /></a>
                                            </div>
                                        </div>
                                    </div>                                    

                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-sm-12 text-center">                                        
                                        <asp:TextBox ID="Textsearch" runat="server" Width="300px" Visible="false"></asp:TextBox>
                                        <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" Visible="false" />
                                        <asp:Button ID="BtnShowEFTFile" runat="server" Text="Show EFT Files" CssClass="btn btn-primary btn-sm" OnClick="BtnShowEFTFile_Click" />
                                        <asp:Button ID="BtnEFT" runat="server" Text="Create EFT File" CssClass="btn btn-primary btn-sm" OnClientClick="return EFTSelectedOrNot();" OnClick="BtnEFT_Click" />
                                        <asp:Button ID="BtnConfirmPay" runat="server" Text="Confirm Payment" CssClass="btn btn-primary btn-sm" OnClientClick="return Confirmation('confirm');" />
                                        <asp:Button ID="BtnCancel" runat="server" Text="Cancel Payment" CssClass="btn btn-primary btn-sm" OnClientClick="return Confirmation('cancel');" />
                                        <asp:Button ID="BtnCancelled" runat="server" Text="NEFT Return" CssClass="btn btn-primary btn-sm" OnClick="BtnCancelled_Click" />
                                        <asp:Button ID="BtnPaid" runat="server" Text="Paid" CssClass="btn btn-primary btn-sm" OnClick="BtnPaid_Click" />
                                        <asp:Button ID="BtnUnPaid" runat="server" Text="UnPaid" CssClass="btn btn-primary btn-sm" OnClick="BtnUnPaid_Click" />
                                        <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="btn btn-primary btn-sm" OnClick="ExcelImageBtn_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <%--<div class="row">
  <div class="col-sm-3">Claims Processed From</div>
  <div class="col-sm-3"> 
 <input id="Text1" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor3x" onclick="cal0x.select(document.getElementById('<%=Text1.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="Div1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ></div>  
 </div>
 <div class="col-sm-3">
Claims Processed To</div>
 <div class="col-sm-3"> 
 <input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor2x" onclick="cal0x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>  

  </div>
  </div>--%>
            <div class="container-fluid">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                        <div style="width: 100%">
                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                            <asp:GridView CssClass="gridView" ID="GridEFTData" runat="server"
                                AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="CHKBOX"
                                CaptionAlign="Left" AllowPaging="true" PageSize="100" OnRowDataBound="GridEFTData_OnRowDataBound" OnPageIndexChanging="GridEFTData_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                            <asp:ImageButton runat="server" ID="ImgLock" ImageUrl="~/images/lock.jpg" Visible="false" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <input id="chkAll" runat="server" enableviewstate="true" onclick="javascript:SelectAllCheckboxes(this);"
                                                type="checkbox" />
                                        </HeaderTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                        <HeaderStyle Width="25px" />
                                    </asp:TemplateField>
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="refno" HeaderText="Ref Id" SortExpression="refno" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ALTREFNO" HeaderText="Other Deduction Ref Id" SortExpression="ALTREFNO" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PAYMENTTYPE" HeaderText="Payment Type" SortExpression="PAYMENTTYPE" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="pr_name" HeaderText="Patient" SortExpression="pr_name" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ENTITYNAME" HeaderText="Hospital" SortExpression="ENTITYNAME" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PR_TPAID" HeaderText="Member Id" SortExpression="PR_TPAID" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="DeductionType" HeaderText="Deduction Type" SortExpression="DeductionType" />
                                    <%--<asp:BoundField DataField="BILLTOT" HeaderText="Bill Amt." SortExpression="BILLTOT"/>--%>
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CLAIMAPPAMOUNT" HeaderText="Approved Amt." SortExpression="CLAIMAPPAMOUNT" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="OTHER_DEDUCTION_AMT" HeaderText="Corpus Fund/TDS Amt." SortExpression="OTHER_DEDUCTION_AMT" />
                                    <asp:HyperLinkField ControlStyle-CssClass="btn-link" DataNavigateUrlFields="EFTFILEID" DataTextField="EFTFILEID" HeaderText="Corpus Fund/TDS EFT File Id" DataNavigateUrlFormatString="FM_EFT_Data.aspx?EFTFILEID={0}&PAGETYPE=OtherPayment" Target="_blank" SortExpression="EFTFILEID" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="STATUS" HeaderText="Payment Status" SortExpression="STATUS">
                                        <ItemStyle ForeColor="RoyalBlue" />
                                    </asp:BoundField>
                                    <%--<asp:BoundField DataField="NETPAYBLE" HeaderText="Net Payable" SortExpression="NETPAYBLE" />
<asp:BoundField DataField="STATUS" HeaderText="Payment Status" SortExpression="STATUS">
<ItemStyle ForeColor="RoyalBlue" />
</asp:BoundField>
<asp:HyperLinkField DataNavigateUrlFields="EFTFILEID" DataTextField="EFTFILEID" HeaderText="EFT File Id" DataNavigateUrlFormatString="FM_EFT_Data.aspx?EFTFILEID={0}&PAGETYPE='cash'" Target="_blank" SortExpression="EFTFILEID" /> 
<asp:BoundField DataField="EFTREFID" HeaderText="Bank EFT Id" SortExpression="EFTREFID"/>--%>
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CREATIONTIME1" HeaderText="Excel Creation Time" SortExpression="CREATIONTIME" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CREATEDBY" HeaderText="Created By" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CONFIRMTIME1" HeaderText="Confirmation Time" SortExpression="CONFIRMTIME" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CONFIRMBY" HeaderText="Confirmed By" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TPAZONE" HeaderText="Zone" SortExpression="TPAZONE" />
                                </Columns>
                                <HeaderStyle CssClass="form-label small" />
                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                            </asp:GridView>
                        </div>

                        <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" />
                        <input type="hidden" runat="server" id="HidIndv" />
                        <asp:GridView CssClass="gridView" ID="GridEFTFile" runat="server"
                            AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                            CaptionAlign="Left" AllowPaging="true" PageSize="25" OnRowDataBound="GridEFTFile_OnRowDataBound" OnSelectedIndexChanged="GridEFTFile_SelectedIndexChanged" DataKeyNames="EFTFILE,EFTFILEID">
                            <Columns>
                                <asp:TemplateField HeaderText="Select">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
                                    </ItemTemplate>
                                    <HeaderTemplate>
                                    </HeaderTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                    <HeaderStyle Width="25px" />
                                </asp:TemplateField>
                                <asp:HyperLinkField ControlStyle-CssClass="btn-link" DataNavigateUrlFields="EFTFILEID" DataTextField="EFTFILEID" HeaderText="EFT File Id" DataNavigateUrlFormatString="FM_INDV_EFT_CONF_OTHERPAYMENT.aspx?EFTFILEID={0}&PAGETYPE1=OtherPayment" Target="_blank" SortExpression="EFTFILEID" />
                                <asp:TemplateField>
                                    <HeaderTemplate>EFT Excel File</HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton CommandName="Select" ID="PostBackButton" runat="Server" Text="Download" OnDataBinding="PostBackBind_DataBinding">
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="EFTREFID" HeaderText="Bank EFT Ref Id" SortExpression="EFTREFID" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TOTALAMT1" HeaderText="Required Amt." SortExpression="TOTALAMT1" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="STATUS" HeaderText="Payment Status" SortExpression="STATUS">
                                    <ItemStyle ForeColor="RoyalBlue" />
                                </asp:BoundField>
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CREATIONTIME1" HeaderText="Excel Creation Time" SortExpression="CREATIONTIME" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CREATEDBY" HeaderText="Created By" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CONFIRMTIME1" HeaderText="Confirmation Time" SortExpression="CONFIRMTIME" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CONFIRMBY" HeaderText="Confirmed By" />
                            </Columns>
                            <HeaderStyle CssClass="form-label small" />
                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                        </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                        <asp:AsyncPostBackTrigger ControlID="GridEFTData" />
                        <asp:AsyncPostBackTrigger ControlID="BtnPaid" />
                        <asp:AsyncPostBackTrigger ControlID="BtnUnPaid" />
                        <asp:AsyncPostBackTrigger ControlID="BtnEFT" />
                        <asp:AsyncPostBackTrigger ControlID="BtnShowEFTFile" />
                        <asp:AsyncPostBackTrigger ControlID="BtnCancelled" />
                        <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                        <asp:AsyncPostBackTrigger ControlID="BtnEmailYes" />
                        <asp:AsyncPostBackTrigger ControlID="BtnEmailNo" />
                        <asp:AsyncPostBackTrigger ControlID="BtnConfYes" />
                        <asp:AsyncPostBackTrigger ControlID="BtnCancelYes" />
                        <asp:AsyncPostBackTrigger ControlID="btnCashelessSearch" />
                    </Triggers>
                </asp:UpdatePanel>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Panel ID="PanelEmailConfirm" runat="server" Style="display: none" CssClass="modalPopup">
                            <div class="contents" style="text-align: center;">
                                <asp:Panel ID="Panel3" runat="server" CssClass="gridheader">
                                    Do you want to send the EFT file to the Bank Manager ? 
                                </asp:Panel>
                                <br />
                                <asp:Button ID="BtnEmailYes" runat="server" Text="Yes" Width="80" CssClass="btn btn-primary btn-sm" OnClick="BtnEmailYes_Click" />&nbsp;
                                        <asp:Button ID="BtnEmailNo" runat="server" Width="80" Text="No" CssClass="btn btn-primary btn-sm" OnClick="BtnEmailNo_Click" />&nbsp; 
                                        <input type="hidden" id="Hidden1" runat="server" />
                            </div>
                        </asp:Panel>
                        <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground"
                            TargetControlID="Hidden1" BehaviorID="MPE3"
                            PopupControlID="PanelEmailConfirm" X="300" Y="200"
                            PopupDragHandleControlID="PanelEmailConfirm" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Panel ID="PanelCancel" runat="server" Style="display: none; width: 500px" CssClass="modalPopup">
                            <div class="contents">
                                <asp:Panel ID="Panel4" runat="server" CssClass="headerContent">
                                    Are You Sure to Cancel
                                            <asp:Label ID="LblEftFile1" runat="server"></asp:Label>
                                    's Claim Payment? 
                                </asp:Panel>
                                Please Enter Cancellation Remarks:<sup style="color: red">*</sup>
                                <br />
                                <asp:TextBox ID="TxtCancelremarks" runat="server" Width="90%" MaxLength="100"></asp:TextBox>
                            </div>
                            <br />
                            <div style="text-align: center;">
                                <asp:Button ID="BtnCancelYes" runat="server" Text="OK" Width="80" CssClass="btn btn-primary btn-sm" OnClientClick="return validateCancelPayment();" OnClick="BtnCancelYes_Click" />&nbsp;&nbsp;
                                        <asp:Button ID="BtnCancelNo" runat="server" Width="80" Text="Cancel" CssClass="btn btn-primary btn-sm" />
                                <input type="hidden" id="HidTarget" runat="server" />
                            </div>
                        </asp:Panel>
                        <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground"
                            TargetControlID="HidTarget" BehaviorID="MPE2"
                            PopupControlID="PanelCancel"
                            CancelControlID="BtnCancelNo" PopupDragHandleControlID="Panel4" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Panel ID="PanelConfirm" runat="server" Style="display: none; width: 800px" CssClass="modalPopup">
                            <div class="contents">
                                <asp:Panel ID="Panel2" runat="server" CssClass="headerContent">
                                    Are You Sure to Confirm EFT File
                                            <asp:Label ID="LblEftfile" runat="server"></asp:Label>
                                    's Claim Payment? 
                                </asp:Panel>
                                <table style="width: 100%" class="content">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtEFTID" class="form-label small">Bank EFT Ref Id<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtEFTID" runat="server" CssClass="form-control small" MaxLength="30"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="txtFromDate" class="form-label small">Online EFT Date Time<sup style="color: red">*</sup></label>
                                            <div class="input-group">
                                                <input id="txtFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                                <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                                    <img alt="" src="../images/calendar.jpg" /></a>
                                                <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff"></div>
                                                <asp:DropDownList ID="ddlhour" runat="server" CssClass="form-control small">
                                                    <asp:ListItem>01</asp:ListItem>
                                                    <asp:ListItem>02</asp:ListItem>
                                                    <asp:ListItem>03</asp:ListItem>
                                                    <asp:ListItem>04</asp:ListItem>
                                                    <asp:ListItem>05</asp:ListItem>
                                                    <asp:ListItem>06</asp:ListItem>
                                                    <asp:ListItem>07</asp:ListItem>
                                                    <asp:ListItem>08</asp:ListItem>
                                                    <asp:ListItem>09</asp:ListItem>
                                                    <asp:ListItem>10</asp:ListItem>
                                                    <asp:ListItem>11</asp:ListItem>
                                                    <asp:ListItem>12</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" CssClass="form-control small"></asp:TextBox>
                                                <asp:DropDownList ID="ddlampm" runat="server" CssClass="form-select small">
                                                    <asp:ListItem>AM</asp:ListItem>
                                                    <asp:ListItem>PM</asp:ListItem>
                                                </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" />
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtConfRem" class="form-label small">Confirmation Remarks<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtConfRem" runat="server" Width="98%" MaxLength="500"></asp:TextBox>
                                        </div>
                                    </div>
                                </table>
                            </div>
                            <br />
                            <div style="text-align: center;">
                                <asp:Button ID="BtnConfYes" runat="server" Text="Confirm" Width="100" CssClass="btn btn-primary btn-sm" OnClientClick="return validateConfirmPayment();" OnClick="BtnConfYes_Click" />&nbsp;&nbsp;
                                        <asp:Button ID="BtnConfNo" runat="server" Width="100" Text="Cancel" CssClass="btn btn-primary btn-sm" />
                                <input type="hidden" id="HidEftId" runat="server" />
                            </div>
                        </asp:Panel>
                        <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground"
                            TargetControlID="HidEftId" BehaviorID="MPE1" Y="80"
                            PopupControlID="PanelConfirm"
                            CancelControlID="BtnConfNo" PopupDragHandleControlID="Panel2" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:Panel ID="PanelTDSOK" runat="server" Style="display: none; width: 350px" CssClass="modalPopup">
                    <div class="contents">
                        <asp:Panel ID="Panel5" runat="server" CssClass="headerContent">
                            <asp:Label ID="LblTDS" runat="server"></asp:Label>
                        </asp:Panel>

                    </div>
                    <br />
                    <div style="text-align: center;">
                        <asp:Button ID="BtnTDSOK" runat="server" Text="Ok" Width="100" CssClass="btn btn-primary btn-sm" OnClick="BtnTDSOK_Click" />&nbsp;&nbsp;
                                <input type="hidden" id="HidTdsOK" runat="server" />
                    </div>
                </asp:Panel>
                <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="modalBackground"
                    TargetControlID="HidTdsOK" BehaviorID="MPETDS"
                    PopupControlID="PanelTDSOK"
                    PopupDragHandleControlID="PanelTDSOK" />
                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
                        <div class="header">Searching...</div>
                        <div class="body">
                            <img src="../imagesNew/activity.gif" alt="" />
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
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
