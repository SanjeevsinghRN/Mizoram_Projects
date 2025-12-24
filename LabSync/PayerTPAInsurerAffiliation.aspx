<%@ Page Language="C#" AutoEventWireup="true" EnableSessionState="ReadOnly" CodeFile="PayerTPAInsurerAffiliation.aspx.cs" Inherits="LabSync_PayerTPAInsurerAffiliation" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Insurer & TPA Affiliation</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>

<script type="text/javascript" language="javascript">
 
function SelectAllCheckboxes(spanChk,GridId)
{
 
 var oItem = spanChk.children;
 var theBox= (spanChk.type=="checkbox") ?
 spanChk : spanChk.children.item[0];
 xState=theBox.checked;
 elm=theBox.form.elements;
  var grid;
     for(i=0;i<elm.length;i++)
     {
         if(elm[i].type=="checkbox" &&  elm[i].id!=theBox.id)
         {
             grid=elm[i].id.split("_");
             if(GridId==grid[0])
                 {
                     if(elm[i].checked!=xState)
                     {
                        elm[i].click();
                     }
                 }
         }
     } 
 }
 
function BtnInsuVisibility()
{ 
document.getElementById('<%=Updatebtn.ClientID%>').style.display='none';
setTimeout('MakeBtnVisible()',10000);
}

function BtnTPAVisibility()
{ 
document.getElementById('<%=BtnUpdate1.ClientID%>').style.display='none';
setTimeout('MakeBtnTPAVisible()',10000);
}
function MakeBtnVisible()
{
document.getElementById('<%=Updatebtn.ClientID%>').style.display='';
}
function MakeBtnTPAVisible()
{
document.getElementById('<%=BtnUpdate1.ClientID%>').style.display='';
}
 
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server"> 
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr>
<td> 
<ul id="searchtab" class="shadetabs" style="text-align:center; font-size:11px; ">
<li><a href="#" rel="searchtab1">Insurance Affiliation</a></li>
<li><a href="#" rel="searchtab2">TPA Affiliation</a></li>
</ul>

<div style="border:1px solid gray; width:99%; margin-bottom: 1em; padding: 5px" class="contents">

<div id="searchtab1" class="tabcontent" >
<table style="width:100%" class="content">
<tr>
<td> 
<asp:GridView CssClass="content" ID="GridAffInsurance" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left">
 <Columns>
 <asp:TemplateField>
 <HeaderTemplate>
 <input id="chkAll1" runat="server" enableviewstate="true" onclick="javascript:SelectAllCheckboxes(this,'GridAffInsurance');"
 type="checkbox" />
 </HeaderTemplate>
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect1" runat="server" EnableViewState="true" />
 </ItemTemplate>
 <HeaderStyle  Width="35px" />
 </asp:TemplateField>
 <asp:BoundField DataField="INSCOMPNAME" HeaderText="Entity Name" HeaderStyle-Width="50%">
 </asp:BoundField>
 <asp:BoundField DataField="INSCOMPCODE" HeaderText="Entity Code"> 
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView> 

</td>
</tr>
<tr>
<td style="height: 50px;vertical-align:top;">
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="Updatebtn" /> 
 </Triggers>
 </asp:UpdatePanel> 
 <br /> 
 <asp:Button ID="Updatebtn" runat="server" Text="Update"  Width="120px" CssClass="formbutton" OnClick="Updatebtn_OnClick" />
  <br />
</td>
</tr>
</table>
</div>
<div id="searchtab2" class="tabcontent" >
<table style="width:100%" class="content" >
<tr>
<td> 

<asp:GridView CssClass="content" ID="GridAffTPA" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" >
 <Columns>
 <asp:TemplateField>
 <HeaderTemplate>
 <input id="chkAll" runat="server" enableviewstate="true" onclick="javascript:SelectAllCheckboxes(this,'GridAffTPA');"
 type="checkbox" />
 </HeaderTemplate>
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server" EnableViewState="true" />
 </ItemTemplate>
 <HeaderStyle  Width="35px" />
 </asp:TemplateField>
 <asp:BoundField DataField="TPANAME" HeaderText="Entity Name" HeaderStyle-Width="50%">
 </asp:BoundField>
 <asp:BoundField DataField="TPACODE" HeaderText="Entity Code"> 
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
</td>
</tr>
<tr>
<td style="height: 50px;vertical-align:top">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Labtpamsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnUpdate1" /> 
 </Triggers>
 </asp:UpdatePanel> 
 <br />
 <asp:Button ID="BtnUpdate1" runat="server" Text="Update"  Width="120px" CssClass="formbutton" OnClick="BtnUpdate1_Click" />
 <br /> 
</td>
</tr>
</table>
</div>
 
</div>
</td>
</tr>
</table>
<script type="text/javascript">

var myprofile=new ddtabcontent("searchtab")
myprofile.setpersist(true)
myprofile.setselectedClassTarget("link") //"link" or "linkparent"
myprofile.init()

</script>
</form>
</body>
</html>
