<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UploadMemberExcel.aspx.cs" Inherits="Payer_UploadMemberExcel" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Add/Update Member Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script language="javascript" type="text/javascript">
  
function ValidateFileExt()
{

if(document.getElementById("<%=DdlInsTPA.ClientID%>"))
{
if(document.getElementById("<%=DdlInsTPA.ClientID%>").value=="0")
{
alert("Please Select Insurance Company !!");
document.getElementById("<%=DdlInsTPA.ClientID%>").focus();
return false;
}
}

 var filename = document.getElementById('<%=FileUpload1.ClientID%>').value; 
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

HIDENBTN();

}

function UploadedFilesVisibility(option)
{
   if(option=='onload')
   {
   document.getElementById('DivExcelFiles').style.display='none';
   }
   else
   {   
    if(document.getElementById('DivExcelFiles').style.display=='none')
    {document.getElementById('DivExcelFiles').style.display='block';
    }
    else
    {    document.getElementById('DivExcelFiles').style.display='none';
    }
   } 
   parent.resizeCaller();  
}

function HIDENBTN()
 {
     document.getElementById("<%=BTNUpdate.ClientID%>").style.visibility='hidden';
     setTimeout("document.getElementById('<%=BTNUpdate.ClientID%>').style.visibility='visible'",100000)
 }
</script>
</head>
<body ondragstart="return false" draggable="false" onload="UploadedFilesVisibility('onload');">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table style="width:100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
  <tr >
  <td style="height:600px; vertical-align:top"> 
<div style="width:100%; text-align:center" class="headerContent">Upload Member Excel &nbsp; <input id="BtnShow" type="button" value="Show Uploaded Excel" class="formbutton" onclick="UploadedFilesVisibility('click');" /></div>
<br />
<div style="width:100%; text-align:left;" id="DivExcelFiles">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
<asp:GridView CssClass="content" ID="GVUploadedFiles" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="True" PageSize="10"   OnPageIndexChanging="GVUploadedFiles_PageIndexChanging" >
 <Columns>
 <asp:BoundField DataField="filename" HeaderText="Excel Filename"  />
 <asp:BoundField DataField="uploadedby" HeaderText="Uploaded By" />
 <asp:BoundField DataField="uploadtime" HeaderText="Upload Time" />
 <asp:BoundField DataField="membersize" HeaderText="Member Size" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
</contenttemplate>   
 </asp:UpdatePanel>
</div>
<div style="width:100%; text-align:left;" id="Div_InsCorp" runat="server">
&nbsp;<asp:Label ID="LblIns_TPA" CssClass="contentbold" runat="server" Width="25%"></asp:Label>: &nbsp; <asp:DropDownList ID="DdlInsTPA" runat="server" CssClass="content" OnSelectedIndexChanged="DdlInsTPA_SelectedIndexChanged" AutoPostBack="true"/><br />
<%--&nbsp;<asp:Label ID="LblCorp" runat="server" CssClass="contentbold" Width="25%">Corporate</asp:Label>: &nbsp; <asp:DropDownList ID="DdlCorporate" runat="server" CssClass="content" /><br />
--%>&nbsp;<asp:Label ID="lblPolicyType" runat="server" CssClass="contentbold" Width="25%">Policy Type</asp:Label>: &nbsp; 
<asp:DropDownList ID="ddlpolicytype" Width="20%" runat="server" CssClass="content" />
<br />
&nbsp;<asp:Label ID="LblFamilyCardNo" runat="server" CssClass="contentbold" Width="25%">Family Policy No./ Card No. Key</asp:Label>: &nbsp; <asp:DropDownList ID="DdlEmpNPS" runat="server" CssClass="content" />
</div>
<br />
&nbsp;<asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="25%">Member Excel File<sup>*</sup></asp:Label>: &nbsp; 
<asp:FileUpload ID="FileUpload1" runat="server"/> 
<asp:Button id="BTNUpdate" runat="server" CssClass="formbutton" Text="Upload Member Excel File" OnClick="BTNUpdate_Click" OnClientClick="return ValidateFileExt();" ></asp:Button>
<br />
<br />
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVUpload" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:BoundField DataField="Member" HeaderText="Member"  />
 <asp:BoundField DataField="MemberType" HeaderText="Member Type" />
 <asp:BoundField DataField="Mobile" HeaderText="Mobile" />
 <asp:BoundField DataField="Zone" HeaderText="Zone" />
 <asp:BoundField DataField="ExcelRow" HeaderText="Excel Row No." />
 <asp:TemplateField HeaderText="Select">
 <ItemTemplate>
<asp:Label ID="lblremarks" runat="server" Text='<%# Eval("REMARKS") %>' ></asp:Label>
 </ItemTemplate>
 <HeaderTemplate>Upload Failure Remarks</HeaderTemplate>
 <ItemStyle ForeColor="Red" />
 </asp:TemplateField>
<asp:BoundField DataField="MemberID" HeaderText="Member Id" >
 <ItemStyle ForeColor="DarkGreen" />
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>    
</td>
  </tr>
  </table>
</form>
</body>
</html>
