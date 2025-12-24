<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsValidationScoreCardWeight.aspx.cs" Inherits="LabSync_ClaimsValidationScoreCardWeight" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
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
 var y=document.body.scrollHeight-150; 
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
if(document.getElementById('<%=TextBox1.ClientID%>').value.length < 1)
{
alert("Please Enter Valid Valid Member & Policy !!");
document.getElementById("<%=TextBox1.ClientID%>").focus();
return false;
}
if(parseInt(document.getElementById('<%=TextBox1.ClientID %>').value,10)< 1 )
{
alert("Please Enter Valid Member & Policy value should be greater than 0 value !! ");
document.getElementById('<%=TextBox1.ClientID %>').focus();
return false;
}
if(document.getElementById('<%=TextBox2.ClientID%>').value.length < 1)
{
alert("Please Enter Valid Remaining Sum Assured !!");
document.getElementById("<%=TextBox2.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=TextBox5.ClientID%>').value.length < 1)
{
alert("Please Enter Valid Stay Duration !!");
document.getElementById("<%=TextBox5.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=TextBox6.ClientID%>').value.length < 1)
{
alert("Please Enter Valid Package Bill Difference !!");
document.getElementById("<%=TextBox6.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=TextBox25.ClientID%>').value.length < 1)
{
alert("Please Enter Valid Green Score Threshould Value !!");
document.getElementById("<%=TextBox25.ClientID%>").focus();
return false;
}
if(parseInt(document.getElementById('<%=TextBox25.ClientID %>').value,10)< 50)
{
alert("Green Score Threshould Value should be greater than or equal 50 % !! ");
document.getElementById('<%=TextBox25.ClientID %>').focus();
return false;
}
if(document.getElementById('<%=TextBox26.ClientID%>').value.length < 1)
{
alert("Please Enter Valid Red Score Threshould Value !!");
document.getElementById("<%=TextBox26.ClientID%>").focus();
return false;
}
  
var Package=new Array("<%=TextBox1.ClientID %>","<%=TextBox2.ClientID %>","<%=TextBox3.ClientID %>","<%=TextBox4.ClientID %>","<%=TextBox5.ClientID %>","<%=TextBox6.ClientID %>","<%=TextBox7.ClientID %>","<%=TextBox8.ClientID %>","<%=TextBox9.ClientID %>","<%=TextBox10.ClientID %>","<%=TextBox11.ClientID %>","<%=TextBox12.ClientID %>","<%=TextBox13.ClientID %>","<%=TextBox14.ClientID %>","<%=TextBox15.ClientID %>","<%=TextBox16.ClientID %>","<%=TextBox17.ClientID %>","<%=TextBox18.ClientID %>","<%=TextBox19.ClientID %>","<%=TextBox20.ClientID %>","<%=TextBox21.ClientID %>","<%=TextBox22.ClientID %>","<%=TextBox23.ClientID %>","<%=TextBox24.ClientID %>","<%=TextBox25.ClientID %>","<%=TextBox26.ClientID %>","<%=Txtepilepsy.ClientID %>","<%=txtcancer.ClientID %>","<%=txtarthiritis.ClientID %>","<%=txtcongenital.ClientID %>","<%=txtsmoking.ClientID %>");  
for(var i=0;i<Package.length;i=i+1)
{
if(document.getElementById(Package[i]).value.length>1)
{
if(!parseInt(document.getElementById(Package[i]).value,10))
{
alert("Please Enter Claims Validation ScoreCard Weights value in Number !! ");
document.getElementById(Package[i]).focus();    
return false;
}
}
}

if(parseInt(document.getElementById('<%=TextBox25.ClientID %>').value,10)<= parseInt(document.getElementById('<%=TextBox26.ClientID %>').value,10))
{
alert("Please Enter Red Score Threshould value less than Green Score Threshould value !! ");
document.getElementById('<%=TextBox26.ClientID %>').focus();
return false;
}

if(document.getElementById('<%=BTNUpdate.ClientID%>').value=="Save")
{ 
if(document.getElementById('<%=GV1.ClientID%>'))
{
var gridViewCtl = document.getElementById('<%=GV1.ClientID%>');
var tpaname=document.getElementById("<%=ddlTPA.ClientID%>").options[document.getElementById("<%=ddlTPA.ClientID%>").selectedIndex].text;
for(var i=1;i<gridViewCtl.rows.length;i++)
{
if(tpaname==gridViewCtl.rows[i].cells[26].innerHTML)
{
alert("Payer:"+gridViewCtl.rows[i].cells[26].innerHTML+" Claims Validation ScoreCard Weights already Added please update information !!"); 
return false;
}
}
}
}


document.getElementById('<%=BTNUpdate.ClientID%>').style.display='none';
setTimeout('ShowButton()',10000);
}
function ShowButton() 
{
document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
}

function FloatValidate(eventRef)
{
if(DigitValidate(eventRef)==false)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode == 46)
{ return true; }else{ return false; }
}else{ return true; }}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td  class="headerContent">
 Claims Validation ScoreCard Weights (Weight Range is From 0-999)
 </td>
 </tr>
 <tr>
 <td > 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
 <table  style="width:100%;" id="TR_payer"  runat="server" class="contents"> 
 <tr id="TR_payer1" runat="server" >
 <td style="width:25%" class="contentbold">
 Payer<sup>*</sup></td>
 <td style="width:75%" colspan="3" >
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content"  AutoPostBack="true"   >
</asp:DropDownList>
 </td>
 </tr>
 
 <tr class="headerContent2">
 <td style="width:25%;">
     Valid Member &amp; Policy<sup>*</sup></td>
 <td style="width:25%;">
     Remaining Sum Assured<sup>*</sup></td>
 <td style="width:25%;">
     Open PreAuth</td>
 <td style="width:25%;">
     Open Claims</td>
 </tr>
 
 <tr>
 <td><asp:TextBox ID="TextBox1" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox2" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox3" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox4" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 </tr>
  <tr>
 <td colspan="4">
 <asp:GridView CssClass="content" ID="GVRules" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="RULEID" CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 
 <asp:BoundField DataField="RULEID" HeaderText="Rule ID" HeaderStyle-Width="25%" />
 <asp:BoundField DataField="RULENAME" HeaderText="Rule Name"  HeaderStyle-Width="25%" />
 <asp:BoundField DataField="RULEDESC"  HeaderText="Description" HeaderStyle-Width="25%"  />
  <asp:TemplateField HeaderText="Weight"  HeaderStyle-Width="25%" >  
  <ItemTemplate>   
  <asp:TextBox ID="Txtcost" runat="server" Text='<%# Eval("DCCOST") %>'  Width="65px" MaxLength="3" OnLoad="TextBox_Load" /> 
 </ItemTemplate> 
</asp:TemplateField>
 </Columns> 
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
 <tr class="headerContent2">
 <td>
     Stay Duration <sup>*</sup></td>
 <td> Package Bill Difference<sup>*</sup></td>
 <td>Room Rent Charges</td>
 <td>
     <asp:Label ID="lblICUCharges" runat="server" >ICU Charges/Day</asp:Label></td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TextBox5" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox6" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox7" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox8" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 </tr>
 <tr class="headerContent2">
 <td><asp:Label ID="LblSurgeonFees" runat="server" >Surgeon Fees</asp:Label></td>
 <td><asp:Label ID="LblDocFees" runat="server" >Doctor Fees</asp:Label></td>
 <td><asp:Label ID="LblNursingCharges" runat="server" >Nursing Charges/Day</asp:Label></td>
 <td><asp:Label ID="LblPharmacy" runat="server" >Pharmacy Charges</asp:Label></td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TextBox9" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox10" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox11" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox12" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 </tr>
 <tr class="headerContent2">
 <td><asp:Label ID="LblInvestigation" runat="server" >Investigation/Lab Charges</asp:Label></td>
 <td><asp:Label ID="LblImplant" runat="server" >Implant Charges</asp:Label></td>
 <td><asp:Label ID="LblOT" runat="server" >OT Charges</asp:Label></td>
 <td><asp:Label ID="LblDialysis" runat="server" >Dialysis Charges</asp:Label></td>
 </tr>
<tr>
 <td><asp:TextBox ID="TextBox13" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox14" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox15" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox16" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 </tr>
 <tr class="headerContent2">
 <td><asp:Label ID="LblHyper" runat="server" >PED - Hypertension</asp:Label></td>
 <td><asp:Label ID="LblDia" runat="server" >PED - Diabetic</asp:Label></td>
 <td><asp:Label ID="LblHeart" runat="server" >PED - Heart</asp:Label></td>
 <td><asp:Label ID="LblCOPD" runat="server" >PED - COPD</asp:Label></td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TextBox17" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox18" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox19" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox20" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 </tr>
 <tr class="headerContent2">
 <td><asp:Label ID="LblSTD" runat="server" >PED - S.T.D.</asp:Label></td>
 <td><asp:Label ID="LblAsthama" runat="server" >PED - Bronchail Asthama</asp:Label></td>
  <td><asp:Label ID="LblOtherPED" runat="server" >PED - Others</asp:Label></td>
 <td><asp:Label ID="LblAlcohol" runat="server" >Alcohol/Drugs History</asp:Label></td>

 </tr>
 <tr>
 <td><asp:TextBox ID="TextBox21" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox22" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox23" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox24" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 </tr>
 <tr class="headerContent2">
 <td><asp:Label ID="LblEpilepsy" runat="server" >PED - Epilepsy</asp:Label></td>
 <td><asp:Label ID="Lblcancer" runat="server" >PED - Cancer</asp:Label></td>
  <td><asp:Label ID="lblarthiritis" runat="server" >PED - Arthritis</asp:Label></td>
 <td><asp:Label ID="lblcongenital" runat="server" >PED - Congenital Disease</asp:Label></td>

 </tr>
 <tr>
 <td><asp:TextBox ID="Txtepilepsy" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="txtcancer" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="txtarthiritis" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="txtcongenital" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 </tr>
 <tr class="headerContent2">
  <td><asp:Label ID="lblsmoking" runat="server" >Smoking History</asp:Label></td>
 <td><asp:Label ID="LblGreen" runat="server" >Green Score Threshould (%) (>)<sup>*</sup></asp:Label></td>
 <td><asp:Label ID="LblRed" runat="server" >Red Score Threshould (%)(<)<sup>*</sup></asp:Label></td>
  <td><asp:Label ID="LblOrange" runat="server" >Orange Score Threshould (%) (Range)</asp:Label></td>


 </tr>
 <tr>
  <td><asp:TextBox ID="txtsmoking" runat="server" MaxLength="3" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox25" runat="server" MaxLength="2" Width="65px"></asp:TextBox></td>
 <td><asp:TextBox ID="TextBox26" runat="server" MaxLength="2" Width="65px"></asp:TextBox></td>
 <td><asp:Label ID="LblOrangeThre" runat="server" ></asp:Label></td>
 <td></td>
 </tr>
  <tr >
 <td >
 <asp:Button ID="BTNUpdate" runat="server" Width="100px" Text="Save" CssClass="formbutton" OnClientClick="return validateFields();" OnClick="BTNUpdate_Click"  />
 &nbsp;<asp:Button ID="BTNCANCEl" runat="server" Width="100px" Text="Cancel" CssClass="formbutton" OnClick="BTNCANCEl_Click"   />
 </td>
 </tr>
 </table> 
 </contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GV1"></asp:AsyncPostBackTrigger>
</Triggers> 
</asp:UpdatePanel>

</td>
</tr>
<tr>
<td>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" Font-Size="9px" ID="GV1" runat="server" Width="98%" AutoGenerateColumns="False"  
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left"
 AllowPaging="true" PageSize="30"  DataKeyNames="ENTITYCODE" OnPageIndexChanging="GV1_PageIndexChanging" OnSelectedIndexChanged="GV1_SelectedIndexChanged"  >
 <Columns>
 <asp:BoundField DataField="VALIDPOLICY" HeaderText="Valid Member" />
 <asp:BoundField DataField="REMAINSUM" HeaderText="Rem. Sum" />
<asp:BoundField DataField="OPENPREAUTH" HeaderText="PreAuth" />
<asp:BoundField DataField="OPENCLAIM" HeaderText="Claims" />
 <asp:BoundField DataField="STAYDUR" HeaderText="Stay" />
 <asp:BoundField DataField="PACKBILL" HeaderText="Package Diff." />
<asp:BoundField DataField="ROOMRENT" HeaderText="Room Rent" />
 <asp:BoundField DataField="ICURENT" HeaderText="ICU " />
 <asp:BoundField DataField="SURGEN" HeaderText="Surgeon" />
<asp:BoundField DataField="DOCTOR" HeaderText="Doctor" />
 <asp:BoundField DataField="NURSING" HeaderText="Nursing" />
 <asp:BoundField DataField="PHARMACY" HeaderText="Pharmacy" />
<asp:BoundField DataField="LABCHARGE" HeaderText="Investigation" />
 <asp:BoundField DataField="IMPLANT" HeaderText="Implant" />
 <asp:BoundField DataField="OT" HeaderText="OT" />
<asp:BoundField DataField="DIALYSIS" HeaderText="Dialysis" />
 <asp:BoundField DataField="HYPERTENSION" HeaderText="PED - Hypertension" />
<asp:BoundField DataField="DIABETIC" HeaderText="Diabetic" />
 <asp:BoundField DataField="HEART" HeaderText="Heart" />
 <asp:BoundField DataField="COPD" HeaderText="COPD" />
<asp:BoundField DataField="STD" HeaderText="S.T.D." />
 <asp:BoundField DataField="ASTHAMA" HeaderText="Bronchail Asthama" />
 <asp:BoundField DataField="PEDOTHERS" HeaderText="PED - Others" />
<asp:BoundField DataField="DRUGS" HeaderText="Alcohol/ Drugs" />
<asp:BoundField DataField="GREENSCORE" HeaderText="Green Thr." />
<asp:BoundField DataField="REDCORE" HeaderText="Red Thr." />
   <asp:BoundField DataField="ENTITYNAME"  HeaderText="Entity" />
   <asp:BoundField DataField="ENTITYCODE" HeaderText="code" Visible="false" />
 <asp:CommandField ShowSelectButton="True"  SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent2" Font-Size="10px" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 <asp:AsyncPostBackTrigger ControlID="ddlTPA" />
  <asp:AsyncPostBackTrigger ControlID="BTNCANCEl" />
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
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
