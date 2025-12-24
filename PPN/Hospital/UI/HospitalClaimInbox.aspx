<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HospitalClaimInbox.aspx.cs"
    MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" EnableEventValidation="false"
    Inherits="PPN_Hospital_UI_HospitalClaimInbox" Title="MSHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
   <%-- <link rel="stylesheet" href="../../../Content/Custom.css" type="text/css" />
    <link href="../../../CSS_Class_V2/NewUI/quick.css?v1.0.2" rel="stylesheet" />--%>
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
            if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 6) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtname.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (document.getElementById('<%=statusDDL.ClientID%>').value != 'Select Claims Status') {
                IsValid = true;
            }
            if (!IsValid) {
                alert("Please Enter correct value/Minimum 7 characters for search");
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
        <style type="text/css">
        body{
            font-size:14px !important;
        }
        .form-check label {
    padding-left: 7px !important;
    /* font-weight: 500 !important; */
}
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
   <div class="container-fluid" style="background: #fff; margin-top: 45px;">
        <div class="row">
    
<header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px; margin-bottom: 20px;">
    <div class="container-fluid justify-content-center" style="width: 100%;">
        <div class="formheader-mizoram">
            <h3 style="font-weight: 700;color:#8b58c1 !important; ">Claims Inbox</h3>
        </div>
    </div>
</header>

</div>

    <div class="row mt-2">
        <div class="col-md-3">
            <label for="txtRefNo" class="text-secondary text-uppercase fw-semibold label-colour">Ref No.</label>
            <input id="txtRefNo" type="text" runat="server" class="form-control" />
        </div>

        <div class="col-md-3">
            <label for="txtname" class="text-secondary text-uppercase fw-semibold label-colour">Name.</label>
            <input id="txtname" type="text" runat="server" class="form-control" />
            <asp:Label ID="lbltotal" CssClass="content" runat="server" Visible="False"></asp:Label>
        </div>

        <div class="col-md-3">
            <label for="txtUrnNo" class="text-secondary text-uppercase fw-semibold label-colour">Payer/TPA.</label>
            <asp:DropDownList ID="ddltpa" runat="server" CssClass="form-control small" Width="100%"></asp:DropDownList>
        </div>

        <div class="col-md-3">
            <label for="txtCardNo" class="text-secondary text-uppercase fw-semibold label-colour">Status.</label>
            <asp:DropDownList ID="statusDDL" runat="server" CssClass="form-control small" Width="100%"></asp:DropDownList>
        </div>
    </div>

    <div class="row mt-3 text-center">
        <div class="col-12">
            <asp:Button ID="BTNunsub" runat="server" Text="UnSubmitted" CssClass="btn btn-primary btn-sm" OnClick="BTNunsub_Click" />
            <asp:Button ID="BTNsub" runat="server" Text="Submitted" CssClass="btn btn-primary btn-sm" OnClick="BTNsub_Click" />
            <asp:Button ID="BTNUnProcessed" runat="server" Text="UnProcessed" CssClass="btn btn-primary btn-sm" OnClick="BTNUnProcessed_Click" />
            <asp:Button ID="BTNProcessed" runat="server" Text="Processed" CssClass="btn btn-primary btn-sm" OnClick="BTNProcessed_Click" />
            <asp:ImageButton ID="BTNsearch" runat="server" ImageUrl="../../../images/search.gif" CssClass="align-middle" OnClick="BTNsearch_Click" OnClientClick="return Validatesearch();"></asp:ImageButton>
        </div>
    </div>
<div class="table-responsive">
    <div class="row mt-3">
        <div class="col-12">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                    <asp:GridView CssClass="custom-grid display" ID="dgrdsearch" runat="server" Width="100%" DataSourceID="ObjectDataSource1"
                        OnRowDataBound="dgrdsearch_RowDataBound"
                        AutoGenerateColumns="False" AllowSorting="True" AllowPaging="True"
                        OnPageIndexChanging="dgrdsearch_PageIndexChanging1" PageSize="12">
                        <Columns>
                            <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno"
                                DataNavigateUrlFormatString="ClaimsRedirect.aspx?refno={0}" SortExpression="refno" />
                            <asp:BoundField HeaderText="Patient" DataField="pr_name" SortExpression="pr_name" />
                            <asp:BoundField HeaderText="Payer" DataField="pr_tpa" SortExpression="pr_tpa" />
                            <asp:BoundField HeaderText="Submit Time" DataField="CLAIMSUBTIME" SortExpression="dateorder" />
                            <asp:BoundField HeaderText="Process Time" DataField="CLAIMPROTIME" SortExpression="ClaimProcesTime" />
                            <asp:BoundField HeaderText="Claim Status" DataField="CLAIMSTATUS" SortExpression="CLAIMSTATUS" />
                            <asp:BoundField HeaderText="App Amt" DataField="claimappamount" SortExpression="claimappamount" />
                        </Columns>

                        <PagerTemplate>
                            <div class="pager d-flex align-items-center gap-2 small">
                                <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page"
                                    CommandArgument="First" Text="«" CssClass="btn btn-light btn-sm" />
                                <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page"
                                    CommandArgument="Prev" Text="‹" CssClass="btn btn-light btn-sm" />
                                <asp:Label ID="lblPageInfo" runat="server" CssClass="text-secondary text-uppercase fw-semibold label-colour"
                                    Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
                                <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page"
                                    CommandArgument="Next" Text="›" CssClass="btn btn-light btn-sm" />
                                <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page"
                                    CommandArgument="Last" Text="»" CssClass="btn btn-light btn-sm" />
                            </div>
                        </PagerTemplate>

                        <AlternatingRowStyle BackColor="GhostWhite" />
                    </asp:GridView>
                </ContentTemplate>

                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="BTNunsub" />
                    <asp:AsyncPostBackTrigger ControlID="BTNsub" />
                    <asp:AsyncPostBackTrigger ControlID="BTNUnProcessed" />
                    <asp:AsyncPostBackTrigger ControlID="BTNSearch" />
                    <asp:AsyncPostBackTrigger ControlID="BTNProcessed" />
                </Triggers>
            </asp:UpdatePanel>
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

    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
        <div class="container">
            <div class="header">Loading...</div>
            <div class="body">
                <img src="../../../imagesNew/activity.gif" alt="" />
            </div>
        </div>
    </asp:Panel>
</div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>