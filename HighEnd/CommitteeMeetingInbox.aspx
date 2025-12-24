<%@ Page Title="" Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="CommitteeMeetingInbox.aspx.cs" Inherits="HighEnd_CommitteeMeetingInbox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>MSHCS : HighEnd</title>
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
                yearRange: "-100:+0"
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
        }
        function Validatesearch() {
            var IsValid = false;

            if (document.getElementById('<%=ddlPackage.ClientID%>').value != 'Select') {
                IsValid = true;
            }
            if (document.getElementById('<%=txtMeetingHeldAt.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtDate.ClientID%>').value.length == 10) {
                IsValid = true;
            }

            if (!IsValid) {
                alert("Please Enter correct value for search");
            }

            var dt = document.getElementById('<%=txtDate.ClientID %>');
            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    IsValid = false;
                }
            }

            if (IsValid && document.getElementById('<%=txtMeetingHeldAt.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtMeetingHeldAt.ClientID%>").value, "Committee Meeting Held At");
            }

            return IsValid;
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
        <h6>HighEnd Committee Meeting Inbox</h6>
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
                                <asp:Label ID="Label3" runat="server" CssClass="form-label small">Package</asp:Label>
                                <asp:DropDownList ID="ddlPackage" runat="server" CssClass="form-select small" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="Label1" runat="server" CssClass="form-label small">Committee Meeting Date</asp:Label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtDate" CssClass="form-control small" runat="server" MaxLength="10" />
                                    <a id="anchor2x" onclick="cal0x.select(document.getElementById('<%=txtDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                        <img alt="" src="../images/calendar.jpg" /></a>
                                </div>
                                <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -110px;"></div>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="Label2" runat="server" CssClass="form-label small">Committee Meeting Held At</asp:Label>
                                <asp:TextBox ID="txtMeetingHeldAt" runat="server" CssClass="form-control small" MaxLength="100" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="LblPayerProvider" runat="server" CssClass="form-label small">Hospital</asp:Label>
                                <asp:DropDownList ID="DdlProvider" runat="server" CssClass="form-select small" AutoPostBack="true" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12 text-center">
                                <asp:ImageButton ID="ImageButton2" OnClientClick="return Validatesearch();" OnClick="btnsearch_ServerClick" runat="server" CssClass="align-middle" ImageUrl="../images/search.gif"></asp:ImageButton>
                                <input id="BTNunprocessed" type="button" class="btn btn-primary btn-sm" value="Unprocessed" runat="server" onserverclick="BTNunprocessed_ServerClick" />
                                <input id="BTNprocessed" type="button" class="btn btn-primary btn-sm" value="Processed" runat="server" onserverclick="BTNprocessed_ServerClick" />
                                <input id="btnall" type="button" value="All Transactions" class="btn btn-primary btn-sm" runat="server" onserverclick="btnall_ServerClick" />
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Label ID="LBLmsg" runat="server" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="message" runat="server" CssClass="form-label small"></asp:Label>
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:GridView CssClass="gridView" ID="dgrdsearch" runat="server" Width="100%"
                                            AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                            CaptionAlign="Left" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging" DataSourceID="ObjectDataSource1" OnRowDataBound="dgrdsearch_RowDataBound" OnRowCommand="dgrdsearch_OnRowCommand" PageSize="10" DataKeyNames="COMMITTEE_MEETING_ID">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        Sr.#
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Lock">
                                                    <ItemTemplate>
                                                        <asp:ImageButton runat="server" ID="ImgLock" />
                                                        <asp:HyperLink NavigateUrl="" ID="HlinkBlock" runat="server" ForeColor="red" Visible="false" Target="_blank"></asp:HyperLink>
                                                        <asp:Button ID="lnkUnLock" Text="UnLock" runat="server" Visible="false" CommandName="UnLock" CssClass="btn btn-primary btn-sm" Width="55px"></asp:Button>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Committee Meeting Date" DataField="COMMITTEE_MEETING_DATE1" SortExpression="COMMITTEE_MEETING_DATE"></asp:BoundField>
                                                <asp:HyperLinkField DataTextField="PROCEDURENAME" HeaderText="Package" DataNavigateUrlFields="COMMITTEE_MEETING_ID"
                                                    DataNavigateUrlFormatString="MeetingApprovePatient.aspx?refno={0}" SortExpression="COMMITTEE_MEETING_DATE1" Target="_blank" />
                                                <asp:BoundField HeaderText="Meeting Held At" DataField="MEETING_HELDAT" SortExpression="MEETING_HELDAT" />
                                                <asp:BoundField HeaderText="Submitted Date" DataField="SUBMITTED_DATE1" SortExpression="SUBMITTED_DATE" />
                                                <asp:BoundField HeaderText="Submitted By" DataField="SUBMITTED_BY" SortExpression="SUBMITTED_BY" />


                                                <asp:HyperLinkField Text="Print" HeaderText="UIIC Letter" DataNavigateUrlFields="COMMITTEE_MEETING_ID"
                                                    DataNavigateUrlFormatString="MeetingApproveUiic.aspx?meetingId={0}" Target="_blank" />

                                                <asp:HyperLinkField Text="Print" HeaderText="Hospital Letter" DataNavigateUrlFields="COMMITTEE_MEETING_ID"
                                                    DataNavigateUrlFormatString="MeetingApproveHospital.aspx?meetingId={0}" Target="_blank" />

                                                <asp:HyperLinkField Text="Print" HeaderText="Patient Letter" DataNavigateUrlFields="COMMITTEE_MEETING_ID"
                                                    DataNavigateUrlFormatString="MeetingApprovePatientView.aspx?meetingId={0}" Target="_blank" />


                                            </Columns>
                                            <HeaderStyle CssClass="form-label-smallgrid small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="BTNUnProcessed" />
                                        <asp:AsyncPostBackTrigger ControlID="BTNprocessed" />
                                        <asp:AsyncPostBackTrigger ControlID="btnall" />
                                        <asp:AsyncPostBackTrigger ControlID="ImageButton2" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <table width="100%" class="content">


        <tr>
            <td colspan="4">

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
            </td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
