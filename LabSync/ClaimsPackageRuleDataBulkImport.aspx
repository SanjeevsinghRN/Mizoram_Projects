<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsPackageRuleDataBulkImport.aspx.cs" Inherits="LabSync_ClaimsPackageRuleDataBulkImport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title>remedinet.com: Claims Validation Rules </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
  <link type="text/css" href="../Progress.css" rel="stylesheet" />
  <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
   <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=130; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 }
function validateFields() 
{

if(document.getElementById('<%=ddlTPA.ClientID%>').value=="0")
{
alert("Please Select Payer !!");
document.getElementById("<%=ddlTPA.ClientID%>").focus();
return false;
} 

if(document.getElementById('<%=DdlCitysource.ClientID%>').value=="Select Your City ")
{
alert("Please Select Source City !!");
document.getElementById("<%=DdlCitysource.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=DdlCitydesti.ClientID%>').value=="Select Your City ")
{
alert("Please Select Destination City !!");
document.getElementById("<%=DdlCitydesti.ClientID%>").focus();
return false;
}

if(document.getElementById('<%=DdlCitysource.ClientID%>').value==document.getElementById('<%=DdlCitydesti.ClientID%>').value)
{
alert("You have to Choose Diffrerent Destination City !!");
document.getElementById("<%=DdlCitydesti.ClientID%>").focus();
return false;
}


document.getElementById('<%=BTNUpdate.ClientID%>').style.display='none';
setTimeout('ShowButton()',20000);

}
function ShowButton() 
{
document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
}


</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td  class="headerContent">
 Bulk Import of Package Validation/Alerts Rules from Source City to Destination City
 </td>
 </tr>
 <tr>
 <td > 
 <table style="width:100%;"  class="contents"> 
 <tr id="TR_payer" runat="server">
 <td style="width:20%" class="contentbold">
 Payer<sup>*</sup></td>
 <td style="width:80%">
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content"  AutoPostBack="true"  >
</asp:DropDownList>
 </td>
 </tr>
 
 <tr class="headerContent2">
 <td>Source City<sup>*</sup>
 </td>
<td >Destination City<sup>*</sup></td>
 
 </tr>
 <tr>
 <td>
 <asp:DropDownList ID="DdlCitysource" runat="server" CssClass="content" >
</asp:DropDownList>
 </td>
 <td>
<asp:DropDownList ID="DdlCitydesti" runat="server" CssClass="content" >
</asp:DropDownList>
 </td>
 </tr>
 </table> 
 <asp:Button ID="BTNUpdate" runat="server" Width="100px" Text="Bulk Import" CssClass="formbutton" OnClientClick="return validateFields();" OnClick="BTNUpdate_Click"  />
</td>
</tr>
<tr>
<td style="height:200px">
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" ID="GV1" runat="server" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="true" PageSize="25" OnPageIndexChanging="GV1_PageIndexChanging" >
 <Columns>
 <asp:BoundField DataField="PKGICDDESC" HeaderText="ICD PCS/ Package" />
 <asp:BoundField DataField="PROVIDERCITY" HeaderText="City" />
<asp:BoundField DataField="GENDER" HeaderText="Gender" />
<asp:BoundField DataField="AGEGROUP" HeaderText="Age Group" />
 <asp:BoundField DataField="duration" HeaderText="Stay Duration" />
 <asp:TemplateField >
 <HeaderTemplate >Package Rate: Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("TAXMALE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
<asp:TemplateField >
 <HeaderTemplate >Room Rent: % : Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("roomrent") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >ICU Charges: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("ICUrent") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Surgeon: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("SURGEONFEE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Doctor: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("DOCRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Nursing: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("NURSRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Pharmacy: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("PHARMARATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 
  <asp:TemplateField >
 <HeaderTemplate >Investigation: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("LABRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Implant: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("IMPLANTRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >OT: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("OTRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Dialysis: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("DIALYSISRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
   <asp:BoundField DataField="ENTITYNAME"  HeaderText="Entity" />
   <asp:BoundField DataField="ENTITYCODE" HeaderText="code" Visible="false" />
 </Columns> 
 <HeaderStyle CssClass="headerContent2" Font-Size="10px" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 <asp:AsyncPostBackTrigger ControlID="BtnSMSYes" />
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
   <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
  <asp:Panel ID="PanelSMS" runat="server" Style="display: none;" CssClass="modalPopup">
  
 <asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <div class="contents">
  <asp:Panel ID="PanelSMSDrag" runat="server" CssClass="headerContent">  
   Destination city:'<%=ViewState["piename"]%>' having '<%=ViewState["desicnt"]%>' Records Are You Sure to insert with Source City: '<%=ViewState["source"]%>'  Records ? 
  </asp:Panel> 
  </div>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnSMSYes" />
</Triggers>
</asp:UpdatePanel>
 <br /> 
  <div style="text-align: center;">
  <input type="hidden" id="HidTarget" runat="server" />  
  <asp:Button ID="BtnSMSYes" runat="server" Text="OK"  Width="80" CssClass="formbutton" OnClick="BtnSMSYes_Click" />&nbsp;&nbsp;
  <asp:Button ID="BtnSMSNo" runat="server" Width="80" Text="Cancel" CssClass="formbutton"/> 
  </div> 
 </asp:Panel>
 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground"  
  TargetControlID="HidTarget" BehaviorID="MPE2" 
  PopupControlID="PanelSMS"  
  CancelControlID="BtnSMSNo"  PopupDragHandleControlID="PanelSMSDrag" /> 
  </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </form>
</body>
</html>
