<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master"
    AutoEventWireup="true" CodeFile="AdvancedSearchTPA.aspx.cs" Inherits="PPN_TPA_UI_AdvancedSearchTPA"
    Title="MSHCS" EnableSessionState="ReadOnly" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" src="../jquery-1.2.6.js"></script>
    <script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>
    <script src="../../../CalendarPopup.js"></script>
    <script src="../../../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../../../DateValidation1.js"></script>
    <script src="../jquery-1.8.2.js"></script>
    <script src="../mfs100.js"></script>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
        <script type="text/javascript" language="JavaScript">
            $(function () {
                $(".datepicker").datepicker({
                    onSelect: function (selectedDate) {
                        //alert(selectedDate);
                        Getdateofbirth();
                    },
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
    <script type="text/javascript" language="javascript">
        function ValidateDate() {
            if ((document.getElementById('<%=TxtPname.ClientID%>').value.length < 3) && (document.getElementById('<%=RefNoTB.ClientID%>').value.length < 3)) {
                alert("Please Enter Patient Name or Ref Id or Date of surgery or Type of Procedure !!!");
                return false;
            }
            if ((document.getElementById('<%=txtFromDate.ClientID%>').value.length > 3) && (document.getElementById('<%=txtToDate.ClientID%>').value.length > 3) && (document.getElementById('<%=txtExpectedDateSurgery.ClientID%>').value.length > 3)) {
                alert("Please select either from date and to date or expected date of surgery!!!");
                return false;
            }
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

        <%--function date1() {
            alert(1);
            if (document.getElementById('<%=txtToDate.ClientID%>').value) {
                var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;

                if (compareDate(date1, date2) == false) {
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    return false;
                }
                else {
                    return true;
                }
            }
        }--%>
    </script>
    <script type="text/javascript" language="javascript">

        function SetContextKey(flag) {
            var a = document.getElementById('<%=hospcodetxt.ClientID %>').value;
            a = 'H|' + a;
            if ($find('PackageBehavior1')) {
                $find('PackageBehavior1').set_contextKey(a);
            }
            if (flag == 'onchange') {
                document.getElementById('<%=TxtPackage.ClientID %>').value = "";
            }
        }
        var isvalid = false;
        function ValidatePackageAval() {
            if (document.getElementById('<%=TxtPackage.ClientID %>').value.length < 1) {
                isvalid = false;
            }
        }
        function PackageSelected(source, eventArgs) {
            var rates = eventArgs.get_value();
            //alert(rates);
            document.getElementById('<%=HidPkg.ClientID %>').value = rates;
            if (rates.length > 3) {
                isvalid = true;
            }
            else {
//document.getElementById('<%=TxtPackage.ClientID %>').value="";
            }
        }

        function ValidatePackagename() {
            if (document.getElementById('<%=TxtPackage.ClientID %>').value.length > 0) {
                if (!isvalid) {
                    //alert('Please Enter valid Package Name !!');
                    document.getElementById('<%=TxtPackage.ClientID %>').value = "";
                    document.getElementById('<%=HidPkg.ClientID %>').value = "";
                    return false;
                }
                if (document.getElementById('<%=HidPkg.ClientID%>').value.length < 3) {
                    alert('Invalid Package Name');
                    document.getElementById('<%=TxtPackage.ClientID %>').value = "";
                    return false;
                }
            }
        }
    </script>
    <script type="text/javascript" language="JavaScript" id="Script1">      


        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.showNavigationDropdowns();

        var cal4x = new CalendarPopup("Div4");
        cal4x.showNavigationDropdowns();

        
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
            if (id == 'testdiv1' || id == 'anchor1x' || id == 'anchor2x') {
                document.getElementById('testdiv1').style.display = 'block';
            }
            else {
                document.getElementById('testdiv1').style.display = 'none';
            }

            if (id == 'Div4' || id == 'anchor6x') {
                document.getElementById('Div4').style.display = 'block';
            }
            else {
                document.getElementById('Div4').style.display = 'none';
            }
        });
    </script>
    <div class="form-header" id="myHeader">
        <h6>Advanced Search</h6>
    </div>
    <div class="container-fluid">
        <div id="accordion1">
            <div class="card">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse1">
                        <input type="hidden" id="hospcodetxt" runat="server" />
                    </a>
                </div>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Patient Name</label>
                                <asp:TextBox ID="TxtPname" CssClass="form-control small" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Hospital</label>
                                <asp:DropDownList ID="HospitalDDL" CssClass="form-select small" runat="server">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Ref Id</label>
                                <asp:TextBox ID="RefNoTB" runat="server" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Status</label>
                                <asp:DropDownList ID="statusDDL" CssClass="form-select small" runat="server">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Request type</label>
                                <asp:DropDownList ID="RequestTypeDDL" CssClass="form-select small" runat="server">
                                    <asp:ListItem Value="PreAuth">PreAuth</asp:ListItem>
                                    <asp:ListItem Value="Claims">Claims</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Time Period: From</label>
                                <div class="input-group">
                                    <input id="txtFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                    <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                        <img alt="" src="../../../images/calendar.jpg" /></a>
                                </div>
                                <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-top:-90px;" ondeactivate='date1()'></div>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">To</label>
                                <div class="input-group">
                                    <input id="txtToDate" class="form-control small" runat="server" type="text" onchange='date1()' enableviewstate="true" maxlength="10" />
                                    <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                        <img alt="" src="../../../images/calendar.jpg" /></a>
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Date of Procedure/Surgery</label>
                                <div class="input-group">
                                    <input id="txtExpectedDateSurgery" class="form-control small" runat="server" type="text" enableviewstate="true" maxlength="10" />
                                    <a id="anchor6x" onclick="cal4x.select(document.getElementById('<%=txtExpectedDateSurgery.ClientID%>'),'anchor6x','dd/MM/yyyy'); return false;">
                                        <img alt="" src="../../../images/calendar.jpg" /></a>
                                </div>
                                <div id="Div4" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-top:-90px;"></div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Type of Procedure/Surgery</label>
                                <asp:TextBox ID="TxtPackage" CssClass="form-control small" runat="server"></asp:TextBox>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../../../PPN/TPA/UI/AdvancePackageSearch.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="HidPkg" />
                            </div>
                            <div class="col-sm-9 mt-auto">
                                <asp:Button ID="AdvSearchBTN" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="AdvSearchBTN_Click" OnClientClick="return ValidateDate()" />
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:Label ID="lblMsg" runat="server" CssClass="form-label small"></asp:Label>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:GridView ID="dgrdsearch" CssClass="gridview" runat="server" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left"
                                            AllowPaging="True" OnRowDataBound="RowDataBound" OnPageIndexChanging="dgrdsearch_PageIndexChanging" PageSize="20" DataSourceID="ObjectDataSource1" EnableViewState="false">
                                            <Columns>
                                                <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno"
                                                    DataNavigateUrlFormatString="../UI/TPADetails.aspx?refno={0}" SortExpression="refno" />
                                                <asp:BoundField DataField="pr_name" HeaderText="Patient Name" SortExpression="pr_name" />
                                                <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" SortExpression="HOSPNAME" />
                                                <asp:BoundField DataField="DATETIME" HeaderText="Submitted Time" SortExpression="dateorder" />
                                                <asp:BoundField DataField="PREAUTHSTATUS" HeaderText="Status" SortExpression="PREAUTHSTATUS" />
                                                <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App Amt (INR)" SortExpression="TOTALAPPAMOUNT" />
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="AdvSearchBTN" />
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
                                            <img src="../../../imagesNew/activity.gif" alt="" />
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
</asp:Content>
