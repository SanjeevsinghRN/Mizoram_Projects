<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PreAuthPayerInbox.aspx.cs" Inherits="Payer_PreAuthPayerInbox" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Payer PreAuth  Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  

 pnlPopup.style.display = '';	 

 var x=400;
 var y=150; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 
 pnlPopup.style.display = 'none';
 } 
 
function Validatesearch()
{
if(document.getElementById('<%=Textsearch.ClientID%>').value.length>3)
{
return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
}
else
{

alert("Please enter search input with minimum 4 characters !!");
return false;

}
}

 function excelValidate()
  { 
    document.getElementById("<%=BtnExcel.ClientID%>").style.visibility='hidden';    
    setTimeout("document.getElementById('<%=BtnExcel.ClientID%>').style.visibility='visible'",10000) 
  }

 </script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center">
  <table style="width:100%;">
  <tr>
  <td style="height:500px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent"> PreAuth Management </div>
  <br />
  <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click"/>
 <br />
 <br />
 <asp:DropDownList ID="ddltpa" runat="server" CssClass="content"  Visible="false">
 </asp:DropDownList> &nbsp; 
 <asp:DropDownList ID="ddlhosp" runat="server" CssClass="content">
 </asp:DropDownList> &nbsp; 
 <asp:DropDownList ID="DDLtpaZone" runat="server"  CssClass="content">
 </asp:DropDownList> &nbsp; 
 <asp:Button ID="BtnProc" runat="server" Text="Processed" CssClass="formbutton" Width="110px" OnClick="BtnProc_Click" /> 
 <asp:Button ID="BtnUnProc" runat="server" Text="UnProcessed" CssClass="formbutton" Width="110px" OnClick="BtnUnProc_Click"  /> 
  <asp:Button ID="BtnExcel" runat="server" Text="Excel MIS" OnClientClick="return excelValidate();" CssClass="formbutton" Width="110px" OnClick="BtnExcel_Click"  /> 
     <br />
    
 <br /> 
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="GridMember" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="10"  DataKeyNames="CLAIMSTATUS"  OnPageIndexChanging="GridMember_PageIndexChanging" OnRowDataBound="GridMember_RowDataBound" >
 <Columns>
  <asp:HyperLinkField DataTextFormatString="Re-Request" DataTextField="REFNO" HeaderText="Re-Request" DataNavigateUrlFields="REFNO" 
 DataNavigateUrlFormatString="PreAuthPayer.aspx?refno={0}&reqtype=rerequest" Target="_top"/>
 <asp:BoundField HeaderText="Ref ID" DataField="refno" SortExpression="refno" />
 <asp:BoundField HeaderText="Patient" DataField="pr_name" SortExpression="pr_name" />
 <asp:BoundField HeaderText="Hospital" DataField="hospname" SortExpression="hospname" />
 <asp:BoundField HeaderText="Member Id" DataField="PR_TPAID" SortExpression="PR_TPAID" />
 <asp:BoundField HeaderText="Policy/Card No." DataField="PR_POLNO" SortExpression="PR_POLNO" />
 <asp:BoundField HeaderText="Mobile" DataField="PR_MOBILE" SortExpression="PR_MOBILE" />
 <asp:BoundField HeaderText="Main Member/ Employee" DataField="EMPLOYEENAME" SortExpression="EMPLOYEENAME" />
 <asp:BoundField HeaderText="Corporate/ Society" DataField="PR_CORP" SortExpression="PR_CORP" /> 
 <asp:BoundField HeaderText="Zone" DataField="TPAZONE" SortExpression="TPAZONE" />
 <asp:BoundField HeaderText="PreAuth App Amt."  DataField="TOTALAPPAMOUNT" SortExpression="TOTALAPPAMOUNT" />
 <asp:BoundField HeaderText="Process Time" DataField="AUTHORIZEDTIME"  SortExpression="dateorder1" />
 <asp:BoundField HeaderText="PreAuth Status" DataField="PREAUTHSTATUS" SortExpression="PREAUTHSTATUS"  ItemStyle-ForeColor="RoyalBlue" />
  </Columns>
 <HeaderStyle CssClass="headerContent"  Font-Size="10px"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
 <asp:asyncPostBackTrigger ControlID="BtnProc" /> 
 <asp:asyncPostBackTrigger ControlID="BtnUnProc" /> 
 </Triggers>
 </asp:UpdatePanel>  
   
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
 <div class="header">Searching...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
</td>
  </tr>
  </table>
    </div>
  <br />
    </form>
</body>
</html>
