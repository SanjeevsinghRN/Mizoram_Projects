<%@ Page Title="" Language="C#" MasterPageFile="~/DashBoard/HS_Report_User.master" AutoEventWireup="true" CodeFile="StatusWise_Prefix_Count.aspx.cs" Inherits="DashBoard_StatusWise_Prefix_Count" EnableEventValidation="false"  ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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

<table class="content trbaccolor" style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">

<tr>
    <td style="width:25%" class="contentbold">Zone</td>
    <td style="width:25%"><asp:DropDownList ID="ddlDistrict" CssClass="textbox" runat="server"></asp:DropDownList></td>
    <td class="contentbold" style="width:25%"><asp:Label ID="lblAge" runat="server" Text="Age" Visible="false" /></td>
    <td style="width:25%">
        <asp:DropDownList ID="ddlAge" runat="server" Visible="false">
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
    <td class="contentbold" style="width:25%">Hospital</td>
    <td style="width:25%"><asp:DropDownList ID="DdlProvider" runat="server" CssClass="textbox" ></asp:DropDownList></td>
    <td class="contentbold"><asp:Label ID="lblOwnerType" runat="server" Text="Owner Type" Visible="false"></asp:Label></td>
    <td><asp:DropDownList ID="ddlOwnerType" runat="server" CssClass="textbox" Visible="false" ></asp:DropDownList>
    </td>
</tr>

<tr>
    <td class="contentbold">Caste</td>
    <td><asp:DropDownList ID="ddlCaste" runat="server" CssClass="textbox"></asp:DropDownList>  </td>
    <td style="width:25%" class="contentbold">Gender</td>
    <td style="width:25%"><asp:DropDownList ID="ddlGender" CssClass="textbox" runat="server"></asp:DropDownList></td>
</tr>

<tr>
    <td></td>
    <td></td>
    <td></td>
    <td><asp:Button ID="btnSearch" runat="server" CssClass="btnsmallstyle" Text="Search" OnClick="btnSearch_Click" OnClientClick="javascript:$('#divprogress').show();" />
        <asp:Button ID="btnDownload" runat="server" CssClass="btnsmallstyle" Text="Download" OnClick="btnDownload_Click" /> 
    </td>
</tr>

<tr>
<td colspan="4">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
</contenttemplate>
    <Triggers>
        <asp:PostBackTrigger ControlID="btnSearch" />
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
</td>

</tr>

<tr>
<td colspan="4">
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate> 
    <table width="100%" >       
        <tr class="dashboard_header backcolorgreen forecolore">
            <td colspan="20" style="width:85%" align ="center"><strong style="font-size:larger"> Daily_Year Wise Preauth Status Report</strong></td>
        </tr>
        <tr  class="dashboard_header2">
            <td class="contentbold" style="width:10%">S.No</td>
            <td class="contentbold" >Activity</td>
            <td class="contentbold">Status</td>
            <td class="contentbold">H</td>
            <td class="contentbold">2H</td>
            <td class="contentbold">3H</td>
            <td class="contentbold">4H</td>
            <td class="contentbold">5H</td>
            <td class="contentbold">6H</td>
            <td class="contentbold">7H</td>
            <td class="contentbold">8H</td>
            <td class="contentbold">9H</td>
            <td class="contentbold">Old Policy (Total)</td>
            <td class="contentbold">X</td>
            <td class="contentbold">Grand Total</td>
        </tr>

        <tr>
            <td class="contentbold">1</td>
            <td colspan="2" class="contentbold">Total No. of Preauth. Sought for</td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Submit_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td rowspan="2" class="contentbold">2</td>
            <td rowspan="2" class="contentbold">Pre-Authorisation provided CMCHIS</td>
            <td class="contentbold">No. of Approved</td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">Amount Approved in Rs.</td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_2HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_3HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_4HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_5HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_6HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_7HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_8HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_9HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_OldPolicyAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_10HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Pvt_GrandTotalAmt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td rowspan="2" class="contentbold">3</td>
            <td rowspan="2" class="contentbold">Pre-Authorisation provided Government</td>
            <td class="contentbold">No. of Approved</td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">Amount Approved in Rs.</td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_2HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_3HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_4HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_5HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_6HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_7HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_8HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_9HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_OldPolicyAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_10HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_App_Govt_GrandTotalAmt" runat="server"></asp:Label></td>
        </tr>       

        <tr>
            <td class="contentbold">4</td>
            <td class="contentbold">Cancelled</td>
            <td class="contentbold"></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Cancel_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td rowspan="3" class="contentbold">5</td>
            <td rowspan="3" class="contentbold">Process Pending</td>
            <td class="contentbold">DENIED</td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Denied_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">NEED MORE INFO</td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_NeedMoreInfo_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">PROCESS</td>
            <td class="contentbold"><asp:Label ID="lblP_Process_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Process_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Process_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Process_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Process_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Process_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Process_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Process_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Process_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Process_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Process_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblP_Process_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr class="dashboard_header backcolorgreen forecolore" >
            <td colspan="20" style="width:85%" align ="center"><strong style="font-size:larger">Daily_Year Wise Claims Status Report</strong></td>
        </tr>

        <tr  class="dashboard_header1">
            <td class="contentbold" style="width:10%">S.No</td>
            <td class="contentbold" >Activity</td>
            <td class="contentbold">Status</td>
            <td class="contentbold">H</td>
            <td class="contentbold">2H</td>
            <td class="contentbold">3H</td>
            <td class="contentbold">4H</td>
            <td class="contentbold">5H</td>
            <td class="contentbold">6H</td>
            <td class="contentbold">7H</td>
            <td class="contentbold">8H</td>
            <td class="contentbold">9H</td>
            <td class="contentbold">Old Policy (Total)</td>
            <td class="contentbold">XH</td>
            <td class="contentbold">Grand Total</td>
        </tr>

        <tr>
            <td rowspan="2" class="contentbold">1</td>
            <td rowspan="2" class="contentbold">Pre-Auth / Approved</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">Amt.</td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_2HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_3HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_4HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_5HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_6HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_7HAmt" runat="server"></asp:Label></td>
             <td class="contentbold"><asp:Label ID="lblC_P_App_8HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_9HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_OldPolicyAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_10HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_P_App_GrandTotalAmt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td rowspan="2" class="contentbold">2</td>
            <td rowspan="2" class="contentbold">Received</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold"><asp:Label ID="lblC_Received_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">Preauth Amt.</td>
            <td class="contentbold"><asp:Label ID="lblC_Received_HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_2HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_3HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_4HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_5HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_6HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_7HAmt" runat="server"></asp:Label></td>
             <td class="contentbold"><asp:Label ID="lblC_Received_8HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_9HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_OldPolicyAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_10HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Received_GrandTotalAmt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td rowspan="2" class="contentbold">3</td>
            <td rowspan="2" class="contentbold">Approved</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold"><asp:Label ID="lblC_App_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">Amt.</td>
            <td class="contentbold"><asp:Label ID="lblC_App_HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_2HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_3HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_4HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_5HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_6HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_7HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_8HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_9HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_OldPolicyAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_10HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_GrandTotalAmt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td rowspan="2" class="contentbold">4</td>
            <td rowspan="2" class="contentbold">Govt. Hospitals Approved</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">Amt.</td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_2HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_3HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_4HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_5HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_6HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_7HAmt" runat="server"></asp:Label></td>
             <td class="contentbold"><asp:Label ID="lblC_App_Govt_8HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_9HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_OldPolicyAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_10HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_App_Govt_GrandTotalAmt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">5</td>
            <td class="contentbold">In Process</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold"><asp:Label ID="lblC_Process_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Process_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Process_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Process_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Process_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Process_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Process_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Process_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Process_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Process_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Process_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Process_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">6</td>
            <td class="contentbold">Need More Info</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_NeedMoreInfo_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">7</td>
            <td class="contentbold">Denied</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Denied_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td rowspan="2" class="contentbold"8</td>
            <td rowspan="2" class="contentbold">Paid Out <br />(Bank Confirmed)</td>
            <td class="contentbold">Nos.</td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_2HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_3HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_4HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_5HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_6HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_7HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_8HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_9HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_OldPolicyCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_10HCnt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_GrandTotalCnt" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentbold">Amt.</td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_2HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_3HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_4HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_5HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_6HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_7HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_8HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_9HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_OldPolicyAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_10HAmt" runat="server"></asp:Label></td>
            <td class="contentbold"><asp:Label ID="lblC_Paid_GrandTotalAmt" runat="server"></asp:Label></td>
        </tr>
    </table>
</contenttemplate>
    <Triggers>
        <asp:PostBackTrigger ControlID="btnSearch" />
    </Triggers>
</asp:UpdatePanel>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel2">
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
</td>
</tr>


</table>
 
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Loading...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>

</asp:Content>

