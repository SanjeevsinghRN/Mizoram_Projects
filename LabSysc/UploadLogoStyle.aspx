<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UploadLogoStyle.aspx.cs" Inherits="LabSync_webfolder" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hConnect: Manage Provider Logos </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <script language="javascript" type="text/javascript">
 function ValidateFiles()
 { 
 if(document.getElementById("<%=LblEntityname.ClientID%>").innerHTML.length<3)
 {
  alert("Please Select One Entity !!");
  return false;
 }
 
 var isselect=false;
 var control=new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>"); 
 for(i=0;i<3;i++)
 { 
 if(document.getElementById(control[i]).value.length>3)
 {
 isselect=true;
 break;
 }
 }
 if(!isselect)
 {
 alert("Please Select atleast one File !!");
 return false;
 }
 
 
 var regexpr=/(.JPG|.JPEG|.GIF|.PNG|.jpeg|.jpg|.gif|.png)$/;
 var flag=true;
 
 for(i=0;i<2;i++)
 { 
 if(document.getElementById(control[i]).value.length>3)
 {
 if (document.getElementById(control[i]).value.search(regexpr)==-1) 
 {
 flag=false;
 break;
 }
 } 
 } 
 if(!flag)
 {
 alert("Only png, jpg and gif File Format is Allowed !!");
 return false;
 }
 
 regexpr=/(.css)$/; 
 if(document.getElementById(control[2]).value.length>3)
 {
 if (document.getElementById(control[2]).value.search(regexpr)==-1) 
 {
 alert("Only css stylesheet File Format is Allowed !!");
 return false;
 }
 } 
 
 document.getElementById('<%=BTNUpdate.ClientID%>').style.display='none';
 setTimeout('ShowButton()',10000);  
 }
 
 function ShowButton() 
 {
 document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
 }
 </script>
 
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td  class="headerContent">
 Update/Upload Image Logos and Style of Entities
 </td>
 </tr>
 <tr>
 <td > 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <table style="width:100%;" id="TB_Logo" runat="server"> 
 <tr>
 <td style="width:25%" class="contentbold">
 Entity Name</td>
 <td style="width:75%" >
 <asp:Label ID="LblEntityname" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Entity Image Logo (jpg, png, gif)</td>
 <td >
 <asp:Label ID="TxtLogoLoc" runat="server" Width="250px"  ></asp:Label>
 <asp:FileUpload ID="File1" runat="server" />
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Entity Style Sheet (.CSS)</td>
 <td >
 <asp:Label ID="TxtStyleSheet" runat="server" Width="250px"  ></asp:Label>
 <asp:FileUpload ID="File3" runat="server" />
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Entity InnerBan Image </td>
 <td >
 <asp:Label ID="TxtInnerBan" runat="server" Width="250px"  ></asp:Label>
 <asp:FileUpload ID="File2" runat="server" />
 </td>
 </tr>
 <tr>
 <td colspan="2"> 
 <asp:Button ID="BTNUpdate" runat="server" Text="Upload" CssClass="formbutton" OnClientClick="return ValidateFiles();" OnClick="BTNUpdate_Click"/>
 </td>
 </tr>
 </table> 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GridAdWords" /> 
 <asp:PostBackTrigger ControlID="BTNUpdate" />
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 
 </tr>
 
 
 <tr>
 <td > 
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridAdWords" runat="server" Width="100%" AllowPaging="true" PageSize="10" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
 CaptionAlign="Left" DataKeyNames="entitycode,entitytype" OnSelectedIndexChanged="GridAdWords_SelectedIndexChanged">
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" SortExpression="ENTITYNAME" />
 <asp:BoundField DataField="LOGO" HeaderText="Entity Image Logo" SortExpression="LOGO" />
 <asp:BoundField DataField="STYLESHEET" HeaderText="Entity Style Sheet" SortExpression="STYLESHEET" />
 <asp:BoundField DataField="INNERBAN" HeaderText="Entity InnerBan Image" SortExpression="INNERBAN" />
 <asp:CommandField ShowSelectButton="True" SelectText="Update"  />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:PostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
 
 </form>
</body>
</html>
