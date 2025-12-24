<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="false" CodeFile="MemberMedical.aspx.cs" Inherits="Payer_MemberMedical" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Add/Update Member Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>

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
</script>
<script type="text/javascript" language="javascript">
function ValidateFileExt()
{
var regexpr=/(.JPG|.JPEG|.GIF|.PDF|.jpeg|.jpg|.gif|.pdf)$/;
var flag=true;
if(document.getElementById("<%=File0.ClientID%>").value.length>3)
{
if (document.getElementById("<%=File0.ClientID%>").value.search(regexpr)==-1) 
{
alert("Only pdf, jpg and gif File Format is Allowed !!");
return false;
}
} 
else
{
alert("Please Select a File !!");
return false;
} 
}
var Rbcontrol=new Array("<%=rbHT.ClientID%>","<%=rbDiabetic.ClientID%>","<%=rbHeart.ClientID%>","<%=rbCOPD.ClientID%>","<%=rbSTD.ClientID%>","<%=rbAsthama.ClientID%>","<%=rbDiseases.ClientID%>","<%=rbDrugsIntox.ClientID%>","<%=RadEpilepsy.ClientID%>","<%=RadCancer.ClientID%>","<%=RadArthritis.ClientID%>","<%=RdoSmoking.ClientID%>");
var Txtmonthcontrol=new Array("<%=txtHTMONTH.ClientID %>","<%=txtDiabeticMONTH.ClientID %>","<%=txtHEARTMONTH.ClientID %>","<%=txtCOPDMONTH.ClientID %>","<%=txtHIVMONTH.ClientID %>","<%=txtASThMONTH.ClientID %>","<%=txtothMONTH.ClientID %>","<%=txtalcMONTH.ClientID %>","<%=txtEpiMONTH.ClientID %>","<%=txtCanMONTH.ClientID %>","<%=txtArtMONTH.ClientID %>","<%=txtsmoMONTH.ClientID %>");  
var Txtyearcontrol=new Array("<%=txtHTYEAR.ClientID %>","<%=txtDiabeticYEAR.ClientID %>","<%=txtHEARTYEAR.ClientID %>","<%=txtCOPDYEAR.ClientID %>","<%=txtHIVYEAR.ClientID %>","<%=txtASThYEAR.ClientID %>","<%=txtothYEAR.ClientID %>","<%=txtalcYEAR.ClientID %>","<%=txtEpiYEAR.ClientID %>","<%=txtCanYEAR.ClientID %>","<%=txtArtYEAR.ClientID %>","<%=txtsmoYEAR.ClientID %>");  
function FinalValidation()
{
for(i=0;i<Rbcontrol.length;i++)
{  
var rdo=document.getElementsByName(Rbcontrol[i]); 
for(j=0;j<rdo.length;j++)
{ 
if(rdo[j].checked)
{
if(rdo[j].value=="Yes")
{
if((document.getElementById(Txtmonthcontrol[i]).value.length<1)&&(document.getElementById(Txtyearcontrol[i]).value.length<1))
{
alert("Please Enter Since When Years/Months !!");
document.getElementById(Txtmonthcontrol[i]).focus();
return false;
}
}
}
}
}
                                                                                                                                                                                                                                                         
var PEDMONTH=new Array("<%=txtHTMONTH.ClientID %>","<%=txtDiabeticMONTH.ClientID %>","<%=txtHEARTMONTH.ClientID %>","<%=txtCOPDMONTH.ClientID %>","<%=txtHIVMONTH.ClientID %>","<%=txtASThMONTH.ClientID %>","<%=txtEpiMONTH.ClientID %>","<%=txtCanMONTH.ClientID %>","<%=txtArtMONTH.ClientID %>","<%=txtothMONTH.ClientID %>","<%=txtalcMONTH.ClientID %>","<%=txtsmoMONTH.ClientID %>");  
for(var i=0;i<PEDMONTH.length;i=i+1)
{
if(document.getElementById(PEDMONTH[i]).value.length>1)
{
if(parseInt(document.getElementById(PEDMONTH[i]).value,10)>= 12)
{
alert("Please Enter a Month less than 12  !! ");
document.getElementById(PEDMONTH[i]).focus();    
return false;
}
}
}
}

function DisableRdoOnload()
{ 
for(i=0;i<Rbcontrol.length;i++)
{  
var rdo=document.getElementsByName(Rbcontrol[i]); 
for(j=0;j<rdo.length;j++)
{ 
if(rdo[j].checked)
{
if(rdo[j].value=="Yes")
{
document.getElementById(Txtmonthcontrol[i]).disabled=false;
document.getElementById(Txtyearcontrol[i]).disabled=false;
}  
else
{
document.getElementById(Txtmonthcontrol[i]).disabled=true;
document.getElementById(Txtyearcontrol[i]).disabled=true;
document.getElementById(Txtmonthcontrol[i]).value="";
document.getElementById(Txtyearcontrol[i]).value="";
}
}
}
}
if(top.location!=document.location)
{
parent.resizeCaller();
}
}

function RdoCliked(val)
{
var rdo=document.getElementsByName(Rbcontrol[val]); 
for(j=0;j<rdo.length;j++)
{ 
if(rdo[j].checked)
{
if(rdo[j].value=="Yes")
{
document.getElementById(Txtmonthcontrol[val]).disabled=false;
document.getElementById(Txtyearcontrol[val]).disabled=false;
}  
else
{
document.getElementById(Txtmonthcontrol[val]).disabled=true;
document.getElementById(Txtyearcontrol[val]).disabled=true;
document.getElementById(Txtmonthcontrol[val]).value="";
document.getElementById(Txtyearcontrol[val]).value="";
}
}
}
}
 </script>
</head>
<body ondragstart="return false" draggable="false"  onload="DisableRdoOnload()">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%; text-align:center" class="headerContent">Member Medical Information</div>
<table style="width:100%" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr class="contentBack">
 <td class="contentbold">
 Blood Group</td>
 <td>
 <asp:DropDownList ID="DDLBloodGroup" runat="server" CssClass="contents">
 </asp:DropDownList>
 </td>
<td class="contentField">Identification Marks
 </td>
 <td>
 <asp:TextBox ID="Iremarks" runat="server" MaxLength="300" Width="98%" TextMode="MultiLine"></asp:TextBox>
 </td>
 </tr>
 <tr class="headerContent2">
 <td colspan="2" >
 Pre-Existing Diseases/Past History</td>
 <td colspan="2"> Since When & Remarks</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" style="width:25%">
 Hyper Tension</td>
 <td style="width:25%">
 <asp:RadioButtonList ID="rbHT" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtHTYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtHTMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months <asp:TextBox ID="txtHT" runat="server" MaxLength="300" Width="68%"></asp:TextBox><ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server"
 TargetControlID="txtHT"
 WatermarkText="If Yes, Since When & Remarks"
 WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Diabetic</td>
 <td >
 <asp:RadioButtonList ID="rbDiabetic" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtDiabeticYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtDiabeticMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months
 <asp:TextBox ID="txtDiabetic" runat="server" MaxLength="175" Width="68%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtDiabetic" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Heart</td>
 <td >
 <asp:RadioButtonList ID="rbHeart" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2">
 <asp:TextBox ID="txtHEARTYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtHEARTMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months
  <asp:TextBox ID="txtHeart" runat="server" MaxLength="175" Width="68%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtHeart" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 COPD</td>
 <td >
 <asp:RadioButtonList ID="rbCOPD" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem >No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td colspan="2">
 <asp:TextBox ID="txtCOPDYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtCOPDMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months
  <asp:TextBox ID="txtcopd" runat="server" MaxLength="175" Width="68%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="txtcopd" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 S.T.D./HIV</td>
 <td >
 <asp:RadioButtonList ID="rbSTD" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2">
 <asp:TextBox ID="txtHIVYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtHIVMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months
  
 <asp:TextBox ID="txtstd" runat="server" MaxLength="175" Width="68%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtstd" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Bronchail Asthama</td>
 <td >
 <asp:RadioButtonList ID="rbAsthama" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtASThYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtASThMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months
 
 <asp:TextBox ID="txtAsthama" runat="server" MaxLength="175" Width="68%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtAsthama" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
  Epilepsy</td>
 <td >
 <asp:RadioButtonList ID="RadEpilepsy" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtEpiYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtEpiMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months
  <asp:TextBox ID="TxtEpilepsy" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtEpilepsy" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr >
 <td class="contentField" >
  Cancer</td>
 <td >
 <asp:RadioButtonList ID="RadCancer" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2">
 <asp:TextBox ID="txtCanYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtCanMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months
  
 <asp:TextBox ID="TxtCancer" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender23" runat="server" TargetControlID="TxtCancer" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
  Arthritis</td>
 <td >
 <asp:RadioButtonList ID="RadArthritis" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtArtYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtArtMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months
  
 <asp:TextBox ID="TxtArthritis" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender24" runat="server" TargetControlID="TxtArthritis" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr >
 <td class="contentField" >
 Congenital Disease</td>
 <td >
 <asp:RadioButtonList ID="RadCongDis" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td class="contentField" >
  Consanguineous Marriage
 </td>
 <td >
 <asp:RadioButtonList ID="RadConsangMarriage" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Other Diseases</td>
 <td >
 <asp:RadioButtonList ID="rbDiseases" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtothYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtothMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months
  
 <asp:TextBox ID="txtDiseases" runat="server" MaxLength="175" Width="68%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtDiseases" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Alcohol/Drugs History</td>
 <td >
 <asp:RadioButtonList ID="rbDrugsIntox" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td colspan="2" >
 <asp:TextBox ID="txtalcYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtalcMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months
  <asp:TextBox ID="txtAlcoholDrug" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtAlcoholDrug" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Smoking History
 </td>
 <td >
 <asp:RadioButtonList ID="RdoSmoking" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td colspan="2" >
 <asp:TextBox ID="txtsmoYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Years <asp:TextBox ID="txtsmoMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox> Months
  <asp:TextBox ID="TxtSmoking" runat="server" MaxLength="195" Width="68%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="TxtSmoking" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr  >
 <td class="contentbold">
 Allergies (Medication)</td>
 <td colspan="3" >
 <asp:TextBox ID="TxtPersAllergyMed" runat="server" Width="99%" Rows="4" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
 </td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentbold" >
 Allergies (Environment)</td>
 <td colspan="3">
 <asp:TextBox ID="TxtPersAllergyEnv" runat="server" Width="99%" MaxLength="500" Rows="4" TextMode="MultiLine"></asp:TextBox>
 </td>
 
 </tr>
 <tr>
 <td class="contentbold">
 Allergies (Food)</td>
 <td colspan="3">
 <asp:TextBox ID="TxtPersAllergyFood" runat="server" Width="99%" MaxLength="500" Rows="4" TextMode="MultiLine"></asp:TextBox>
 </td>
 
 </tr>
 <tr id="TR_AddNewFile" style="display:none">
 <td colspan="4">
<div style="width:100%; text-align:center" class="headerContent">Member Medical Reports</div>
 <asp:GridView ID="GVUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="content" 
 Width="100%"  AllowPaging="false" OnSelectedIndexChanged="GVUploadedFiles_SelectedIndexChanged">
 <AlternatingRowStyle BackColor="GhostWhite" HorizontalAlign="Left" />
 <Columns>
 <asp:BoundField DataField="FILENAME" HeaderText="Uploaded Reports/Files" />
 <asp:BoundField DataField="REMARKS" HeaderText="Remarks" />
 <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>

 <br />
&nbsp;
 <asp:FileUpload ID="File0" runat="server" onchange="return ValidateFileExt();" />
 &nbsp;
 <asp:TextBox ID="txtremark0" runat="server" MaxLength="150" Width="60%"></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="txtremark0" WatermarkText="Enter File Related Remarks" WatermarkCssClass="watermarked" />
<br />
 &nbsp; <asp:Button ID="BtnUpload" runat="server" Text="Upload New File" CssClass="formbutton" Width="120px" OnClick="BtnUpload_Click"  OnClientClick="return ValidateFileExt();"/>
 </td>
 </tr>
 <tr style="display:none">
 <td class="contentField">
Special Remarks</td>
 <td colspan="3">
 <asp:TextBox ID="TxtRemarks" runat="server" MaxLength="4000" Width="99%" TextMode="MultiLine" Rows="5"></asp:TextBox></td>
 </tr>
</table>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LBLMessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnMedical"></asp:AsyncPostBackTrigger>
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
<asp:Button ID="BtnMedical" runat="server" Text="Update" CssClass="formbuttonb" Width="120px" OnClientClick="return FinalValidation()" OnClick="BtnMedical_OnClick"/>

</form>
</body>
</html>
