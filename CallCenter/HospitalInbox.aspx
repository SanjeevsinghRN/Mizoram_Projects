<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HospitalInbox.aspx.cs" Inherits="CallCenter_HospitalInbox" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="HospitalInbox.aspx.cs" Inherits="CallCenter_HospitalInbox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <%--<link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../jquery-1.2.6.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <%--Date start--%>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
    <script type="text/javascript" language="JavaScript">
        $(function () {
            $(".datepicker").datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: "-100:+0",
                dateFormat: 'dd/mm/yy'
            });
        });

        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }

    </script>
    <%--Date end--%>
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
    <script type="text/javascript" language="javascript" id="Script1">

        function HospSelected1(source, eventArgs) {
            document.getElementById('<%=TxtHospCode1.ClientID%>').value = eventArgs.get_value();
        }
        function ClearHospCode1(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            if (keyCode != 13) {
                document.getElementById('<%=TxtHospCode1.ClientID%>').value = "";
            }
        }

        var cal1x = new CalendarPopup("testdiv1");


        function popupcal(i) {
            var ca = new CalendarPopup("testdiv1");
            ca.select(txt, a, 'dd/MM/yyyy');
        }


        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }
        function SetMasterContextKey() {
            var a = document.getElementById('<%=Hidentitycode.ClientID %>').value;
            var b = document.getElementById('<%=HidEntitytype.ClientID %>').value;

            var c = a + '-' + b;
            if ($find('ACBHospName')) {
                $find('ACBHospName').set_contextKey(c);
            }

        }
        function HospAutoSelected(source, eventArgs) {
            document.getElementById('<%=TxtHospCode1.ClientID%>').value = eventArgs.get_value();
        }
        function FinalValidation() {
            if (document.getElementById('<%=txtHospitalName.ClientID %>').value.length < 3) {
                alert('Please enter the hospital name more than 3 characters !!');
                document.getElementById('<%=txtHospitalName.ClientID %>').focus();
            }

        }
    </script>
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
    <script type="text/javascript" language="javascript" id="cal0x">
        var cal0x = new CalendarPopup("Div1");
        cal0x.showNavigationDropdowns();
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
            if (id == 'Div1' || id == 'anchor3x' || id == 'anchor2x')
                document.getElementById('Div1').style.display = 'block';
            else
                document.getElementById('Div1').style.display = 'none';
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
        <div style="width: 100%; text-align: center; visibility: hidden;">
            <img alt="" src="../../images_hcon/logo_callcenter.jpg" id="hconlogo1" />
        </div>
        <div style="width: 100%; visibility: hidden;">
            <div class="row">
                <div class="col-sm-6">
                    <asp:HyperLink ID="lnk_NewComplaint" runat="server" NavigateUrl="~/CallCenter/ComplaintNew.aspx">New Complaint</asp:HyperLink>
                    <asp:HyperLink ID="lnk_ComplaintInbox" runat="server" NavigateUrl="~/CallCenter/ComplaintInbox.aspx">Complaint Inbox</asp:HyperLink>
                    <asp:HyperLink ID="lnk_ComplaintMis" runat="server" NavigateUrl="~/CallCenter/ComplaintMis.aspx">Complaint MIS</asp:HyperLink>
                    <asp:HyperLink ID="lnk_Triggers" runat="server" NavigateUrl="~/CallCenter/HospitalInbox.aspx" ForeColor="#FF3300">Triggers</asp:HyperLink>
                    <asp:HyperLink ID="lnk_Profile" runat="server" Target="_blank" NavigateUrl="~/hConnect/ProfilehCon.aspx">Profile</asp:HyperLink>
                </div>
                <div class="col-sm-3">
                    <asp:Label ID="lblUser" runat="server" Font-Bold="False"></asp:Label>
                </div>
                <div class="col-sm-3">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/UserManagement/Logout.aspx" Font-Bold="False" Style="font-weight: 700">Logout</asp:HyperLink>
                </div>
            </div>
        </div>
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" onunload="window.history.forward(1);">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="form-header" id="myHeader">
            <h6>Call Center Triggers</h6>
        </div>
        <div class="container-fluid">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Information</a>
                        <input type="hidden" id="pid_hidden" runat="server" />
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body" style="min-height:200px;">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="txtHospitalName" class="form-label small">Hospital Name</label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtHospitalName" runat="server" MaxLength="250" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="ACEHospName" BehaviorID="ACBHospName" runat="server" UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetTpaAffHospitallist" ServicePath="HospitalAuto_CC.asmx" TargetControlID="txtHospitalName" OnClientItemSelected="HospAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TWEHospName" runat="server" TargetControlID="txtHospitalName" WatermarkText="Enter Hospital" WatermarkCssClass="form-control small" />
                                        <input type="hidden" runat="server" id="TxtHospCode1" />
                                        <input type="hidden" runat="server" id="Hidentitycode" />
                                        <input type="hidden" runat="server" id="HidEntitytype" />
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <label for="txtFromDate" class="form-label small">Duration From</label>
                                    <div class="input-group">
                                        <input id="txtFromDate" type="text" maxlength="10" class="form-control small" readonly="readonly" runat="server" />
                                        <a id="anchor2x" onclick="cal0x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                    <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -110px;"></div>
                                </div>
                                <div class="col-sm-3">
                                    <label for="txtToDate" class="form-label small">Duration To</label>
                                    <div class="input-group">
                                        <input id="txtToDate" type="text" maxlength="10" class="form-control small" readonly="readonly" runat="server" />
                                        <a id="anchor3x" onclick="cal0x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                </div>
                                <div class="col-sm-3 mt-auto">
                                    <asp:Button ID="BtnSearch" OnClientClick="return ValidateDate();" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="BtnSearch_Click" Width="91px" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:Label ID="LblMsg" runat="server" CssClass="form-label small"></asp:Label>
                                    <br />
                                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                    <asp:GridView CssClass="gridView" ID="dgrdsearch" runat="server" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                        CaptionAlign="Left" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging" DataSourceID="ObjectDataSource1" PageSize="10" DataKeyNames="Hospcode,HOSPNAME" OnRowDataBound="dgrdsearch_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Sr No.
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--<asp:HyperLinkField DataTextField="HOSPNAME" HeaderText="HOSPNAME" DataNavigateUrlFields="Hospcode"
DataNavigateUrlFormatString="ComplaintInbox.aspx?REFNO={0}" SortExpression="HOSPNAME" />--%>
                                            <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="Hospital Name" DataField="HOSPNAME" SortExpression="HOSPNAME" />
                                            <%--<asp:BoundField HeaderText="Money Collection" DataField="MoneyCollectCnt" SortExpression="MoneyCollectCnt" /> --%>
                                            <asp:HyperLinkField DataTextField="MoneyCollectCnt" HeaderText="Money Collection" DataNavigateUrlFields="Hospcode"
                                                DataNavigateUrlFormatString="ComplaintInbox.aspx?REFNO={0}&Type=Money" SortExpression="MoneyCollectCnt" />
                                            <%--<asp:BoundField HeaderText="Hospital Repeated" DataField="TotalCnt" SortExpression="TotalCnt" /> --%>
                                            <asp:HyperLinkField DataTextField="TotalCnt" HeaderText="Hospital Repeated" DataNavigateUrlFields="Hospcode"
                                                DataNavigateUrlFormatString="ComplaintInbox.aspx?REFNO={0}&Type=Repeat" SortExpression="TotalCnt" />
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <%--<div class="bluecontent" style=" width:100%; background-image:url('../hConnect/ajaxtabs/shade.gif'); text-align:right">
 
 Powered By <a href="http://www.remedinet.com" target="remedinet"> Remedinet <img alt="Remedinet" src="../images/logo.png" style="border:0;" /></a>
 </div>--%>
        <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
            <div class="container">
                <div class="header">
                    Checking...
                </div>
                <div class="body">
                    <img src="../imagesNew/activity.gif" alt="" />
                </div>
            </div>
        </asp:Panel>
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
