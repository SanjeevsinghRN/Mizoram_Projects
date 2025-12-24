<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TPAClaimInbox.aspx.cs" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" EnableEventValidation="false"
    Inherits="PPN_Hospital_UI_HospitalClaimInbox" Title="MSHCS" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="ClaimsInbox" runat="server">
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
    <script type="text/javascript" src="../../../dhtmlwindow/dhtmlwindow.js"></script>
    <script type="text/javascript" language="javascript">
        function HospSelected1(source, eventArgs) {
            document.getElementById('<%=TxtHospCode1.ClientID%>').value = eventArgs.get_value();
        }
        function ClearHospCode1(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            if (keyCode != 13) {
                document.getElementById('<%=TxtHospCode1.ClientID%>').value = "";
            }
        }
        function SetMasterContextKey(flag) {
            var a = document.getElementById('<%=Hidentitycode.ClientID %>').value;
            var b = document.getElementById('<%=HidEntitytype.ClientID %>').value;

            var c = a + '-' + b + '-dashboard';
            if ($find('ACBHospName')) {
                $find('ACBHospName').set_contextKey(c);
            }

        }
        function HospAutoSelected(source, eventArgs) {
            var rates = eventArgs.get_value();

            if (rates.length >= 1) {
                document.getElementById('<%=TxtHospCode1.ClientID %>').value = rates;
                if (rates.length > 3) {
                    isvalid = true;
                }
                else {
                    document.getElementById('<%=ddltpa.ClientID %>').value = "";
                }
            }

        //document.getElementById('<%=TxtHospCode1.ClientID%>').value = eventArgs.get_value();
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
            if (document.getElementById('<%=ddltpa.ClientID%>').value != 'All') {
                IsValid = true;
            }
            if (document.getElementById('<%=statusDDL.ClientID%>').value != 'Select Claims Status') {
                IsValid = true;
            }
            if (document.getElementById('<%=DdlPkgCategory.ClientID%>').value != '0') {
                IsValid = true;
            }
            if (document.getElementById('<%=Ddlpkgsubcategory.ClientID%>').value != '0') {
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

        function loadRevertClaimsStatus(reqtype, refno, Patientname) {
            dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/ClaimsRevert.aspx?reqtype=" + reqtype + "&refno=" + refno + "&Patientname=" + Patientname + "", "Revert Claims Status", "width=890px,height=350px,resize=1,scrolling=1,center=1", "recal")
        }

    </script>
    <div class="form-header" id="myHeader">
        <h6>Claims Inbox</h6>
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
                                <input id="txtRefNo" placeholder="Refno" type="text" class="form-control small" runat="server" maxlength="100" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="Label1" runat="server">Name</asp:Label>
                                <input class="form-control small" id="txtname" placeholder="Name" type="text" runat="server" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="Label2" runat="server">URN No.</asp:Label>
                                <input id="txtUrnNo" placeholder="URN" type="text" class="form-control small" runat="server" maxlength="100" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="Label4" runat="server">Card No.</asp:Label>
                                <input id="txtCardNo" placeholder="Card No" class="form-control small" type="text" runat="server" maxlength="100" />
                            </div>
                        </div>
                        <%--<div class="row">
<td style="width:25%;" class="form-label_new" ><asp:Label CssClass="form-label small" ID="Label5" runat="server" >Hospital</asp:Label></div>
<td style="width:25%;"><asp:DropDownList ID="ddltpa" runat="server" CssClass="content" ></asp:DropDownList></div>
<td class="form-label_new" style="width:25%;"><asp:Label CssClass="form-label small" ID="LabelPkgCategory" runat="server">Package Category</asp:Label></div>
<td style="width:25%;"><asp:DropDownList ID="DdlPkgCategory" runat="server" CssClass="content" ></asp:DropDownList></div>
</div>--%>
                        <div class="row">
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="Label5" runat="server">Hospital</asp:Label>
                                <asp:TextBox ID="ddltpa" placeholder="Hosp. Name" CssClass="form-control small" runat="server" MaxLength="200"></asp:TextBox>
                                <ajaxToolkit:AutoCompleteExtender ID="ACEHospName" BehaviorID="ACBHospName" runat="server" UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetTpaAffHospitallist" ServicePath="../../HospitalAuto_Tpa.asmx" TargetControlID="ddltpa" OnClientItemSelected="HospAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                <%--<ajaxToolkit:TextBoxWatermarkExtender ID="TWEHospName" runat="server" TargetControlID="ddltpa" WatermarkText="Enter Hospital" WatermarkCssClass="watermarked" />--%>
                                <input type="hidden" runat="server" id="TxtHospCode1" />
                                <input type="hidden" runat="server" id="Hidentitycode" />
                                <input type="hidden" runat="server" id="HidEntitytype" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LabelPkgCategory" runat="server">Package Category</asp:Label>
                                <asp:DropDownList ID="DdlPkgCategory" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="Label6" runat="server">Status</asp:Label>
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
                                <asp:DropDownList ID="Ddlpkgsubcategory" runat="server" CssClass="form-select small" Visible="false"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Zone</label>
                                <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small" AutoPostBack="True" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-9 mt-auto">
                                <asp:ImageButton ID="BTNsearch" runat="server" ImageUrl="../../../images/search.gif" OnClientClick="return Validatesearch();" OnClick="BTNsearch_Click1" ImageAlign="AbsMiddle"></asp:ImageButton>
                                <asp:Button ID="BTNsub" runat="server" Text="Submitted" CssClass="btn btn-primary btn-sm" OnClick="BTNsub_Click" Visible="false" />
                                <asp:Button ID="BTNUnProcessed" runat="server" Text="UnProcessed" CssClass="btn btn-primary btn-sm" OnClick="BTNUnProcessed_Click" />
                                <asp:Button ID="BTNProcessed" runat="server" Text="Processed" CssClass="btn btn-primary btn-sm" OnClick="BTNProcessed_Click" />
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Label CssClass="form-label small" ID="message" runat="server"></asp:Label>
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:GridView CssClass="gridView" ID="dgrdsearch" runat="server" DataSourceID="ObjectDataSource1"
                                            AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left"
                                            AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging1" PageSize="20" OnRowDataBound="dgrdsearch_RowDataBound" OnRowCommand="dgrdsearch_OnRowCommand" DataKeyNames="refno">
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
                                                        <asp:Image runat="server" ID="ImgLock" />
                                                        <asp:HyperLink NavigateUrl="" ID="HlinkBlock" runat="server" ForeColor="red" Visible="false" Target="_blank"></asp:HyperLink>
                                                        <asp:Button ID="lnkUnLock" Text="UnLock" runat="server" Visible="false" CommandName="UnLock" CssClass="btn btn-primary btn-sm" Width="55px"></asp:Button>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>

                                                <%--Karthick changed on flagging start 21-04-2014--%>
                                                <asp:TemplateField HeaderText="Msg" Visible="true">
                                                    <ItemTemplate>

                                                        <asp:ImageButton runat="server" ID="imgbtn_msg" ImageUrl="~/images/blank.png" CommandName="" CommandArgument="" />
                                                        <asp:ImageButton runat="server" ID="imgbtn_msgU" ImageUrl="~/images/blank.png" CommandName="" CommandArgument="" />
                                                        <asp:ImageButton runat="server" ID="imgbtn_msgD" ImageUrl="~/images/blank.png" CommandName="" CommandArgument="" />
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <%--Karthick changed on flagging end 21-04-2014--%>
                                                <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno" DataNavigateUrlFormatString="~/CGHS/ClaimTPA.aspx?refno={0}" SortExpression="refno" />
                                                <asp:BoundField HeaderText="Patient Name" DataField="pr_name" SortExpression="pr_name">
                                                    <ItemStyle Width="120px" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Card No" DataField="pr_polno" SortExpression="pr_polno" />
                                                <asp:BoundField HeaderText="Zone" DataField="tpazone" SortExpression="tpazone" />
                                                <asp:BoundField HeaderText="Hospital" DataField="hospname" SortExpression="hospname">
                                                    <ItemStyle Width="130px" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Submit Time" DataField="CLAIMSUBMIT_DATE" SortExpression="CLAIMSUBTIME"></asp:BoundField>
                                                <asp:BoundField HeaderText="Process Time" DataField="CLAIMPROCESS_DATE" SortExpression="CLAIMPROTIME" />
                                                <asp:BoundField HeaderText="Claim Status" DataField="CLAIMSTATUS" SortExpression="CLAIMSTATUS" />
                                                <asp:BoundField HeaderText="App Amt." DataField="claimappamount" SortExpression="claimappamount" />
                                                <asp:TemplateField Visible="false">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="BtnPrint" OnClick="BtnPrint_OnClick" runat="Server" Text="Print" OnDataBinding="BtnPrint_DataBinding">
                                                        </asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Select" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label CssClass="form-label small" ID="lblHid" Text='<%# Eval("HID") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Aging (Days)" DataField="AGING" SortExpression="AGINGSORT"></asp:BoundField>
                                                <asp:BoundField HeaderText="Total Aging (Days)" DataField="TOTAGING" SortExpression="TOTAGINGSORT"></asp:BoundField>
                                                <asp:BoundField HeaderText="Package" DataField="PACKAGE_PRO" SortExpression="PACKAGE_PRO" />
                                                <asp:BoundField HeaderText="Category" DataField="PKG_CATEGORY" SortExpression="PKG_CATEGORY" />
                                                <%--Karthick changed on flagging start 21-04-2014--%>
                                                <asp:BoundField DataField="INT_MSG_STATUS" Visible="False" />
                                                <asp:BoundField DataField="INT_MSG_LASTPOSTEDBY" Visible="False" />
                                                <asp:BoundField DataField="HIST_TABLE_SIZE" Visible="False" />
                                                <asp:TemplateField>
                                                    <HeaderTemplate>Revert</HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="lnkRevert" runat="server" Text="Revert" NavigateUrl="" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="TPA Name" DataField="TPA_NAME" SortExpression="TPA_NAME" />
                                                <%--Karthick changed on flagging end 21-04-2014--%>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="BTNUnProcessed" />
                                        <asp:AsyncPostBackTrigger ControlID="BTNprocessed" />
                                        <asp:AsyncPostBackTrigger ControlID="BTNsub" />
                                        <asp:AsyncPostBackTrigger ControlID="BTNsearch" />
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
