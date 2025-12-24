<%@ Page Title="" Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="CommitteeMeeting.aspx.cs" Inherits="HighEnd_CommitteeMeeting" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>MSHCS : HighEnd</title>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
    <script type="text/javascript" language="javascript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript">
        $(function () {
            $(".date_format").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                yearRange: "-100:+1"
            });
        });
    </script>

    <script type="text/javascript" language="javascript">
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
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = 'none';
        }
        function onLoading() {
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlLoad, x, y);
        }
        function onLoaded() {
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = 'none';
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>

    <script language="javascript" type="text/javascript">
        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }

        function InIEvent() {
            $(".date_format").bind("keydown", function (e) {
                if (e.keyCode == 46) {
                    return true;
                }
                else {
                    return false;
                }
            });

        }
        $(document).ready(InIEvent);
    </script>


    <script language="javascript" type="text/javascript">
        function FinalValidation() {
            var dt = document.getElementById('<%=txtDate.ClientID %>');
            if (dt.value.length != 10) {
                alert("Enter Committee Meeting Date");
                dt.focus();
                return false;
            }

            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }
            }

            if (document.getElementById('<%=txtHeldAt.ClientID %>').value.length < 3) {
                alert("Please Enter Committee Meeting Held At");
                document.getElementById('<%=txtHeldAt.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=txtHeldAt.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtHeldAt.ClientID%>").value, "Committee Meeting Held At")) {
                    return false;
                }
            }


            var flag = false;
            var gridView = document.getElementById("<%=GVDisease.ClientID %>");
            var rows = gridView.getElementsByTagName("tr")
            var donorFlag = true;
            for (var i = 1; i < rows.length; i++) {
                var chkAvail = GetChildControl(rows[i], "checkAvailable");
                if (chkAvail.checked == true) {
                    flag = true;
                    break;
                }
            }
            if (flag == false) {
                alert('Please Select Minimum One Procedure');
                return false;
            }

            return true;
        }

        function GetChildControl(element, id) {
            var child_elements = element.getElementsByTagName("*");
            for (var i = 0; i < child_elements.length; i++) {
                if (child_elements[i].id.indexOf(id) != -1) {
                    return child_elements[i];
                }
            }
        }
    </script>
    <script type="text/javascript" language="javascript" id="cal0x">
        document.write(getCalendarStyles());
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
            if (id == 'Div1' || id == 'anchor2x')
                document.getElementById('Div1').style.display = 'block';
            else
                document.getElementById('Div1').style.display = 'none';
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <script type="text/javascript">
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
        </script>
        <asp:Panel ID="pnlLoad" runat="server" Style="display: none;">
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
        <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
            <div class="modal-fullscreen">
                <div class="d-flex justify-content-center align-items-center vh-100">
                    <div class="container-wrapper">
                        <div class="body">
                            <span style="color: white;">Saving...</span>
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
            <h6>Highend Committee Metting</h6>
        </div>
        <div class="container-fluid" style="min-height: 400px;">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Detail</a>
                        <asp:HyperLink ID="HyperLinkHOME" runat="server" Width="210px" Text="HOME" NavigateUrl="CommitteeMeetingInbox.aspx" Visible="false"></asp:HyperLink>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body" id="TR_RefNo" runat="server">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label ID="lblHospital" runat="server" Text="Payer" CssClass="form-label small" /><sup>*</sup>
                                    <asp:TextBox ID="TxtHospital" runat="server" CssClass="form-control small" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Committee Meeting Date</label><sup>*</sup>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtDate" CssClass="form-control small" runat="server" MaxLength="10" AutoPostBack="true" OnTextChanged="CalculateSchemeCount_TextChanged" />
                                        <a id="anchor2x" onclick="cal0x.select(document.getElementById('<%=txtDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                    <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -110px;"></div>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Committee Meeting Held At</label><sup>*</sup>
                                    <asp:TextBox ID="txtHeldAt" runat="server" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 mt-auto">
                                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveYes_Click" OnClientClick="return FinalValidation();" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:GridView CssClass="gridView" ID="GVDisease" runat="server" Width="100%"
                                                AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                                CaptionAlign="Left" AllowPaging="false" DataKeyNames="ProcedureName" OnRowDataBound="GVDisease_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Available" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="checkAvailable" runat="server" Checked="true" EnableViewState="true" ToolTip='<%# Eval("AVAILABLE") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="ProcedureName" HeaderText="Procedure Name"></asp:BoundField>

                                                    <asp:TemplateField HeaderText="Consultant 1" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblConsultant1" runat="server" Text='<%# Eval("Consultant1") %>' Visible="false" />
                                                            <asp:DropDownList ID="ddlConsultant1" runat="server" CssClass="form-select small" MaxLength="500" AppendDataBoundItems="true">
                                                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Consultant 2" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblConsultant2" runat="server" Text='<%# Eval("Consultant2") %>' Visible="false" />
                                                            <asp:DropDownList ID="ddlConsultant2" runat="server" CssClass="form-select small" MaxLength="500" AppendDataBoundItems="true">
                                                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Consultant 3" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblConsultant3" runat="server" Text='<%# Eval("Consultant3") %>' Visible="false" />
                                                            <asp:DropDownList ID="ddlConsultant3" runat="server" CssClass="form-select small" MaxLength="500" AppendDataBoundItems="true">
                                                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Consultant 4" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblConsultant4" runat="server" Text='<%# Eval("Consultant4") %>' Visible="false" />
                                                            <asp:DropDownList ID="ddlConsultant4" runat="server" CssClass="form-select small" MaxLength="500" AppendDataBoundItems="true">
                                                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Consultant 5" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblConsultant5" runat="server" Text='<%# Eval("Consultant5") %>' Visible="false" />
                                                            <asp:DropDownList ID="ddlConsultant5" runat="server" CssClass="form-select small" MaxLength="500" AppendDataBoundItems="true">
                                                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Consultant 6" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblConsultant6" runat="server" Text='<%# Eval("Consultant6") %>' Visible="false" />
                                                            <asp:DropDownList ID="ddlConsultant6" runat="server" CssClass="form-select small" MaxLength="500" AppendDataBoundItems="true">
                                                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="btnSubmit" />
                                            <asp:AsyncPostBackTrigger ControlID="txtDate" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel1">
            <Animations>
<OnUpdating>
<Parallel duration="0"> 
<ScriptAction Script="onLoading();" /> 
</Parallel>
</OnUpdating>
<OnUpdated>
<Parallel duration="0">
<ScriptAction Script="onLoaded();" /> 
</Parallel> 
</OnUpdated>
            </Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>


        <asp:UpdatePanel ID="UpdatePanelMessage" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
                <asp:AsyncPostBackTrigger ControlID="txtDate" />
            </Triggers>
        </asp:UpdatePanel>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanelMessage">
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
