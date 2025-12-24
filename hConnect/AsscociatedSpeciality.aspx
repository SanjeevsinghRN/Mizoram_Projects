<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AsscociatedSpeciality.aspx.cs" Inherits="hConnect_AsscociatedDiagnostics" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <link rel="stylesheet" href="../stylehcon.css" type="text/css" />
 <title>hConnect: Affiliated Speciality</title> 

 <script type="text/javascript" language="javascript" >
  
     function ValidateDDlSpeciality() {
         if (document.getElementById("<%=DdlProvider.ClientID%>").value == 0) {
             alert("Please Select a Provider !!");
             return false;
         }
         return true;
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
 
 </script>
</head>
<body ondragstart="return false" draggable="false"  style="text-align:center" onload="if(top.location!=document.location){parent.resizeCaller();}" >
 <form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 


 <table class="contents" style="width:100%; ">
 <tr> 
 <td class="headerContent2" >
 Medical Specialities at Hospital/Diagnostic Centre: 
 <asp:DropDownList ID="DdlProvider" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged">
 </asp:DropDownList> 
 </td> </tr> 
 
 <tr>
 <td>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
  <asp:AsyncPostBackTrigger ControlID="DdlProvider" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 <tr> <td >
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 
 <asp:GridView CssClass="content" ID="AffSpeciality" runat="server" Width="100%"
     AutoGenerateColumns="False" AllowSorting="True">
 <Columns> 
 <asp:TemplateField>
 <HeaderTemplate>
 <input id="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" type="checkbox" enableviewstate="true" />
 </HeaderTemplate>
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server" enableviewstate="true"/>
 </ItemTemplate> 
 <ItemStyle HorizontalAlign="Center" />
 <HeaderStyle Width="30px" HorizontalAlign="Center" />
 </asp:TemplateField> 
 
 <asp:TemplateField>
 <HeaderTemplate> Speciality 
 </HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="Lblspecility" Text='<%# Eval("SPECIALITYNAME") %>' runat="server" />
 </ItemTemplate>  
  <ItemStyle HorizontalAlign="Left" />
 </asp:TemplateField>
 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" /> 
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
 </Triggers>
 </asp:UpdatePanel>  
 
 
 
 </td>
 </tr> 
 <tr>
 <td align="center">
 <asp:Button ID="BTNUpdate" runat="server" Text="Update" CssClass="formbutton" OnClick="BTNUpdate_Click"/>
 </td>
 </tr>
 </table>


 </form>
</body>
</html>
