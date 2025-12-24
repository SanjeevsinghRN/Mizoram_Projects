<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_MIS.aspx.cs" EnableEventValidation="false" ValidateRequest="false" Inherits="Payer_FM_MIS" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>MSHCS : Claims MIS Reports </title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <style>
    .modal-fullscreen {
        position: fixed;
        top: 50%;
        left: 50%;
        transform: translate(-50%, -50%);
        background-color: rgba(0, 0, 0, 0.5); /* Semi-transparent background */
        padding: 20px;
        border-radius: 10px;
        z-index: 1000; /* Ensure it stays on top */
    }

    .modal-fullscreen .header {
        font-size: 18px;
        color: white;
        margin-bottom: 10px;
        text-align: center;
    }

    .modal-fullscreen .body {
        text-align: center;
    }

    .modal-overlay {
        position: fixed;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background-color: rgba(0, 0, 0, 0.5); /* Dark semi-transparent overlay */
        z-index: 999; /* Below the modal */
        display: none; /* Initially hidden */
    }
</style>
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
        cal1x.showNavigationDropdowns();
        //Added by Vigneshvel On 30-08-2024 {Hide calendar controls, if date not selected}
        document.addEventListener('click', function (event) {
            var clickedElement = event.target;
            var id = clickedElement.id;
            if (!id) {
                var parentWithId = clickedElement.closest('[id]');
                if (parentWithId) {
                    id = parentWithId.id;
                }
            }
            if (id == 'testdiv1' || id == 'anchor1x' || id == 'anchor2x')
                document.getElementById('testdiv1').style.display = 'block';
            else
                document.getElementById('testdiv1').style.display = 'none';
        });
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
</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        <div class="form-header" id="myHeader">
            <h6>MIS</h6>
        </div>
        <div class="container-fluid" style="overflow: hidden; min-height: 400px;">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Claims Payment MIS</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <table style="width: 100%">
                                <tr>
                                    <td style="width: 25%" class="form-label small">
                                        <asp:Label ID="LblPayerProvider" runat="server">Hospital</asp:Label></td>
                                    <td style="width: 25%" class="form-label small">City\Location</td>
                                    <td class="form-label small">Status </td>
                                    <td class="form-label small">Zone </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="DdlProvider" runat="server" CssClass="form-select small"></asp:DropDownList></td>
                                    <td>
                                        <asp:DropDownList ID="DdlDistrict" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="DdlStatus" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </td>
                                </tr>
                                <%--<tr id="distid" runat="server" visible="false">
    <td class="form-label small">
 District
 </td>
 <td>
 <asp:DropDownList id="DdlDistrict" runat="server" CssClass="content" >
 </asp:DropDownList>
 </td> 
    </tr>--%>
                                <tr>
                                    <td class="form-label small">Duration: From </td>
                                    <td class="form-label small">To </td>
                                </tr>
                                <tr>
                                    <td>
                                        <div class="input-group-row">
                                            <input id="txtFromDate" runat="server" type="text" class="form-control small" enableviewstate="true" maxlength="10" />
                                            <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                                <img alt="" src="../images/calendar.jpg" /></a>
                                        </div>
                                        <div id="testdiv1" style="visibility: hidden; position: absolute; z-index: 1; background-color: #f8f8ff; margin-top: -70px;"></div>
                                    </td>
                                    <td>
                                        <div class="input-group-row">
                                            <input id="txtToDate" runat="server" type="text" class="form-control small" enableviewstate="true" maxlength="10" />
                                            <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                                <img alt="" src="../images/calendar.jpg" /></a>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                            <table style="width: 100%;">
                                <tr align="center">
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <br />
                                                <asp:Button ID="BTNMIS" runat="server" Text="Generate MIS" CssClass="btn btn-primary btn-sm" Width="130px" OnClientClick="return ValidateDate()" OnClick="BTNMIS_Click" />
                                                &nbsp;<asp:Button ID="BtnresetMis" runat="server" Text=" Generate Resettle MIS Excel" CssClass="btn btn-primary btn-sm" OnClick="BtnresetMis_Click" Visible="false" />
                                                &nbsp;
                                                <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="btn btn-primary btn-sm" Width="130px" OnClick="ExcelImageBtn_Click" />
                                                &nbsp;
                                                <asp:Button ID="BTNChart" runat="server" Visible="false" Text="Pie Chart" CssClass="btn btn-primary btn-sm" Width="130px" OnClientClick="return ValidateDate()" />
                                                &nbsp;<asp:Button ID="BTNBar" runat="server" Visible="false" Text="Bar Graph" CssClass="btn btn-primary btn-sm" Width="130px" OnClientClick="return ValidateDate()" />
                                                &nbsp;<asp:Button ID="BTNTAT" runat="server" Visible="false" CssClass="btn btn-primary btn-sm" Width="130px" Text="TAT Graph" OnClientClick="return ValidateDate()" />
                                                <br />
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="ExcelImageBtn" />
                                                <asp:PostBackTrigger ControlID="BtnresetMis" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Label ID="Lblmsg" runat="server" CssClass="blueform-label_new"></asp:Label>

                                    <asp:GridView CssClass="gridView" ID="MisGridView" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                        CaptionAlign="Left" AllowPaging="true" PageSize="20" OnPageIndexChanging="MisGridView_PageIndexChanging">
                                        <Columns>
                                            <asp:BoundField DataField="REFNO" HeaderText="Ref Id" SortExpression="REFNO" />
                                            <asp:BoundField DataField="PR_NAME" HeaderText="Patient" SortExpression="PR_NAME" />
                                            <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" SortExpression="HOSPNAME" />
                                            <asp:BoundField DataField="TPAZONE" HeaderText="Zone" SortExpression="TPAZONE" />
                                            <asp:BoundField DataField="PR_TPAID" HeaderText="Patient Payer Id" SortExpression="PR_TPAID" />
                                            <asp:BoundField DataField="claimtype" HeaderText="Claim Type" SortExpression="claimtype" Visible="false" />
                                            <asp:BoundField DataField="BILLTOT" HeaderText="Bill Amt." SortExpression="BILLTOT" />
                                            <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="App.Amt." SortExpression="CLAIMAPPAMOUNT" />
                                            <asp:BoundField DataField="ST" HeaderText="ST" SortExpression="ST" />
                                            <asp:BoundField DataField="CLAIMPROCESSFEE" HeaderText="Claim Process Fee" SortExpression="CLAIMPROCESSFEE" Visible="false" />
                                            <asp:BoundField DataField="TDS" HeaderText="TDS" SortExpression="TDS" />
                                            <asp:BoundField DataField="OTHER_DEDUCTION_AMT" HeaderText="Corpus Fund" SortExpression="OTHER_DEDUCTION_AMT" />
                                            <asp:BoundField DataField="NETPAYBLE" HeaderText="Net Payable" SortExpression="NETPAYBLE" />
                                            <asp:BoundField DataField="banktrnid" HeaderText="Bank EFT Ref Id." SortExpression="banktrnid" />
                                            <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS">
                                                <ItemStyle ForeColor="RoyalBlue" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Claim Status" SortExpression="CLAIMSTATUS">
                                                <ItemStyle ForeColor="RoyalBlue" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="CLAIMPROTIME1" HeaderText="Claim Process Time" SortExpression="CLAIMPROTIME" />
                                            <asp:BoundField DataField="CREATIONTIME1" HeaderText="EFT Creation Time" SortExpression="CREATIONTIME" />
                                            <asp:BoundField DataField="CONFIRMTIME1" HeaderText="Payment Confirmation Time" SortExpression="CONFIRMTIME" />
                                            <asp:BoundField DataField="timediff" HeaderText="TAT" SortExpression="timediff">
                                                <ItemStyle ForeColor="Blue" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="CREATEDBY" HeaderText="EFT Created By" />
                                            <asp:BoundField DataField="CONFIRMBy" HeaderText="Payment Confirmed By" />
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="BTNMIS" />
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
                            <asp:Panel ID="pnlPopup" runat="server" Style="display: none;" >
                                <div class="modal-fullscreen">
                                    <div class="header">Processing...</div>
                                    <div class="body">
                                        <img src="../imagesNew/activity.gif" alt="" />
                                    </div>
                                </div>
                            </asp:Panel>
                            <div id="modalOverlay" class="modal-overlay"></div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </form>
</body>
</html>
