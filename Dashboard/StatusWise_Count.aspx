<%@ Page Title="" Language="C#" MasterPageFile="~/DashBoard/HS_Report_User.master" AutoEventWireup="true" CodeFile="StatusWise_Count.aspx.cs" Inherits="DashBoard_StatusWise_Count" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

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
    </script>
    <table style="width: 100%" class="content trbaccolor table " onmouseover="if(top.location!=document.location){parent.resizeCaller();}">

        <tr>
            <td class="contentbold">Hosp. City/Location
            </td>
            <td>
                <asp:DropDownList ID="ddlHospCity" AutoPostBack="true" CssClass="textbox" OnSelectedIndexChanged="ddlHospCity_SelectedIndexChanged" runat="server"></asp:DropDownList>

            </td>
            <td class="contentbold"></td>

            <td></td>
        </tr>

        <tr>
            <td style="width: 25%" class="contentbold">Zone</td>
            <td style="width: 25%">
                <asp:DropDownList ID="ddlDistrict" CssClass="textbox" runat="server"></asp:DropDownList></td>
            <td class="contentbold" style="width: 25%">
                <asp:Label ID="lblAge" runat="server" Text="Age" Visible="false" /></td>
            <td style="width: 25%">
                <asp:DropDownList ID="ddlAge" runat="server" Visible="false" CssClass="textbox">
                    <asp:ListItem Value="All">All</asp:ListItem>
                    <asp:ListItem Value="0-5">0-5</asp:ListItem>
                    <asp:ListItem Value="6-13">6-13</asp:ListItem>
                    <asp:ListItem Value="14-19">14-19</asp:ListItem>
                    <asp:ListItem Value="20-60">20-60</asp:ListItem>
                    <asp:ListItem Value="61-1000">Above 60</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>

        <tr>
            <td class="contentbold">Hospital</td>
            <td>
                <asp:DropDownList ID="DdlProvider" runat="server" CssClass="textbox"></asp:DropDownList></td>
            <td class="contentbold">Owner Type</td>
            <td>
                <asp:DropDownList ID="ddlOwnerType" runat="server" CssClass="textbox"></asp:DropDownList></td>
        </tr>

        <tr>
            <td class="contentbold"></td>
            <td></td>
            <td class="contentbold">Directorate</td>
            <td style="width: 25%">
                <asp:DropDownList ID="ddlServiceType" runat="server" CssClass="textbox">
                    <asp:ListItem Text="select" Value="-1" Selected="True"></asp:ListItem>
                    <asp:ListItem Text="DME" Value="DME" />
                    <asp:ListItem Text="DMS" Value="DMS" />
                    <asp:ListItem Text="DPH" Value="DPH" />
                    <asp:ListItem Text="OTHERS" Value="OTHERS" />
                </asp:DropDownList>
            </td>
        </tr>

        <tr>
            <td class="contentbold">Caste</td>
            <td>
                <asp:DropDownList ID="ddlCaste" runat="server" CssClass="textbox"></asp:DropDownList>
            </td>
            <td class="contentbold">Gender</td>
            <td>
                <asp:DropDownList ID="ddlGender" CssClass="textbox" runat="server"></asp:DropDownList></td>
        </tr>

        <tr>
            <td class="contentbold">RefNo Prefix</td>
            <td>
                <asp:DropDownList ID="ddlRefNoPrefix" runat="server" CssClass="textbox"></asp:DropDownList></td>
            <td class="contentbold">Speciality</td>
            <td>
                <asp:DropDownList ID="Ddlspeciality" runat="server" CssClass="textbox"></asp:DropDownList>
            </td>
            <td></td>
        </tr>

        <tr>
            <td></td>
            <td></td>
            <td></td>
            <td>
                <asp:Button ID="btnSearch" CssClass="btnsmallstyle" runat="server" Text="Search" OnClick="btnSearch_Click" OnClientClick="javascript:$('#divprogress').show();" />
                <asp:Button ID="btnDownload" CssClass="btnsmallstyle" runat="server" Text="Download" OnClick="btnDownload_Click" />
            </td>
        </tr>

        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
               <%-- <ajaxtoolkit:updatepanelanimationextender id="UpdatePanelAnimationExtender1" runat="server" targetcontrolid="UpdatePanel1">
                    <animations>
                        <onupdating>
                            <parallel duration="0">
                                <scriptaction script="onUpdating();" />
                            </parallel>
                        </onupdating>
                        <onupdated>
                            <parallel duration="0">
                                <scriptaction script="onUpdated();" />
                            </parallel>
                        </onupdated>
                    </animations>
                </ajaxtoolkit:updatepanelanimationextender>--%>
            </td>

        </tr>
    </table>

    <table style="width: 50%; margin: 2rem auto; background: #fff;" class="content trbaccolor table " onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
        <tr class="dashboard_header backcolorgreen forecolore">
            <td colspan="4" style="width: 85%" align="center"><strong style="font-size: larger">Preauth Status Report</strong></td>
        </tr>
        <tr class="dashboard_header1">
            <td class="contentbold" style="width: 10%">S.No</td>
            <td class="contentbold">Activity</td>
            <td class="contentbold">Status</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">Cumulative Total</td>
        </tr>

        <tr class="trbaccolor">
            <td class="contentbold">1</td>
            <td colspan="2" class="contentbold">Total No. of Preauth. Sought for</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblPreauth_SubmitCnt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td rowspan="2" class="contentbold">2</td>
            <td rowspan="2" class="contentbold">Pre-Authorisation provided CMCHIS</td>
            <td class="contentbold">No. of Approved</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblPreauth_ApprovedCnt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td class="contentbold">Amount Approved in Rs.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblPreauth_ApprovedAmount" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td rowspan="2" class="contentbold">3</td>
            <td rowspan="2" class="contentbold">Pre-Authorisation provided Government</td>
            <td class="contentbold">No. of Approved</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblPreauth_Approved_Govt_Cnt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td class="contentbold">Amount Approved in Rs.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblPreauth_Approved_Govt_Amount" runat="server"></asp:Label></td>
        </tr>


        <tr class="trbaccolor">
            <td class="contentbold">4</td>
            <td class="contentbold">Cancelled</td>
            <td class="contentbold"></td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblPreauth_CancelledCnt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td rowspan="3" class="contentbold">5</td>
            <td rowspan="3" class="contentbold">Process Pending</td>
            <td class="contentbold">DENIED</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblPreauth_DeniedCnt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td class="contentbold">NEED MORE INFO</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblPreauth_NeedMoreInfoCnt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td class="contentbold">PROCESS</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblPreauth_ProcessCnt" runat="server"></asp:Label></td>
        </tr>

        <tr class="dashboard_header backcolorgreen forecolore">
            <td colspan="4" style="width: 85%" align="center"><strong style="font-size: larger">Claims Status Report</strong></td>
        </tr>

        <tr class="dashboard_header1">
            <td class="contentbold">S.No</td>
            <td class="contentbold">Activity</td>
            <td class="contentbold">Status</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">Cumulative Total</td>
        </tr>

        <tr class="trbaccolor">
            <td rowspan="2" class="contentbold">1</td>
            <td rowspan="2" class="contentbold">Pre-Auth / Approved</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_PreauthAppCnt" runat="server"></asp:Label></td>
        </tr>
        <tr class="trbaccolor">
            <td class="contentbold">Amt.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_PreauthAppAmt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td rowspan="2" class="contentbold">2</td>
            <td rowspan="2" class="contentbold">Received</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_ReceivedCnt" runat="server"></asp:Label></td>
        </tr>
        <tr class="trbaccolor">
            <td class="contentbold">Preauth Amt.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_ReceivedAmt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td rowspan="2" class="contentbold">3</td>
            <td rowspan="2" class="contentbold">Approved</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_AppCnt" runat="server"></asp:Label></td>
        </tr>
        <tr class="trbaccolor">
            <td class="contentbold">Amt.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_AppAmt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td rowspan="2" class="contentbold">4</td>
            <td rowspan="2" class="contentbold">Govt. Hospital Approved</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_App_Govt_Cnt" runat="server"></asp:Label></td>
        </tr>
        <tr class="trbaccolor">
            <td class="contentbold">Amt.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_App_Govt_Amt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td class="contentbold">5</td>
            <td class="contentbold">In Process</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_ProcessCnt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td class="contentbold">6</td>
            <td class="contentbold">Need More Info</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_NeedMoreInforCnt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td class="contentbold">7</td>
            <td class="contentbold">Denied</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_DeniedCnt" runat="server"></asp:Label></td>
        </tr>

        <tr class="trbaccolor">
            <td rowspan="2" class="contentbold">8</td>
            <td rowspan="2" class="contentbold">Paid Out
                <br />
                (Bank Confirmed)</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_PaidCnt" runat="server"></asp:Label></td>
        </tr>
        <tr class="trbaccolor">
            <td class="contentbold">Amt.</td>
            <td class="contentbold" style="text-align: right; padding-right: 10px;">
                <asp:Label ID="lblClaims_PaidAmt" runat="server"></asp:Label></td>
        </tr>

    </table>

    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
        <div class="container">
            <div class="header">Loading...</div>
            <div class="body">
                <img src="../imagesNew/activity.gif" alt="" />
            </div>
        </div>
    </asp:Panel>

</asp:Content>

