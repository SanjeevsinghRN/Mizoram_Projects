<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="OP_PreAuthInbox_RTPCR.aspx.cs" Inherits="OP_PPN_OP_PreAuthInbox_RTPCR" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <title>remedinet.com: Online Health Insurance Network </title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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

            if (document.getElementById('<%=statusDDL.ClientID%>').value != 'Select PreAuth Status') {
                IsValid = true;
            }

            if (!IsValid) {
                alert("Please Enter correct value for search");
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" id="yahoo-com" class=" yui-skin-sam">
        <div class="form-header" id="myHeader">
            <h6>PreAuth RTPCR Inbox</h6>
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
                                    <input id="txtRefNo" placeholder="Ref No." class="form-control small" type="text" runat="server" maxlength="100" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label1" runat="server">Name</asp:Label>
                                    <input id="Text1" placeholder="Name" class="form-control small" type="text" runat="server" maxlength="30" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label2" runat="server">URN No.</asp:Label>
                                    <input id="txtUrnNo" class="form-control small" placeholder="URN No." type="text" runat="server" maxlength="100" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label4" runat="server">Card No.</asp:Label>
                                    <input id="txtCardNo" placeholder="Card No." type="text" class="form-control small" runat="server" maxlength="100" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label6" runat="server">Ref No.</asp:Label>
                                    <input id="Text2" placeholder="Ref No." class="form-control small" type="text" runat="server" maxlength="100" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label7" runat="server">Name</asp:Label>
                                    <input id="Text3" placeholder="Name" class="form-control small" type="text" runat="server" maxlength="30" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label8" runat="server">URN No.</asp:Label>
                                    <input id="Text4" class="form-control small" placeholder="URN No." type="text" runat="server" maxlength="100" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label9" runat="server">Card No.</asp:Label>
                                    <input id="Text5" placeholder="Card No." type="text" class="form-control small" runat="server" maxlength="100" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="lblType" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddltpa" runat="server" CssClass="form-select small">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label5" runat="server">Status</asp:Label>
                                    <asp:DropDownList ID="statusDDL" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label10" runat="server">TPA Name</asp:Label>
                                    <asp:DropDownList ID="ddlTPAName" runat="server" CssClass="form-select small">
                                        <asp:ListItem>-Select-</asp:ListItem>
                                        <asp:ListItem>MDI</asp:ListItem>
                                        <asp:ListItem>VIDAL</asp:ListItem>
                                        <asp:ListItem>MEDIASSIST</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label13" runat="server">Zone.</asp:Label>
                                    <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small" Width="100%" AutoPostBack="True" Visible="false" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="LblSearchH" runat="server">Name/Ref No./Card No.</asp:Label>
                                    <input id="txtname" type="text" runat="server" maxlength="30" />
                                </div>
                                <div class="col-sm-3"></div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 mt-auto text-center">
                                    <asp:Button ID="BTNunprocessed" runat="server" Text="UnProcessed" CssClass="btn btn-primary btn-sm" OnClick="BTNunprocessed_ServerClick" />
                                    <input class="btn btn-primary btn-sm" id="BTNprocessed" type="button" value="Processed" runat="server" onserverclick="BTNprocessed_ServerClick" />
                                    <input class="btn btn-primary btn-sm" id="btnall" type="button" value="All Transaction" runat="server" onserverclick="btnall_ServerClick" />
                                    <asp:ImageButton ID="ImageButton1" OnClientClick="return Validatesearch();" runat="server" ImageUrl="../images/search.gif" OnClick="ImageButton1_Click" CssClass="serch_img" ImageAlign="AbsMiddle"></asp:ImageButton>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label CssClass="form-label small" ID="LBLmsg" runat="server"></asp:Label>
                                            <%--<asp:Label CssClass="form-label small" ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>--%>
                                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                            <asp:GridView CssClass="gridView-small" ID="dgrdsearch" runat="server" PageSize="10"
                                                AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowDataBound="dgrdsearch_RowDataBound" OnRowCommand="dgrdsearch_OnRowCommand"
                                                OnPageIndexChanging="dgrdsearch_PageIndexChanging" CaptionAlign="Left" AllowPaging="True" DataKeyNames="refno">
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>Sr.#</HeaderTemplate>
                                                        <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Lock">
                                                        <ItemTemplate>
                                                            <asp:ImageButton runat="server" ID="ImgLock" />
                                                            <asp:HyperLink NavigateUrl="" ID="HlinkBlock" runat="server" ForeColor="red" Visible="false" Target="_blank"></asp:HyperLink>
                                                            <asp:Button ID="lnkUnLock" Text="UnLock" runat="server" Visible="false" CommandName="UnLock" CssClass="formbutton" Width="55px"></asp:Button>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Mail">
                                                        <ItemTemplate>
                                                            <asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="" CommandName="" CommandArgument="" />
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <%--Karthick changed on flagging start 23-05-2018--%>
                                                    <asp:TemplateField HeaderText="Msg" Visible="true">
                                                        <ItemTemplate>

                                                            <asp:ImageButton runat="server" ID="imgbtn_msg" ImageUrl="~/images/blank.png" CommandName="" CommandArgument="" />
                                                            <asp:ImageButton runat="server" ID="imgbtn_msgU" ImageUrl="~/images/blank.png" CommandName="" CommandArgument="" />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <%--Karthick changed on flagging end 23-05-2018--%>
                                                    <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno" DataNavigateUrlFormatString="~/OP_PPN/OP_PreAuthProcessView.aspx?refno={0}" SortExpression="refno" />
                                                    <asp:BoundField HeaderText="Patient" DataField="pr_name" SortExpression="pr_name" />
                                                    <asp:BoundField HeaderText="TPA" DataField="tpaname" SortExpression="tpaname" />
                                                    <asp:BoundField HeaderText="Zone" DataField="tpazone" SortExpression="tpazone" />
                                                    <asp:BoundField HeaderText="Process Time" DataField="AUTHORIZEDTIME" SortExpression="dateorder" />
                                                    <asp:BoundField HeaderText="Diagnostic Center" DataField="HOSPNAME" SortExpression="HOSPNAME" />
                                                    <asp:BoundField HeaderText="Card No" DataField="pr_polno" SortExpression="pr_polno" />
                                                    <asp:BoundField HeaderText="Submit Time" DataField="Adate" SortExpression="datetime_new" />
                                                    <asp:BoundField HeaderText="Preauth Status" DataField="status" SortExpression="status" ItemStyle-Font-Bold="true" />
                                                    <%--<asp:BoundField HeaderText="App Amt." DataField="TOTALAPPAMOUNT" SortExpression="TOTALAPPAMOUNT" >
<ItemStyle ForeColor="Blue" />
</asp:BoundField>
<asp:BoundField DataField="mailstatus" Visible="False" />
<asp:BoundField DataField="lastpostedby" Visible="False" />
<asp:BoundField HeaderText="Aging (days hh:mi:ss)"  DataField="AGING" SortExpression="AGING" > 
</asp:BoundField>
<asp:BoundField HeaderText="Total Aging (days hh:mi:ss)"  DataField="TOTAGING" SortExpression="TOTAGING" > 
</asp:BoundField>--%>
                                                    <asp:BoundField HeaderText="App Amt." DataField="TOTALAPPAMOUNT" SortExpression="TOTALAPPAMOUNT" ItemStyle-ForeColor="Blue"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Aging (days hh:mi:ss)" DataField="AGING" SortExpression="AGING"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Total Aging (days hh:mi:ss)" DataField="TOTAGING" SortExpression="TOTAGING"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Package Name" DataField="PACKAGE_PRO" SortExpression="PACKAGE_PRO" />
                                                    <%--Karthick changed on flagging start 23-05-2018--%>
                                                    <asp:BoundField DataField="INT_MSG_STATUS" Visible="False" />
                                                    <asp:BoundField DataField="INT_MSG_LASTPOSTEDBY" Visible="False" />
                                                    <asp:BoundField DataField="HIST_TABLE_SIZE" Visible="False" />
                                                    <%--Karthick changed on flagging end 23-05-2018--%>
                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BTNUnProcessed" />
                                            <asp:AsyncPostBackTrigger ControlID="BTNprocessed" />
                                            <asp:AsyncPostBackTrigger ControlID="btnall" />
                                            <asp:AsyncPostBackTrigger ControlID="ImageButton1" />
                                            <asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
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
