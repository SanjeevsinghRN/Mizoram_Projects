<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RelationMapper.aspx.cs" Inherits="LabSync_RelationMapper" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Relation Add/Update Mapping </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript">
 function ValidateEntry()
 { 
var str="<";
var str1="/>";
var str2="--";
var str3=";";

 if(document.getElementById('<%=ddlTPA.ClientID%>').value=="0")
 {
    alert("Please Select a Payer !!");
    document.getElementById('<%=ddlTPA.ClientID%>').focus();
    return false;
 }
 if(document.getElementById('<%=DdlRelation.ClientID%>').value=="0")
 {
    alert("Please Select a Relation !!");
    document.getElementById('<%=DdlRelation.ClientID%>').focus();
    return false;
 }
 if(document.getElementById('<%=TxtMapperrelation.ClientID%>').value.length<1)
{
 alert('Please Enter Mapper relationCode !!');
 document.getElementById("<%=TxtMapperrelation.ClientID%>").focus();
 return false;
}
if(document.getElementById('<%=TxtMapperrelationname.ClientID%>').value.length<1)
{
 alert('Please Enter Mapper relationName!!');
 document.getElementById("<%=TxtMapperrelationname.ClientID%>").focus();
 return false;
}
 if(document.getElementById('<%=BTNUpdate.ClientID%>').value=="Save")
 { 
 if(document.getElementById('<%=GVrelation.ClientID%>'))
 {
 var gridViewCtl = document.getElementById('<%=GVrelation.ClientID%>');
 var excelfield=document.getElementById('<%=DdlRelation.ClientID%>').value;
 var mapfield=document.getElementById('<%=TxtMapperrelation.ClientID%>').value;
 for(var i=1;i<gridViewCtl.rows.length;i++)
 {
 
     if(excelfield==gridViewCtl.rows[i].cells[1].innerHTML)
     {
        alert("HS Relation Field Already Mapped to Mapper Relation Field: "+gridViewCtl.rows[i].cells[3].innerHTML+"...Please Update it !!");
        document.getElementById('<%=DdlRelation.ClientID%>').focus();
        return false;
     }
 }
 }
 }
var input=document.getElementById("<%=TxtMapperrelation.ClientID%>").value;
var input1=document.getElementById("<%=TxtMapperrelationname.ClientID%>").value;
if((input.indexOf(str)>=0)||(input.indexOf(str1)>=0)||(input.indexOf(str2)>=0)||(input.indexOf(str3)>=0))
{
 alert("Invalid Mapper Relation Code !!");
 document.getElementById('<%=TxtMapperrelation.ClientID%>').focus();
 return false;
}
if((input1.indexOf(str)>=0)||(input1.indexOf(str1)>=0)||(input1.indexOf(str2)>=0)||(input1.indexOf(str3)>=0))
{
 alert("Invalid Mapper Relation Name !!");
 document.getElementById('<%=TxtMapperrelationname.ClientID%>').focus();
 return false;
}
}
</script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 var gridView = $get('<%= this.GVrelation.ClientID %>'); 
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
 
 </script>
</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%;">
<div style="width:100%; text-align:center" class="headerContent">Relation Mapping
</div>
<asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="200px">Payer<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlTPA_SelectedIndexChanged" >
 </asp:DropDownList> 
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:Label ID="Label2" runat="server" CssClass="contentbold" Width="200px">Relation<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="DdlRelation" runat="server" CssClass="content" ></asp:DropDownList> <br />
  <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="200px">Mapper Relation Code<sup>*</sup></asp:Label> : 
<asp:TextBox ID="TxtMapperrelation" runat="server" MaxLength="200"></asp:TextBox><br />
 <asp:Label ID="Label4" runat="server" CssClass="contentbold" Width="200px">Mapper Relation Name<sup>*</sup></asp:Label> : 
<asp:TextBox ID="TxtMapperrelationname" runat="server" MaxLength="200"></asp:TextBox><br />
   <asp:Button id="BTNUpdate" runat="server" CssClass="formbutton" Text="Save" OnClick="BTNUpdate_Click" OnClientClick="return ValidateEntry();" ></asp:Button>
   &nbsp; <asp:Button id="BtnReset" runat="server" CssClass="formbutton" Text="Reset" OnClick="BtnReset_Click" ></asp:Button>
  
  </contenttemplate>
 <Triggers>
  <asp:asyncPostBackTrigger ControlID="ddlTPA" /> 
   <asp:asyncPostBackTrigger ControlID="GVrelation" /> 
 </Triggers>
 </asp:UpdatePanel> 
  

 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVrelation" runat="server" Width="100%" AllowPaging="false"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="ENTITYCODE" OnSelectedIndexChanged="GVExcelTemplate_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="HSRELATIONNAME" HeaderText="HS Relation Name" />
  <asp:BoundField DataField="HSRELATIONCODE" HeaderText="HS Relation Code" />
 <asp:BoundField DataField="MAPPERRCODE" HeaderText="Mapper Relation Code">
 </asp:BoundField>
 <asp:BoundField DataField="MAPPERRNAME" HeaderText="Mapper Relation Name">
 </asp:BoundField>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 <asp:AsyncPostBackTrigger ControlID="ddlTPA" />
 <asp:AsyncPostBackTrigger ControlID="BtnReset" />  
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
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </div>
 </form>
</body>
</html>
