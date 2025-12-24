<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true"
    CodeFile="OP_PPNHistoryMIS.aspx.cs" Inherits="OP_CGHS_OP_PPNHistoryMIS" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>hComm: Hospital Management Platform MIS Reports </title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");
    </script>
    <script language="javascript" type="text/javascript">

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
                    if (!maxdate(190)) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
            }
        }
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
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

        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="parent.resizeCaller();" id="yahoo-com" class=" yui-skin-sam">
        <div class="form-header" id="myHeader">
            <h6>MIS History</h6>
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
                                    <asp:Label CssClass="form-label small" ID="Label5" runat="server">Request type</asp:Label>
                                    <asp:DropDownList ID="RequestTypeDDL" runat="server" AutoPostBack="true" CssClass="form-select small" OnSelectedIndexChanged="RequestTypeDDL_SelectedIndexChanged">
                                        <asp:ListItem Value="PreAuth">PreAuth</asp:ListItem>
                                        <asp:ListItem Value="Claims">Claims</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label6" runat="server">Status</asp:Label>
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
                                    <asp:Label CssClass="form-label small" ID="LblH" runat="server">Hospital</asp:Label>
                                    <asp:DropDownList ID="HospitalDDL" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="LblPayer" runat="server">Payer </asp:Label>
                                    <asp:DropDownList ID="ddlTPA" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="row" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="lblZone" runat="server">Zone</asp:Label><br />
                                    <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="content"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="lblTAT" runat="server">TAT </asp:Label><br />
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
                                    <asp:Label CssClass="form-label small" ID="Label1" runat="server">Hospital</asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label2" runat="server">Payer </asp:Label>
                                </div>
                            </div>
                            <div id="TR_DistBoard" visible="false" runat="server">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" ID="LblDistrict" runat="server">District</asp:Label>
                                        <asp:DropDownList ID="DdlDistrict" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="DdlCategory" runat="server" CssClass="form-select small" Visible="False"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div id="TR_QueryPend" visible="false" runat="server">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Filter By </asp:Label>
                                        <asp:DropDownList ID="DdlDateFilter" runat="server" CssClass="form-select small">
                                            <asp:ListItem Value="ST" Selected="true">Submission Time</asp:ListItem>
                                            <asp:ListItem Value="AT">Authorized Time</asp:ListItem>
                                            <asp:ListItem Value="BT">Both</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" ID="LblQuery" runat="server">Query Response Pending</asp:Label><br />
                                        <asp:DropDownList ID="DdlQueryPend" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label3" runat="server">Duration: From [DD/MM/YYYY]</asp:Label>
                                    <div class="input-group">
                                        <input id="txtFromDate" class="form-control small" runat="server" type="text" enableviewstate="true" maxlength="10" />
                                        <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar5.jpg" /></a>
                                    </div>
                                    <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-top:-90px;" ondeactivate='date1()'></div>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label4" runat="server">To [DD/MM/YYYY]</asp:Label>
                                    <div class="input-group">
                                        <input id="txtToDate" class="form-control small" runat="server" type="text" enableviewstate="true" maxlength="10" />
                                        <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar5.jpg" /></a>
                                    </div>
                                </div>
                                <div class="col-sm-6 mt-auto">
                                    <asp:Button ID="BTNGenerateMIS" runat="server" Text="Generate MIS" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateDate()" OnClick="BTNGenerateMIS_Click" />
                                    <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="btn btn-primary btn-sm" OnClientClick="HIDEBTN('btnexcel');" OnClick="ExcelImageBtn_Click" />
                                    <asp:Button ID="Expandmis" runat="server" CssClass="btn btn-primary btn-sm" OnClientClick="return expmisValidate();" Text="Expanded MIS" Visible="false" OnClick="Expandmis_Click"></asp:Button>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label CssClass="form-label small" ID="Lblmsg" runat="server"></asp:Label>
                                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
                                            <asp:GridView ID="GVHistoryMIS" runat="server" CssClass="gridView" RowHeaderColumn="HOSPITAL" AllowSorting="True" PageSize="20" OnPageIndexChanging="GVHistoryMIS_PageIndexChanging1" AllowPaging="True" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:BoundField DataField="refno" HeaderText="Ref No." SortExpression="refno" />
                                                    <asp:BoundField DataField="historyid" HeaderText="History Id" />
                                                    <asp:BoundField DataField="pr_name" HeaderText="Patient Name" SortExpression="pr_name" />
                                                    <asp:BoundField DataField="pr_sex" HeaderText="Gender" />
                                                    <asp:BoundField DataField="DCNAME" HeaderText="Hospital" SortExpression="DCNAME" />
                                                    <asp:BoundField DataField="tpazone" HeaderText="Payer Zone" SortExpression="tpazone" Visible="false" />
                                                    <asp:BoundField DataField="datetime" HeaderText="Submission Time" SortExpression="DATETIME1" />
                                                    <asp:BoundField DataField="AUTHORIZEDTIME1" HeaderText="Authorized Time" SortExpression="AUTHORIZEDTIME" />
                                                    <asp:BoundField DataField="TIMEDIFF" HeaderText="TAT" SortExpression="timediff1" Visible="false">
                                                        <ItemStyle ForeColor="Blue" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS" />
                                                    <asp:BoundField HeaderText="Bill Amt" DataField="billamt" SortExpression="billamt" />
                                                    <asp:BoundField HeaderText="Preauth Amt." DataField="Preauthamt" SortExpression="Preauthamt" Visible="false" />
                                                    <asp:BoundField HeaderText="App. Amt" DataField="appamount" SortExpression="appamount" />
                                                    <asp:BoundField HeaderText="Policy/ Card Type" DataField="poltype" SortExpression="poltype" />
                                                    <asp:BoundField HeaderText="Speciality" DataField="docspeciality" SortExpression="docspeciality" Visible="false" />

                                                    <asp:BoundField HeaderText="District" DataField="district" SortExpression="district" />


                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>
                                            &nbsp; &nbsp; &nbsp;&nbsp;
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BTNGenerateMIS" />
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
                                            <div class="header">Loading...</div>
                                            <div class="body">
                                                <img src="../imagesNew/activity.gif" alt="" />
                                            </div>
                                        </div>
                                    </asp:Panel>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="container-fluid">
            <br />
            <br />
            <br />
            &nbsp;&nbsp;
        </div>
    </body>
</asp:Content>
