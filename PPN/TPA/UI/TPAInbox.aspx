<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TPAInbox.aspx.cs"
    MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" Inherits="UI_GenTPAinbox" Title="MSHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--<link type="text/css" rel="stylesheet" href="../Content/bootstrap.css" />
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.min-custom.css" />
    <link type="text/css" rel="stylesheet" href="../Content/Custom.css" />
   
    <link href="../Content/Custom.css" rel="stylesheet" />--%>
    <%--  <link type="text/css" rel="stylesheet" href="../Content/Custom_TMS.css" />
  <link rel="stylesheet" type="text/css" href="path/to/dhtmlwindow.css">--%>

    <%-- <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>--%>
    <script type="text/javascript" language="javascript">
        function showMessage(message) {
        //alert(message);
            <%--document.getElementById('<%= LBLmsg.ClientID %>').innerText = message;--%>
            setTimeout(function () {
                $('.modal-backdrop').remove();
                var modal = new bootstrap.Modal(document.getElementById('alertModal'));
                modal.show();
            }, 200);

            return false;
        }
        function HideMessage() {
            // Hide the modal
            $('#alertModal').modal('hide');
        }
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
            if (document.getElementById('<%=ddltpa.ClientID%>').value != " ") {
                if (document.getElementById('<%=ddltpa.ClientID%>').value != '  All ') {
                    IsValid = true;
                }
            }
            if (document.getElementById('<%=DdlPkgCategory.ClientID%>').value != '0') {
                IsValid = true;
            }

            if (document.getElementById('<%=statusDDL.ClientID%>').value != 'Select PreAuth Status') {
                IsValid = true;
            }
           <%-- if (document.getElementById('<%=Ddlpkgsubcategory.ClientID%>').value != '0') {
                IsValid = true;
            }--%>
            if (!IsValid) {
                alert("Please Enter correct value for search");
            }

            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0 && document.getElementById('<%=txtUrnNo.ClientID %>').value.length < 10) {
                alert("Please Enter MUHCS ID");
                IsValid = false;
            }

            <%--if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
            }--%>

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
    <style type="text/css">
        body {
            font-size: 12px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <%--<div class="form-header" id="myHeader">
        <h6>PreAuth Inbox</h6>
    </div>--%>
    <%--  <header class="navbar navbar-default navbar-fixed-top input-group-row" style="margin-top: 50px; padding-bottom: 0px !important;">
            <div class="form-header-navbar" style="text-align: center; align-self: end; width: 10%; border-bottom-right-radius: 50px;">
                <asp:ImageButton ID="Btn_HeaderHome" runat="server" ToolTip="Click here for move to Home page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Home-40.png" Height="20" />&nbsp;
            <asp:ImageButton ID="Btn_HeaderRefresh" runat="server" ToolTip="Click here for refresh the page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Refresh-40.png" Height="20" />
            </div>
            <div style="background: #f6f6f6; width: 90%;">
                <div class="formheader-mizoram">PreAuth Inbox</div>
            </div>
        </header>--%>
    <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px;">
        <div class="container-fluid justify-content-center" style="width: 100%;">
            <div class="formheader-mizoram">
                <h3 style="font-weight: 700;">PreAuth Inbox</h3>
            </div>
        </div>

    </header>
    <br />
    <br />

    <div class="container-fluid1">
        <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
            <div class="modal-fullscreen">
                <div class="d-flex justify-content-center align-items-center vh-100">
                    <div class="container-wrapper ">
                        <div class="body">
                            <span style="color: white;">Loading...</span>
                            <br />
                            <img src="../../../imagesNew/ajax2.gif" height="25" width="25" alt="" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <div id="accordion1">
            <div class="card">
                <%--<div class="card-header" id="divUserDetails" runat="server">
                    <div class="col-sm-12"><a>PreAuth Inbox</a></div>
                </div>--%>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">
                        <div class="container-fluid">

                            <div class="col-md-3">
                                <label for="txtRefNo" class="text-secondary text-uppercase fw-semibold label-colour">Ref No.</label>
                                <input id="txtRefNo" type="text" runat="server" class="form-control small" />
                            </div>

                            <div class="col-md-3">
                                <label for="txtname" class="text-secondary text-uppercase fw-semibold label-colour">Name.</label>
                                <input id="txtname" type="text" runat="server" class="form-control small" />
                                <asp:Label ID="lbltotal" CssClass="content" runat="server" Visible="False"></asp:Label>
                            </div>

                            <div class="col-md-3">
                                <label for="txtUrnNo" class="text-secondary text-uppercase fw-semibold label-colour">MUHCS ID.</label>
                                <input id="txtUrnNo" type="text" runat="server" class="form-control small" maxlength="12" />
                            </div>

                            <div class="col-md-3 mt-auto">
                                <label for="txtCardNo" class="text-secondary text-uppercase fw-semibold label-colour">Hospital.</label>
                                <div style="display: flex; align-items: center; gap: 8px;">
                                    <asp:TextBox ID="ddltpa"
                                        placeholder="Hospital"
                                        CssClass="form-control small"
                                        runat="server"
                                        MaxLength="200"
                                        ReadOnly="true"
                                        onmousedown="this.removeAttribute('readonly');"
                                        onclick="this.removeAttribute('readonly');">
                                    </asp:TextBox>

                                    <asp:Button ID="BTNSearch"
                                        runat="server"
                                        Text="Search"
                                        CssClass="btn btn-primary btn-sm"
                                        OnClientClick="return Validatesearch();"
                                        OnClick="btnsearch_ServerClick" />
                                </div>

                            </div>

                            <div class="row mb-3" style="display: none;">
                                <div class="col-md-3">
                                    <label for="txtCardNo" class="text-secondary text-uppercase fw-semibold label-colour">Card No.</label>
                                    <input id="txtCardNo" type="text" runat="server" class="form-control small" />
                                </div>

                                <div class="col-md-3">
                                    <label for="txtCardNo" class="text-secondary text-uppercase fw-semibold label-colour">Payer.</label>
                                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control small">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="row mb-3">
                                <div class="col-12 text-center">
                                    <input id="BTNunprocessed" type="button" class="btn btn-primary btn-sm" value="Preauth Initiated" runat="server" onserverclick="BTNunprocessed_ServerClick" />
                                    <input id="BTNprocessed" type="button" class="btn btn-primary btn-sm" value="Preauth Approved" runat="server" onserverclick="BTNprocessed_ServerClick" />
                                    <input id="BTNRejected" type="button" class="btn btn-primary btn-sm" value="Preauth Rejected" runat="server" onserverclick="BTNRejected_ServerClick" />
                                    <input id="btnall" type="button" value="All Cases" class="btn btn-primary btn-sm" runat="server" onserverclick="btnall_ServerClick" />
                              <asp:Button ID="BtnSuspicious" runat="server" Text="Suspicious" CssClass="btn btn-primary btn-sm"  PostBackUrl="~/Payer/SuspiciousDataInbox.aspx?ReqType=B" />
                               
                                    </div>
                            </div>
                            <div class="row">
                                <div class="col-12">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <%--<asp:Label ID="LBLmsg" runat="server" CssClass="blueform-label_new"></asp:Label>
<asp:Label ID="message" runat="server" CssClass="blueform-label_new"></asp:Label>--%>

                                            <asp:GridView CssClass="custom-grid display" ID="dgrdsearch" runat="server" AutoGenerateColumns="False" OnPageIndexChanging="dgrdsearch_PageIndexChanging1"
                                                AllowSorting="True" AllowPaging="True" OnRowDataBound="dgrdsearch_RowDataBound"
                                                OnRowCommand="dgrdsearch_OnRowCommand" PageSize="10" DataKeyNames="refno" OnSorting="dgrdsearch_Sorting">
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
                                                            <asp:Button ID="lnkUnLock" Text="UnLock" runat="server" Visible="false" CommandName="UnLock" CssClass="formbutton" Width="55px"></asp:Button>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>
                                                    <%-- <asp:TemplateField HeaderText="Mail" Visible="false">
            <ItemTemplate>
                <asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="" CommandName="" CommandArgument="" />
            </ItemTemplate>
           
        </asp:TemplateField>--%>
                                                    <%--Karthick changed on flagging start 15-04-2014--%>
                                                    <asp:TemplateField HeaderText="Msg" Visible="true">
                                                        <ItemTemplate>

                                                            <asp:ImageButton runat="server" ID="imgbtn_msg" ImageUrl="~/images/blank.png" CommandName="" CommandArgument="" />
                                                            <asp:ImageButton runat="server" ID="imgbtn_msgU" ImageUrl="~/images/blank.png" CommandName="" CommandArgument="" />
                                                        </ItemTemplate>

                                                    </asp:TemplateField>
                                                    <%--Karthick changed on flagging end 15-04-2014--%>
                                                    <asp:HyperLinkField
                                                        DataTextField="refno"
                                                        HeaderText="Ref ID"
                                                        DataNavigateUrlFields="refno"
                                                        DataNavigateUrlFormatString="TPADetails.aspx?refno={0}"
                                                        Target="SingleTab" />
                                                    <%-- <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno"
            DataNavigateUrlFormatString="TPADetails.aspx?refno={0}" SortExpression="refno" />--%>
                                                    <asp:BoundField HeaderText="Patient" DataField="pr_name" />
                                                    <%-- <asp:BoundField HeaderText="Zone" DataField="tpazone" SortExpression="tpazone" />--%>
                                                    <asp:BoundField HeaderText="Hospital" DataField="hospname"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Submit Time" DataField="Adate" SortExpression="datetime_new" />
                                                    <asp:BoundField HeaderText="Process Time" DataField="processtime" SortExpression="AUTHORIZEDTIME_NEW" />
                                                    <asp:BoundField HeaderText="Preauth Status" DataField="status" ItemStyle-Font-Bold="true" />
                                                    <asp:BoundField HeaderText="App Amt." DataField="TOTALAPPAMOUNT"></asp:BoundField>
                                                    <asp:BoundField DataField="mailstatus" Visible="False" />
                                                    <asp:BoundField DataField="lastpostedby" Visible="False" />
                                                    <asp:BoundField HeaderText="Validation" DataField="VREMARKS" SortExpression="VREMARKS" Visible="false"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Aging (days hh:mi:ss)" DataField="AGING" SortExpression="AGINGSORT"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Total Aging (days hh:mi:ss)" DataField="TOTAGING" SortExpression="TOTAGINGSORT"></asp:BoundField>
                                                    <%--<asp:BoundField HeaderText="Corporate" DataField="pr_corp" SortExpression="pr_corp" />--%>
                                                    <%-- <asp:BoundField HeaderText="Package Name" DataField="PACKAGE_PRO" SortExpression="PACKAGE_PRO" />--%>
                                                    <asp:BoundField HeaderText="Package Category" DataField="PKG_CATEGORY" />
                                                    <%-- <asp:TemplateField>
            <HeaderTemplate>HMIS Remarks</HeaderTemplate>
            <ItemTemplate>
                <asp:Image ID="ImgYes" runat="server" />
                <asp:Image ID="imgNo" runat="server" />
                <asp:Image ID="ImgYes1" runat="server" />
                <asp:Image ID="imgNo1" runat="server" />
            </ItemTemplate>
        </asp:TemplateField>--%>
                                                    <%-- <asp:BoundField HeaderText="TPA_Name" DataField="tpa_name" SortExpression="tpa_name" />--%>
                                                    <asp:BoundField HeaderText="Hosp Status" DataField="hospstatus" ItemStyle-Font-Bold="true" />
                                                    <%--Karthick changed on flagging start 15-04-2014--%>
                                                    <asp:BoundField DataField="INT_MSG_STATUS" Visible="False" />
                                                    <asp:BoundField DataField="INT_MSG_LASTPOSTEDBY" Visible="False" />
                                                    <asp:BoundField DataField="HIST_TABLE_SIZE" Visible="False" />
                                                    <%--Karthick changed on flagging end 15-04-2014--%>
                                                </Columns>
                                                <PagerTemplate>
                                                    <div class="pager">
                                                        <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page" class="text-secondary text-uppercase fw-semibold label-colour" CommandArgument="First" Text="«" Font-Bold="true" />
                                                        <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page" class="text-secondary text-uppercase fw-semibold label-colour" CommandArgument="Prev" Text="‹" Font-Bold="true" />
                                                        <asp:Label ID="lblPageInfo" runat="server" class="text-secondary text-uppercase fw-semibold label-colour"
                                                            Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
                                                        <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page" class="text-secondary text-uppercase fw-semibold label-colour" CommandArgument="Next" Text="›" Font-Bold="true" />
                                                        <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page" class="text-secondary text-uppercase fw-semibold label-colour" CommandArgument="Last" Text="»" Font-Bold="true" />
                                                    </div>
                                                </PagerTemplate>

                                                <%--<HeaderStyle CssClass="text-secondary text-uppercase fw-semibold label-colour" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                            </asp:GridView>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BTNUnProcessed" />
                                            <asp:AsyncPostBackTrigger ControlID="BTNprocessed" />
                                            <asp:AsyncPostBackTrigger ControlID="btnall" />
                                            <%-- <asp:AsyncPostBackTrigger ControlID="ImageButton2" />--%>
                                            <asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
                                            <asp:AsyncPostBackTrigger ControlID="statusDDL" />
                                        </Triggers>
                                    </asp:UpdatePanel>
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
                        </div>

                        <div class="row" style="display: none">
                            <div class="col-sm-3">
                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">Hospital</label>
                                <asp:TextBox ID="TextBox1" placeholder="Hospital" CssClass="form-control small" runat="server" MaxLength="200"></asp:TextBox>
                                <ajaxToolkit:AutoCompleteExtender ID="ACEHospName" BehaviorID="ACBHospName" runat="server" UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetTpaAffHospitallist" ServicePath="../../HospitalAuto_Tpa.asmx" TargetControlID="ddltpa" OnClientItemSelected="HospAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                <%--<ajaxToolkit:TextBoxWatermarkExtender ID="TWEHospName" runat="server" TargetControlID="ddltpa" WatermarkText="Enter Hospital" WatermarkCssClass="watermarked" />--%>
                                <input type="hidden" runat="server" id="TxtHospCode1" />
                                <input type="hidden" runat="server" id="Hidentitycode" />
                                <input type="hidden" runat="server" id="HidEntitytype" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label ID="LabelPkgCategory" runat="server" CssClass="text-secondary text-uppercase fw-semibold label-colour">Package Category</asp:Label>
                                <asp:DropDownList ID="DdlPkgCategory" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">Status</label>
                                <asp:DropDownList ID="statusDDL" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">TPA Name</label>
                                <asp:DropDownList ID="ddlTPAName" runat="server" CssClass="form-select small">
                                    <asp:ListItem>-Select-</asp:ListItem>
                                    <asp:ListItem>MDI</asp:ListItem>
                                    <asp:ListItem>VIDAL</asp:ListItem>
                                    <asp:ListItem>MEDIASSIST</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-3" style="display: none">
                            <label for="" class="text-secondary text-uppercase fw-semibold label-colour">Zone</label>
                            <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small">
                            </asp:DropDownList>
                        </div>
                        <div class="row" style="display: none">
                            <div class="col-sm-3">
                                <asp:Label ID="LblPkgSubcategory" runat="server" Visible="false" CssClass="text-secondary text-uppercase fw-semibold label-colour">Package Sub-Category</asp:Label>
                                <asp:DropDownList ID="Ddlpkgsubcategory" runat="server" CssClass="form-select small" Visible="false"></asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:UpdatePanel ID="Upl_Message" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="modal fade" id="alertModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
                <div class="modal-dialog" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title label_head textAlignCenter fontWeightBold" style="float: left; color: #BA4A00">
                                <b>Message</b>
                            </h4>
                            <%--<button type="button" class="align-content-end" data-dismiss="modal" onclick="HideMessage();" style="background: none; border: none; font-weight: bold; color: red; float: right;">❌</button>--%>
                        </div>
                        <div class="modal-body">
                            <div id="Div_AlertSuccess" runat="server" class="alert alert-success">
                            </div>
                            <div id="Div_AlertInfo" runat="server" class="alert alert-info">
                                <strong>Info!</strong> Indicates a neutral informative change or action.
               
                            </div>

                            <div id="Div_AlertWarning" runat="server" class="alert alert-warning">
                            </div>

                            <div id="Div_AlertDanger" runat="server" class="alert alert-danger">
                            </div>

                            <div id="divmessage" runat="server" style="display: none;">
                                <i class="fa fa-info-circle" style="padding-top: -1%;"></i>
                                <asp:Label ID="Lblmsg" CssClass="text-secondary text-uppercase fw-semibold label-colour" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary btn-sm" data-dismiss="modal" onclick="HideMessage();">OK</button>
                            <input type="hidden" id="hidPayer" runat="server" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
