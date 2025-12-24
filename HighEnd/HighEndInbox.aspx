<%@ Page Title="" Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="HighEndInbox.aspx.cs" Inherits="HighEnd_HighEndInbox" %>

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
        function onUpdating() {
            debugger;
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
            if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtname.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtCardNo.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (document.getElementById('<%=ddltpa.ClientID%>').value != '  All ') {
                IsValid = true;
            }
            if (document.getElementById('<%=statusDDL.ClientID%>').value != '0') {
                IsValid = true;
            }
            if (!IsValid) {
                alert("Please Enter correct value for search");
            }

            if (IsValid && document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRefNo.ClientID%>").value, "RefNo");
            }
            if (IsValid && document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Name");
            }
            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
            }
            if (IsValid && document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Card No");
            }
            return IsValid;
        }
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
        <h6>HighEnd Inbox</h6>
    </div>
    <div class="container-fluid" style="min-height: 400px;">
        <div id="accordion1">
            <div class="card">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse1">Detail</a>
                </div>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body" id="TR_RefNo" runat="server">
                        <div class="row">
                            <div class="col-sm-3">
                                <asp:Label ID="Label3" runat="server" CssClass="form-label small">Ref No.</asp:Label>
                                <input id="txtRefNo" type="text" runat="server" class="form-control small" maxlength="100" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="LblSearchH" runat="server" CssClass="form-label small">Name</asp:Label>
                                <input id="txtname" type="text" runat="server" class="form-control small" maxlength="30" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="Label1" runat="server" CssClass="form-label small">URN No.</asp:Label>
                                <input id="txtUrnNo" type="text" runat="server" class="form-control small" maxlength="100" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="Label2" runat="server" CssClass="form-label small">Card No.</asp:Label>
                                <input id="txtCardNo" type="text" runat="server" class="form-control small" maxlength="100" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <asp:Label ID="lblProvider" runat="server" CssClass="form-label small">Payer/Hospital</asp:Label>
                                <asp:DropDownList ID="ddltpa" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="Label4" runat="server" CssClass="form-label small">Status</asp:Label>
                                <asp:DropDownList ID="statusDDL" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="Label5" runat="server" CssClass="form-label small">Zone</asp:Label>
                                <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3 mt-auto">
                                <asp:ImageButton ID="ImageButton2" OnClientClick="return Validatesearch();" OnClick="btnsearch_ServerClick" runat="server" ImageUrl="../images/search.gif"></asp:ImageButton>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12 text-center">
                                <input id="BTNunprocessed" type="button" class="btn btn-primary btn-sm" value="Unprocessed" runat="server" onserverclick="BTNunprocessed_ServerClick" />
                                <input id="BTNprocessed" type="button" class="btn btn-primary btn-sm" value="Processed" runat="server" onserverclick="BTNprocessed_ServerClick" />
                                <input id="btnall" type="button" value="All Transactions" class="btn btn-primary btn-sm" runat="server" onserverclick="btnall_ServerClick" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        <asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:GridView CssClass="gridView" ID="dgrdsearch" runat="server"
                                            AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                            CaptionAlign="Left" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging" DataSourceID="ObjectDataSource1" OnRowDataBound="dgrdsearch_RowDataBound" OnRowCommand="dgrdsearch_OnRowCommand" PageSize="10" DataKeyNames="refno">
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

                                                <asp:HyperLinkField DataTextField="REFNO" HeaderText="REFNO" DataNavigateUrlFields="REFNO"
                                                    DataNavigateUrlFormatString="HighEndReq.aspx?refno={0}" SortExpression="REFNO" />
                                                <asp:BoundField HeaderText="Urn" DataField="PR_TPAID" SortExpression="PR_TPAID"></asp:BoundField>
                                                <asp:BoundField HeaderText="Patient" DataField="PATIENT_NAME" SortExpression="PATIENT_NAME" />
                                                <asp:BoundField HeaderText="Zone" DataField="PAYER_ZONE" SortExpression="PAYER_ZONE" />
                                                <asp:BoundField HeaderText="Hospital" DataField="HOSPNAME" SortExpression="HOSPNAME" />
                                                <asp:BoundField HeaderText="Committee Meeting Date" DataField="COMMITTEE_MEETING_DATE1" SortExpression="COMMITTEE_MEETING_DATE"></asp:BoundField>
                                                <asp:BoundField HeaderText="Last Submit Date" DataField="LAST_SUBMITTED_DATE" SortExpression="LAST_SUBMITTED_DATE"></asp:BoundField>
                                                <asp:BoundField HeaderText="Processed Date" DataField="LAST_PROCESSED_DATE" SortExpression="PROCESSED_DATE"></asp:BoundField>
                                                <asp:BoundField HeaderText="Request" DataField="TPA_REQUEST" SortExpression="TPA_REQUEST"></asp:BoundField>
                                                <asp:BoundField HeaderText="Response" DataField="TPA_RESPONSE" SortExpression="TPA_RESPONSE"></asp:BoundField>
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
                                        <asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
                                        <asp:AsyncPostBackTrigger ControlID="statusDDL" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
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
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
