<%@ Page Title="" Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="HighEndFollowupMIS.aspx.cs" Inherits="HighEnd_HighEndFollowupMIS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>MSHCS : Claims MIS Reports </title>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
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

        function expmisValidate() {
            if (!ValidateDate()) {
                return false;
            }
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
    <script type="text/javascript" language="javascript" id="cal1x">
        document.write(getCalendarStyles());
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
        <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
            <div class="modal-fullscreen">
                <div class="d-flex justify-content-center align-items-center vh-100">
                    <div class="container-wrapper ">
                        <div class="body">
                            <span style="color: white;">Processing...</span>
                            <br />
                            <img src="../imagesNew/ajax2.gif" height="25" width="25" alt="" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <div id="modalOverlay" class="modal-overlay"></div>
        <div style="width: 100%; text-align: center; visibility: hidden;">
            <img alt="" src="../imagesNew/activity.gif" id="hconlogo1" />
        </div>
        <div class="form-header" id="myHeader">
            <h6>HighEnd Followup MIS</h6>
        </div>
        <div class="container-fluid" style="min-height: 400px;">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Detail</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label ID="LblPayerProvider" runat="server" CssClass="form-label small">Hospital</asp:Label>
                                    <asp:DropDownList ID="DdlProvider" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="Label1" runat="server" CssClass="form-label small">Duration From</asp:Label>
                                    <div class="input-group">
                                        <input id="txtFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                        <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                    <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-top:-100px;"></div>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="Label2" runat="server">Duration To</asp:Label>
                                    <div class="input-group">
                                        <input id="txtToDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                        <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                </div>
                                <div class="col-sm-3"></div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="BTNMIS" runat="server" Text="Generate MIS" CssClass="btn btn-primary btn-sm" Width="130px" OnClientClick="return ValidateDate()" OnClick="BTNMIS_Click" />
                                    <asp:Button ID="ExcelImageBtn" runat="server" Text="Download MIS" CssClass="btn btn-primary btn-sm" Width="130px" OnClick="ExcelImageBtn_Click" />
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <div onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
                                        <div style="width: 100%;">
                                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Label ID="Lblmsg" runat="server" CssClass="form-label small"></asp:Label>

                                                    <asp:GridView CssClass="gridView" ID="MisGridView" runat="server" Width="100%"
                                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" AllowPaging="true" PageSize="20" OnPageIndexChanging="MisGridView_PageIndexChanging">
                                                        <Columns>
                                                            <asp:BoundField DataField="refno" HeaderText="REFNO" SortExpression="refno" />
                                                            <asp:BoundField DataField="CURRENT_QUARTER" HeaderText="CURRENT QUARTER" SortExpression="CURRENT_QUARTER" />
                                                            <asp:BoundField DataField="QUARTER1_SUBMITTED_STATUS" HeaderText="SUBMITTED STATUS" SortExpression="QUARTER1_SUBMITTED_STATUS" />
                                                            <asp:BoundField DataField="QUARTER1_SUBMITTEDDATE" HeaderText="SUBMITTED DATE" SortExpression="QUARTER1_SUBMITTED_DATE" />
                                                            <asp:BoundField DataField="QUARTER1_UIIC_PM_STATUS" HeaderText="UIIC_PM_STATUS" SortExpression="QUARTER1_UIIC_PM_STATUS" />
                                                            <asp:BoundField DataField="QUARTER1_UIIC_PMDATE" HeaderText="UIIC_PM_DATE" SortExpression="QUARTER1_UIIC_PM_DATE" />
                                                            <asp:BoundField DataField="QUARTER1_MO_APPROVED_AMOUNT" HeaderText="MO_APPROVED_AMOUNT" SortExpression="QUARTER1_MO_APPROVED_AMOUNT" />
                                                            <asp:BoundField DataField="QUARTER1_MO_PAYMENT_RELEASEDDATE" HeaderText="MO_PAYMENT_RELEASED_DATE" SortExpression="QUARTER1_MO_PAYMENT_RELEASED_DATE" />
                                                            <asp:BoundField DataField="QUARTER1_MO_STATUS" HeaderText="MO_STATUS" SortExpression="QUARTER1_MO_STATUS" />
                                                            <asp:BoundField DataField="QUARTER1_MODATE" HeaderText="MO_DATE" SortExpression="QUARTER1_MO_DATE" />
                                                        </Columns>
                                                        <HeaderStyle CssClass="form-label-smallgrid small" />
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
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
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

