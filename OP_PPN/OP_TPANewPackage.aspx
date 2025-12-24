<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_TPANewPackage.aspx.cs" Inherits="OP_PPN_OP_TPANewPackage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Upload New Package Rates for Provider</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script language="javascript" type="text/javascript">
function Validateinfo()
{
if(document.getElementById('<%=HospitalDDL.ClientID %>').value=="All")
{
alert("Please Select a Provider !!");
return false;
} 
if(document.getElementById('<%=FileUpload1.ClientID %>').value.length<5)
{
alert("Please Select a Valid Excel File !!");
return false;
} 
var regexpr = /(.XLS|.CSV|.xls|.csv|.xlsx|.XLSX)$/;
if(document.getElementById("<%=FileUpload1.ClientID%>").value.length>3)
{
if(document.getElementById("<%=FileUpload1.ClientID%>").value.search(regexpr)==-1) 
{  
alert("Only xls or csv Files are Allowed to Upload !!"); 
return false;
}
}
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<table  style="width:100%">
<tr>
<td class="headerContent" colspan="4" >Upload New Package Rates for Provider</td>
</tr>
<tr>
<td class="contentbold" style="width:25%" >Provider Name</td>
<td style="width:25%"><asp:DropDownList ID="HospitalDDL" runat="server" CssClass="content" Width="98%"></asp:DropDownList></td>
<td class="contentbold" style="width:25%" >Grade</td>
<td style="width:25%" ><asp:DropDownList ID="DDLGrade" runat="server"></asp:DropDownList></td>
</tr>
<tr>
<td class="bluecontentbold" style="width:27%" >Upload Package Rate Excel File</td>
<td colspan="3"><asp:FileUpload ID="FileUpload1" runat="server" />&nbsp;&nbsp;<asp:Button ID="UploadBTN" runat="server" Text="Upload" OnClick="UploadBTN_Click" CssClass="formbutton" OnClientClick="return Validateinfo();" /></td> 
</tr>
<tr>
<td colspan="4">
<asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:GridView ID="GridViewUploadPaymentFileListing" runat="server" 
AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" CaptionAlign="Left"
CssClass="content" HorizontalAlign="Left" 
Width="100%" OnRowDataBound="GridViewUploadPaymentFileListing_RowDataBound">
<Columns> 
<asp:BoundField DataField="procedure_description" HeaderText="Name Of Investigation / Treatment Procedure" />
<asp:BoundField HeaderText="Package Rate (General Ward)" DataField="Rate_GeneralWard" />
<asp:BoundField HeaderText="Package Rate (Semi-Private)" DataField="Rate_SemiPvt" />
<asp:BoundField HeaderText="Package Rate (Private)" DataField="Rate_Pvt" /> 
<asp:BoundField DataField="UPDATEDBY" HeaderText="Created By" /> 
<asp:BoundField DataField="UPDATEDON" HeaderText="Created On" /> 
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite"  />
</asp:GridView>
</td> 
</tr>
</table>
</form>
</body>
</html>
