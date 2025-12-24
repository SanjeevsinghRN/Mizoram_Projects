<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PAN_TAN_ServiceTaxHospital.aspx.cs" Inherits="Payer_PAN_TAN_ServiceTaxHospital" ValidateRequest="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>
<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="PAN_TAN_ServiceTaxHospital.aspx.cs" Inherits="Payer_PAN_TAN_ServiceTaxHospital" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Claims Payment Management Platform </title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");
    </script>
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
    </script>
    <script language="javascript" type="text/javascript">
        function showHideContent(id, show) {
            if (document.getElementById(id)) {
                var elem = document.getElementById(id);
                if (show) {
                    elem.style.display = 'block';
                    elem.style.visibility = 'visible';
                }
                else {
                    document.getElementById("<%=btnAuditTrail.ClientID%>").style.display = 'none';
                    elem.style.display = 'none';
                    elem.style.visibility = 'hidden';
                }
                document.getElementById('Lblmsg').innerText = "";
            }
        }
        function ShowHideTds() {
            if (window.document.forms[0].RdTaxExempt[0].checked == true) {
                document.getElementById("<%=TxtTDS.ClientID%>").style.visibility = 'visible';
            }
            else {
                document.getElementById("<%=TxtTDS.ClientID%>").style.visibility = 'hidden';
            }
        }
        function ValidateFields() {
            var dt = document.getElementById('<%=txtFromDate.ClientID %>');
            var dt1 = document.getElementById('<%=txtToDate.ClientID %>');
            var dt2 = document.getElementById('<%=TxtSTFrom.ClientID %>');
            var dt3 = document.getElementById('<%=TxtSTTo.ClientID %>');
            if (document.getElementById('<%=TxtPan.ClientID%>').value.length < 9) {
                alert("Please Enter Proper PAN Number");
                document.getElementById("<%=TxtPan.ClientID%>").focus();
                return false;
            }
            if (!chkSpecialChars1('TxtPan')) {
                return false;
            }
            if (document.getElementById('<%=TxtTan.ClientID%>').value.length > 1) {
                if (!chkSpecialChars1('TxtTan')) {
                    return false;
                }
            }
            if (document.getElementById('<%=TxtServiceNo.ClientID%>').value.length > 1) {
                if (!chkSpecialChars1('TxtServiceNo')) {
                    return false;
                }
                if (document.getElementById('<%=ddlZoneGroup.ClientID %>').value == "0") {
                    alert("Please Select Zone Group");
                    document.getElementById('<%=ddlZoneGroup.ClientID %>').focus();
                    return false;
                }
                if ((dt2.value.length < 1) || (dt3.value.length < 1)) {
                    alert("Please Enter Service Tax Reg. Validity Date");
                    document.getElementById("<%=TxtSTFrom.ClientID%>").focus();
                    return false;
                }
            }

            if (window.document.forms[0].RdTaxExempt[0].checked == true) {
//if(document.getElementById('<%=ddlZoneGroup.ClientID %>').value=="0")
//{
//alert("Please Select Zone Group");
//document.getElementById('<%=ddlZoneGroup.ClientID %>').focus();
                //return false;
                //}
                if (document.getElementById("<%=txtExempLimit.ClientID%>").value.length < 1) {
                    alert("Please Enter TDS Exemption Limit");
                    document.getElementById("<%=txtExempLimit.ClientID%>").focus();
                    return false;
                }
                if (document.getElementById("<%=TxtTDS.ClientID%>").value.length < 1) {
                    alert("Please Enter TDS %");
                    document.getElementById("<%=TxtTDS.ClientID%>").focus();
                    return false;
                }
//if((document.getElementById("<%=TxtTDS.ClientID%>").value=="0.00") || (document.getElementById("<%=TxtTDS.ClientID%>").value=="0"))
//{
//alert("TDS % Should Be Greater Than 0.00");
//document.getElementById("<%=TxtTDS.ClientID%>").focus();
                //return false;
                //} 
                if (parseFloat(document.getElementById("<%=TxtTDS.ClientID%>").value) > 100) {
                    alert('TDS Should Not Be Greater Than 100 (%)');
                    document.getElementById("<%=TxtTDS.ClientID%>").focus();
                    return false;
                }
                if ((dt.value.length < 1) || (dt1.value.length < 1)) {
                    alert("Please Enter Tax Exempt Date");
                    document.getElementById("<%=txtFromDate.ClientID%>").focus();
                    return false;
                }
            }
            else {
                if (((dt2.value.length == 10) && (dt3.value.length < 1)) || ((dt2.value.length < 1) && (dt3.value.length == 10))) {
                    alert("Please Enter valid Service Tax Reg. Validity From-To Date");
                    document.getElementById("<%=TxtSTFrom.ClientID%>").focus();
                    return false;
                }
                if (((dt.value.length == 10) && (dt1.value.length < 1)) || ((dt.value.length < 1) && (dt1.value.length == 10))) {
                    alert("Please Enter Valid Tax Exempt From-To Date");
                    document.getElementById("<%=txtFromDate.ClientID%>").focus();
                    return false;
                }
            }
            if ((dt2.value.length == 10) && (dt3.value.length == 10)) {
                if (document.getElementById("<%=TxtServiceNo.ClientID%>").value.length < 1) {
                    alert("Please Enter Service Tax Reg. No.");
                    document.getElementById("<%=TxtServiceNo.ClientID%>").focus();
                    return false;
                }
            }
            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }
                if (isDate1(dt1.value) == false) {
                    dt1.focus();
                    return false;
                }
                if (!date1()) {
                    return false;
                }
            }
            if (dt2.value.length > 0) {
                var spdate1 = document.getElementById('<%=TxtSTFrom.ClientID%>').value;
                var spdate2 = document.getElementById('<%=TxtSTTo.ClientID%>').value;
                if (isDate1(dt2.value) == false) {
                    dt2.focus();
                    return false;
                }
                if (isDate1(dt3.value) == false) {
                    dt3.focus();
                    return false;
                }
                if (compareDate(spdate1, spdate2) == false) {
                    document.getElementById('<%=TxtSTTo.ClientID%>').value = "";
                    return false;
                }
                else {
                    return true;
                }
            }

            if (document.getElementById('<%=TxtPan.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtPan.ClientID%>").value, "PAN No")) {
                    return false;
                }
            }

            if (document.getElementById('<%=TxtTan.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtTan.ClientID%>").value, "TAN No")) {
                    return false;
                }
            }

            if (document.getElementById('<%=TxtServiceNo.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtServiceNo.ClientID%>").value, "Service Tax Reg. No")) {
                    return false;
                }
            }

            if (document.getElementById('<%=TxtRemExempt.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtRemExempt.ClientID%>").value, "Tax Exempt Reason")) {
                    return false;
                }
            }
        }
        function date1() {
            if (document.getElementById('<%=txtToDate.ClientID%>').value) {
                var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
                if (compareDate(date1, date2) == false) {
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    return false;
                }
                else {
                    var noOfDays = 366;
                    var date1 = document.getElementById('<%=txtToDate.ClientID%>').value;
                    var array2 = date2.split("/");
                    var year2 = array2[2];
                    if ((year % 100 === 0) ? (year % 400 === 0) : (year % 4 === 0)) {
                        noOfDays = 367;
                    }
                    if (!maxdate(noOfDays)) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
            }
        }
        function maxdate(maxval) {
            if (document.getElementById('<%=txtToDate.ClientID%>').value) {
                var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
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
                var difference = to.getTime() - from.getTime();
                var daysDifference = Math.floor(difference / 1000 / 60 / 60 / 24);
                difference -= daysDifference * 1000 * 60 * 60 * 24;
                if (daysDifference >= parseInt(maxval, 10)) {
                    alert("Difference between From Date and To Date should be less than " + maxval + " Days ");
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    return false;
                }
                else {
                    return true;
                }
            }
        }
    </script>
    <script language="javascript" type="text/javascript">
        function txtvalidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            if (keyCode >= 97 && keyCode <= 122) {
                return true;
            }
            else if (keyCode >= 48 && keyCode <= 57) {
                return true;
            }
            else if (keyCode >= 65 && keyCode <= 90) {
                return true;
            }
            else if ((keyCode == 95) || (keyCode == -1) || (keyCode == 8) || (keyCode == 47) || (keyCode == 45)) {
                return true;
            }
            else {
                return false;
            }
        }
        function FloatValidate(eventRef) {
            if (DigitValidate(eventRef) == false) {
                var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
                if (keyCode == 46) { return true; }
                else { return false; }
            }
            else { return true; }
        }
    </script>

    <script language="javascript" type="text/javascript">
        function Validatesearch() {
            if (document.getElementById("<%=txtSearch.ClientID%>").value.length < 3) {
                alert("Please Enter Search Text and proceed");
                return false;
            }
            if (document.getElementById('<%=txtSearch.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtSearch.ClientID%>").value, "Search Text")) {
                    return false;
                }
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>
        <div class="form-header" id="myHeader">
            <h6>Manage Provider Tax IDs: PAN, TAN and Service Tax Reg. No.</h6>
        </div>
        <div style="width: 100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1"></a>
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:UpdatePanel ID="UpdatePanel4" UpdateMode="conditional" runat="server">
                                            <ContentTemplate>
                                                <asp:Button ID="btnAuditTrail" runat="server" Text="Audit Trail" CssClass="btn btn-primary btn-sm" OnClick="AuditTrail_Click" />
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="GVFillProviderPan" />
                                                <asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label id="Label1" for="txtSearch" class="form-label small" runat="server">Hospital :</label>
                                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3 mt-auto">
                                            <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
                                            <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="btn btn-primary btn-sm" Width="130px" OnClick="ExcelImageBtn_Click" />
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-12">
                                                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div width="100%" id="TabProviderAcc" runat="server" visible="false">
                                                            <div class="row">
                                                                <div class="col-sm-3">
                                                                    <label for="LblHospital" class="form-label small">Provider</label>
                                                                    <asp:Label ID="LblHospital" runat="server" CssClass="form-label-value small"></asp:Label>
                                                                </div>
                                                                <div class="col-sm-3">
                                                                    <label for="TxtPan" class="form-label small">PAN<sup>*</sup></label>
                                                                    <asp:TextBox ID="TxtPan" runat="server" MaxLength="30" CssClass="form-control small" onblur="return chkSpecialChars('TxtPan')" Enabled="false"></asp:TextBox>
                                                                </div>
                                                                <div class="col-sm-3">
                                                                    <label for="TxtTan" class="form-label small">TAN</label>
                                                                    <asp:TextBox ID="TxtTan" runat="server" MaxLength="30" CssClass="form-control small" onblur="return chkSpecialChars('TxtTan')"></asp:TextBox>
                                                                </div>
                                                                <div class="col-sm-3">
                                                                    <label for="TxtServiceNo" class="form-label small">Service Tax Reg. No.</label>
                                                                    <asp:TextBox ID="TxtServiceNo" runat="server" MaxLength="30" CssClass="form-control small" onblur="return chkSpecialChars('TxtServiceNo')"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col-sm-3">
                                                                    <label for="RdTaxExempt" class="form-label small">Tax Exempt</label>
                                                                    <asp:RadioButtonList ID="RdTaxExempt" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="form-select small">
                                                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True" Value="N">No</asp:ListItem>
                                                                    </asp:RadioButtonList>
                                                                </div>
                                                                <div class="col-sm-3">
                                                                    <label for="ddlZoneGroup" class="form-label small">Zone Group</label>
                                                                    <asp:DropDownList ID="ddlZoneGroup" runat="server" CssClass="form-select small" AutoPostBack="true" OnSelectedIndexChanged="ddlZoneGroup_SelectedIndexChanged"></asp:DropDownList>
                                                                </div>
                                                                <div class="col-sm-3">
                                                                    <label for="txtExempLimit" class="form-label small">TDS Exemption Limit</label>
                                                                    <asp:UpdatePanel ID="UpdatePanel15" UpdateMode="Conditional" runat="server">
                                                                        <ContentTemplate>
                                                                            <asp:TextBox ID="txtExempLimit" runat="server" MaxLength="16" CssClass="form-control small"></asp:TextBox>
                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                            <asp:AsyncPostBackTrigger ControlID="ddlZoneGroup" />
                                                                        </Triggers>
                                                                    </asp:UpdatePanel>
                                                                </div>
                                                                <div class="col-sm-3">
                                                                    <label for="TxtTDS" class="form-label small">TDS%</label>
                                                                    <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" runat="server">
                                                                        <ContentTemplate>
                                                                            <asp:TextBox ID="TxtTDS" runat="server" MaxLength="4" CssClass="form-control small"></asp:TextBox>
                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                            <asp:AsyncPostBackTrigger ControlID="ddlZoneGroup" />
                                                                        </Triggers>
                                                                    </asp:UpdatePanel>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col-sm-3">
                                                                    <label for="txtFromDate txtToDate" class="form-label small">Exempt : From Date - To Date [DD/MM/YYYY]</label>
                                                                    <div class="input-group">
                                                                        <asp:UpdatePanel ID="UpdatePanel7" UpdateMode="Conditional" runat="server">
                                                                            <ContentTemplate>
                                                                                <input id="txtFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" /><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a>
                                                                                <input id="txtToDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" /><a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a>
                                                                            </ContentTemplate>
                                                                            <Triggers>
                                                                                <asp:AsyncPostBackTrigger ControlID="ddlZoneGroup" />
                                                                            </Triggers>
                                                                        </asp:UpdatePanel>
                                                                    </div>
                                                                </div>
                                                                <div class="col-sm-3">
                                                                    <label for="TxtRemExempt" class="form-label small">Tax Exempt Reason</label>
                                                                    <asp:UpdatePanel ID="UpdatePanel8" UpdateMode="Conditional" runat="server">
                                                                        <ContentTemplate>
                                                                            <asp:TextBox ID="TxtRemExempt" runat="server" MaxLength="500" CssClass="form-control small"></asp:TextBox>
                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                            <asp:AsyncPostBackTrigger ControlID="ddlZoneGroup" />
                                                                        </Triggers>
                                                                    </asp:UpdatePanel>
                                                                </div>
                                                                <div class="col-sm-3">
                                                                    <label for="TxtSTFrom TxtSTTo" class="form-label small">Service Tax Reg. Validity From-To [DD/MM/YYYY]</label>
                                                                    <div class="input-group">
                                                                        <input id="TxtSTFrom" runat="server" class="form-control small" type="text" maxlength="10" /><a id="anchor3x" onclick="cal1x.select(document.getElementById('<%=TxtSTFrom.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a>
                                                                        - 
                                        <input id="TxtSTTo" runat="server" class="form-control small" type="text" maxlength="10" /><a id="anchor4x" onclick="cal1x.select(document.getElementById('<%=TxtSTTo.ClientID%>'),'anchor4x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a>
                                                                    </div>
                                                                </div>
                                                                <div class="col-sm-3"></div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col-sm-12" colspan="4" align="center">
                                                                    <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="conditional" runat="server">
                                                                        <ContentTemplate>
                                                                            <iframe src="" id="iFrame_LDC" visible="false" runat="server" marginwidth="0" marginheight="0" frameborder="0" scrolling="no" style="width: 100%;" height="100px"></iframe>
                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                            <asp:AsyncPostBackTrigger ControlID="GVFillProviderPan" />
                                                                        </Triggers>
                                                                    </asp:UpdatePanel>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col-sm-12" colspan="4" align="center" valign="top">
                                                                    <asp:Button ID="BtnUpdate" runat="server" Text="Update" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFields();" OnClick="BtnUpdate_Click" />
                                                                    <input type="button" value="Cancel" id="BtnReset" class="btn btn-primary btn-sm" onclick="showHideContent('TabProviderAcc', false)" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="GVFillProviderPan"></asp:AsyncPostBackTrigger>
                                                        <asp:AsyncPostBackTrigger ControlID="btnAuditTrail" />
                                                        <asp:AsyncPostBackTrigger ControlID="ddlZoneGroup" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="container-fluid">
                <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                        <asp:GridView CssClass="gridView" ID="GVFillProviderPan" runat="server" AllowPaging="true" PageSize="20"
                            AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                            CaptionAlign="Left" OnSelectedIndexChanged="GVFillProviderPan_SelectedIndexChanged" OnPageIndexChanging="GridPageIndexChanging" DataKeyNames="HOSPCODE,compare,FLAGEXEMPT,fromdate,todate,REGNO_FROM,REGNO_TO,ExemptLimit,ZoneGroupID">
                            <Columns>
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="HOSPNAME" HeaderText="Provider" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PANNO" HeaderText="PAN" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TANNO" HeaderText="TAN" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="taxregno" HeaderText="Service Tax Reg. No." />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="regsdate" HeaderText="Service Tax Reg. Validity" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TAXEXEMPT" HeaderText="Tax Exempt" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TDSPERCENT" HeaderText="TDS %" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="exmptduration" HeaderText="Tax Exempt Period" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ZONEGROUPNAME" HeaderText="Zone Group" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ExemptLimit" HeaderText="Tds Exemption Limit" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="tdsexemptbalamt" HeaderText="Tds Exemption Balance Amount" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TAXEXEMPTREASON" HeaderText="Tax Exempt Reason" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Updatedby" HeaderText="Updated By" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="updatedtime1" HeaderText="Updated Time" />
                                <asp:CommandField ControlStyle-CssClass="btn-link" ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
                            </Columns>
                            <HeaderStyle CssClass="form-label small" />
                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                        </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
                        <asp:AsyncPostBackTrigger ControlID="btnAuditTrail" />
                        <asp:AsyncPostBackTrigger ControlID="ddlZoneGroup" />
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
