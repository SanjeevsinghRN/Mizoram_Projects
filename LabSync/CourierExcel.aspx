<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CourierExcel.aspx.cs" EnableSessionState="ReadOnly"
 ValidateRequest="false" Inherits="LabSync_CourierExcel" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<script language="javascript" type="text/javascript">
 
function ValidateFileExt()
{
var filename = document.getElementById('<%=FileUpload1.ClientID%>').value; 
if (document.getElementById("<%=DdlCourier.ClientID%>").value=="Select")
{
alert("Please Select Courier Company!!");
document.getElementById("<%=DdlCourier.ClientID%>").focus();
return false;
}

if(filename.length>1)
{
var regexpr=/(.xls|.csv|.XLS|.CSV)$/; 

if (filename.search(regexpr)==-1) 
{ 
alert("Only xls or csv Files are Allowed...!!"); 
return false;
} 
}
else
{
alert("Please Select an Excel File !!");
return false;
}
}

function UploadedFilesVisibility(option)
{
 if(option=='visible')
 {
 document.getElementById('DivExcelFiles').style.display='';
 }
 else if(option=='onload')
 {
 document.getElementById('DivExcelFiles').style.display='none';
 }
 else
 { 
 if(document.getElementById('DivExcelFiles').style.display=='none')
 {
 document.getElementById('DivExcelFiles').style.display='block';
 }
 else
 { document.getElementById('DivExcelFiles').style.display='none';
 }
 } 
 parent.resizeCaller(); 
}
</script>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
 <title>Courier Excel Upload</title>
 <link rel="stylesheet" href="../stylesync.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />

 <script type="text/javascript" language="javascript">
 </script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();};">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
 </ajaxToolkit:ToolkitScriptManager>
 <div style="width: 100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <div style="width: 100%;" class="headerContent">
 Courier Status Data Management Through Excel File &nbsp;
 <input id="BtnShow" type="button" value="Show Uploaded Excel" style="width: 150px"
 class="formbutton" onclick="UploadedFilesVisibility('click');" />
 </div>
 <div style="width: 100%; text-align: left;" id="DivExcelFiles">
 <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <ContentTemplate>
 <asp:GridView CssClass="content" ID="GVUploadedFiles" runat="server" Width="100%"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="True" PageSize="20" OnPageIndexChanging="GVUploadedFiles_PageIndexChanging">
 <Columns>
 <asp:BoundField DataField="couriername" HeaderText="Courier Company" />
 <asp:TemplateField>
 <ItemTemplate>
 <asp:LinkButton ID="LBDownload" runat="server" CommandArgument='<%# Eval("filename") %>' OnCommand="LBDownload_OnCommand"
 Text='<%# Eval("filename") %>'></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:BoundField DataField="uploadedby" HeaderText="Uploaded By" />
 <asp:BoundField DataField="uploadtime" HeaderText="Upload Time" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 </asp:GridView>
 </ContentTemplate>
 <Triggers>
 <asp:PostBackTrigger ControlID="GVUploadedFiles" />
 </Triggers>
 </asp:UpdatePanel>
 </div>
 <table style="width: 100%;" class="content">
 <tr>
 <td style="width: 20%;" class="contentbold" valign="top">
 Courier Company<sup>*</sup>
 </td>
 <td style="width: 80%;">
 <asp:DropDownList ID="DdlCourier" runat="server" CssClass="content" />
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Courier Excel File<sup>*</sup>
 </td>
 <td>
 <asp:FileUpload ID="FileUpload1" runat="server" />
  
 </td>
 </tr>
 <tr>
 <td colspan="2">
 <asp:Button ID="BtnUpdate" Text="Courier Status Update" CssClass="formbutton" runat="server"
 Width="150px" OnClick="BtnUpdate_Click" OnClientClick="return ValidateFileExt()" />
 </td>
 </tr>
 <tr>
 <td colspan="2" style="height: 200px;">
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:GridView CssClass="content" ID="GridExcel" runat="server" Width="100%" AutoGenerateColumns="False"
 AllowSorting="True" HorizontalAlign="Left">
 <Columns>
 <asp:BoundField DataField="CONSIGNMENTNO" HeaderText="Consignment#" />
 <asp:BoundField HeaderText="Date" DataField="COURIERDATE" />
 <asp:BoundField HeaderText="Serving Station" DataField="SERV_STATION" />
 <asp:BoundField DataField="STATUS" HeaderText="Status" />
 <asp:BoundField DataField="REMARKS" HeaderText="Remarks" />
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </td>
 </tr>
 </table>
 </div>
 </form>
</body>
</html>
