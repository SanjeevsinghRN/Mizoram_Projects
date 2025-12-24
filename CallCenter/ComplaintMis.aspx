<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="ComplaintMis.aspx.cs" Inherits="CallCenter_ComplaintMis" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>MSHCS : Claims MIS Reports </title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <link rel="stylesheet" href="../Js/jquery-ui.css" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <%--Date start--%>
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
<%--    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.offsetX = -300;
        cal1x.offsetY = -100;
        var today = new Date();
        var thisYear = today.getFullYear();
        var thisMonth = today.getMonth();
        var thisDay = today.getDate();
        var disablemonth = new Date(thisYear, thisMonth, thisDay - 7);
        cal1x.addDisabledDates(null, formatDate(disablemonth, "MM/dd/yyyy"));
    </script>--%>
    <script type="text/javascript" language="javascript">

        function EnableDisableControls() {
            if (document.getElementById("<%=MisGridView.ClientID%>")) {
                document.getElementById("<%=MisGridView.ClientID%>").style.visibility = 'hidden';
            }
            if (document.getElementById("<%=LblMsg.ClientID%>")) {
                document.getElementById("<%=LblMsg.ClientID%>").style.visibility = 'hidden';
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
            if (id == 'Div1' || id == 'anchor2x' || id == 'anchor3x')
                document.getElementById('Div1').style.display = 'block';
            else
                document.getElementById('Div1').style.display = 'none';
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
        <div class="modal-fullscreen">
            <div class="d-flex justify-content-center align-items-center vh-100">
                <div class="container-wrapper ">
                    <div class="body">
                        <span style="color:white;">Checking...</span>
                        <br />
                        <img src="../imagesNew/ajax2.gif" height="25px" width="25px" alt="" />
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
    <div id="modalOverlay" class="modal-overlay"></div>
    <div style="width: 100%; text-align: center; visibility: hidden;">
        <img alt="" src="../imagesNew/activity.gif" id="hconlogo1" />
    </div>
    <div style="width: 100%; visibility: hidden;">
        <div class="row">
            <div class="col-sm-3">
                <asp:HyperLink ID="lnk_NewComplaint" runat="server" NavigateUrl="~/CallCenter/ComplaintNew.aspx">New Complaint</asp:HyperLink>
                <asp:HyperLink ID="lnk_ComplaintInbox" runat="server" NavigateUrl="~/CallCenter/ComplaintInbox.aspx">Complaint Inbox</asp:HyperLink>
                <asp:HyperLink ID="lnk_ComplaintMis" runat="server" NavigateUrl="~/CallCenter/ComplaintMis.aspx" ForeColor="#FF3300">Complaint MIS</asp:HyperLink>
                <asp:HyperLink ID="lnk_Triggers" runat="server" NavigateUrl="~/CallCenter/HospitalInbox.aspx">Triggers</asp:HyperLink>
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
            <h6>Grievance MIS</h6>
        </div>
        <div class="container-fluid" style="min-height: 400px;">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Information</a>
                        <input type="hidden" id="pid_hidden" runat="server" />
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="ddlCallRegarding" class="form-label small">Grievance Regarding</label>
                                    <asp:DropDownList ID="ddlCallRegarding" runat="server" CssClass="form-select small" AutoPostBack="True">
                                        <asp:ListItem Value="">Select Call Regarding</asp:ListItem>
                                        <asp:ListItem Value="Open">Enquiry</asp:ListItem>
                                        <asp:ListItem Value="Closed">Complaint</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="ddlStatus" class="form-label small">Status</label>
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select small" AutoPostBack="True">
                                        <asp:ListItem Value="">Select Status</asp:ListItem>
                                        <asp:ListItem Value="Open">Open</asp:ListItem>
                                        <asp:ListItem Value="Closed">Closed</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="ddlEsclatedto" class="form-label small">Escalated To</label>
                                    <asp:DropDownList ID="ddlEscalated" runat="server" Enabled="false" CssClass="form-select1 form-control small">
                                        </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="ddlHospType" class="form-label small">Hospital</label>
                                    <asp:DropDownList ID="ddlHospType" runat="server" CssClass="form-select small">
                                        <asp:ListItem Value="">Select Hospital </asp:ListItem>
                                        <asp:ListItem Value="Private">Hospital</asp:ListItem>
                                        
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="ddlDistrict" class="form-label small">District</label>
                                    <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select small">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3" >                                  
                                    <label for="ddlComplainType" class="form-label small">Grievance Against</label>
                                   <asp:DropDownList ID="ddlGrievanceAgainst" runat="server" CssClass="form-select1 form-control small">
                                        </asp:DropDownList>
                                </div>
                               
                                <div class="col-sm-3">
                                   <label for="txtFromDate" class="form-label small">Duration From</label>
                                    <div class="input-group">
                                        <input id="txtFromDate" type="text" maxlength="10" class="form-control small" readonly="readonly" runat="server" />
                                        <a id="anchor2x" onclick="cal0x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                    <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -150px;"></div>
                                </div>
                                 <div class="col-sm-3">
                                    <label for="txtToDate" class="form-label small">Duration To</label>
                                    <div class="input-group">
                                        <input id="txtToDate" type="text" maxlength="10" class="form-control small" readonly="readonly" runat="server" />
                                        <a id="anchor3x" onclick="cal0x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                               
                               
                               
                                 <div class="col-sm-3" style="visibility:hidden">
                                      <label for="ddlOwnership" class="form-label small">Ownership Type</label>
                                    <asp:DropDownList ID="ddlOwnership" runat="server" CssClass="form-select small">
                                        <asp:ListItem Value="">Select Ownership</asp:ListItem>
                                        <asp:ListItem Value="Private">Private</asp:ListItem>
                                        <asp:ListItem Value="Government">Government</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="BTNMIS" runat="server" Text="Generate MIS" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateDate()" OnClick="BTNMIS_Click" />
                                    <asp:Button ID="ExcelImageBtn" runat="server" Visible="false" Text="EXCEL MIS" CssClass="btn btn-primary btn-sm" OnClick="ExcelImageBtn_Click" />
                                    <asp:Button ID="Expandmis" runat="server" CssClass="btn btn-primary btn-sm" OnClientClick="return expmisValidate();" Text="Expanded MIS" OnClick="Expandmis_Click"></asp:Button>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:Label ID="LblMsg" runat="server" CssClass="form-label small"></asp:Label>
                                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:GridView CssClass="gridView" ID="MisGridView" runat="server" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
                                                AlternatingRowStyle-BackColor="GhostWhite"
                                                CaptionAlign="Left" AllowPaging="true" PageSize="20" OnPageIndexChanging="MisGridView_PageIndexChanging">
                                                <Columns>
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="refno" HeaderText="Ref No." SortExpression="refno" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Call_regarding" HeaderText="Grievance Regarding" SortExpression="Call_regarding" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="FirstComplaintDate" HeaderText="Complaint Date" SortExpression="FirstComplaintDate_dt" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Complainant_Name" HeaderText="Complainant Name" SortExpression="Complainant_Name" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Mobileno" HeaderText="Mobile No" SortExpression="Mobileno" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Complaint_Type" HeaderText="Complaint Type" SortExpression="Complaint_Type" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="IssueDetails" HeaderText="Issue Details" SortExpression="IssueDetails" />
                                                    <%--<asp:BoundField DataField="Priority" HeaderText="Priority" SortExpression="Priority"  />--%>
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Patient_Name" HeaderText="Patient Name" SortExpression="Patient_Name" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Preauth_refno" HeaderText="Patient Refno" SortExpression="Preauth_refno" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Escalated_to" HeaderText="Escalated To" SortExpression="Escalated_to" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Complain_status" HeaderText="Complaint Status" SortExpression="Complain_status" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Action_Taken" HeaderText="Action Taken" SortExpression="Action_Taken" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Comments" HeaderText="Comments" SortExpression="Comments" />
                                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ProcessedTime" HeaderText="Last Processed Time" SortExpression="ProcessedTime_dt" />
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
                                    <asp:Panel ID="Panel1" runat="server" CssClass="progress" Style="display: none;">
                                        <div class="container">
                                            <div class="header">Processing...</div>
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
