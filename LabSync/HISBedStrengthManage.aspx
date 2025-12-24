<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HISBedStrengthManage.aspx.cs" Inherits="HealthsprintAdmin_HISBedStrengthManage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> MSHCS : hComm Bed Strength Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript">
function SaveValidate()
{
if(document.getElementById("<%=DdlEntity.ClientID%>").value=="Select Hospital")
{
alert('Please Select Hospital');
document.getElementById("<%=DdlEntity.ClientID%>").focus();
return false;
}
var maxBed=document.getElementById("<%=TxtMax.ClientID%>");
if(maxBed.value.length<1)
{
alert('Please Enter Maximum Bed Allocation');
maxBed.focus();
return false;
}
var currBed=document.getElementById("<%=LblCurrent.ClientID%>").innerHTML;
if(currBed.length<1)
{
currBed="0";
}
if(parseInt(currBed)>parseInt(maxBed.value))
{
alert('Maximum Bed Allocation Should not be Less Than Current Bed Allocation');  
maxBed.focus();
return false;
}
}

function MoveToTop()
{
document.getElementById('DivHeader').focus();
document.getElementById("<%=TxtMax.ClientID%>").focus(); 
}

function ClearData()
{
document.getElementById("<%=DdlEntity.ClientID%>").value="Select Hospital";
document.getElementById("<%=DdlEntity.ClientID%>").disabled=false;
document.getElementById("<%=LblCurrent.ClientID%>").innerHTML="";
document.getElementById("<%=TxtMax.ClientID%>").value="";
document.getElementById("<%=BtnSave.ClientID%>").value="Save";
document.getElementById("<%=LblMsg.ClientID%>").innerHTML="";
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
 <form defaultbutton="BtnSave" id="form1" runat="server" >
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <div style="width:100%;" id="DivHeader" class="headerContent"> hComm Bed Strength Management </div>
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <table style="width:100%;">
 <tr class="gridheader">
 <td  style="width:34%;">Hospital Name</td>
 <td  style="width:33%;">Maximum Bed Allocation</td>
 <td  style="width:33%;">Current Bed Allocation</td>
 </tr>
 <tr> 
 <td>
 <asp:DropDownList ID="DdlEntity" runat="server" CssClass="content" Width="98%"/></td>
 
 <td>
 <asp:TextBox ID="TxtMax" runat="server" MaxLength="4" ></asp:TextBox></td>
 
 <td>
 <asp:Label ID="LblCurrent" CssClass="bluecontentbold" runat="server"></asp:Label> 
 </td></tr>
 <tr style="height:50px;">
 <td colspan="3" style="text-align:center;">
 <asp:Button id="BtnSave" runat="server" CssClass="formbutton" Text="Save" OnClick="BtnSave_OnClick" Width="100px"></asp:Button> &nbsp;  
 <input id="BtnClear" type="button" value="Clear" onclick="ClearData();" class="formbutton"  style="width:100px;" />
 </td> </tr>
 </table>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GVBed" /> 
 </Triggers>
 </asp:UpdatePanel>
 <div style="width:100%; height:500px; vertical-align:top">
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:GridView CssClass="content" ID="GVBed" runat="server" EnableViewState="true" AutoGenerateColumns="False" AllowPaging="False" 
  OnSelectedIndexChanged="GVBed_OnSelectedIndexChanged" Width="100%" >
 <Columns>
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Hospital Code" />
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Hospital Name" />
 <asp:BoundField DataField="MAXBEDS" HeaderText="Maximum Bed Allocation" />
 <asp:BoundField DataField="CURRENTBEDS" HeaderText="Current Bed Allocation" />
 <asp:BoundField DataField="ENTRYBY" HeaderText="Entry By" />
 <asp:BoundField DataField="ENTRYDATE" HeaderText="Entry Date" />
 <asp:CommandField SelectText="Update" ShowSelectButton="true" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView> 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSave" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </div>

</form>
</body>
</html>
