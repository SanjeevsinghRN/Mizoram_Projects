<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true"
    CodeFile="OP_AdvancedSearch.aspx.cs" Inherits="OP_PPN_OP_AdvancedSearch" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>remedinet.com:   Advanced Search</title>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" language="JavaScript" id="Script1">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
        //var cal2x = new CalendarPopup("testdiv2");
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
        function ValidateDate() {
            var IsValid = true;
            if (IsValid && ((document.getElementById('<%=TxtPname.ClientID%>').value.length < 3) && (document.getElementById('<%=RefNoTB.ClientID%>').value.length < 3))) {
                alert("Please Enter Patient Name or Ref Id");
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtPname.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPname.ClientID%>").value, "Patient Name");
            }
            if (IsValid && document.getElementById('<%=RefNoTB.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=RefNoTB.ClientID%>").value, "Ref Id");
            }
            if (!IsValid) {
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

        function date1() {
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
        }
    </script>
    <script type="text/javascript" language="javascript">

        function SetContextKey(flag) {
            var entitytype = document.getElementById('<%=HidEntityType.ClientID %>').value;
            if (entitytype == 'T') {
                var a = document.getElementById('<%=TpaDDL.ClientID %>').value;
                a = 'T|' + a;
                if ($find('PackageBehavior1')) {
                    $find('PackageBehavior1').set_contextKey(a);
                }
                if (flag == 'onchange') {
                    document.getElementById('<%=TxtPackage.ClientID %>').value = "";
                }
            }
            else {
                var a = document.getElementById('<%=TpaDDL.ClientID %>').value;
                a = 'D|' + a;
                if ($find('PackageBehavior1')) {
                    $find('PackageBehavior1').set_contextKey(a);
                }
                if (flag == 'onchange') {
                    document.getElementById('<%=TxtPackage.ClientID %>').value = "";
                }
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
    <script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>
    <script type="text/javascript">
        if (document.layers) {
            //Capture the MouseDown event.
            document.captureEvents(Event.MOUSEDOWN);

            //Disable the OnMouseDown event handler.
            document.onmousedown = function () {
                return false;
            };
        }
        else {
            //Disable the OnMouseUp event handler.
            document.onmouseup = function (e) {
                if (e != null && e.type == "mouseup") {
                    //Check the Mouse Button which is clicked.
                    if (e.which == 2 || e.which == 3) {
                        //If the Button is middle or right then disable.
                        return false;
                    }
                }
            };
        }

        //Disable the Context Menu event.
        document.oncontextmenu = function () {
            return false;
        };
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <div class="form-header" id="myHeader">
            <h6>Advanced Search</h6>
        </div>
        <div class="container-fluid">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1"></a>
                        <input type="hidden" id="hospcodetxt" runat="server" />
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label3" runat="server">Patient Name</asp:Label>
                                    <asp:TextBox ID="TxtPname" CssClass="form-control small" runat="server" MaxLength="30"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="lblEntityTypeLabel" runat="server" Text="Payer/TPA"></asp:Label>
                                    <asp:DropDownList ID="TpaDDL" CssClass="form-select small" runat="server"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label1" runat="server">Ref Id</asp:Label>
                                    <asp:TextBox ID="RefNoTB" runat="server" CssClass="form-control small" MaxLength="20"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label2" runat="server">Status</asp:Label>
                                    <asp:DropDownList ID="statusDDL" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label4" runat="server">Request type</asp:Label>
                                    <asp:DropDownList ID="RequestTypeDDL" runat="server" CssClass="form-select small">
                                        <asp:ListItem Value="PreAuth">PreAuth</asp:ListItem>
                                        <asp:ListItem Value="Claims">Claims</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label5" runat="server">Type of Procedure/Surgery</asp:Label>
                                    <asp:TextBox ID="TxtPackage" CssClass="form-control small" runat="server"></asp:TextBox>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                    <%--<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../PPN/TPA/UI/AdvancePackageSearch.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>--%>
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../OP_PPN/OP_AdvancePackageSearch.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="HidPkg" />
                                    <input type="hidden" runat="server" id="HidEntityType" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label6" runat="server">Duration: From</asp:Label>
                                    <div class="input-group">
                                        <input id="txtFromDate" class="form-control small" runat="server" type="text" maxlength="10" readonly="readonly" enableviewstate="true" />
                                        <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>                                        
                                    </div>
                                    <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-top:-110px;"></div>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label7" runat="server">To</asp:Label>
                                    <div class="input-group">
                                        <input id="txtToDate" class="form-control small" runat="server" type="text" onchange='date1()' enableviewstate="true" readonly="readonly" maxlength="10" />
                                        <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                        <%--<div id="testdiv2" style="visibility: hidden; position: absolute; background-color: #f8f8ff" />--%>
                                    </div>
                                </div>
                            </div>
                            <div class="row"><br /></div>
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="AdvSearchBTN" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="AdvSearchBTN_Click" OnClientClick="return ValidateDate()" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label ID="msgLB" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:Label ID="message" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                            <asp:GridView CssClass="gridView" ID="dgrdsearch" runat="server" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="HID"
                                                AllowPaging="True" OnRowDataBound="RowDataBound" OnPageIndexChanging="dgrdsearch_PageIndexChanging" PageSize="20">
                                                <Columns>
                                                    <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID"
                                                        SortExpression="refno" />
                                                    <asp:BoundField HeaderText="Patient Name" DataField="pr_name" SortExpression="pr_name" />
                                                    <asp:BoundField HeaderText="Payer/TPA" DataField="tpaname" SortExpression="tpaname" />
                                                    <asp:BoundField HeaderText="DC Name" DataField="DCNAME" SortExpression="DCNAME" />
                                                    <asp:BoundField HeaderText="Process Time" DataField="AUTHORIZEDTIME" SortExpression="AUTHORIZEDTIME" />
                                                    <asp:BoundField HeaderText="Status" DataField="PREAUTHSTATUS" SortExpression="PREAUTHSTATUS" />
                                                    <asp:BoundField HeaderText="App Amount" DataField="TOTALAPPAMOUNT" SortExpression="TOTALAPPAMOUNT" />
                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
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
<%-- place the update progress div over the gridview control --%>
<ScriptAction Script="onUpdating();" /> 
</Parallel>
</OnUpdating>
<OnUpdated>
<Parallel duration="0">
<%--find the update progress div and place it over the gridview control--%>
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
