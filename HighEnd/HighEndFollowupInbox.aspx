<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HighEndFollowupInbox.aspx.cs" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" EnableEventValidation="false"
    Inherits="HighEnd_HighEndFollowupInbox" Title="MSHCS" %>

<asp:Content ContentPlaceHolderID="head" ID="ClaimsInbox" runat="server">
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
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
            if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtname.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (!IsValid) {
                alert("Please enter search input with minimum 3 characters.");
            }

            if (IsValid && document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRefNo.ClientID%>").value, "RefNo");
            }
            if (IsValid && document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Name");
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
        <h6>Claims Inbox</h6>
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
                                <asp:Label ID="Label1" runat="server" CssClass="form-label small">Ref No</asp:Label>
                                <input id="txtRefNo" type="text" runat="server" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="Label2" runat="server" CssClass="form-label small">Name</asp:Label>
                                <input id="txtname" type="text" runat="server" class="form-control small" />
                                <asp:Label ID="lbltotal" runat="server" Visible="False"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="lblTpa" runat="server" CssClass="form-label small"></asp:Label>
                                <asp:DropDownList ID="ddltpa" runat="server" class="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3 mt-auto">
                                <asp:ImageButton ID="BTNsearch" runat="server" ImageUrl="../images/search.gif" OnClick="BTNsearch_Click" OnClientClick="return Validatesearch();"></asp:ImageButton>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12 text-center">
                                <asp:Button ID="BTNunsub" runat="server" Text="UnSubmitted" CssClass="btn btn-primary btn-sm" OnClick="BTNunsub_Click" />
                                <asp:Button ID="BTNUnProcessed" runat="server" Text="UnProcessed" CssClass="btn btn-primary btn-sm" OnClick="BTNUnProcessed_Click" />
                                <asp:Button ID="BTNProcessed" runat="server" Text="Processed" CssClass="btn btn-primary btn-sm" OnClick="BTNProcessed_Click" />
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>

                                        <asp:Label ID="message" runat="server" CssClass="form-label small"></asp:Label>
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:GridView CssClass="gridView" ID="dgrdsearch" runat="server" Width="100%" DataSourceID="ObjectDataSource1" OnRowDataBound="dgrdsearch_RowDataBound"
                                            AutoGenerateColumns="False" AllowSorting="True" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging1" PageSize="20">
                                            <Columns>
                                                <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno,tpacode"
                                                    DataNavigateUrlFormatString="HighEndFollowup.aspx?refno={0}&payercode={1}" SortExpression="refno" />
                                                <asp:BoundField HeaderText="Patient" DataField="pr_name" SortExpression="pr_name" />
                                                <asp:BoundField HeaderText="Payer" DataField="pr_tpa" SortExpression="pr_tpa" />
                                                <asp:BoundField HeaderText="Submit Time" DataField="CLAIMSUBTIME" SortExpression="dateorder" />
                                                <asp:BoundField HeaderText="Process Time" DataField="CLAIMPROTIME" SortExpression="ClaimProcesTime" />
                                                <asp:BoundField HeaderText="Status" DataField="CLAIMSTATUS" SortExpression="CLAIMSTATUS" />
                                                <asp:BoundField HeaderText="App Amt" DataField="claimappamount" SortExpression="claimappamount" />
                                            </Columns>
                                            <HeaderStyle CssClass="form-label-smallgrid small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                    </ContentTemplate>

                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="BTNUnProcessed" />
                                        <asp:AsyncPostBackTrigger ControlID="BTNSearch" />
                                        <asp:AsyncPostBackTrigger ControlID="BTNProcessed" />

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
