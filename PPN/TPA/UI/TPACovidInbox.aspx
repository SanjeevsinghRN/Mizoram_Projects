<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TPACovidInbox.aspx.cs" ValidateRequest="false" Inherits="PPN_TPA_UI_TPACovidInbox"
    MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" Title="MSHCS" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="tpainbox" runat="server">
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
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
            if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=ddltpa.ClientID%>').value != '  All ') {
                IsValid = true;
            }
            if (document.getElementById('<%=DdlPkgCategory.ClientID%>').value != '0') {
                IsValid = true;
            }
            if (document.getElementById('<%=statusDDL.ClientID%>').value != 'Select PreAuth Status') {
                IsValid = true;
            }
            if (document.getElementById('<%=Ddlpkgsubcategory.ClientID%>').value != '0') {
                IsValid = true;
            }
            if (!IsValid) {
                IsValid = true;
                //alert("Please Enter correct value for search");
            }

            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0 && document.getElementById('<%=txtUrnNo.ClientID %>').value.length != 22) {
                alert("Please Enter URN (22 digit)");
                IsValid = false;
            }

            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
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
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCardNo.ClientID%>").value, "Card No");
            }

            return IsValid;
        }
    </script>
    <div class="form-header" id="myHeader">
        <h6>PreAuth Inbox</h6>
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
                                <asp:Label CssClass="form-label small" ID="Label3" runat="server">Ref No.</asp:Label>
                                <input id="txtRefNo" class="form-control small" type="text" runat="server" maxlength="100" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblSearchH" runat="server">Name</asp:Label>
                                <input id="txtname" class="form-control small" type="text" runat="server" maxlength="30" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="Label1" runat="server">URN No.</asp:Label>
                                <input id="txtUrnNo" class="form-control small" type="text" runat="server" maxlength="100" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="Label2" runat="server">Card No.</asp:Label>
                                <input id="txtCardNo" class="form-control small" type="text" runat="server" maxlength="100" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Hospital</label>
                                <asp:DropDownList ID="ddltpa" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LabelPkgCategory" runat="server">Package Category</asp:Label>
                                <asp:DropDownList ID="DdlPkgCategory" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Status</label>
                                <asp:DropDownList ID="statusDDL" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">TPA Name</label>
                                <asp:DropDownList ID="ddlTPAName" runat="server" CssClass="form-select small">
                                    <asp:ListItem>-Select-</asp:ListItem>
                                    <asp:ListItem>MDI</asp:ListItem>
                                    <asp:ListItem>VIDAL</asp:ListItem>
                                    <asp:ListItem>MEDIASSIST</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblPkgSubcategory" runat="server" Visible="false">Package Sub-Category</asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:DropDownList ID="Ddlpkgsubcategory" runat="server" CssClass="form-select small" Visible="false"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Zone</label>
                                <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-9 mt-auto">
                                <%--<asp:ImageButton ID="ImageButton3" OnClientClick="return Validatesearch();" OnClick="btnsearch_ServerClick" runat="server" ImageUrl="../../../images/search.gif"></asp:ImageButton>--%>
                                <asp:ImageButton ID="ImageButton2" OnClientClick="return Validatesearch();" OnClick="btnsearch_ServerClick" runat="server" ImageUrl="../../../images/search.gif" ImageAlign="AbsMiddle"></asp:ImageButton>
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
                                        <asp:Label CssClass="form-label small" ID="LBLmsg" runat="server"></asp:Label>
                                        <asp:Label CssClass="form-label small" ID="message" runat="server"></asp:Label>
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:GridView CssClass="gridView" ID="dgrdsearch" runat="server" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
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
                                                <asp:TemplateField HeaderText="Mail" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="" CommandName="" CommandArgument="" />
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <%--Karthick changed on flagging start 15-04-2014--%>
                                                <asp:TemplateField HeaderText="Msg" Visible="true">
                                                    <ItemTemplate>

                                                        <asp:ImageButton runat="server" ID="imgbtn_msg" ImageUrl="~/images/blank.png" CommandName="" CommandArgument="" />
                                                        <asp:ImageButton runat="server" ID="imgbtn_msgU" ImageUrl="~/images/blank.png" CommandName="" CommandArgument="" />
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <%--Karthick changed on flagging end 15-04-2014--%>
                                                <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno"
                                                    DataNavigateUrlFormatString="TPADetails.aspx?refno={0}" SortExpression="refno" />
                                                <asp:BoundField HeaderText="Patient" DataField="pr_name" SortExpression="pr_name" />
                                                <asp:BoundField HeaderText="Zone" DataField="tpazone" SortExpression="tpazone" />
                                                <asp:BoundField HeaderText="Hospital" DataField="hospname" SortExpression="hospname"></asp:BoundField>
                                                <asp:BoundField HeaderText="Submit Time" DataField="Adate" SortExpression="datetime_new" />
                                                <asp:BoundField HeaderText="Process Time" DataField="processtime" SortExpression="AUTHORIZEDTIME_NEW" />
                                                <asp:BoundField HeaderText="Preauth Status" DataField="status" SortExpression="status" ItemStyle-Font-Bold="true" />
                                                <asp:BoundField HeaderText="App Amt." DataField="TOTALAPPAMOUNT" SortExpression="TOTALAPPAMOUNT">
                                                    <ItemStyle ForeColor="Blue" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="mailstatus" Visible="False" />
                                                <asp:BoundField DataField="lastpostedby" Visible="False" />
                                                <asp:BoundField HeaderText="Validation" DataField="VREMARKS" SortExpression="VREMARKS" Visible="false">
                                                    <ItemStyle ForeColor="DarkGreen" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Aging (days hh:mi:ss)" DataField="AGING" SortExpression="AGINGSORT"></asp:BoundField>
                                                <asp:BoundField HeaderText="Total Aging (days hh:mi:ss)" DataField="TOTAGING" SortExpression="TOTAGINGSORT"></asp:BoundField>
                                                <asp:BoundField HeaderText="Corporate" DataField="pr_corp" SortExpression="pr_corp" />
                                                <asp:BoundField HeaderText="Package Name" DataField="PACKAGE_PRO" SortExpression="PACKAGE_PRO" />
                                                <asp:BoundField HeaderText="Package Category" DataField="PKG_CATEGORY" SortExpression="PKG_CATEGORY" />
                                                <asp:TemplateField>
                                                    <HeaderTemplate>HMIS Remarks</HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Image ID="ImgYes" runat="server" />
                                                        <asp:Image ID="imgNo" runat="server" />
                                                        <asp:Image ID="ImgYes1" runat="server" />
                                                        <asp:Image ID="imgNo1" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%--Karthick changed on flagging start 15-04-2014--%>
                                                <asp:BoundField DataField="INT_MSG_STATUS" Visible="False" />
                                                <asp:BoundField DataField="INT_MSG_LASTPOSTEDBY" Visible="False" />
                                                <asp:BoundField DataField="HIST_TABLE_SIZE" Visible="False" />
                                                <asp:BoundField HeaderText="TPA NAME" DataField="tpa_name" SortExpression="tpa_name" />
                                                <%--Karthick changed on flagging end 15-04-2014--%>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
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
