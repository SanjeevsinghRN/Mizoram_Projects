<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PPNMISData.aspx.cs" EnableEventValidation="false" ValidateRequest="false" Inherits="CGHS_PPNMISData" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>hComm: Hospital Management Platform MIS Reports</title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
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
    <script language="javascript" type="text/javascript">

        function ValidateDate() {
            var dt = document.getElementById('<%=txtFromDate.ClientID%>');
            var dt1 = document.getElementById('<%=txtToDate.ClientID%>');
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
                    if (!maxdate(15)) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
            }
        }
        function onUpdating() {
            var pnlPopup = $get('<%=this.pnlPopup.ClientID%>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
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
        function expmisValidate() {
            if (!ValidateDate()) {
                return false;
            }
            HIDEBTN('btnexp');
        }

        function excelValidate() {
            if (!ValidateDate()) {
                return false;
            }
            HIDEBTN('btnexcel');
        }

        function RTAValidate() {
            if (!ValidateDate()) {
                return false;
            }
            HIDEBTN('btnrta');
        }

        function HIDEBTN(btntype) {
            var timeout = 10000;
            if (btntype == 'btnexp') {
                document.getElementById("<%=Expandmis.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=Expandmis.ClientID%>').style.visibility='visible'", 10000)
            }
            else if (btntype == 'btnexcel') {
                document.getElementById("<%=ExcelImageBtn.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=ExcelImageBtn.ClientID%>').style.visibility='visible'", 10000)
            }
            else if (btntype == 'btnrta') {
                document.getElementById("<%=BtnRTA.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=BtnRTA.ClientID%>').style.visibility='visible'", 10000)
            }
        }
    </script>
</head>
<body ondragstart="return false" draggable="false" id="yahoo-com" class=" yui-skin-sam">
    <form id="form1" runat="server">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        <div class="form-header" id="myHeader">
            <h6>MIS</h6>
        </div>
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
                                    <label for="LBLFirstname" class="form-label small">Request type</label>
                                    <asp:DropDownList ID="RequestTypeDDL" runat="server" AutoPostBack="true" CssClass="form-select small" OnSelectedIndexChanged="RequestTypeDDL_SelectedIndexChanged">
                                        <asp:ListItem Value="PreAuth">PreAuth</asp:ListItem>
                                        <asp:ListItem Value="Claims">Claims</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="LBLSecondname" class="form-label small">Status </label>
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="statusDDL" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="RequestTypeDDL" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label for="LBLHsid" ID="LblH" class="form-label small" runat="server">Hospital</asp:Label>
                                    <asp:DropDownList ID="HospitalDDL" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label for="LBLEmailid" ID="LblPayer" class="form-label small" runat="server">Payer</asp:Label>
                                    <asp:DropDownList ID="ddlTPA" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label ID="lblZone" class="form-label small" runat="server">Zone</asp:Label>
                                    <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="lblTAT" class="form-label small" runat="server">TAT </asp:Label>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlTAT" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="RequestTypeDDL" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label class="form-label small" runat="server">Gender</asp:Label>
                                    <asp:DropDownList ID="DDLGender" runat="server" CssClass="form-select small">
                                        <asp:ListItem Value="0">Select Gender</asp:ListItem>
                                        <asp:ListItem Value="1">Male</asp:ListItem>
                                        <asp:ListItem Value="2">Female</asp:ListItem>
                                        <asp:ListItem Value="3">Transgender</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label class="form-label small" runat="server">Age Group</asp:Label>
                                    <asp:DropDownList ID="DDLAgeGroup" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label class="form-label small" runat="server">Filter By</asp:Label>
                                    <asp:DropDownList ID="DdlDateFilter" runat="server" CssClass="form-select small">
                                        <asp:ListItem Value="ST" Selected="true">Submission Time</asp:ListItem>
                                        <asp:ListItem Value="AT">Authorized Time</asp:ListItem>
                                        <asp:ListItem Value="FST">First Submission Time</asp:ListItem>
                                        <asp:ListItem Value="BT">Submission Time & Authorized Time</asp:ListItem>
                                        <asp:ListItem Value="LDT">LO Discharge Date</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="col-sm-3">
                                    <asp:Label class="form-label small" runat="server">Discharge Type</asp:Label>
                                    <asp:UpdatePanel ID="dischargePanel" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlDischargetype" CssClass="form-select small" runat="server" Enabled="false" />
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="RequestTypeDDL" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label class="form-label small" runat="server">Duration: From</asp:Label>
                                    <div class="input-group">
                                        <input id="txtFromDate" runat="server" type="text" enableviewstate="true" maxlength="10" class="form-control small" />
                                        <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                    <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-top:-30px;" ondeactivate='date1()'></div>
                                </div>
                                <div class="col-sm-3">
                                    <label class="form-label small">To</label>
                                    <div class="input-group">
                                        <input id="txtToDate" runat="server" type="text" enableviewstate="true" maxlength="10" class="form-control small" />
                                        <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" ID="LblAgent" class="form-label small" Visible="false">Agent</asp:Label>
                                    <asp:DropDownList ID="DDLAgent" runat="server" CssClass="form-select small" Visible="false"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TR_DistVillage" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" ID="lblVillage" Visible="false">Village</asp:Label>
                                    <asp:DropDownList ID="DdlVillage" runat="server" CssClass="form-select small" Width="100%" Visible="false"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" ID="LblDistrict" Visible="false">District</asp:Label>
                                    <asp:DropDownList ID="DdlDistrict" runat="server" CssClass="form-select small" Width="100%" Visible="false"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TR_FamilyCardType" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" ID="lblFamilyType" Visible="false"> Family Type </asp:Label>
                                    <asp:DropDownList ID="DdlFamilyType" runat="server" CssClass="form-select small" Visible="false" Width="100%"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" ID="lblcardType" Visible="false"> Card Type </asp:Label>
                                    <asp:DropDownList ID="DdlCardType" runat="server" CssClass="form-select small" Visible="false" Width="100%"></asp:DropDownList>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="BTNGenerateMIS" runat="server" Text="Generate MIS" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateDate()" OnClick="BTNGenerateMIS_Click" />
                                    <asp:Button ID="BtnCaseVolume" runat="server" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateDate()" Text="Request Volume" OnClick="BtnCaseVolume_Click" Visible="false"></asp:Button>
                                    <asp:Button ID="Btnbillmis" runat="server" CssClass="btn btn-primary btn-sm" Text="Bill MIS" OnClientClick="return ValidateDate()" OnClick="Btnbillmis_Click" Visible="false"></asp:Button>
                                    <asp:Button ID="BtnMaternity" Visible="false" runat="server" CssClass="btn btn-primary btn-sm" Text="Maternity MIS" OnClientClick="return ValidateDate()" OnClick="BtnMaternity_Click"></asp:Button>
                                    <asp:Button ID="BtmPaqckageMIS" runat="server" CssClass="btn btn-primary btn-sm" Width="105px" Text="Package MIS" OnClientClick="return ValidateDate()" OnClick="BtmPaqckageMIS_Click" Visible="false"></asp:Button>
                                    <asp:Button ID="ExcelImageBtn" runat="server" Text="Download EXCEL" CssClass="btn btn-primary btn-sm" OnClientClick="return excelValidate();" OnClick="ExcelImageBtn_Click" />
                                    <asp:Button ID="Expandmis" runat="server" CssClass="btn btn-primary btn-sm" OnClientClick="return expmisValidate();" Text="Expanded MIS" Visible="false" OnClick="Expandmis_Click"></asp:Button>
                                    <asp:Button ID="BtnRTA" runat="server" CssClass="btn btn-primary btn-sm" OnClientClick="return RTAValidate();" Text="Accident MIS" OnClick="BtnRTA_Click" Visible="false"></asp:Button>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
                                            <asp:GridView ID="GridView1" runat="server" CssClass="gridView" RowHeaderColumn="HOSPITAL" AllowSorting="True" PageSize="20" OnPageIndexChanging="GridView1_PageIndexChanging1" AllowPaging="True" AutoGenerateColumns="False" EnableViewState="false">
                                                <Columns>
                                                    <asp:BoundField DataField="refno" HeaderText="Ref No." SortExpression="refno" />
                                                    <asp:BoundField DataField="pr_name" HeaderText="Patient Name" SortExpression="pr_name" />
                                                    <asp:BoundField DataField="pr_sex" HeaderText="Gender" SortExpression="pr_sex" />
                                                    <asp:BoundField DataField="pr_age" HeaderText="Age" SortExpression="pr_age" />
                                                    <asp:BoundField DataField="hospname" HeaderText="Hospital" SortExpression="hospname" />
                                                    <asp:BoundField DataField="pr_tpa" HeaderText="Payer" SortExpression="pr_tpa"></asp:BoundField>
                                                    <asp:BoundField DataField="tpazone" HeaderText="Payer Zone" SortExpression="tpazone" />
                                                    <asp:BoundField DataField="district" HeaderText="District" SortExpression="district" Visible="false" />
                                                    <asp:BoundField DataField="village" HeaderText="Village" SortExpression="village" Visible="false" />
                                                    <asp:BoundField DataField="FAMILYTYPE" HeaderText="Family Type" SortExpression="FAMILYTYPE" Visible="false" />
                                                    <asp:BoundField DataField="FamilyCardType" HeaderText="Card Type" SortExpression="FamilyCardType" Visible="false" />
                                                    <asp:BoundField DataField="AgentName" HeaderText="Agent" SortExpression="AgentName" Visible="false" />
                                                    <asp:BoundField DataField="datetime" HeaderText="Submission Time" SortExpression="dateorder" />
                                                    <asp:BoundField DataField="AUTHORIZEDTIME" HeaderText="Authorized Time" SortExpression="dateorder1" />
                                                    <asp:BoundField DataField="TIMEDIFF" HeaderText="TAT" SortExpression="timediff1">
                                                        <ItemStyle ForeColor="Blue" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS" />
                                                    <asp:BoundField DataField="VALID_TIME" HeaderText="Validation Time" SortExpression="dateorder2" Visible="false" />
                                                    <asp:BoundField DataField="TAT_V" HeaderText="TAT-V " SortExpression="TAT_V" Visible="false">
                                                        <ItemStyle ForeColor="Blue" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="TATI" HeaderText="TAT-I" />
                                                    <asp:BoundField HeaderText="App Amt " DataField="TOTALAPPAMOUNT" SortExpression="TOTALAPPAMOUNT" />
                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>
                                            <asp:GridView CssClass="gridView" ID="GridView3" runat="server" EnableViewState="false" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:BoundField DataField="Tpa" HeaderText="Payer">
                                                        <ItemStyle Width="300" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="DAY" HeaderText="Date" Visible="false" />
                                                    <asp:BoundField DataField="total" HeaderText="#Total Requests"></asp:BoundField>
                                                    <asp:BoundField DataField="processed" HeaderText="#Processed"></asp:BoundField>
                                                    <asp:BoundField DataField="validated" HeaderText="#Validated" Visible="false" />
                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>
                                            <asp:GridView ID="GridView2" runat="server" CssClass="gridView" Visible="false" AutoGenerateColumns="False" EnableViewState="false">
                                                <Columns>
                                                    <asp:BoundField DataField="hospname" HeaderText="Hospital">
                                                        <ItemStyle Width="300" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="total" HeaderText="#Total Requests" />
                                                    <asp:BoundField DataField="processed" HeaderText="#Processed" />
                                                    <asp:BoundField DataField="validated" HeaderText="#Validated" Visible="false" />
                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>
                                            <asp:GridView CssClass="gridView" ID="GridView4" runat="server" EnableViewState="false" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:BoundField DataField="Tpa" HeaderText="Payer" />
                                                    <asp:BoundField DataField="DAY" HeaderText="Date" Visible="false" />
                                                    <asp:BoundField DataField="reqamt" HeaderText="REQ. AMT. ">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="appamt" HeaderText="APP. AMT. ">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>
                                            <asp:GridView CssClass="gridView" ID="GridView5" runat="server" AutoGenerateColumns="False" EnableViewState="false">
                                                <Columns>
                                                    <asp:BoundField DataField="hospname" HeaderText="Hospital" />
                                                    <asp:BoundField DataField="DAY" HeaderText="Date" Visible="false" />
                                                    <asp:BoundField DataField="reqamt" HeaderText="BILL. AMT. ">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="appamt" HeaderText="APP. AMT. ">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>

                                            <asp:GridView CssClass="gridView" ID="GVPackageMIS" runat="server" AutoGenerateColumns="False" EnableViewState="false">
                                                <Columns>
                                                    <asp:BoundField DataField="PACKAGE_PRO" HeaderText="Package Name" />
                                                    <asp:BoundField DataField="volume" HeaderText="Volume" />
                                                    <asp:BoundField DataField="reqamt" HeaderText="Bill. AMT.">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="appamt" HeaderText="APP. AMT.">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>

                                            <asp:GridView CssClass="gridView" ID="GVMaternityHosp" runat="server" EnableViewState="false" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:HyperLinkField DataTextField="Tpa" HeaderText="Payer" DataNavigateUrlFields="hospcode,fromdate,todate,reqtype,hospname,tpa,tpacode" DataNavigateUrlFormatString="MaternityMISZoomIn.aspx?hospcode={0}&fromdate={1}&todate={2}&reqtype={3}&hospname={4}&tpa={5}&tpacode={6}" Target="_blank" />
                                                    <asp:BoundField DataField="Total" HeaderText="Volume">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="LCS" HeaderText="#LCS">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="NORMALDEL" HeaderText="#Normal">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="reqamt" HeaderText="Bill. AMT.">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="appamt" HeaderText="APP. AMT. ">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>

                                            <asp:GridView CssClass="gridView" ID="GVMaternityTPA" runat="server" EnableViewState="false" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:HyperLinkField DataTextField="hospname" HeaderText="Hospital" DataNavigateUrlFields="hospcode,fromdate,todate,reqtype,hospname,tpa,tpacode" DataNavigateUrlFormatString="MaternityMISZoomIn.aspx?hospcode={0}&fromdate={1}&todate={2}&reqtype={3}&hospname={4}&tpa={5}&tpacode={6}" Target="_blank" />
                                                    <asp:BoundField DataField="Total" HeaderText="Volume">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="LCS" HeaderText="#LCS">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="NORMALDEL" HeaderText="#Normal">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="reqamt" HeaderText="Bill. AMT. ">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="appamt" HeaderText="APP. AMT. ">
                                                        <HeaderStyle Width="150px" />
                                                    </asp:BoundField>
                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>
                                            <br />
                                            <br />
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BTNGenerateMIS" />
                                            <asp:AsyncPostBackTrigger ControlID="BtnCaseVolume"></asp:AsyncPostBackTrigger>
                                            <asp:AsyncPostBackTrigger ControlID="Btnbillmis"></asp:AsyncPostBackTrigger>
                                            <asp:AsyncPostBackTrigger ControlID="BtmPaqckageMIS"></asp:AsyncPostBackTrigger>
                                            <asp:AsyncPostBackTrigger ControlID="BtnMaternity"></asp:AsyncPostBackTrigger>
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
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="container-fluid">
            <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
                <div class="container">
                    <div class="header">Loading...</div>
                    <div class="body">
                        <img src="../imagesNew/activity.gif" alt="" />
                    </div>
                </div>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
