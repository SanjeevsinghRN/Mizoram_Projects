<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TaxServiceTDS_Insurance.aspx.cs" Inherits="LabSync_TaxServiceTDS_Insurance" EnableSessionState="ReadOnly" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="TaxServiceTDS_Insurance.aspx.cs" Inherits="LabSync_TaxServiceTDS_Insurance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Service Tax/TDS Management </title>
    <%--<link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");
    </script>
    <script language="javascript" type="text/javascript">
        function ValidateFields() {
            if (document.getElementById('<%=DdlCountry.ClientID %>').value == "Select") {
                alert("Please Select Country");
                document.getElementById('<%=DdlCountry.ClientID %>').focus();
                return false;
            }
            var dt = document.getElementById('<%=txtFromDate.ClientID %>');
            var dt1 = document.getElementById('<%=txtToDate.ClientID %>');
            if (dt.value.length < 3 || dt1.value.length < 3) {
                alert("Please Enter Financial Year");
                dt.focus();
                return false;
            }
            if (document.getElementById('<%=Txt1.ClientID%>').value.length < 1) {
                alert("Please Enter a Valid TDS with Income Tax ID (PAN)");
                document.getElementById("<%=Txt1.ClientID%>").focus();
                return false;
            }
            if (parseInt(document.getElementById('<%=Txt1.ClientID%>').value) > 100) {
                alert('Please Enter TDS with Income Tax ID (PAN) Less then 100%');
                document.getElementById("<%=Txt1.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=TxtOthercess.ClientID%>').value.length < 1) {
                alert("Please Enter a Valid TDS without Income Tax ID (PAN)");
                document.getElementById("<%=TxtOthercess.ClientID%>").focus();
                return false;
            }
            if (parseInt(document.getElementById('<%=TxtOthercess.ClientID%>').value) > 100) {
                alert('Please Enter TDS without Income Tax ID (PAN) Less then 100%');
                document.getElementById("<%=TxtOthercess.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt2.ClientID%>').value.length < 1) {
                alert("Please Enter a Valid Service Tax");
                document.getElementById("<%=Txt2.ClientID%>").focus();
                return false;
            }
            if (parseInt(document.getElementById('<%=Txt2.ClientID%>').value) > 100) {
                alert('Please Enter Service Tax Less then 100%');
                document.getElementById("<%=Txt2.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=txtedu.ClientID%>').value.length < 1) {
                alert("Please Enter a Valid Education Cess");
                document.getElementById("<%=txtedu.ClientID%>").focus();
                return false;
            }
            if (parseInt(document.getElementById('<%=txtedu.ClientID%>').value) > 100) {
                alert('Please Enter Education Cess Less then 100%');
                document.getElementById("<%=txtedu.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=txtothercess1.ClientID%>').value.length < 1) {
                alert("Please Enter a Valid Surcharge");
                document.getElementById("<%=txtothercess1.ClientID%>").focus();
                return false;
            }
            if (parseInt(document.getElementById('<%=txtothercess1.ClientID%>').value) > 100) {
                alert('Please Enter Surcharge Less then 100%');
                document.getElementById("<%=txtothercess1.ClientID%>").focus();
                return false;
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
                else {
                    return true;
                }
            }
            else {
                return true;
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
                    if (!maxdate()) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
            }
        }
        function maxdate() {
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
                if (daysDifference < parseInt(365, 10) || daysDifference > parseInt(366, 10)) {
                    alert("Difference between From Date and To Date should be 1 Year ");
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    return false;
                }
                else {
                    return true;
                }
            }
        }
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
    <%--<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server" autocomplete="off">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
    <div class="form-header" id="myHeader">
        <h6>Service Tax and TDS Master Information</h6>
    </div>
    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1">Information</a>
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="DdlCountry" class="form-label small">Country<sup>*</sup></label>
                                        <asp:DropDownList ID="DdlCountry" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="txtFromDate" class="form-label small">Financial Year <sup>*</sup></label>
                                        <div class="input-group">
                                            <input id="txtFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                            <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                                <img alt="" src="../images/calendar.jpg" /></a>
                                            &nbsp;-&nbsp; 
     <input id="txtToDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                            <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                                <img alt="" src="../images/calendar.jpg" /></a>
                                        </div>
                                        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -90px; "></div>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="Txt1" class="form-label small">TDS with Income Tax ID (PAN)<sup>*</sup></label>
                                        <div class="input-group">
                                            <asp:TextBox ID="Txt1" runat="server" MaxLength="4" CssClass="form-control small"></asp:TextBox>%
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="TxtOthercess" class="form-label small">TDS without Income Tax ID (PAN)<sup>*</sup></label>
                                        <div class="input-group">
                                            <asp:TextBox ID="TxtOthercess" runat="server" MaxLength="4" CssClass="form-control small"></asp:TextBox>%
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="Txt2" class="form-label small">Service Tax<sup>*</sup></label>
                                        <div class="input-group">
                                            <asp:TextBox ID="Txt2" runat="server" MaxLength="4" CssClass="form-control small"></asp:TextBox>%
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="txtedu" class="form-label small">Education Cess<sup>*</sup></label>
                                        <div class="input-group">
                                            <asp:TextBox ID="txtedu" runat="server" MaxLength="4" CssClass="form-control small"></asp:TextBox>%
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="txtothercess1" class="form-label small">Surcharge<sup>*</sup></label>
                                        <div class="input-group">
                                            <asp:TextBox ID="txtothercess1" runat="server" MaxLength="4" CssClass="form-control small"></asp:TextBox>%
                                        </div>
                                    </div>
                                    <div class="col-sm-3"></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="btn btn-primary btn-sm" Visible="false" OnClientClick="return ValidateFields();" OnClick="BtnSave_Click" />
                                        <input type="hidden" id="HidRowindex" runat="server" value="0" />
                                        <br />
                                        <asp:Label ID="Lblmsg" CssClass="bluecontentbold" runat="server"></asp:Label>
                                        <asp:GridView CssClass="gridView" ID="GVTaxation" runat="server" AutoGenerateColumns="False" DataKeyNames="COUNTRY,FIN_YEAR_FROM,FIN_YEAR_TO"
                                            HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" OnSelectedIndexChanged="GVTaxation_SelectedIndexChanged">
                                            <Columns>
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Country" HeaderText="Country" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="FIN_YEAR" HeaderText="Financial Year" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TDSWITHPAN" HeaderText="TDS with PAN" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TDSWITHOUTPAN" HeaderText="TDS without PAN" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ST" HeaderText="Service Tax" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="EDUCESS" HeaderText="Education Cess" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="OTHERCESS" HeaderText="Surcharge" />
                                                <asp:CommandField ControlStyle-CssClass="btn-link" ShowSelectButton="True" SelectText="Update" />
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
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="BtnSave" />
            <asp:AsyncPostBackTrigger ControlID="GVTaxation" />
        </Triggers>
    </asp:UpdatePanel>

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
            <div class="header">Updating...</div>
            <div class="body">
                <img src="../imagesNew/activity.gif" alt="" />
            </div>
        </div>
    </asp:Panel>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>

<%--    </form>
</body>
</html>--%>
