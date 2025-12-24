<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Bank_AC_Data.aspx.cs" Inherits="Payer_Bank_AC_Data" EnableSessionState="ReadOnly" ValidateRequest="false"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
  <title>Claims Payment Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
</script>
<script language="javascript" type="text/javascript">
		
  function showHideContent(id, show)
  { 
 if (document.getElementById(id)) 
 {
  var elem = document.getElementById(id);
 if (show) 
 {
  elem.style.display = 'block';
  elem.style.visibility = 'visible';
 } 
 else
 {
  elem.style.display = 'none';
  elem.style.visibility = 'hidden';
 } 
 document.getElementById('Lblmsg').innerText="";
  
 }
  } 	
function ValidateFields()
{
if(document.getElementById('<%=DdlBank1.ClientID%>').value.length<3)
 {
 alert("Please Select Bank !!");
 document.getElementById("<%=DdlBank1.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=TxtIFSC1.ClientID%>').value.length<3)
 {
 alert("Please Enter IFSC Code!!");
 document.getElementById("<%=TxtIFSC1.ClientID%>").focus();
 return false;
 }
 if(isNaN(parseInt(document.getElementById('<%=TxtIFSC1.ClientID%>').value)))
 {
 alert("Please Enter IFSC Code in Numbers !!");
 document.getElementById("<%=TxtIFSC1.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=DdlAccType1.ClientID%>').value=="0")
 {
 alert("Please Select Account Type !!");
 document.getElementById("<%=DdlAccType1.ClientID%>").focus();
 return false;
 } 
 if(document.getElementById('<%=TxtAccNo.ClientID%>').value.length<3)
 {
 alert("Please Enter Account No. !!");
 document.getElementById("<%=TxtAccNo.ClientID%>").focus();
 return false;
 }
 if(isNaN(parseInt(document.getElementById('<%=TxtAccNo.ClientID%>').value)))
 {
 alert("Please Enter Account No.in Numbers !!");
 document.getElementById("<%=TxtAccNo.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=TxtBeneHospital.ClientID%>').value.length<3)
 {
 alert("Please Enter Beneficiary Name !!");
 document.getElementById("<%=TxtBeneHospital.ClientID%>").focus();
 return false;
 }
  if(!chkSpecialChars1('TxtIFSC1'))
 {
  document.getElementById("<%=TxtIFSC1.ClientID%>").focus();
   return false ;
 }
  if(!chkSpecialChars1('TxtAccNo'))
 {
  document.getElementById("<%=TxtAccNo.ClientID%>").focus();
   return false ;
 }
 if(!chkSpecialChars1('TxtBeneHospital'))
 {
  document.getElementById("<%=TxtBeneHospital.ClientID%>").focus();
   return false ;
 }
}
</script>
</head>
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">    
    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>     
   <div style="width:100%" class="gridheader"> Manage Provider Bank Account Details </div>
    <table style="width:100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">

   <tr>
  <td>
  <asp:UpdatePanel id="UpdatePanel2"  runat="server"  UpdateMode="Conditional">
 <contenttemplate>
  <table width="100%" id="TabProviderAcc" runat="server" visible="false">
  <tr class="headerContent"> 
  <td style="width:17%">
  Provider</td>
  <td style="width:17%">
  Bank<sup>*</sup>
  </td>
  <td style="width:17%">
  IFSC Code<sup>*</sup>
  </td>
  <td style="width:17%" >
 Account Type<sup>*</sup>
  </td> 
  <td style="width:17%" >
 Account No.<sup>*</sup>
  </td>
  <td style="width:17%">
  Beneficiary Name<sup>*</sup>
  </td>
  </tr>
  <tr> 
  <td >
 <asp:Label ID="LblHospital" runat="server" CssClass="bluecontentbold" ></asp:Label>  
  </td>
  <td>
  <asp:DropDownList ID="DdlBank1" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList>
  </td>
  <td>
 <asp:TextBox ID="TxtIFSC1" runat="server" MaxLength="30"></asp:TextBox> 
  </td>
  <td>
 <asp:DropDownList ID="DdlAccType1" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList>
 </td>
  <td>
 <asp:TextBox ID="TxtAccNo" runat="server" MaxLength="30"></asp:TextBox> 
 </td>
  <td>
 <asp:TextBox ID="TxtBeneHospital" runat="server" MaxLength="100"></asp:TextBox> 
  </td> 
  </tr>
  
  <tr>
  <td  colspan="6" align="center">
 <asp:Button ID="BtnUpdate" runat="server" Text="Update"  CssClass="formbutton" OnClientClick="return ValidateFields();" OnClick="BtnUpdate_Click" />
 &nbsp; &nbsp; 
 <input type="Button" value="Cancel" id="BtnReset" class="formbutton" onclick="showHideContent('TabProviderAcc', false)" />
 
  </td>
  </tr>
  </table>
  </contenttemplate>  
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="GridProviderAcc"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
 
  </td>
  </tr>
  <tr>
  <td >
  <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
  
 <asp:GridView CssClass="content" ID="GridProviderAcc" runat="server" Width="100%" AllowPaging="true" PageSize="20"
  AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
  CaptionAlign="Left" OnSelectedIndexChanged="GridProviderAcc_SelectedIndexChanged" OnPageIndexChanging="GridPageIndexChanging" DataKeyNames="HOSPCODE,BANKCODE,ACCTYPEID" >
  <Columns>  
  <asp:BoundField DataField="HOSPNAME" HeaderText="Provider"/>
  <asp:BoundField DataField="BANKNAME" HeaderText="Bank"/>
  <asp:BoundField DataField="IFSCCODE" HeaderText="IFSC Code"/>
  <asp:BoundField DataField="ACCTYPE" HeaderText="Account Type"/>
 <asp:BoundField DataField="ACCNO" HeaderText="Account Number"/>
 <asp:BoundField DataField="BENEFICIARY" HeaderText="Beneficiary Name"/>
  <asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
  </Columns>
  <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"  />
 </asp:GridView>
 </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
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
  </td>
  </tr>
  </table>
    </form>
</body>
</html>
