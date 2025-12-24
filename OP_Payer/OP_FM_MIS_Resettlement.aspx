<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_FM_MIS_Resettlement.aspx.cs" EnableEventValidation="false" ValidateRequest="false" Inherits="OP_Payer_OP_FM_MIS_Resettlement" EnableSessionState="ReadOnly" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="OP_FM_MIS_Resettlement.aspx.cs" Inherits="OP_Payer_OP_FM_MIS_Resettlement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>MSHCS : Claims MIS Reports </title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript">
        function ValidateDate() {
            var dt = document.getElementById('<%=txtFromDate.ClientID %>');
            var dt1 = document.getElementById('<%=txtToDate.ClientID %>');
            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }
                if (isDate1(dt1.value) == false) {
                    dt1.focus();
                    return false;
                }
                return date1();
            }
            return true
        }
    </script>
    <script language="javascript" type="text/javascript">
        function date1() {
            if (document.getElementById('<%=txtToDate.ClientID%>').value) {
                var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
                if (compareDate(date1, date2) == false) {
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    return false;
                }
                else {
                    return maxdate(181);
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
                    alert("Difference between From Date and To Date should be  less than " + maxval + " Days ");
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    return false;
                }
                else {
                    return true;
                }
            }
        }

    </script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");

    </script>
    <script type="text/javascript" language="javascript">

        function EnableDisableControls() {
            if (document.getElementById("<%=MisGridView.ClientID%>")) {
                document.getElementById("<%=MisGridView.ClientID%>").style.visibility = 'hidden';
            }
            if (document.getElementById("<%=Lblmsg.ClientID%>")) {
                document.getElementById("<%=Lblmsg.ClientID%>").style.visibility = 'hidden';
            }
        }
        function ValidateAppTypeSelORNot(btntype) {
            if (btntype == "btnexcel") {
                if ((document.getElementById('<%=MisGridView.ClientID%>')) || (document.getElementById('<%=MisGridView.ClientID%>'))) {
                    document.getElementById("<%=ExcelImageBtn.ClientID%>").style.visibility = 'hidden';
                    setTimeout("document.getElementById('<%=ExcelImageBtn.ClientID%>').style.visibility='visible'", 10000)
                    return true;
                }
                else {
                    alert("First Generate Report to Download !!");
                    return false;
                }
            }

            return ValidateDate();
        }

    </script>
    <script type="text/javascript" language="javascript">

        function onUpdating() {

            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            var gridView = $get('<%= this.MisGridView.ClientID %>');
            pnlPopup.style.display = '';
            var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
            var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);
            var x = gridViewBounds.x;
            var y = gridViewBounds.y + 70;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);

        }

        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
        function Decrement() {
            CounterStart--;
            if (CounterStart <= 0) { onUpdated(); }
            else { setTimeout('Decrement()', 100); }
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="form-header" id="myHeader">
            <h6>Claims Payment MIS</h6>
        </div>
        <div style="width: 100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1"></a>
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblPayerProvider" runat="server" CssClass="form-label small">Hospital</asp:Label>
                                        <asp:DropDownList ID="DdlProvider" runat="server" CssClass="form-select small">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="DdlDistrict" class="form-label small">City\Location</label>
                                        <asp:DropDownList ID="DdlDistrict" runat="server" CssClass="form-select small">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="DdlStatus" class="form-label small">Status</label>
                                        <asp:DropDownList ID="DdlStatus" runat="server" CssClass="form-select small">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="DDLtpaZone" class="form-label small">Zone</label>
                                        <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <%--<div class="row" id="distid" runat="server" visible="false">
    <div class="col-sm-3">
 District
 </div>
 <div class="col-sm-3">
 <asp:DropDownList id="DdlDistrict" runat="server" CssClass="content" >
 </asp:DropDownList>
 </div> 
    </div>--%>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="txtFromDate" class="form-label small">Duration From</label>
                                        <div class="input-group">
                                            <input id="txtFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                            <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                                <img alt="" src="../images/calendar.jpg" /></a>
                                        </div>
                                        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -30px;"></div>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="txtToDate" class="form-label small">Duration To</label>
                                        <div class="input-group">
                                            <input id="txtToDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                            <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                                <img alt="" src="../images/calendar.jpg" /></a>
                                        </div>
                                    </div>
                                    <div class="col-sm-6 mt-auto">
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Button ID="BTNMIS" runat="server" Text="Generate MIS" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateDate()" OnClick="BTNMIS_Click" />
                                                <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="btn btn-primary btn-sm" OnClick="ExcelImageBtn_Click" />
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="ExcelImageBtn" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Label ID="Lblmsg" runat="server" Class="form-label small"></asp:Label>
                                                <asp:GridView CssClass="gridView" ID="MisGridView" runat="server" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                                    CaptionAlign="Left" AllowPaging="true" PageSize="20" OnPageIndexChanging="MisGridView_PageIndexChanging">
                                                    <Columns>
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="REFNO" HeaderText="Resettlement Ref Id" SortExpression="REFNO" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ParentREFNO" HeaderText="REF ID" SortExpression="ParentREFNO" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PR_NAME" HeaderText="Patient" SortExpression="PR_NAME" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ENTITYNAME" HeaderText="Hospital" SortExpression="ENTITYNAME" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TPAZONE" HeaderText="Zone" SortExpression="TPAZONE" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PR_TPAID" HeaderText="Patient Payer Id" SortExpression="PR_TPAID" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="BILLTOT" HeaderText="Bill Amt." SortExpression="BILLTOT" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CLAIMAPPAMOUNT" HeaderText="App.Amt." SortExpression="CLAIMAPPAMOUNT" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ST" HeaderText="ST" SortExpression="ST" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TDS" HeaderText="TDS" SortExpression="TDS" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="OTHER_DEDUCTION_AMT" HeaderText="Corpus Fund" SortExpression="OTHER_DEDUCTION_AMT" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="NETPAYBLE" HeaderText="Net Payable" SortExpression="NETPAYBLE" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="banktrnid" HeaderText="Bank EFT Ref Id." SortExpression="banktrnid" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="STATUS" HeaderText="Status" SortExpression="STATUS">
                                                            <ItemStyle ForeColor="RoyalBlue" />
                                                        </asp:BoundField>
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CLAIMSTATUS" HeaderText="Claim Status" SortExpression="CLAIMSTATUS">
                                                            <ItemStyle ForeColor="RoyalBlue" />
                                                        </asp:BoundField>
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Resetclaimtime1" HeaderText="Resettlement Process Time" SortExpression="Resetclaimtime" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CREATIONTIME1" HeaderText="EFT Creation Time" SortExpression="CREATIONTIME" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CONFIRMTIME1" HeaderText="Payment Confirmation Time" SortExpression="CONFIRMTIME" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="timediff" HeaderText="TAT" SortExpression="timediff">
                                                            <ItemStyle ForeColor="Blue" />
                                                        </asp:BoundField>
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CREATEDBY" HeaderText="EFT Created By" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CONFIRMBy" HeaderText="Payment Confirmed By" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="form-label-smallgrid small" />
                                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="BTNMIS" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="container-fluid">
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
                        <div class="header">Processing...</div>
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
