<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" CodeFile="HEM_Registration_Dashboard.aspx.cs" Inherits="HospEmpanel_HEM_Registration_Dashboard"
    MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Entity Empanelment Management</title>
      <script type="text/javascript" src="../js%20files/Common.js"></script>
    <!-- Minimized and fixed CSS/JS imports -->
    <%--<link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/bootstrap.min.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" rel="stylesheet">
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.2.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>--%>
    <%--<script type="text/javascript" src="https://www.google.com/jsapi"></script>--%>
    <%--<script type="text/javascript" src="../js/google_jsapi.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>--%>

    <%--<script src="../jquery-1.8.2.js"></script>
    <script src="../mfs100.js"></script>--%>
    <script type="text/javascript">
        $(document).ready(function () {
            // Ensure the search filter displays properly
            $('.nav-link').on('click', function () {
                const clickedTab = $(this).text().trim();

                if (clickedTab === "Government Public Hospital Registration") {
                    $("#btnAddNewHospital").show();
                    $("#accordion1").show();
                } else if (clickedTab === "MIS") {
                    $("#btnAddNewHospital").hide();
                    $("#accordion1").hide();
                } else {
                    $("#btnAddNewHospital").hide();
                }
            });
        });
        function openHospitalTab() {
            const url = "Stage1.aspx"; // URL for the new tab
            window.open(url, '_blank');
        }

        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 450;
            var y = 500;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

    </script>   
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <div id="form2" runat="server" autocomplete="off">
        <div class="content" style="overflow-x: auto; padding-top: 20px;">
            <!-- Hidden Field for Role -->
            <asp:HiddenField ID="hfUserRole" runat="server" Value='<%= ViewState["UserRole"] != null ? ViewState["UserRole"].ToString() : string.Empty %>' />

            <!-- Navigation Tabs -->
            <ul id="searchtab" runat="server" class="nav nav-tabs small align-content-center" role="tablist">
                <%string role = hfUserRole.Value;%>
                <% if (role == "SHA HCP Verifier")
                    { %>
                <%--<li class="nav-item">
                    <asp:LinkButton ID="btnTabs" runat="server" CssClass="nav-link" OnCommand="TabChanged" CommandArgument="Registration" OnClientClick="hideAddHospitalButton();">Registration</asp:LinkButton>
                </li>
                <li class="nav-item">
                    <asp:HyperLink ID="btnVerification" runat="server" CssClass="nav-link" NavigateUrl="~/HospEmpanel/HEM_Verfication_Dashboard.aspx" onclick="hideAddHospitalButton();">Verification</asp:HyperLink>
                </li>--%>

                <%-- <li class="nav-item">
                                <asp:LinkButton ID="btnGovernment" runat="server" CssClass="nav-link" OnCommand="TabChanged" OnClientClick="setActiveTab(this); handleNavClick(this);" CommandArgument="Government">Government Public Hospital Registration</asp:LinkButton>
                    <%--<a id="anh_searchtab3" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab3" onclick="handleNavClick(this)">Government Public Hospital Registration</a>
                </li>--%>
                <%--<li class="nav-item">
                    <asp:LinkButton ID="btnMIS" runat="server" CssClass="nav-link" OnCommand="TabChanged" OnClientClick="handleNavClick(this);" CommandArgument="MIS">MIS</asp:LinkButton>
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="btnIncentive" runat="server" CssClass="nav-link" OnCommand="TabChanged" OnClientClick="hideAddHospitalButton();" CommandArgument="Incentive">Incentive Scoring</asp:LinkButton>
                </li>--%>
                <% }
                    else if (role == "DVC")
                    { %>
                <li class="nav-item">
                    <a id="a1" runat="server" class="nav-link active" data-bs-toggle="tab" href="#searchtab2">Verification</a>
                </li>
                <% }
                    else if (role == "SVC")
                    { %>
                <li class="nav-item">
                    <a id="a2" runat="server" class="nav-link active" data-bs-toggle="tab" href="#searchtab2">Verification</a>
                </li>
                <li class="nav-item">
                    <asp:HyperLink ID="lnkIncentiveScoring" runat="server" CssClass="nav-link" NavigateUrl="~/HospEmpanel/HEM_Incentive_Scoring_Dashboard.aspx">Incentive Scoring </asp:HyperLink>
                </li>

                <% } %>
            </ul>
            <!-- Search Filter -->
            <asp:UpdatePanel ID="upddata" runat="server">
    <ContentTemplate>
            <asp:Panel ID="pnlSearchFilter" runat="server">
                <div class="card-header">
                    <a>Hospital/Provider Empanelment Request</a>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="txtHospRefNo" class="form-label small">Hospital Ref No</label>
                            <asp:TextBox ID="txtHospRefNo" runat="server" CssClass="form-control medium" placeholder="Enter Hospital Reference Number"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="txtHospname" class="form-label small">Hospital Name</label>
                            <asp:TextBox ID="txtHospname" runat="server" CssClass="form-control medium" placeholder="Enter Hospital Name"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="txtHospCode" class="form-label small">Hospital Code</label>
                            <asp:TextBox ID="txtHospCode" runat="server" CssClass="form-control medium" placeholder="Enter Hospital Code"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="txtEmailName" class="form-label small">Email</label>
                            <asp:TextBox ID="txtEmailName" runat="server" CssClass="form-control medium" placeholder="Enter Email Address"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="txtMobile" class="form-label small">Mobile Number</label>
                            <asp:TextBox ID="txtMobile" runat="server" onkeypress="return HandleNumberInput(event, this, 10);" onkeyup="return HandleNumberInput(event, this, 10);" onpaste="return HandleNumberInput(event, this, 10);" ondrop="return HandleNumberInput(event, this, 10);" MaxLength="10" CssClass="form-control medium" placeholder="Enter Mobile Number"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="lbldistrict" class="form-label small">District</label>
                            <asp:DropDownList ID="Ddl_vDistrict" runat="server" Width="98%" CssClass="form-select small" AutoPostBack="true">
                                <asp:ListItem Text="Select District" Value="" />
                            </asp:DropDownList>
                        </div>
                        <%--<form autocomplete="off">--%>
                            <div class="col-sm-3">
                                <label for="txtHospType" class="form-label small">Hospital Type</label>
                                <asp:TextBox ID="txtHospType" runat="server" CssClass="form-control medium"
                                    placeholder="Enter Hospital Type" AutoCompleteType="Disabled" autocomplete="off">
                                </asp:TextBox>
                            </div>
                        <%--</form>--%>
                        <div class="col-sm-3">
                            <asp:Button ID="BTNSearch" Style="margin-top: 8%" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClientClick="onUpdating(); return Validatesearch();" OnClick="btnsearch_ServerClick" />
                            <asp:Button ID="BTNReset" Style="margin-top: 8%" runat="server" Text="Reset" CssClass="btn btn-primary btn-sm" OnClientClick="onUpdating(); return Validatesearch();" OnClick="btnReset_ServerClick" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3"></div>
                        <!-- Empty column for spacing -->
                        <div class="col-sm-10 d-flex justify-content-center align-items-center">
                            <asp:Button ID="BTNUnProcessed" runat="server" Text="UnProcessed" CssClass="btn btn-primary btn-sm me-3" OnClick="BTNUnProcessed_Click" OnClientClick="onUpdating()" />
                            <asp:Button ID="btnreceived" runat="server" Text="Processed" CssClass="btn btn-primary btn-sm me-3" OnClick="btnreceived_ServerClick" OnClientClick="onUpdating()" />
                            <asp:Button ID="btnall" runat="server" Text="All Transaction" CssClass="btn btn-primary btn-sm me-3" OnClick="btnall_ServerClick" OnClientClick="onUpdating()" />

                            <%-- <input class="btn btn-primary btn-sm me-3" id="btnreceived" type="submit" value="Processed" runat="server" onserverclick="btnreceived_ServerClick" OnClientClick="onUpdating()" />
                            <input class="btn btn-primary btn-sm me-3" id="btnall" type="submit" value="All Transaction" runat="server" onserverclick="btnall_ServerClick" OnClientClick="onUpdating()" />--%>
                        </div>
                    </div>


                    <!-- GridView For Showing The Details -->
                    <div class="row">
                       <div class="col-sm-12">
                        <asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold" Visible="false"></asp:Label>
                        <asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
                        <asp:GridView ID="dgrdsearch" runat="server" CssClass="custom-grid display" Width="100%" PageSize="8" OnRowDataBound="dgrdsearch_RowDataBound" OnPageIndexChanging="dgrdsearch_PageIndexChanging" AllowPaging="True" CaptionAlign="Left" HorizontalAlign="Left" AllowSorting="True" AutoGenerateColumns="False" OnPageIndexChanged="dgrdsearch_PageIndexChanged" RowStyle-HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite">
                            <Columns>
                                <asp:TemplateField HeaderText="SL No">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:HyperLinkField HeaderText="Hospital Ref No" DataTextField="REFNO" DataNavigateUrlFields="REFNO" DataNavigateUrlFormatString="~/HospEmpanel/HEM_RegistrationDetails.aspx?refno={0}" />
                                <asp:BoundField HeaderText="HID" DataField="HID" Visible="false" />
                                <asp:BoundField HeaderText="Hospital Code" DataField="PAYER_CODE" />
                                <asp:BoundField HeaderText="Hospital Name" DataField="PROVIDER_ENTITY_NAME" />
                                <asp:BoundField HeaderText="Hospital Type" DataField="PROVIDER_OWNERSHIP" />
                                <asp:BoundField HeaderText="Email" DataField="Email" />
                                <asp:BoundField HeaderText="Phone Number" DataField="MD_MOBILE" />
                                <asp:BoundField HeaderText="Status" DataField="CURRENT_STATUS" />
                            </Columns>
                            <PagerTemplate>
                                <div class="pager">
                                    <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page" class="form-label small" CommandArgument="First" Text="«" Font-Bold="true" />
                                    <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page" class="form-label small" CommandArgument="Prev" Text="‹" Font-Bold="true" />
                                    <asp:Label ID="lblPageInfo" runat="server" class="form-label small"
                                        Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
                                    <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page" class="form-label small" CommandArgument="Next" Text="›" Font-Bold="true" />
                                    <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page" class="form-label small" CommandArgument="Last" Text="»" Font-Bold="true" />
                                </div>
                            </PagerTemplate>
                            <%--                            <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />--%>
                        </asp:GridView>
                           </div>
                    </div>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
                <div class="modal-fullscreen">
                    <div class="d-flex justify-content-center align-items-center vh-100">
                        <div class="container-wrapper ">
                            <div class="body">
                                <span style="color: white;">Loading...</span>
                                <br />
                                <img src="../imagesNew/ajax2.gif" height="25" width="25" alt="" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
                </asp:UpdatePanel>
            <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_EnrollResponse" runat="server" TargetControlID="upddata">
    <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
<OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
</ajaxToolkit:UpdatePanelAnimationExtender>
        </div>
    </div>
</asp:Content>
