<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PMJAY_API.aspx.cs" Inherits="PMJAY_PMJAY_API" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Payer Claims  Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>    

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
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" >
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 

<table width="90%" border="0" class="tblmsearch" >
<tr>
    <td colspan="2" align="center"><img src="../images_hcon/cmchistn_logo.jpg" alt="" /></td>
</tr>

<tr>
    <td colspan="2" align="center"><asp:Label ID="lblHeading" runat="server" CssClass="bluecontentbold"  style="font-size:25px" Text="PMJAY Integration API" ></asp:Label><br /><br /></td>
</tr> 

<tr>
    <td colspan="2" align="center"><asp:TextBox ID="txtJson" runat="server" TextMode="MultiLine" Rows="10" Columns="120"></asp:TextBox><br /><br /></td>
</tr> 

<tr>
   <td colspan="2" align="center" >
        <input id="btnPackageService" type="button" value="Package Service" class="formbutton" runat="server" onserverclick="btnPackageService_ServerClick" /> &nbsp;&nbsp;&nbsp;
        <input id="btnTransactionService" type="button" value="Transaction Service" class="formbutton" runat="server" onserverclick="btnTransactionService_ServerClick" /> &nbsp;&nbsp;&nbsp;
        <input id="btnCheckWallet" type="button" value="Check Wallet Service" class="formbutton" runat="server" onserverclick="btnCheckWalletService_ServerClick" /> &nbsp;&nbsp;&nbsp;
        <input id="btnHospitalService" type="button" value="Hospital Service" class="formbutton" runat="server" onserverclick="btnHospitalService_ServerClick" /> &nbsp;&nbsp;&nbsp;
       <input id="btnManPowerService" type="button" value="Man Power Service" class="formbutton" runat="server" onserverclick="btnManPowerService_ServerClick" /> &nbsp;&nbsp;&nbsp;
   </td>
</tr>

<tr>
    <td colspan="2">
        <input type="radio" runat="server" id="optTextLink" name="optPmjayLink" checked="true" />Test Link
        <input type="radio" runat="server" id="optLiveLink" name="optPmjayLink" />Live Link
    </td>
</tr> 

<tr>
<td colspan="2" >
    <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
    <contenttemplate> 
        <asp:Label ID="LBLApiName" runat="server" CssClass="bluecontentbold" style="color:brown;font-size:15px" ></asp:Label> <br /><br />
               
        <asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold" style="color:red" ></asp:Label><br /><br /><br /><br />

        <div style="width:1100px"><b>Sample Package API:</b><br />
            <asp:Label ID="LBLPackageJson" runat="server" CssClass="bluecontentbold" style="word-wrap: break-word" ></asp:Label> 
        </div><br /><br />

        <div style="width:1100px"><b>Sample Transaction API:</b><br />
            <asp:Label ID="LBLTransJson" runat="server" CssClass="bluecontentbold" style="word-wrap: break-word" ></asp:Label> 
        </div><br /><br />

        <div style="width:1100px"><b>Sample Check Wallet API:</b><br />
            <asp:Label ID="LBLCheckWalletJson" runat="server" CssClass="bluecontentbold" style="word-wrap: break-word" ></asp:Label> 
        </div><br /><br />

        <div style="width:1100px"><b>Sample Hospital API:</b><br />
            <asp:Label ID="LBLHospitalJson" runat="server" CssClass="bluecontentbold" style="word-wrap: break-word" ></asp:Label> 
        </div><br /><br />

        <div style="width:1100px"><b>Sample ManPower API:</b><br />
            <asp:Label ID="LBLManPowerJson" runat="server" CssClass="bluecontentbold" style="word-wrap: break-word" ></asp:Label> 
        </div><br /><br />

    </contenttemplate>
    <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnPackageService" /> 
            <asp:AsyncPostBackTrigger ControlID="btnTransactionService" /> 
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
    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
    <div class="container">
    <div class="header">Loading...</div>
    <div class="body">
    <img src="../imagesNew/activity.gif" alt="" />
    </div>
    </div>
    </asp:Panel> 
</td>
</tr>
</table>
</form>
</body>
</html>
