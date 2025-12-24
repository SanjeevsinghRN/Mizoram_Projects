<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BillingPackageTPA.aspx.cs" Inherits="hComm_BillingPackage"  EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
 <title>hComm: Hospital Management Platform: Billing Package</title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating(){ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=140; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() { 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
pnlPopup.style.display = 'none';
} 

function ValidateSearch()
{
return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
}

function TpaAutoSelected(source, eventArgs ) 
{
     document.getElementById("HidTpaCode").value="";
     var TpaID=eventArgs.get_value();
      
     if(TpaID.length>2)
     { 
      var TpaCode = TpaID.split("|");
      if(TpaCode[0] ==  document.getElementById("txtTpa").value)
      document.getElementById("HidTpaCode").value=TpaCode[1]; 
     }
}

function InsurCompAutoSelected(source, eventArgs ) 
{
     document.getElementById("HidInsCode").value="";
     var InsurID=eventArgs.get_value();
     if(InsurID.length>2)
     { 
      var InsurCode = InsurID.split("|");
      if(InsurCode[0] ==  document.getElementById("txtInsurComp").value)
      document.getElementById("HidInsCode").value=InsurCode[1]; 
     }
}

</script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="BtnSearch">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <div style="width:100%;text-align:center" class="headerContent">Payer/TPA Specific Billing Package Information <a href="NewPackageTPA.aspx" id="a_newbranch" runat="server" class="formbutton"> &nbsp; Add New Package TPA Rate &nbsp; </a></div>
 <div id="TrZone" runat="server" visible="false" class="contentBack" style="width:100%"> 
 <span class="contentbold" style="width:150px; display:inline-block"> Zone/City<sup>*</sup></span> : 
 <asp:DropDownList ID="DdlZone" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlZone_OnSelectedIndexChanged">
 </asp:DropDownList>
 <br />
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <span class="contentbold" style="width:150px; display:inline-block"> Provider</span> :  
 <asp:DropDownList ID="DdlHosp" runat="server" CssClass="content" OnSelectedIndexChanged="DdlHosp_OnSelectedIndexChanged" AutoPostBack="true" >
 </asp:DropDownList>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DdlZone" />
 </Triggers>
 </asp:UpdatePanel>
 </div>
  <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <table style="width:100%;" >
 <tr>
 <td style="height:50px; text-align:center">
<asp:TextBox ID="txtTpa" runat="server" style="width: 15%;" AutoPostBack="true" OnTextChanged="txtTpa_OnTextChanged" ></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACETpa" BehaviorID="ACBTpa" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPayer" ServicePath="../hComm/PayerAffAuto.asmx" TargetControlID="txtTpa" OnClientItemSelected ="TpaAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACETpa" runat="server"  TargetControlID="txtTpa" WatermarkText="Enter Payer/TPA" WatermarkCssClass="watermarked" />
 <input type="hidden" runat="server" id="HidTpaCode" />
 <asp:TextBox ID="txtInsurComp" runat="server" style="width: 20%;" AutoPostBack="true" OnTextChanged="txtInsurComp_OnTextChanged" ></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEInsurComp" BehaviorID="ACBInsurComp" runat="server" MinimumPrefixLength="3" ServiceMethod="GetInsurance" ServicePath="../hComm/InsuranceAffAuto.asmx" TargetControlID="txtInsurComp" OnClientItemSelected ="InsurCompAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACEInsurComp" runat="server"  TargetControlID="txtInsurComp" WatermarkText="Enter Insurance Company" WatermarkCssClass="watermarked" />
 <input type="hidden" runat="server" id="HidInsCode" />
  <asp:DropDownList ID="DdlRoomType" runat="server"  Width="15%" CssClass="content" OnSelectedIndexChanged="DdlRoomType_SelectedIndexChanged" AutoPostBack="true" >
 </asp:DropDownList>
 <asp:TextBox ID="Textsearch" runat="server" Width="20%" MaxLength="50"></asp:TextBox>&nbsp;
 <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="formbutton" OnClick="BtnSearch_OnClick" OnClientClick="return ValidateSearch();" />
 </td>
 </tr>
 <tr>
 <td  style="height:500px; vertical-align:top; ">

 <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
 
 <asp:GridView CssClass="content" ID="GVBillPackage" runat="server" EnableViewState="false" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" PageSize="10" OnPageIndexChanging="GVBillPackage_OnPageIndexChanging" AllowPaging="True" > 
 <Columns> 
 <asp:HyperLinkField DataTextField="PACKAGENAME"  HeaderText="Billing Package" SortExpression="PACKAGENAME" DataNavigateUrlFields="PKGTPAID" DataNavigateUrlFormatString="NewPackageTPA.aspx?pkgtpaId={0}" /> 
 <asp:BoundField DataField="TPANAME" HeaderText="Payer/TPA" SortExpression="TPANAME"/>
 <asp:BoundField DataField="INSCOMPNAME" HeaderText="Insurance Company" SortExpression="INSCOMPNAME"/>
 <asp:BoundField DataField="ROOMTYPE" HeaderText="Room Type" SortExpression="ROOMTYPE"/>
 <asp:BoundField DataField="CORPNAME" HeaderText="Corporate" SortExpression="CORPNAME"/>
 <asp:BoundField DataField="SPECIALITYNAME" HeaderText="Medical Speciality" SortExpression="SPECIALITYNAME"/>
 <asp:BoundField DataField="DESCRIPTION" HeaderText="Package Description" SortExpression="DESCRIPTION"/> 
 <asp:BoundField DataField="TOTALCHARGE" HeaderText="Billing Charges" SortExpression="TOTALCHARGE"/>
 <asp:BoundField DataField="SDATE1" HeaderText="Valid: From Date" SortExpression="SDATE"/>
 <asp:BoundField DataField="EDATE1" HeaderText="To Date" SortExpression="EDATE"/>
 <asp:BoundField DataField="STATUS" HeaderText="Active" SortExpression="STATUS"/>
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" /> 
 </asp:GridView>
 
 <br />
 </td>
 </tr>
 </table>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSearch" /> 
 <asp:AsyncPostBackTrigger ControlID="DdlHosp" />
 <asp:AsyncPostBackTrigger ControlID="txtTpa" />
 <asp:AsyncPostBackTrigger ControlID="txtInsurComp" />
 <asp:AsyncPostBackTrigger ControlID="DdlRoomType" />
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
 <div class="header">Searching...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 </form>
</body>
</html>
