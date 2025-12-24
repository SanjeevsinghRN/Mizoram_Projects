<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PreAuth_DataMapper.aspx.cs"  Inherits="LabSync_PreAuth_DataMapper" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Field Add/Update Mapping </title>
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
 if(document.getElementById('<%=Ddltabname.ClientID%>').value=="Select Table Name")
 {
    alert("Please Select a Table Name !!");
    document.getElementById('<%=Ddltabname.ClientID%>').focus();
    return false;
 }
 if(document.getElementById('<%=DdlMappedField.ClientID%>').value=="0")
 {
    alert("Please Select DB Mapping Field !!");
    document.getElementById('<%=DdlMappedField.ClientID%>').focus();
    return false;
 } 
 if(document.getElementById('<%=txttable.ClientID%>').value.length<1)
{
alert("Please Enter Payer Mapper Table Name !!");
document.getElementById('<%=txttable.ClientID%>').focus();
return false;
} 
if(document.getElementById('<%=TxtMapper.ClientID%>').value.length<1)
{
alert("Please Enter Payer Mapping Field Name !!");
document.getElementById('<%=TxtMapper.ClientID%>').focus();
return false;
} 


if(document.getElementById('<%=ddltype.ClientID%>').value=="Select Data Type")
{
alert("Please Select Payer Mapping Field Data Type !!");
document.getElementById('<%=ddltype.ClientID%>').focus();
return false;
} 
if(document.getElementById('<%=txtleng.ClientID%>').value.length<1)
{
 alert('Please Select Payer Mapping Field Data Length !!');
 document.getElementById("<%=txtleng.ClientID%>").focus();
 return false;
}

if(document.getElementById('<%=BTNUpdate.ClientID%>').value=="Update")
{ 
var names=document.getElementById('<%=HidFd.ClientID%>').value;  
var hsfd= document.getElementById('<%=TxtMapper.ClientID%>').value;
if(names==hsfd)
{
return true;
}
}

 if(document.getElementById('<%=GVExcelTemplate.ClientID%>'))
 {
 var gridViewCtl = document.getElementById('<%=GVExcelTemplate.ClientID%>');
 var excelfield=document.getElementById('<%=Ddltabname.ClientID%>').value;
 var mapfield=document.getElementById('<%=DdlMappedField.ClientID%>').value;
 var tpafield=document.getElementById('<%=TxtMapper.ClientID%>').value;
 for(var i=1;i<gridViewCtl.rows.length;i++)
 {
     if((excelfield==gridViewCtl.rows[i].cells[0].innerHTML)&&(mapfield==gridViewCtl.rows[i].cells[1].innerHTML)&&(tpafield==gridViewCtl.rows[i].cells[5].innerHTML))
     {
        alert("HS Table Field : "+mapfield+" Already Mapped to Payer Mapping Field : "+gridViewCtl.rows[i].cells[5].innerHTML+"...Please Update it !!");
        return false;
     }
}          
}

var input=document.getElementById("<%=TxtMapper.ClientID%>").value;
var input1=document.getElementById("<%=txtleng.ClientID%>").value;
var input2=document.getElementById("<%=txttable.ClientID%>").value;
if((input2.indexOf(str)>=0)||(input2.indexOf(str1)>=0)||(input2.indexOf(str2)>=0)||(input2.indexOf(str3)>=0))
{
 alert("Invalid Payer Table Name !!");
 document.getElementById('<%=txttable.ClientID%>').focus();
 return false;
}
if((input.indexOf(str)>=0)||(input.indexOf(str1)>=0)||(input.indexOf(str2)>=0)||(input.indexOf(str3)>=0))
{
 alert("Invalid Payer Mapping Field Name !!");
 document.getElementById('<%=TxtMapper.ClientID%>').focus();
 return false;
}
if((input1.indexOf(str)>=0)||(input1.indexOf(str1)>=0)||(input1.indexOf(str2)>=0)||(input1.indexOf(str3)>=0))
{
 alert("Invalid Payer Mapping Field Length !!");
 document.getElementById('<%=txtleng.ClientID%>').focus();
 return false;
}
}
</script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 var gridView = $get('<%= this.GVExcelTemplate.ClientID %>'); 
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

<table  style="width:100%;"  onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr>
<td>


<div style="width:100%; text-align:center" class="headerContent"> Field Mapping 
</div>
<asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="200px">Payer<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlTPA_SelectedIndexChanged" >
 </asp:DropDownList> 

<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Label2" runat="server" CssClass="contentbold" Width="200px">HS Table Name<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="Ddltabname" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlexcelColumnNo_OnSelectedIndexChanged" > 
 </asp:DropDownList><br />  
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="200px"> HS Table Field Name<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="DdlMappedField" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlMappedField_OnSelectedIndexChanged"  > 
 </asp:DropDownList> &nbsp;&nbsp; <asp:Label ID="lbltype" runat="server" CssClass="contentbold"></asp:Label> 
 &nbsp; <asp:Label ID="lbllength" runat="server" CssClass="contentbold" ></asp:Label>  <br />
<asp:Label ID="Label4" runat="server" CssClass="contentbold" Width="200px"> HS Table Mandatory Field<sup>*</sup></asp:Label> : 
<asp:CheckBox ID="CBMandatory" runat="server" />True <br />
<asp:Label ID="Label7" runat="server" CssClass="contentbold" Width="200px"> Payer Mapper Table Name<sup>*</sup></asp:Label> :
<asp:TextBox ID="txttable" runat="server" MaxLength="200"></asp:TextBox><br />
<asp:Label ID="Label6" runat="server" CssClass="contentbold" Width="200px"> Payer Mapping Field Name<sup>*</sup></asp:Label> :
<asp:TextBox ID="TxtMapper" runat="server" MaxLength="200"></asp:TextBox>
<asp:DropDownList ID="ddltype" runat="server" CssClass="content"  > 
 </asp:DropDownList>&nbsp; <asp:TextBox ID="txtleng" runat="server" MaxLength="4"></asp:TextBox><br />
<asp:Label ID="Label5" runat="server" CssClass="contentbold" Width="200px"> Payer Table Mandatory Field<sup>*</sup></asp:Label> : 
<asp:CheckBox ID="CBMandatorytpa" runat="server" />True <br />
<asp:Button id="BTNUpdate" runat="server" CssClass="formbutton" Text="Save" OnClick="BTNUpdate_Click" OnClientClick="return ValidateEntry();" ></asp:Button>
   &nbsp; <asp:Button id="BtnReset" runat="server" CssClass="formbutton" Text="Reset" OnClick="BtnReset_Click" ></asp:Button>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GVExcelTemplate" /> 
  <asp:asyncPostBackTrigger ControlID="Ddltabname" /> 
 </Triggers>
 </asp:UpdatePanel>  
 <br />
     
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> <input type="hidden" id="HidFd" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVExcelTemplate" runat="server" Width="100%" AllowPaging="false"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="MAPPERFIELDNAME" OnSelectedIndexChanged="GVExcelTemplate_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="HSTABLENAME" HeaderText="Table Name" />
  <asp:BoundField DataField="HSFIELDNAME" HeaderText="HS Table Field Name" />
  <asp:BoundField DataField="HSFIELDTYPE" HeaderText="HS Field Type" />
  <asp:BoundField DataField="HSFIELDLEN" HeaderText="HS Field length" />
  <asp:BoundField DataField="HSMANDATORY" HeaderText="HS Mandatory Field" />
  <asp:BoundField DataField="MAPPERTABLENAME" HeaderText="Mapper Table Name">
 </asp:BoundField>
 <asp:BoundField DataField="MAPPERFIELDNAME" HeaderText="Mapping Field Name">
 </asp:BoundField>
  <asp:BoundField DataField="MAPPERFIELDTYPE" HeaderText="Mapper Field Type" />
  <asp:BoundField DataField="MAPPERFIELDLEN" HeaderText="Mapper Field length" />
 <asp:BoundField DataField="TPAMANDATORY" HeaderText="Payer Mandatory Field" />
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
 </td>
</tr>
</table>

 </form>
</body>
</html>
