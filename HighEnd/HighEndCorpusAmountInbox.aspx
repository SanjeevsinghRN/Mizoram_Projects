<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HighEndCorpusAmountInbox.aspx.cs" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" Inherits="HighEnd_HighEndCorpusAmountInbox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>MSHCS : Claims MIS Reports </title>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
    <script type="text/javascript" language="javascript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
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
      <%--  if (document.getElementById('<%=statusDDL.ClientID%>').value != '0') {
            IsValid = true;
        }--%>

            if (document.getElementById('<%=ddlPackage.ClientID%>').value != 'Select') {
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
    <script type="text/javascript" language="javascript">

        function onUpdating() {

            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            var gridView = $get('<%= this.dgrdsearch.ClientID %>');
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
        <h6>HighEnd Corpus Amount</h6>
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
                                <asp:Label ID="Label4" runat="server" CssClass="form-label small">Package</asp:Label>
                                <asp:DropDownList ID="ddlPackage" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="Label5" runat="server" CssClass="form-label small">Zone</asp:Label>
                                <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3 mt-auto">
                                <asp:ImageButton ID="ImageButton2" OnClientClick="return Validatesearch();" OnClick="ImageButton2_Click" CssClass="mt-auto" runat="server" ImageUrl="../images/search.gif"></asp:ImageButton>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12 text-center">
                                <input id="btnunsubmitted" type="button" value="Unsubmitted" class="btn btn-primary btn-sm" runat="server" onserverclick="btnunsubmitted_ServerClick" />
                                <input id="BTNunprocessed" type="button" class="btn btn-primary btn-sm" value="Unprocessed" runat="server" onserverclick="BTNunprocessed_ServerClick" />
                                <input id="BTNprocessed" type="button" class="btn btn-primary btn-sm" value="Processed" runat="server" onserverclick="BTNprocessed_ServerClick" />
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
                                            CaptionAlign="Left" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging" DataSourceID="ObjectDataSource1"
                                            OnRowDataBound="dgrdsearch_RowDataBound" OnRowCommand="dgrdsearch_RowCommand1" PageSize="10">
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

                                                <asp:HyperLinkField DataTextField="refno" HeaderText="REFNO" DataNavigateUrlFields="REFNO"
                                                    DataNavigateUrlFormatString="HighEndCorpusAmount.aspx?refno={0}" SortExpression="REFNO" />

                                                <asp:BoundField HeaderText="Hospital Name" DataField="HOSPNAME" SortExpression="HOSPITAL_NAME" />
                                                <asp:BoundField HeaderText="Patient Name" DataField="pr_name" SortExpression="PATIENT_NAME" />
                                                <asp:BoundField HeaderText="Package Name" DataField="PACKAGE_PRO" SortExpression="PACKAGE_NAME" />
                                                <asp:BoundField HeaderText="Govt Package Cost" DataField="GOVT_PACKAGE_COST" SortExpression="GOVT_PACKAGE_COST" />
                                                <asp:BoundField HeaderText="Claim status" DataField="CLAIMSTATUS" SortExpression="CLAIM_STATUS" />
                                                <asp:BoundField HeaderText="Claims Head date" DataField="CLAIMSPROCESS_DATE" SortExpression="CLAIMS_HEAD_DATE" />
                                                <asp:BoundField HeaderText="Claims Head Amount" DataField="CLAIMAPPAMOUNT" SortExpression="CLAIMS_HEAD_AMOUNT" />
                                                <asp:BoundField HeaderText="Highend Corpus Status " DataField="CORPUS_RELEASE_STATUS" SortExpression="CORPUS_RELEASE_STATUS" />
                                            </Columns>
                                            <HeaderStyle CssClass="form-label-smallgrid small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="BTNUnProcessed" />
                                        <asp:AsyncPostBackTrigger ControlID="BTNprocessed" />
                                        <asp:AsyncPostBackTrigger ControlID="ImageButton2" />
                                        <asp:AsyncPostBackTrigger ControlID="btnunsubmitted" />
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
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%--<td align="left" class="contentbold">Status</td>
<td align="left" ><asp:DropDownList ID="statusDDL" runat="server" Width="100%" CssClass="content">
           <asp:ListItem>SELECT STATUS</asp:ListItem> 
            <asp:ListItem>PROCESSED</asp:ListItem>  
            <asp:ListItem>UNPROCESSED</asp:ListItem>  
             </asp:DropDownList></td>--%>
    <%--<td style="width:25%;" class="contentbold"></td>
<td style="width:25%;"></td>--%>

    <%--<tr id="downloadexcel" runat="server">
<asp:Button ID="BTNMIS" runat="server" Text="Generate MIS" CssClass="btn btn-primary btn-sm" Width="130px" OnClientClick="return ValidateDate()" OnClick="BTNMIS_Click" /> 
&nbsp; <asp:Button ID="ExcelImageBtn" runat="server" Text="Download MIS" CssClass="btn btn-primary btn-sm" Width="130px"  OnClick="ExcelImageBtn_Click" />  
</tr>--%>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
