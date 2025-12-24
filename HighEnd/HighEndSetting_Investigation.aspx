<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HighEndSetting_Investigation.aspx.cs" Inherits="HighEnd_HighEndSetting_Investigation" %>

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
                <td class="gridheader" colspan="2">Highend Investigation Setting</td>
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
                <td colspan="4" id="td_grid_setting_header" class="gridheader">Highend Setting Details</td>
            </tr>

             <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold">DONOR</td>
                <td style="width: 25%;">
                    <asp:DropDownList ID="ddlDonor" runat="server">
                        <asp:ListItem Value="">Select</asp:ListItem>
                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                        <asp:ListItem Value="N">No</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td style="width: 25%;" class="contentbold">STAGE</td>
                <td style="width: 25%;">
                     <asp:DropDownList ID="ddlStage" runat="server">
                        <asp:ListItem Value="">Select</asp:ListItem>
                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                        <asp:ListItem Value="N">No</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold">BMT</td>
                <td style="width: 25%;">
                     <asp:DropDownList ID="ddlBmt" runat="server">
                        <asp:ListItem Value="">Select</asp:ListItem>
                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                        <asp:ListItem Value="N">No</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td style="width: 25%;" class="contentbold">TRANSPLANTTYPE</td>
                <td style="width: 25%;">
                     <asp:DropDownList ID="ddlTransplantType" runat="server">
                        <asp:ListItem Value="">Select</asp:ListItem>
                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                        <asp:ListItem Value="N">No</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold">TRANSPLANTTYPE NAME</td>
                <td style="width: 25%;"><asp:TextBox ID="txtTransplantType" runat="server" Text='' Width="95%"></asp:TextBox></td>
                <td style="width: 25%;" class="contentbold">COMMITTEE PACKAGE RATE</td>
                <td style="width: 25%;"><asp:TextBox ID="txtPackageRate" runat="server" Text='' Width="95%"></asp:TextBox></td>
            </tr>
            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold">PROCEDURE SHORTNAME</td>
                <td style="width: 25%;"><asp:TextBox ID="txtProcedureShortName" runat="server" Text='' Width="95%"></asp:TextBox></td>
                <td style="width: 25%;" class="contentbold">                   
                    <asp:Button ID="btnUpdateSetting" runat="server" Text="Update Highend Setting" CssClass="formbutton" OnClick="btnUpdateSetting_Click" />
                </td>
                <td style="width: 25%;"></td>
            </tr>


            <tr>
                <td colspan="4" id="td_grid_recipient_header" class="gridheader">Recipient Investigation Details</td>
            </tr>


            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold"><asp:Label ID="Label1" runat="server">Test Name</asp:Label></td>
                <td style="width: 25%;"><asp:TextBox ID="txtReceiptTestName" runat="server" Text='' Width="95%"></asp:TextBox></td>
                <td style="width: 25%;" class="contentbold"></td>
                <td style="width: 25%;"></td>
            </tr>

             <tr style="width: 100%">
              <td style="width: 25%;" class="contentbold"><asp:Label ID="Label4" runat="server">Display Order</asp:Label></td>
                <td style="width: 25%;"><asp:TextBox ID="txtReceiptDisplayOrder" runat="server" Text='' Width="95%"></asp:TextBox></td>
                <td style="width: 25%;" class="contentbold">                   
                    <asp:Button ID="BtnAddReceiptTest" runat="server" Text="Add Receipt Investigation" CssClass="formbutton" OnClick="BtnAddReceiptTest_Click" />
                 </td>
                <td style="width: 25%;"></td>
            </tr>

            <tr>
                <td colspan="4" runat="server">
                    <asp:GridView CssClass="content" ID="GVRecipient" runat="server" Width="100%" AutoGenerateColumns="False" EnableViewState="true"
                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="PROCEDURENAME,INVESTIGATION_ID,PATIENT_TYPE" OnRowDataBound="GV_RowDataBound">
                        <Columns>

                            <asp:TemplateField HeaderText="Test Name" ItemStyle-Width="15%">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtTestName" runat="server" Text='<%# Eval("TESTNAME") %>' Width="95%" Enabled="false"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Display Order" ItemStyle-Width="5%">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtDisplayOrder" runat="server" Text='<%# Eval("DISPLAYORDER") %>' Width="95%"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Available" ItemStyle-Width="10%">
                                <ItemTemplate>
                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("ACTIVE") %>'></asp:CheckBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="GhostWhite" />
                    </asp:GridView>
                </td>
            </tr>

             <tr>
                <td colspan="4" align="center">
                    <asp:Button ID="BtnUpdateReceiptTest" runat="server" Text="Update Receipt Investigation" CssClass="formbutton" OnClick="BtnUpdateReceiptTest_Click" />
                </td>
            </tr>

            <tr>
                <td colspan="4" id="td_grid_donor_header" class="gridheader">Donor Investigation Details</td>
            </tr>

            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold"><asp:Label ID="Label2" runat="server">Test Name</asp:Label></td>
                <td style="width: 25%;"><asp:TextBox ID="txtDonorTestName" runat="server" Text='' Width="95%"></asp:TextBox></td>
                <td style="width: 25%;" class="contentbold"></td>
                <td style="width: 25%;"></td>
            </tr>

            <tr style="width: 100%">
                <td style="width: 25%;" class="contentbold"><asp:Label ID="Label5" runat="server">Display Order</asp:Label></td>
                <td style="width: 25%;"><asp:TextBox ID="txtDonorDisplayOrder" runat="server" Text='' Width="95%"></asp:TextBox></td>
                <td style="width: 25%;" class="contentbold">                   
                    <asp:Button ID="BtnAddDonorTest" runat="server" Text="Add Donor Investigation" CssClass="formbutton" OnClick="BtnAddDonorTest_Click" />
                 </td>
                <td style="width: 25%;"></td>
            </tr>

            <tr>
                <td colspan="4" runat="server">
                    <asp:GridView CssClass="content" ID="GVDonor" runat="server" Width="100%" AutoGenerateColumns="False" EnableViewState="true"
                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="PROCEDURENAME,INVESTIGATION_ID,PATIENT_TYPE" OnRowDataBound="GV_RowDataBound">
                        <Columns>

                            <asp:TemplateField HeaderText="Test Name" ItemStyle-Width="15%">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtTestName" runat="server" Text='<%# Eval("TESTNAME") %>' Width="95%"  Enabled="false"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Display Order" ItemStyle-Width="5%">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtDisplayOrder" runat="server" Text='<%# Eval("DISPLAYORDER") %>' Width="95%"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Available" ItemStyle-Width="10%">
                                <ItemTemplate>
                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("ACTIVE") %>'></asp:CheckBox>
                                </ItemTemplate>                               
                            </asp:TemplateField>

                        </Columns>
                        <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="GhostWhite" />
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="4" align="center">
                    <asp:Button ID="BtnUpdateDonorTest" runat="server" Text="Update Donor Investigation" CssClass="formbutton" OnClick="BtnUpdateDonorTest_Click" />
                </td>
            </tr>

        </table>


        <asp:UpdatePanel ID="UpdatePanelMessage" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="BtnAddReceiptTest" />
                <asp:PostBackTrigger ControlID="BtnAddDonorTest" />
                 <asp:PostBackTrigger ControlID="BtnUpdateReceiptTest" />
                <asp:PostBackTrigger ControlID="BtnUpdateDonorTest" />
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
