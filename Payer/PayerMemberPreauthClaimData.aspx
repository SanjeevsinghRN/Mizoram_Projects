<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerMemberPreauthClaimData.aspx.cs" Inherits="Payer_PayerMemberPreauthClaimData" EnableSessionState="ReadOnly" EnableViewState="false" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> Preauth/Claims File Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="PayerMemberPreauthClaimData.aspx.cs" Inherits="Payer_PayerMemberPreauthClaimData" EnableEventValidation="false" viewStateEncryptionMode ="Never" enableViewStateMac="false"  ValidateRequest="false" %>

<asp:Content ContentPlaceHolderID ="ContentPlaceHolder1" ID="preenhance" runat="server" >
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
   
<%--</head>
<body ondragstart="return false" draggable="false" >--%>
 <%--<form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">--%>
 <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> --%>
 <div style="width:100%; text-align:center">
      <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px;">
<div class="container-fluid justify-content-center" style="width: 100%;">
    <div class="formheader-mizoram">
        <h3 style="font-weight: 700;">Payer Member IP/OP - Preauth/Claims/Re-Imbursement Data</h3>
    </div>
</div>
          </header>
 <table style="width:100%">
 <tr>
 <td> 
     


 <%--<div style="width:100%;" class="headerContent">Payer Member IP/OP - Preauth/Claims/Re-Imbursement Data
 </div>--%>
 <asp:UpdatePanel id="UpdatePanel11" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg1" runat="server" CssClass="bluecontentbold" style="top: 90px;"></asp:Label>
 <asp:GridView CssClass="content" ID="GridIPPreauth" runat="server" Width="100%"  
 AutoGenerateColumns="False"  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" OnRowDataBound="GridIPPreauth_RowDataBound">
 <Columns>
<asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno" HeaderStyle-Width="110"
 DataNavigateUrlFormatString="../PPN/TPA/UI/TPADetails.aspx?refno={0}" />
 <asp:BoundField HeaderText="Payer Zone" DataField="TPAZONE" />
 <asp:BoundField HeaderText="Patient Name" DataField="pr_name"  />
 <asp:BoundField HeaderText="Policy/Card No." DataField="pr_polno"  />
 <asp:BoundField HeaderText="Patient Payer ID" DataField="pr_tpaid"  />
 <asp:BoundField HeaderText="Hospital" DataField="hospname" />
 <asp:BoundField HeaderText="Preauth Status" DataField="status" />
 <asp:BoundField HeaderText="Authorised Time" DataField="PROCESSTIME" />
 <asp:BoundField HeaderText="App Amt(INR)" DataField="TOTALAPPAMOUNT" />  
  </Columns>
 <HeaderStyle CssClass="headerContent"/>
 </asp:GridView>
</contenttemplate>
</asp:UpdatePanel>
 <br />
   <asp:UpdatePanel id="UpdatePanel12" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LblClaims1" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridIPClaims" runat="server" Width="100%" 
 AutoGenerateColumns="False"  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" OnRowDataBound="GridIPClaims_RowDataBound">
 <Columns>
<asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno" HeaderStyle-Width="110"
 DataNavigateUrlFormatString="../CGHS/ClaimHistory.aspx?refno={0}" />
 <asp:BoundField HeaderText="Payer Zone" DataField="TPAZONE" />
 <asp:BoundField HeaderText="Patient Name" DataField="pr_name"  />
 <asp:BoundField HeaderText="Policy/Card No." DataField="pr_polno"  />
 <asp:BoundField HeaderText="Patient Payer ID" DataField="pr_tpaid"  />
 <asp:BoundField HeaderText="Hospital" DataField="hospname" />
 <asp:BoundField HeaderText="Claim Status" DataField="status" />
  <asp:BoundField HeaderText="Authorised Time" DataField="PROCESSTIME" />
 <asp:BoundField HeaderText="App Amt(INR)" DataField="TOTALAPPAMOUNT" />   
  </Columns>
 <HeaderStyle CssClass="headerContent"/>
 </asp:GridView>
 </contenttemplate>
</asp:UpdatePanel>
  <asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridPreauth" runat="server" Width="100%"  
 AutoGenerateColumns="False"  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" OnRowDataBound="GridPreauth_RowDataBound">
 <Columns>
<asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno" HeaderStyle-Width="110"
 DataNavigateUrlFormatString="../OP_PPN/OP_PreAuthProcessView.aspx?refno={0}" />
 <asp:BoundField HeaderText="Payer Zone" DataField="TPAZONE" />
 <asp:BoundField HeaderText="Patient Name" DataField="pr_name"  />
 <asp:BoundField HeaderText="Policy/Card No." DataField="pr_polno"  />
 <asp:BoundField HeaderText="Patient Payer ID" DataField="pr_tpaid"  />
 <asp:BoundField HeaderText="Hospital" DataField="DCNAME" />
 <asp:BoundField HeaderText="Preauth Status" DataField="status" />
 <asp:BoundField HeaderText="Authorised Time" DataField="PROCESSTIME" />
 <asp:BoundField HeaderText="App Amt(INR)" DataField="TOTALAPPAMOUNT" /> 
  </Columns>
 <HeaderStyle CssClass="headerContent"/>
 </asp:GridView>
</contenttemplate>
</asp:UpdatePanel>
 <br />
   <asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LblClaims" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridClaims" runat="server" Width="100%" 
 AutoGenerateColumns="False"  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" OnRowDataBound="GridClaims_RowDataBound">
 <Columns>
<asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno" HeaderStyle-Width="110"
 DataNavigateUrlFormatString="../OP_CGHS/OP_ClaimProcessView.aspx?refno={0}" />
 <asp:BoundField HeaderText="Payer Zone" DataField="TPAZONE" />
 <asp:BoundField HeaderText="Patient Name" DataField="pr_name"  />
 <asp:BoundField HeaderText="Policy/Card No." DataField="pr_polno"  />
 <asp:BoundField HeaderText="Patient Payer ID" DataField="pr_tpaid"  />
 <asp:BoundField HeaderText="Hospital" DataField="DCNAME" />
 <asp:BoundField HeaderText="Claim Status" DataField="status" />
  <asp:BoundField HeaderText="Authorised Time" DataField="PROCESSTIME" />
 <asp:BoundField HeaderText="App Amt(INR)" DataField="TOTALAPPAMOUNT" />  
 
  </Columns>
 <HeaderStyle CssClass="headerContent"/>
 </asp:GridView>
 </contenttemplate>
</asp:UpdatePanel>


<br />
   <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LblReImburse" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridReImburse" runat="server" Width="100%" 
 AutoGenerateColumns="False"  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" OnRowDataBound="GridReImburse_RowDataBound">
 <Columns>
<asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" HeaderStyle-Width="110" DataNavigateUrlFields="refno,HID,CLAIMTYPE"
 DataNavigateUrlFormatString="../OP_PPN/OP_PreAuthProcessView.aspx?refno={0}&HID={1}&ctype={2}"  />
 <asp:BoundField HeaderText="Payer Zone" DataField="TPAZONE" />
 <asp:BoundField HeaderText="Patient Name" DataField="pr_name"  />
 <asp:BoundField HeaderText="Policy/Card No." DataField="pr_polno"  />
 <asp:BoundField HeaderText="Patient Payer ID" DataField="pr_tpaid"  />
 <asp:BoundField HeaderText="Hospital" DataField="DCNAME"  />
 <asp:BoundField HeaderText="Claim Status" DataField="status" />
  <asp:BoundField HeaderText="Authorised Time" DataField="PROCESSTIME" />
 <asp:BoundField HeaderText="App Amt(INR)" DataField="TOTALAPPAMOUNT" />  
 
  </Columns>
 <HeaderStyle CssClass="headerContent"/>
 </asp:GridView>
 </contenttemplate>
</asp:UpdatePanel>
 </td>
 </tr>
 </table>
 
 </div>
    </asp:Content>
 <%--</form>
</body>
</html>--%>
