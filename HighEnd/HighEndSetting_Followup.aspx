<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HighEndSetting_Followup.aspx.cs" Inherits="HighEnd_HighEndSetting_Followup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>MSHCS : HighEnd</title>
    <link rel="stylesheet" href="../Style.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <%--<script type="text/javascript" src="../../../jquery-1.2.6.js"></script>--%>
    <%--<script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>--%>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>


    <link rel="stylesheet" href="../js/jquery-ui.css" />
    <script src="../js/jquery-1.12.4.js"></script>
    <script src="../js/jquery-ui.js"></script>


    <script type="text/javascript" language="javascript">
        $(function () {
            $(".date_format").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                yearRange: "-100:+0"
            });
        });
    </script>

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
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = 'none';
        }
        function onLoading() {
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlLoad, x, y);
        }
        function onLoaded() {
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = 'none';
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>

    <script language="javascript" type="text/javascript">
        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }

        function InIEvent() {
            $(".date_format").bind("keydown", function (e) {
                if (e.keyCode == 46) {
                    return true;
                }
                else {
                    return false;
                }
            });

        }
        $(document).ready(InIEvent);
    </script>


</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>

        <script type="text/javascript">
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
        </script>

        <table width="100%" style="text-align: left;" class="content">

            <tr style="width: 100%">
                <td class="gridheader" colspan="2">Highend Followup Setting</td>
            </tr>

            <tr id="TR_RefNo" runat="server">
                <td class="gridheader" colspan="4">
                    <asp:HyperLink ID="HyperLinkHOME" runat="server" Width="210px" Text="HOME" NavigateUrl="MeetingHeldAtInbox.aspx"></asp:HyperLink>
                </td>
            </tr>

            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold">
                    <asp:Label ID="LblPayerProvider" runat="server">Payer</asp:Label></td>
                <td style="width: 25%;">
                    <asp:DropDownList ID="DdlProvider" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged"></asp:DropDownList></td>
                <td style="width: 25%;" class="contentbold">
                    <asp:Label ID="Label3" runat="server">Package</asp:Label></td>
                <td style="width: 25%;">
                    <asp:DropDownList ID="ddlPackage" runat="server" Width="98%" AutoPostBack="true" OnSelectedIndexChanged="ddlPackage_SelectedIndexChanged" /></td>
            </tr>


            <tr>
                <td colspan="4" id="td_grid_setting_header" class="gridheader">Highend Followup Settings</td>
            </tr>

             <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold">ACTIVE</td>
                <td style="width: 25%;">
                    <asp:DropDownList ID="ddlActive" runat="server">
                        <asp:ListItem Value="">Select</asp:ListItem>
                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                        <asp:ListItem Value="N">No</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td style="width: 25%;" class="contentbold">CYCLE</td>
                <td style="width: 25%;">
                     <asp:DropDownList ID="ddlCycle" runat="server">
                        <asp:ListItem Value="">Select</asp:ListItem>
                        <asp:ListItem Value="Quaterly">Quaterly</asp:ListItem>
                        <asp:ListItem Value="HalfYearly">Half Yearly</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold">REQUEST AMOUNT FOLLOWUP1</td>
                <td style="width: 25%;"><asp:TextBox ID="txtREQUEST_AMOUNT_FOLLOWUP1" runat="server" Text='' Width="95%" MaxLength="7"></asp:TextBox></td>
                <td style="width: 25%;" class="contentbold">REQUEST AMOUNT FOLLOWUP2</td>
                <td style="width: 25%;"><asp:TextBox ID="txtREQUEST_AMOUNT_FOLLOWUP2" runat="server" Text='' Width="95%" MaxLength="7"></asp:TextBox></td>
            </tr>
            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold">REQUEST AMOUNT FOLLOWUP3</td>
                <td style="width: 25%;"><asp:TextBox ID="txtREQUEST_AMOUNT_FOLLOWUP3" runat="server" Text='' Width="95%" MaxLength="7"></asp:TextBox></td>
                <td style="width: 25%;" class="contentbold">REQUEST AMOUNT FOLLOWUP4</td>
                <td style="width: 25%;"><asp:TextBox ID="txtREQUEST_AMOUNT_FOLLOWUP4" runat="server" Text='' Width="95%" MaxLength="7"></asp:TextBox></td>
            </tr>
            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold">DURATION IN MONTHS FOLLOWUP1</td>
                <td style="width: 25%;"><asp:TextBox ID="txtDURATION_MONTHS_FOLLOWUP1" runat="server" Text='' Width="95%" MaxLength="2"></asp:TextBox></td>
                <td style="width: 25%;" class="contentbold">DURATION IN MONTHS FOLLOWUP2</td>
                <td style="width: 25%;"><asp:TextBox ID="txtDURATION_MONTHS_FOLLOWUP2" runat="server" Text='' Width="95%" MaxLength="2"></asp:TextBox></td>
            </tr>
            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold">DURATION IN MONTHS_FOLLOWUP3</td>
                <td style="width: 25%;"><asp:TextBox ID="txtDURATION_MONTHS_FOLLOWUP3" runat="server" Text='' Width="95%" MaxLength="2"></asp:TextBox></td>
                <td style="width: 25%;" class="contentbold">DURATION IN MONTHS FOLLOWUP4</td>
                <td style="width: 25%;"><asp:TextBox ID="txtDURATION_MONTHS_FOLLOWUP4" runat="server" Text='' Width="95%" MaxLength="2"></asp:TextBox></td>
            </tr>

            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold"></td>
                <td style="width: 25%;"></td>
                <td style="width: 25%;" class="contentbold">                   
                    <asp:Button ID="btnUpdateSetting" runat="server" Text="Update Highend Followup Setting" CssClass="formbutton" OnClick="btnUpdateSetting_Click" />
                </td>
                <td style="width: 25%;"></td>
            </tr>


        </table>


        <asp:UpdatePanel ID="UpdatePanelMessage" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnUpdateSetting" />
            </Triggers>
        </asp:UpdatePanel>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanelMessage">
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
                <div class="header">Saving...</div>
                <div class="body">
                    <img src="../imagesNew/activity.gif" alt="" />
                </div>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlLoad" runat="server" CssClass="progress" Style="display: none;">
            <div class="container">
                <div class="header">Loading...</div>
                <div class="body">
                    <img src="../imagesNew/activity.gif" alt="" />
                </div>
            </div>
        </asp:Panel>

    </form>
</body>
</html>
