<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HospitalIPupdate.aspx.cs"
 MasterPageFile="~/PPN/MasterPages/Hospital/HS_Hosp_User.master" EnableEventValidation="false"
 Inherits="PPN_Hospital_UI_HospitalIPupdate" Title="MSHCS" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="inbox" runat="server">
<link rel="stylesheet" href="../../../Style.css" type="text/css" />
<link type="text/css" href="../../../Progress.css" rel="stylesheet" />
<%--<script type="text/javascript" src="../../../jquery-1.2.6.js"></script>--%>
<%--<script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>--%>
<script type="text/javascript" language="javascript" src="../../../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>

    <link rel="stylesheet" href="../../../js/jquery-ui.css"/>
    <script src="../../../js/jquery-1.12.4.js"></script>
	<script src="../../../js/jquery-ui.js"></script>

    <script type="text/javascript" language="javascript">
        $(function () {
            $(".date_format").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                yearRange: "-10:+0"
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
    $(".nonSchemeValue").keyup(function () {
        var add = 0;
        $(".nonSchemeValue").each(function () {
            add += Number($(this).val());
        });

        $(".nonSchemeTotal").text(add);
    });

    $(".date_format").bind("keydown", function (e) {
        //alert(e.keyCode);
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
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
</script>

<table width="100%" style="text-align:left;" class="content">
    
<tr style="width:100%">
<td class="gridheader" colspan="4">Hospital IP Update</td>
</tr>

<tr>
<td style="width:25%" class="contentField"><asp:Label ID="lblHospital" runat="server" /><sup>*</sup></td>
<td style="width:25%"><asp:TextBox ID="TxtHospital" runat="server" Width="98%" Enabled="false"></asp:TextBox>
</td>
<td style="width:25%" class="contentField"><asp:Label ID="lblProvider" runat="server" /><sup>*</sup></td>
<td style="width:25%"><asp:DropDownList ID="DdlProvider" runat="server" CssClass="content" Width="98%" AutoPostBack ="true" OnSelectedIndexChanged="CalculateSchemeCount_TextChanged"></asp:DropDownList></td>
</tr>

<tr>
<td class="contentField" style="width:25%">Date<sup>*</sup></td>
<td style="width:25%"><asp:TextBox id="txtDate" CssClass="date_format" runat="server" style="width: 121px" maxlength="10"  AutoPostBack ="true" OnTextChanged="CalculateSchemeCount_TextChanged" /></td>
<td class="contentField" style="width:25%"></td>
<td style="width:25%" class="contentField"></td>
</tr>

<tr>
    <td colspan="4">
    <asp:UpdatePanel id="UpdatePanelDate" runat="server" UpdateMode="Conditional">
    <contenttemplate>
        <table width="100%" style="text-align:left;" class="content">

            <tr style="width:100%" class="gridheader">
                <td class="contentField" colspan="2">Total No of patients admitted other than CMCHIS in your hospital (Per day)</td>
                <td class="contentField" colspan="2">Total No of patients admitted under CMCHIS in your hospital  (Per day)</td>
            </tr>

            <tr>
            <td class="contentField" style="width:25%">Male (Per day)<sup>*</sup></td>
            <td style="width:25%"><asp:TextBox ID="txtNonScheme_Male" runat="server" Width="98%" class="nonSchemeValue" ></asp:TextBox></td>
            <td class="contentField" style="width:25%">Male (Per day)<sup>*</sup></td>
            <td style="width:25%" class="contentField"><asp:TextBox ID="txtScheme_Male" runat="server" Width="98%"  Enabled="false"></asp:TextBox></td>
            </tr>

            <tr>
            <td class="contentField" style="width:25%">Female (Per day)<sup>*</sup></td>
            <td style="width:25%"><asp:TextBox ID="txtNonScheme_Female" runat="server" Width="98%" class="nonSchemeValue" ></asp:TextBox></td>
            <td class="contentField" style="width:25%">Female (Per day)</td>
            <td style="width:25%" class="contentField"><asp:TextBox ID="txtScheme_Female" runat="server" Width="98%"  Enabled="false"></asp:TextBox></td>
            </tr>

            <tr class="contentBack">
            <td class="contentField" style="width:25%">Grand Total (other than CMCHIS)</td>
            <td style="width:25%"><asp:Label ID="lblNonScheme_Total" runat="server" Width="98%" class="nonSchemeTotal"></asp:Label></td>
            <td class="contentField" style="width:25%">Grand Total (CMCHIS)</td>
            <td style="width:25%" class="contentField"><asp:Label ID="lblScheme_Total" runat="server" Width="98%"></asp:Label></td>
            </tr>
        </table>
        </contenttemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="txtDate" />
             <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
        </Triggers>
        </asp:UpdatePanel>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender4" runat="server" TargetControlID="UpdatePanelDate">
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
<td colspan="4" align="center">
    <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="formbutton" Width="120px" OnClick="BtnSaveYes_Click" />  
</td>
</tr>

</table>

<asp:UpdatePanel id="UpdatePanelMessage" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
</contenttemplate>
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
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Saving...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>
        <asp:Panel ID="pnlLoad" runat="server" CssClass="progress" style="display:none;">
        <div class="container">
        <div class="header">Loading...</div>
        <div class="body">
        <img src="../imagesNew/activity.gif" alt="" />
        </div>
        </div>
        </asp:Panel>
</asp:Content>