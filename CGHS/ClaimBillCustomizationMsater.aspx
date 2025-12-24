<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimBillCustomizationMsater.aspx.cs" Inherits="CGHS_ClaimBillCustomisationMsater" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Claim Bill Invisibility Master</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
<script type="text/javascript">
function OnTreeClick(evt)
{
 var src = window.event != window.undefined ? window.event.srcElement : evt.target;
 var isChkBoxClick = (src.tagName.toLowerCase() == "input" && src.type == "checkbox");
 if(isChkBoxClick)
 {
     var parentTable = GetParentByTagName("table", src);
     var nxtSibling = parentTable.nextSibling;
     if(nxtSibling && nxtSibling.nodeType == 1)
     {
         if(nxtSibling.tagName.toLowerCase() == "div") 
         {
             CheckUncheckChildren(parentTable.nextSibling, src.checked);
         }
     }
 CheckUncheckParents(src, src.checked);
 }
}

 function CheckUncheckChildren(childContainer, check)
{
 var childChkBoxes = childContainer.getElementsByTagName("input");
      var childChkBoxCount = childChkBoxes.length;
 for(var i=0;i<childChkBoxCount;i++)
 {
     childChkBoxes[i].checked = check;
 }
}

function CheckUncheckParents(srcChild, check)
{
 var parentDiv = GetParentByTagName("div", srcChild);
 var parentNodeTable = parentDiv.previousSibling;
 if(parentNodeTable)
 {
     var checkUncheckSwitch;
     if(check) 
     {
         var isAllSiblingsChecked = AreAllSiblingsChecked(srcChild);
         if(isAllSiblingsChecked)
                 checkUncheckSwitch = true;
         else
                 return; 
     }
     else 
     {
         checkUncheckSwitch = false;
     }
     var inpElemsInParentTable = parentNodeTable.getElementsByTagName("input");
     if(inpElemsInParentTable.length > 0)
     {
         var parentNodeChkBox = inpElemsInParentTable[0];
         parentNodeChkBox.checked = checkUncheckSwitch;
        CheckUncheckParents(parentNodeChkBox, checkUncheckSwitch);
     }
 }
}

function AreAllSiblingsChecked(chkBox)
{
 var parentDiv = GetParentByTagName("div", chkBox);
 var childCount = parentDiv.childNodes.length;
 for(var i=0;i<childCount;i++)
 {
     if(parentDiv.childNodes[i].nodeType == 1)
     {
         if(parentDiv.childNodes[i].tagName.toLowerCase() == "table")
         {
             var prevChkBox = parentDiv.childNodes[i].getElementsByTagName("input")[0];
             if(!prevChkBox.checked)
             {
                 return false;
             }
         }
     }
 }
 return true;
}

function GetParentByTagName(parentTagName, childElementObj)
{
 var parent = childElementObj.parentNode;
 while(parent.tagName.toLowerCase() != parentTagName.toLowerCase())
     {
         parent = parent.parentNode;
     }
 return parent;
}

</script>
</head>
<script type="text/javascript" language="javascript">
function FormFieldValidate()
{
if(document.getElementById('<%=ddlEntity.ClientID%>').value =="Select")
 {
 alert('Please Select Entity Name');
 return false;
 }
//var treeView = document.getElementById("<%= TrvClaimCust.ClientID %>");
//var checkBoxes = treeView.getElementsByTagName("input");
//var checkedCount = 0;
//var counter = 0; 
//var atLeast = 1;
//for (var i = 0; i < checkBoxes.length; i++) 
//{ 
//    if (checkBoxes[i].checked) 
//    { 
//        counter++; 
//    } 
//} 
//if (atLeast > counter) 
//{ 
// alert('Please check atleast one checkbox');
// return false;
// }
 document.getElementById("<%=BtnSave.ClientID%>").style.visibility='hidden';
 setTimeout("document.getElementById('<%=BtnSave.ClientID%>').style.visibility='visible'",10000)
}
</script>
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <div style="width:100%; " class="headerContent">Claim Bill Invisibility Master</div>
 <asp:XmlDataSource ID="XmlDataSource1" runat="server" DataFile="../CGHS/ClaimCustomization.xml">
 </asp:XmlDataSource>
 <table style="width:100%">
 <tr>
<td style="width:35%" valign="top">
<asp:Label ID="LblEntity" runat="server" CssClass="contentbold" Width="90px">Entity Name<sup>*</sup></asp:Label> &nbsp&nbsp
<asp:DropDownList ID="ddlEntity"  runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlEntity_SelectedIndexChanged" > </asp:DropDownList> <br />
<asp:TreeView ID="TrvClaimCust" LeafNodeStyle-CssClass="content" CssClass="contentbold" runat="server" DataSourceID="XmlDataSource1" ShowCheckBoxes="All" LeafNodeStyle-Font-Bold="false"  LeafNodeStyle-ForeColor="blue" ParentNodeStyle-ForeColor="blue" ExpandDepth="1" ><%--onclick="checkBox_Click(event)"--%>
<DataBindings>
<asp:TreeNodeBinding DataMember="Item" TextField="Name" ValueField="Value" SelectAction="None"  />
<asp:TreeNodeBinding DataMember="Option" TextField="Control" ValueField="Value"  SelectAction="none" />  
</DataBindings>
</asp:TreeView><br />
<asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="formbuttonb" Width="120px" OnClick="btnSave_Click" OnClientClick="return FormFieldValidate();"/> 
<asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label> 
</td>
<td valign="top">
<%--<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
<contenttemplate>--%>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" ID="GvPackageGrade" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="false" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left">
<Columns>
<asp:BoundField DataField="HEADERNAME" HeaderText="Header Name" />
<asp:BoundField DataField="SUBHEADERNAME" HeaderText="Sub Header Name" />
<asp:BoundField DataField="CREATEDBY" HeaderText="Created By" />
<asp:BoundField DataField="CREATEDON" HeaderText="Created Date" />
</Columns> 
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
</asp:GridView>
<%--</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="TrvClaimCust" /> 
<asp:AsyncPostBackTrigger ControlID="ddlEntity" /> 
<asp:AsyncPostBackTrigger ControlID="BtnSave" /> 
</Triggers>
</asp:UpdatePanel>--%>
</td>
</tr>
</table>
<%--<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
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
</ajaxToolkit:UpdatePanelAnimationExtender>--%> 
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Updating...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel> 
</form>
<script type="text/javascript">
var checkBoxes = document.getElementsByTagName("input");
for (var i = 0; i < checkBoxes.length; i++)
{
    if (checkBoxes[i].type == "checkbox")
    {
        $addHandler(checkBoxes[i], "click", checkBox_Click);
    }
}
</script>
</body>
</html>
