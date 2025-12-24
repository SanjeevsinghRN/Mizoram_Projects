<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OtherDuduction.aspx.cs" Inherits="Payer_OtherDuduction"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >

<head id="Head1" runat="server">
<title>Other Duduction</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
    function CheckDecimal(inputtxt)   
    {   
        var decimal=  /^[-+]?[0-9]+\.[0-9]+$/;   
         if(!inputtxt.value.match(decimal))   
        { 
        alert('Please enter decimal value for deduction.')    
        return true;  
        }    
    }  
function NumericValidation(page)
{
var keyvalue=0;
if(navigator.appName=='Microsoft Internet Explorer')
{
    keyvalue=event.keyCode;
}
else
{
    keyvalue=page.which;
}
if((keyvalue >= 48 && keyvalue <= 57 )||(keyvalue == 46 )||(keyvalue == 37 )|| (keyvalue == 13))
{
return true;
}
else
{
alert("Only Numbers, Period and Percentage Symbols are allowed");
return false;
}
}

 </script>
 
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.GridAff.ClientID %>'); 
 
 pnlPopup.style.display = '';	 
 var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
 var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);
 
 var x=gridViewBounds.x;
 var y=gridViewBounds.y+50; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
 
 pnlPopup.style.display = 'none';
 } 
 
 
function SelectAllCheckboxes(spanChk){
 
 var oItem = spanChk.children;
 var theBox= (spanChk.type=="checkbox") ? 
 spanChk : spanChk.children.item[0];
 xState=theBox.checked;
 elm=theBox.form.elements;

 for(i=0;i<elm.length;i++)
 if(elm[i].type=="checkbox" && 
 elm[i].id!=theBox.id)
 {
 
 if(elm[i].checked!=xState)
 elm[i].click();
 
 }


 }
 
function validateCheckBoxes() {
var isValid = false;
var gridView = document.getElementById('<%= GridAff.ClientID %>');
for (var i = 1; i < gridView.rows.length; i++) {
var inputs = gridView.rows[i].getElementsByTagName('input');
if (inputs != null) {
if (inputs[0].type == "checkbox") {
if (inputs[0].checked) {
isValid = true;
return true;
}
}
}
}
alert("Please select atleast one checkbox");
return false;
}
 
 function ValidateFields()
 {
  
 if(document.getElementById('<%=DDLProviderOwnrType.ClientID%>').value=="0")
 {
 alert("Please select provider owner type !!");
 document.getElementById("<%=DDLProviderOwnrType.ClientID%>").focus();
 return false;
 }
 
 if(document.getElementById('<%=DDLDeductionType.ClientID%>').value=="0")
 {
 alert("Please select deduction type !!");
 document.getElementById("<%=DDLDeductionType.ClientID%>").focus();
 return false;
 }
 
 if(document.getElementById('<%=txtDuductionType.ClientID%>').value.length<1)
{
alert("Please enter deduction type.");
document.getElementById("<%=txtDuductionType.ClientID%>").focus();
return false;
}

 
if(document.getElementById('<%=txtDeduction.ClientID%>').value.length<0)
{
alert("Please enter deduction(0-100%).");
document.getElementById("<%=txtDeduction.ClientID%>").focus();
return false;
}

if(document.getElementById('<%=txtIDPrefix.ClientID%>').value.length<0)
{
alert("Please enter deduction ID prefix.");
document.getElementById("<%=txtIDPrefix.ClientID%>").focus();
return false;
}



var isValid = false;
var gridView = document.getElementById('<%= GridAff.ClientID %>');
for (var i = 1; i < gridView.rows.length; i++) 
{
var inputs = gridView.rows[i].getElementsByTagName('input');
if (inputs != null)
 {
if (inputs[0].type == "checkbox")
 {
if (inputs[0].checked)
 {
isValid = true;
return true;
}
}
}
}
alert("Please select atleast one hospital");
return false;
 }

 </script>

</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
 <form id="form1" runat="server">

 <table style="width:100%" onmouseover="parent.resizeCaller();">
 <tr>
 <td> 
 
 <div style="width:100%;" class="headerContent">Hospital and Deduction Type Management </div>
  <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
  <asp:UpdatePanel ID="UpdatePanel5" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
 <table style="width:100%" >
 <tr class="headerContent2">
<td style="width: 25%">
Provider Ownership Type<sup>*</sup>
</td>
<td style="width: 25%">
Deduction Type <sup>*</sup>
</td>
<td style="width: 25%">
Deduction(0-100%)<sup>*</sup>
</td>
<td style="width: 25%">
Deduction Id Prefix<sup>*</sup>
</td>
</tr>
<tr>
<td>
<asp:DropDownList ID="DDLProviderOwnrType" runat="server" CssClass="content" Width="98%" 
 AutoPostBack="True" OnSelectedIndexChanged="DDLProviderOwnrType_SelectedIndexChanged" >
 </asp:DropDownList>

</td>
<td >
 <asp:DropDownList ID="DDLDeductionType" runat="server" Width="50%" AutoPostBack="True"  CssClass="content"
  OnSelectedIndexChanged="DDLDeductionType_SelectedIndexChanged">
 </asp:DropDownList> 
 <asp:TextBox ID="txtDuductionType" runat="server"  MaxLength="30" Width="40%"></asp:TextBox>
 
</td>
<td>
<%--<asp:TextBox ID="txtDeduction" runat="server" MaxLength="5"Width="95%" 
onchange="CheckDecimal(this)" 
 ></asp:TextBox>--%>
 <asp:TextBox ID="txtDeduction" runat="server" MaxLength="5" Width="95%" ></asp:TextBox>
 
</td>
<td>
<asp:TextBox ID="txtIDPrefix" runat="server" Width="95%" MaxLength="3"></asp:TextBox>
</td>
</tr>
 <tr>
 <td colspan ="4">
 <asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left"  DataKeyNames="HOSPCODE" OnRowDataBound="GridAff_OnRowDataBound"  >
 <Columns>
 <asp:TemplateField>
 <HeaderTemplate>
 <input id="chkAll" runat="server" enableviewstate="true" onclick="javascript:SelectAllCheckboxes(this);"
 type="checkbox" />
 </HeaderTemplate>
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server" EnableViewState="true" />
 </ItemTemplate>
 <HeaderStyle  Width="35px" />
 </asp:TemplateField>
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital Name">
 </asp:BoundField>
 <asp:BoundField DataField="HOSPCODE" HeaderText="Hospital Code" Visible ="false"> 
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
</td>
 </tr>
 
 <tr>
 <td colspan ="4">
  <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
  <br />
  <asp:RangeValidator ID="rvDeductin" runat="server" ControlToValidate="txtDeduction" Enabled="true"
 MinimumValue="0" MaximumValue="100" CssClass="bluecontentbold" ErrorMessage="Please enter deduction between 0 to 100"
  Type="Double" ForeColor="#7e9fff"></asp:RangeValidator>
 <br />
 <asp:Button ID="Updatebtn" runat="server" Text="Save"  Width="120px" 
 CssClass="formbutton" CausesValidation="true" OnClientClick="return  ValidateFields();" OnClick="Updatebtn_Click"/>
 </td>
 </tr>
 </table>
  </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="Updatebtn" />
 <asp:AsyncPostBackTrigger ControlID="DDLProviderOwnrType" />
 <asp:AsyncPostBackTrigger ControlID="DDLDeductionType" />
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
<tr>
 <td> 
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel5">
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
 <div class="header">Please wait...</div>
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
