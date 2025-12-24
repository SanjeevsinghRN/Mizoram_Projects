<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PackageInvestigationMap.aspx.cs" Inherits="Payer_PackageInvestigationMap" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Package Investigation Mapping</title> 
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.GridAff.ClientID %>'); 
 pnlPopup.style.display = '';
 var x=80;
 var y=60; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
 pnlPopup.style.display = 'none';
 } 
 
function ValidateFields() 
{
var PayMethod=document.getElementById('<%=ddlTPA.ClientID %>').value;
 if(PayMethod=="Select Payer" || PayMethod==0)
  {
 alert('Please Select Payer !!');
 return false;
  }
if(document.getElementById('<%=HidPkg.ClientID%>').value.length < 1)
{
alert("Please Enter a Procedure Name !!");
document.getElementById("<%=TxtPkg.ClientID%>").focus();
return false;
}
//if((document.getElementById('<%=TxtHidRebind.ClientID%>').value.length < 1) || (document.getElementById('<%=CPTHidden.ClientID%>').value.length < 1))
//{
//alert("Please Enter a Valid Pre Operative Name or Valid Post Operative Name!!");
////document.getElementById("<%=TxtPreOP.ClientID%>").focus();
//return false;
//}
//if(document.getElementById('<%=CPTHidden.ClientID%>').value.length < 1)
//{
//alert("Please Enter a Valid Post Operative Name !!");
//document.getElementById("<%=TxtPostOP.ClientID%>").focus();
//return false;
//}

 if(!validateInput('Updatebtn','OnClick'))
      {
        return false;
      }

}

function ValidateFieldsRem() 
{
  
}

function ConfirmDelete()
{
    var PayMethod=document.getElementById('<%=ddlTPA.ClientID %>').value;
     if(PayMethod=="Select Payer" || PayMethod==0)
      {
         alert('Please Select Payer !!');
         return false;
      }
      CheckSelectedOrNot();
      //document.getElementById('<%=hdnConfirm.ClientID %>').value = confirm ("Are you Sure want to delete?")
}




</script>
<script type="text/javascript" language="javascript">
function SetContextKey(flag)
{ 
var a=document.getElementById('<%=hospcodetxt.ClientID %>').value;
if($find('AutoCompleteBehavior'))
{
$find('AutoCompleteBehavior').set_contextKey(a); 
}
if(flag=='onchange')
{
document.getElementById('<%=TxtPkg.ClientID %>').value="";
}
}
var isvalid=false;
function ValidatePackageAval()
{
if(document.getElementById('<%=TxtPkg.ClientID %>').value.length<1)
{
isvalid=false;
}
}
function PackageSelected(source, eventArgs ) 
{
var rates=eventArgs.get_value();
document.getElementById('<%=HidPkg.ClientID %>').value=rates;
if(rates.length>3)
{
isvalid=true;
}
else
{
document.getElementById('<%=TxtPkg.ClientID %>').value="";
}
}

function ValidatePackagename()
{
if(document.getElementById('<%=TxtPkg.ClientID %>').value.length>0)
{
if(!isvalid)
{
alert('Please Enter valid Package Name !!');
document.getElementById('<%=TxtPkg.ClientID %>').value="";
document.getElementById('<%=HidPkg.ClientID %>').value="";
return false;
}
if(document.getElementById('<%=HidPkg.ClientID%>').value.length<3)
{
alert('Invalid Package Name');
document.getElementById('<%=TxtPkg.ClientID %>').value="";
return false;
}
}
}
</script>

<script type="text/javascript" language="javascript">
function SetContextKey1(flag)
{ 
var a=document.getElementById('<%=hospcodetxt.ClientID %>').value;
if($find('AutoCompleteBehavior1'))
{
$find('AutoCompleteBehavior1').set_contextKey(a); 
}
if(flag=='onchange')
{
document.getElementById('<%=TxtPreOP.ClientID %>').value="";
}
}
var isvalid=false;
function ValidatePackageAval1()
{
if(document.getElementById('<%=TxtPreOP.ClientID %>').value.length<1)
{
isvalid=false;
}
}
function PackageSelected1(source, eventArgs ) 
{
var rates=eventArgs.get_value();
document.getElementById('<%=TxtPreOP.ClientID %>').value=rates;
document.getElementById('<%=TxtHidRebind.ClientID%>').value=rates;
if(rates.length>3)
{
isvalid=true;
}
else
{
document.getElementById('<%=TxtPreOP.ClientID %>').value="";
}
}

function ValidatePackagename1()
{
if(document.getElementById('<%=TxtPreOP.ClientID %>').value.length>0)
{
if(!isvalid)
{
alert('Please Enter valid Post Operative Name !!');
document.getElementById('<%=TxtPreOP.ClientID %>').value="";
document.getElementById('<%=TxtHidRebind.ClientID %>').value="";
return false;
}
if(document.getElementById('<%=TxtHidRebind.ClientID%>').value.length<3)
{
alert('Invalid Pre OP Name');
document.getElementById('<%=TxtPreOP.ClientID %>').value="";
return false;
}
}
}
</script>

<script type="text/javascript" language="javascript">
function SetContextKey2(flag)
{ 
var a=document.getElementById('<%=hospcodetxt.ClientID %>').value;
if($find('AutoCompleteBehavior5'))
{
$find('AutoCompleteBehavior5').set_contextKey(a); 
}
if(flag=='onchange')
{
document.getElementById('<%=TxtPostOP.ClientID %>').value="";
}
}
var isvalid=false;
function ValidatePackageAval2()
{
if(document.getElementById('<%=TxtPostOP.ClientID %>').value.length<1)
{
isvalid=false;
}
}
function PackageSelected2(source, eventArgs ) 
{
var rates=eventArgs.get_value();
document.getElementById('<%=TxtPostOP.ClientID %>').value=rates;
document.getElementById('<%=CPTHidden.ClientID%>').value=rates;
if(rates.length>3)
{
isvalid=true;
}
else
{
document.getElementById('<%=TxtPostOP.ClientID %>').value="";
}
}

function ValidatePackagename2()
{
if(document.getElementById('<%=TxtPostOP.ClientID %>').value.length>0)
{
if(!isvalid)
{
alert('Please Enter valid Post Operative Name !!');
document.getElementById('<%=TxtPostOP.ClientID %>').value="";
document.getElementById('<%=CPTHidden.ClientID %>').value="";
return false;
}
if(document.getElementById('<%=CPTHidden.ClientID%>').value.length<3)
{
alert('Invalid Post OP Name');
document.getElementById('<%=TxtPostOP.ClientID %>').value="";
return false;
}
}
}
function CheckSelectedOrNot()
{

 all=document.getElementsByTagName("input");
 flag=false;
 count=0;
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 count++;
 if(all[i].checked==true)
 {
 flag=true;
 break;
 }
 }
 }
 if(flag)
 {
 rowindex=count;
 return true;
 }
 else
 {
 alert("Please Select a role !!");
 return false;
 }
}
</script>
</head>
<body ondragstart="return false" draggable="false">
   <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
  <input type="hidden" id="hospcodetxt" runat="server" />
  <input type="hidden" runat="server" id="hdnConfirm" />
 <table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td style="height:400px" valign="top"> 
 <div style="width:100%;" class="headerContent">Package Investigation Mapping &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
 <asp:Button ID="BtnBUlkUpload" runat="server" OnClick="BtnBUlkUpload_Click" Text="Bulk Upload" CssClass="formbutton" Visible="false"/>
 </div>
 <span class="contentbold" style="width:200px; display:inline-block">Entity<sup>*</sup>  </span> 
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlTPA_SelectedIndexChanged" >
 </asp:DropDownList> 
 <br />
  <br />
<span class="contentbold" style="width:200px; display:inline-block">Procedure Name<sup>*</sup>  </span> 
<asp:TextBox ID="TxtPkg" runat="server" Width="70%" MaxLength="300"  AutoPostBack="true"></asp:TextBox> 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="TxtPkg" WatermarkText="Enter Procedure Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" BehaviorID="AutoCompleteBehavior" runat="server" MinimumPrefixLength="3" ServiceMethod="GetpackageAuto" ServicePath="../LabSync/Package.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPkg" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
 <input type="hidden" runat="server" id="HidPkg" />
 
 <br />
  <br />
 <span class="contentbold" style="width:200px; display:inline-block">Pre Operative Investigation  </span> 
<asp:TextBox ID="TxtPreOP" runat="server"  Width="70%"  MaxLength="300"   ></asp:TextBox> 
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="TxtPreOP" WatermarkText="Enter Pre Investigation"  WatermarkCssClass="watermarked" /> 
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPrePostOPDetails" ServicePath="../Payer/PrePostOperative.asmx" 
TargetControlID="TxtPreOP" OnClientItemSelected ="PackageSelected1" UseContextKey="true"> </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtHidRebind" /> 
  <br />
    <br />
  <span class="contentbold" style="width:200px; display:inline-block">Post Operative Investigation  </span> 
<asp:TextBox ID="TxtPostOP" runat="server" Width="70%" MaxLength="300" ></asp:TextBox> 
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="TxtPostOP" WatermarkText="Enter Post Investigation" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="AutoCompleteBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPrePostOPDetails" ServicePath="../Payer/PrePostOperative.asmx" 
TargetControlID="TxtPostOP" OnClientItemSelected ="PackageSelected2" UseContextKey="true" > </ajaxToolkit:AutoCompleteExtender>
 <input type="hidden" runat="server" id="CPTHidden" />
 <br />
 <asp:Button ID="Updatebtn" runat="server" Text="Update"  Width="100px" CssClass="formbutton" OnClientClick="return  ValidateFields();" OnClick="Updatebtn_Click" />&nbsp;&nbsp;
 <asp:Button ID="btnRemove" runat="server" Text="Remove"  Width="100px" CssClass="formbutton" Visible="false" OnClientClick="return ConfirmDelete();" OnClick="btnRemove_Click"/>
 <br />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate>  
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%"  OnPageIndexChanging="GridAff_PageIndexChanging"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="PACKAGEINVESTIGATIONSMAPID"
 CaptionAlign="Left"  >
 <Columns>
 <asp:TemplateField>
 <HeaderTemplate></HeaderTemplate>
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect1" runat="server" EnableViewState="true" />
 </ItemTemplate>
 <HeaderStyle  Width="35px" />
 </asp:TemplateField>
 <asp:BoundField DataField="PROCEDURECODE" HeaderText="Procedure Code">
 </asp:BoundField>
<asp:BoundField DataField="PROCEDURENAME" HeaderText="Procedure Name">
 </asp:BoundField>
 <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative">
 </asp:BoundField>
 <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative"> 
 </asp:BoundField>
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entitycode"> 
 </asp:BoundField>

 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView> 
 </contenttemplate>
 <Triggers>

 <asp:AsyncPostBackTrigger ControlID="Updatebtn" /> 
 </Triggers>
 </asp:UpdatePanel> 
 <br />
 </td>
 </tr>
<tr>
 <td> 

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
 </form>
</body>
</html>
