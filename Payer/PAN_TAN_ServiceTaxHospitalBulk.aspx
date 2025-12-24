<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PAN_TAN_ServiceTaxHospitalBulk.aspx.cs" Inherits="Payer_PAN_TAN_ServiceTaxHospitalBulk" ValidateRequest="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="PAN_TAN_ServiceTaxHospitalBulk.aspx.cs" Inherits="Payer_PAN_TAN_ServiceTaxHospitalBulk" %>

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

        function ValidateFields() {
            var dt = document.getElementById('<%=txtFromDate.ClientID %>');
            var dt1 = document.getElementById('<%=txtToDate.ClientID %>');

            if (window.document.forms[0].RdTaxExempt[0].checked == true) {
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
                if (((dt.value.length == 10) && (dt1.value.length < 1)) || ((dt.value.length < 1) && (dt1.value.length == 10))) {
                    alert("Please Enter Valid Tax Exempt From-To Date");
                    document.getElementById("<%=txtFromDate.ClientID%>").focus();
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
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
                            <div class="card-body" id="TabProviderAcc" runat="server">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="DdlProvOwnership" class="form-label small">Ownership</label>
                                        <asp:DropDownList ID="DdlProvOwnership" runat="server" CssClass="form-select small" AutoPostBack="true" OnSelectedIndexChanged="ddlZoneGroup_SelectedIndexChanged">
                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                            <asp:ListItem Value="2">Government</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="ddlZoneGroup" class="form-label small">Zone Group</label>
                                        <asp:DropDownList ID="ddlZoneGroup" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlZoneGroup_SelectedIndexChanged" CssClass="form-select small"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="RdTaxExempt" class="form-label small">Tax Exempt</label>
                                        <asp:RadioButtonList ID="RdTaxExempt" runat="server" CssClass="form-check small" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                                            <asp:ListItem Selected="True" Value="N">No</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="txtExempLimit" class="form-label small">TDS Exemption Limit</label>
                                        <asp:TextBox ID="txtExempLimit" runat="server" MaxLength="16" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="TxtTDS" class="form-label small">TDS%</label>
                                        <asp:TextBox ID="TxtTDS" runat="server" MaxLength="4" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="txtFromDate txtToDate" class="form-label small">Exempt : From Date - To Date [DD/MM/YYYY]</label>
                                        <div class="input-group">
                                            <input id="txtFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" /><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a>
                                            <input id="txtToDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" /><a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a>
                                            <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -120px; margin-left: -340px;" ondeactivate='date1()'></div>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="TxtRemExempt" class="form-label small">Tax Exempt Reason</label>
                                        <asp:TextBox ID="TxtRemExempt" runat="server" MaxLength="500" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3 mt-auto">
                                        <asp:Button ID="BtnUpdate" runat="server" Text="Update" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFields();" OnClick="BtnUpdate_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
                                        <ContentTemplate>
                                            <asp:Label ID="Lblmsg" runat="server" CssClass="form-label small"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                    <asp:GridView CssClass="gridView" ID="GVFillProviderPan" runat="server" AllowPaging="false"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                        CaptionAlign="Left" DataKeyNames="HOSPCODE,AFFILIATED,PANNO,TANNO,TAXREGNO,REGNO_FROM,REGNO_TO"
                                        OnRowDataBound="GVFillProviderPan_OnRowDataBound">
                                        <Columns>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <input id="chkAll" runat="server" enableviewstate="true" onclick="javascript: SelectAllCheckboxes(this);" type="checkbox" />
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelect" runat="server" EnableViewState="true" />
                                                </ItemTemplate>
                                                <HeaderStyle Width="35px" />
                                            </asp:TemplateField>
                                            <asp:BoundField ControlStyle-CssClass="form-label small" DataField="HOSPNAME" HeaderText="HOSPNAME" />
                                            <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PANNO" HeaderText="PANNO" />
                                            <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TANNO" HeaderText="TANNO" />
                                            <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TAXREGNO" HeaderText="TAXREGNO" />
                                            <asp:BoundField ControlStyle-CssClass="form-label small" DataField="REGNO_FROM" HeaderText="REGNO_FROM" />
                                            <asp:BoundField ControlStyle-CssClass="form-label small" DataField="REGNO_TO" HeaderText="REGNO_TO" />
                                        </Columns>
                                        <HeaderStyle CssClass="form-label-smallgrid small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="container-fluid">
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

