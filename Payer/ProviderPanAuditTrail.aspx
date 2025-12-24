<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProviderPanAuditTrail.aspx.cs" Inherits="Payer_ProviderPanAuditTrail" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Claims Payment Management Platform </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
</head>
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<div style="width:100%" class="headerContent"  onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
Provider Tax IDs: PAN, TAN and Service Tax Reg. No. Audit Trail for
<asp:Label ID="lblProvider" runat="server" ></asp:Label>
</div><br/><br/>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" ID="GVFillProviderPan" runat="server" Width="100%" AllowPaging="true" PageSize="20"
AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
CaptionAlign="Left" OnPageIndexChanging="GVFillProviderPan_PageIndexChanging" >
<Columns>
<asp:BoundField DataField="Pan" HeaderText="PAN"/>
<asp:BoundField DataField="Tan" HeaderText="TAN"/>
<asp:BoundField DataField="TaxRegno" HeaderText="Service Tax Reg. No."/>
<asp:BoundField DataField="ZONEGROUPNAME" HeaderText="Zone Group"/>
<asp:BoundField DataField="TAXEXEMPT" HeaderText="Tax Exempt"/>
<asp:BoundField DataField="TdsPerc" HeaderText="TDS %"/>
<asp:BoundField DataField="TdsExemptLimit" HeaderText="Tax Exempt Limit"/>
<asp:BoundField DataField="ExemptedAmt" HeaderText="Exempted Amount "/>
<asp:BoundField DataField="TdsExmptDuration" HeaderText="Tax Exempt Period"/> 
<asp:BoundField DataField="StDuration" HeaderText="Service Tax Reg. Validity"/> 
<asp:BoundField DataField="TaxExemptReason" HeaderText="Tax Exempt Reason"/>
<asp:BoundField DataField="UpdatedBy" HeaderText="Updated By"/>
<asp:BoundField DataField="UpdatedOn" HeaderText="Updated Time"/>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left"  />
</asp:GridView>
</form>
</body>
</html>
