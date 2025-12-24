<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NotifiableDisease.aspx.cs"
    MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" EnableEventValidation="false"
    Inherits="PPN_Hospital_UI_NotifiableDisease" Title="MSHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <%--<link rel="stylesheet" href="../../../Style.css" type="text/css" />
<link type="text/css" href="../../../Progress.css" rel="stylesheet" />--%>
    <%--<script type="text/javascript" src="../../../jquery-1.2.6.js"></script>--%>
    <%--<script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>--%>
    <link rel="stylesheet" href="../../../Js/jquery-ui.css" />

    <script type="text/javascript" src="../../../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../../../jquery-1.2.6.js"></script>
    <script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../../../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
    <script type="text/javascript" src="../../../jquery-1.8.2.js"></script>
    <script type="text/javascript" src="../../../mfs100.js"></script>
    <script type="text/javascript"language="javascript" src="../../../DateValidation1.js"></script>
    <script type="text/javascript" src="../../../js/jquery-1.12.4.js"></script>
    <script type="text/javascript" src="../../../js/jquery-ui.js"></script>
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
    <script type="text/javascript">
        if (document.layers) {
            //Capture the MouseDown event.
            document.captureEvents(Event.MOUSEDOWN);

            //Disable the OnMouseDown event handler.
            document.onmousedown = function () {
                return false;
            };
        }
        else {
            //Disable the OnMouseUp event handler.
            document.onmouseup = function (e) {
                if (e != null && e.type == "mouseup") {
                    //Check the Mouse Button which is clicked.
                    if (e.which == 2 || e.which == 3) {
                        //If the Button is middle or right then disable.
                        return false;
                    }
                }
            };
        }

        //Disable the Context Menu event.
        document.oncontextmenu = function () {
            return false;
        };
    </script>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <table style="text-align: left; width: 100%;" class="content" oncontextmenu="return false">
        <tr style="width: 100%">
            <td class="form-header" colspan="4">Notifiable Disease</td>
        </tr>
        <tr id="TR_RefNo" runat="server">
            <%--<td  colspan="4" class="form-header">
 <asp:HyperLink ID="HyperLinkHOME" runat="server" Width="210px" Text="HOME" NavigateUrl="HospitalPreauthInbox.aspx"></asp:HyperLink> 
</td>--%>
        </tr>

        <tr>
            <td style="width: 25%" class="form-label small">
                <asp:Label ID="lblHospital" runat="server" /><sup>*</sup></td>
            <td style="width: 25%" class="form-label small">
                <asp:Label ID="lblProvider" runat="server" /><sup>*</sup></td>
            <td class="form-label small" style="width: 25%">Reporting Date<sup>*</sup></td>
            <td class="form-label small" style="width: 25%">Available</td>
        </tr>
        <tr>
            <td style="width: 25%">
                <asp:TextBox ID="TxtHospital" runat="server" Width="98%" Enabled="false" CssClass="form-control small"></asp:TextBox></td>
            <td style="width: 25%">
                <asp:DropDownList ID="DdlProvider" runat="server" CssClass="form-select small" Width="98%" AutoPostBack="true" OnSelectedIndexChanged="CalculateSchemeCount_TextChanged"></asp:DropDownList></td>
            <td>
                <asp:TextBox ID="txtDate" CssClass="date_format form-control small" runat="server" MaxLength="10" AutoPostBack="true" OnTextChanged="CalculateSchemeCount_TextChanged" onpaste="JavaScript:return false;" /></td>
            <td style="width: 25%" class="contentField">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:RadioButtonList ID="optAvailable" runat="server" RepeatDirection="Horizontal" CssClass="form-check small">
                            <asp:ListItem>Yes</asp:ListItem>
                            <asp:ListItem>No</asp:ListItem>
                        </asp:RadioButtonList>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="DdlProvider" />
                        <asp:AsyncPostBackTrigger ControlID="txtDate" />
                        <asp:AsyncPostBackTrigger ControlID="GVDisease" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>

        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView CssClass="gridview" ID="GVDisease" runat="server" Width="100%"
                            AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                            CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVDisease_RowDataBound">
                            <HeaderStyle CssClass="gridheader1" />
                            <AlternatingRowStyle BackColor="GhostWhite" />
                            <Columns>

                                <asp:TemplateField HeaderText="Positive" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="checkAvailable" runat="server" Checked="true" EnableViewState="true" ToolTip='<%# Eval("AVAILABLE") %>' AutoPostBack="true" OnCheckedChanged="chkProc_Click" />
                                        <asp:HiddenField ID="hidPatientCount" runat="server" Value='<%# Eval("patientCount") %>' />
                                        <asp:HiddenField ID="hidAvail" runat="server" Value='<%# Eval("AVAILABLE") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Notifiable Disease"></asp:BoundField>

                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnSubmit" />
                        <asp:AsyncPostBackTrigger ControlID="txtDate" />
                    </Triggers>
                </asp:UpdatePanel>
                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel1">
                    <Animations>
<OnUpdating>
<Parallel duration="0"> 
<ScriptAction Script="onLoading();" /> 
</Parallel>
</OnUpdating>
<OnUpdated>
<Parallel duration="0">
<ScriptAction Script="onLoaded();" /> 
</Parallel> 
</OnUpdated>
                    </Animations>
                </ajaxToolkit:UpdatePanelAnimationExtender>
            </td>
        </tr>
        <tr>
            <td>
                        <br />
            </td>
        </tr>
        <tr>
            <td colspan="4" align="center">
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary btn-sm" Width="120px" OnClick="BtnSaveYes_Click" />
            </td>
        </tr>
        <tr>
            <td colspan="4" style="padding-bottom: 30px;">
                <div></div>
                <br />
            </td>
        </tr>
    </table>

    <asp:UpdatePanel ID="UpdatePanelMessage" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Label ID="lblMessage" runat="server" CssClass="blueform-label_new"></asp:Label>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit" />
            <asp:AsyncPostBackTrigger ControlID="txtDate" />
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
                <img src="../../../imagesNew/activity.gif" alt="" />
            </div>
        </div>
    </asp:Panel>
    <div style="padding-bottom: 30px;"></div>
    <br />
</asp:Content>
