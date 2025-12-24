<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master"
    AutoEventWireup="true" CodeFile="PatientDetails.aspx.cs" Inherits="CGHS_PatientDetails" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>MSHCS : PreAuth Request</title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" src="../jquery-1.2.6.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script src="../jquery-1.8.2.js"></script>
    <script src="../mfs100.js"></script>

    <%--Date start--%>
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
    <%--Date end--%>

    <script type="text/javascript" language="javascript" id="Script1">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.showNavigationDropdowns();
        var cal2x = new CalendarPopup("testdiv2");
        cal2x.showNavigationDropdowns();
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
            if (id == 'testdiv2' || id == 'anchor1x')
                document.getElementById('testdiv2').style.display = 'block';
            else
                document.getElementById('testdiv2').style.display = 'none';
        });


        function compareDate(fromDate, toDate) {
            var array1 = fromDate.split("/");
            var array2 = toDate.split("/");

            var month1 = array1[1];
            var day1 = array1[0];
            var year1 = array1[2];
            var month2 = array2[1];
            var day2 = array2[0];
            var year2 = array2[2];
            var flag = false;

            if (parseInt(year1, 10) < parseInt(year2, 10)) {
                return true;
            }
            else if (parseInt(year1, 10) == parseInt(year2, 10)) {
                if (parseInt(month1, 10) < parseInt(month2, 10)) {
                    return true;
                }
                else if (parseInt(month1, 10) == parseInt(month2, 10)) {
                    if (parseInt(day1, 10) <= parseInt(day2, 10)) {
                        return true;
                    }
                    else {
                        flag = true;
                    }
                }
                else {
                    flag = true;





                }
            }
            else {
                flag = true;
            }
            if (flag) {
                return false;
            }

        }

        function FinalValidation() {
            var now = new Date();
            now.setDate(now.getDate() + 1);
            var date2 = now.format("dd/MM/yyyy");
            var IsValid = true;
            var dt = document.getElementById('<%=txtDate.ClientID %>');
            if (IsValid && document.getElementById('<%=txtDate.ClientID %>').value.length != 10) {
                alert("Please Enter the Entry Date");
                dt.focus();
                IsValid = false;
            }
            if (IsValid && (document.getElementById('<%=txtDate.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=txtDate.ClientID%>').value) == false)) {
                document.getElementById("<%=txtDate.ClientID%>").focus();
                IsValid = false;
            }
           <%-- if (IsValid && document.getElementById('<%=txtDate.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtDate.ClientID%>').value, date2)) {
                alert("Entry Date Should Be Less than or equal to Today Date");
                document.getElementById("<%=txtDate.ClientID%>").focus();
                IsValid = false;
            }--%>
            if (IsValid && document.getElementById('<%=txtIPAdmitted.ClientID%>').value.length == 0) {
                alert("Please Enter the No of IP Patients Admitted");
                document.getElementById("<%=txtIPAdmitted.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtIPAdmitted.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtIPAdmitted.ClientID%>").value, "No of IP Patients Admitted");
            }
            if (IsValid && document.getElementById('<%=txtIPDischarged.ClientID%>').value.length == 0) {
                alert("Please Enter the No of IP Patients Discharged");
                document.getElementById("<%=txtIPDischarged.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtIPDischarged.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtIPDischarged.ClientID%>").value, "No of IP Patients Discharged");
            }

            if (IsValid && document.getElementById('<%=txtOPAdmitted.ClientID%>').value.length == 0) {
                alert("Please Enter the No of OP Patients Admitted");
                document.getElementById("<%=txtOPAdmitted.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtOPAdmitted.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtOPAdmitted.ClientID%>").value, "No of OP Patients Admitted");
            }

            if (IsValid && document.getElementById('<%=txtOPDischarged.ClientID%>').value.length == 0) {
                alert("Please Enter the No of OP Patients Discharged");
                document.getElementById("<%=txtOPDischarged.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtOPDischarged.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtOPDischarged.ClientID%>").value, "No of OP Patients Discharged");
            }

            if (!IsValid) {
                return false;
            }
        }
    </script>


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
            <h6>In Out Patient History</h6>
        </div>
        <div class="container-fluid">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">No of Patient Admitted and Discharged for a day</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <table width="100%" style="text-align: left;">
                                        <tr>
                                            <td class="form-control1 ">
                                                <label for="txtRefNo" class="form-label small">Entry Date.<sup style="color:red;">*</sup></label><br />
                                                <div class="input-group-row">
                                                <input id="txtDate" runat="server" style="width: 90%" class="form-control small" type="text" enableviewstate="true" readonly="readonly" maxlength="10" />
                                                <a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                                    <img alt="" src="../images/calendar.jpg" /></a>
                                                    </div>
                                                <div id="testdiv2" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-top:-90px;" ondeactivate='date1()' />
                                            </td>
                                            <td class="form-control1">
                                                <label for="txtname" class="form-label small">TPA/Payer<sup style="color:red;">*</sup>.</label><br />
                                                <asp:DropDownList ID="DdlProvider" CssClass="form-control small" runat="server" Width="98%">
                                                </asp:DropDownList></td>
                                            <td class="form-control1"><label for="txtUrnNo" class="form-label small">No of IP Patients Admitted<sup style="color:red;">*</sup></label><br />
                                                <asp:TextBox ID="txtIPAdmitted" CssClass="form-control small" runat="server" Width="98%" MaxLength="5"></asp:TextBox></td>

                                            <td class="form-control1"><label for="txtCardNo" class="form-label small">No of OP Patients Admitted<sup style="color:red;">*</sup></label><br />
                                                <asp:TextBox ID="txtOPAdmitted" CssClass="form-control small" runat="server" Width="98%" MaxLength="5"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <label for="txtIPDischarged" class="form-label small">No of IP Patients Discharged<sup style="color:red;">*</sup></label><br />
                                                <asp:TextBox ID="txtIPDischarged" runat="server" Style="text-align: end" CssClass="form-control small" Width="98%" MaxLength="5"></asp:TextBox>
                                            </td>
                                            <td>
                                                <label for="txtOPDischarged" class="form-label small">No of OP Patients Discharged<sup style="color:red;">*</sup></label>
                                                <br />
                                                <asp:TextBox ID="txtOPDischarged" runat="server" Style="text-align: start" CssClass="form-control small" Width="98%" MaxLength="5"></asp:TextBox>

                                            </td>
                                            <td colspan="2" class="mt-auto"><br />
                                                <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClientClick="return FinalValidation();" class="btn btn-primary btn-sm" OnClick="btnSubmitClick" />
                        <asp:Button runat="server" ID="btnReset" Text="Reset" class="btn btn-primary btn-sm" OnClick="btnReset_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="4">
                                                 <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                    <br />
                    <br />
                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
                    <asp:GridView ID="dgrdsearch" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CaptionAlign="Left" CssClass="gridView" DataKeyNames="ENTRY_DATE" DataSourceID="ObjectDataSource1" HorizontalAlign="Left" OnPageIndexChanging="dgrdsearch_PageIndexChanging" PageSize="10" Width="100%">
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Sr No.
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:HyperLinkField DataTextField="ENTRY_DATE" HeaderText="Entry Date" SortExpression="ENTRY_DATE" />
                            <asp:HyperLinkField DataTextField="HID" HeaderText="History Id" SortExpression="HID" />
                            <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital Name" SortExpression="HOSPNAME" />
                            <asp:BoundField DataField="IPADMITTED" HeaderText="No of IP Patients Admitted" SortExpression="IPADMITTED" />
                            <asp:BoundField DataField="IPDISCHARGED" HeaderText="No of IP Patients Discharged" SortExpression="IPDISCHARGED" />
                            <asp:BoundField DataField="OPADMITTED" HeaderText="No of OP Patients Admitted" SortExpression="OPADMITTED" />
                            <asp:BoundField DataField="OPDISCHARGED" HeaderText="No of OP Patients Discharged" SortExpression="OPDISCHARGED" />
                            <asp:BoundField DataField="SUBMIT_BY" HeaderText="Submitted by" SortExpression="SUBMIT_BY" />
                            <asp:BoundField DataField="SUBMIT_DATE" HeaderText="Submitted Date" SortExpression="aging" />
                        </Columns>
                        <HeaderStyle CssClass="form-label small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                    </asp:GridView>
                    <br />
                    <br />
                    <asp:Label ID="lblMessagedays" runat="server" CssClass="bluecontentbold"></asp:Label>
                    <br />
                </ContentTemplate>
                <Triggers>
                    <%--<asp:asyncPostBackTrigger ControlID="DdlProvider" /> --%>
                    <asp:PostBackTrigger ControlID="btnSubmit" />

                </Triggers>
            </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="container-fluid">
           
            <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel5">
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
                    <div class="header">Saving...</div>
                    <div class="body">
                        <img src="../imagesNew/activity.gif" alt="" />
                    </div>
                </div>
            </asp:Panel>
        </div>
    </body>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">&nbsp;<br /><br /><br /></div>
</asp:Content>
