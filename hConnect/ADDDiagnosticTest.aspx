<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ADDDiagnosticTest.aspx.cs" Inherits="hConnect_ADDDiagnosticTest" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <link rel="stylesheet" href="../stylehcon.css" type="text/css" />
 <title>hConnect: Affiliated Diagnostics</title>
 <script language="javascript" type="text/javascript">
     function input_validate() {
         var DcTest = document.getElementById("<%=TxtDcTest.ClientID%>").value;
         var Description = document.getElementById("<%=Txtdescription.ClientID%>").value;
         var str = "<";
         var str1 = "/>";
         var str2 = "--";
         var str3 = ";";
         if (document.getElementById('<%=DDLTpa.ClientID %>').value == "0") {
             alert("Please Select Payer/TPA !!");
             document.getElementById('<%=DDLTpa.ClientID %>').focus();
             return false;
         }
         if (document.getElementById('<%=DDLSpeciality.ClientID %>').value == "0") {
             alert("Please Select Speciality !!");
             document.getElementById('<%=DDLSpeciality.ClientID %>').focus();
             return false;
         }
         if (DcTest.length < 4) {
             alert("Please Enter Valid DC Test Name !!");
             document.getElementById("<%=TxtDcTest.ClientID%>").value = "";
             document.getElementById("<%=TxtDcTest.ClientID%>").focus();
             return false;
         }

         if (document.getElementById('<%=TxtDcTest.ClientID%>').value.length > 0) {
             if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDcTest.ClientID%>").value, "Diagnostic Test Name")) {
                 return false;
             }
         }

         if (document.getElementById('<%=Txtdescription.ClientID%>').value.length > 0) {
             if (!chkSpecialCharsByCntrl(document.getElementById("<%=Txtdescription.ClientID%>").value, "Description")) {
                 return false;
             }
         }
     }
function chkSpecialChars(txtbx)
{
var input=document.getElementById(txtbx).value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;";
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again.!!");
document.getElementById(txtbx).value="";
document.getElementById(txtbx).focus();
return false;
}
}
return true;
} 
 </script>
 
</head>
<body ondragstart="return false" draggable="false" >
 <form id="form1" runat="server">
 <div>
 <table class="contents" id="TABLE1" style="width:100%;">
 <tr > <td class="headerContent" colspan="2">
 Add Diagnostic Tests</td> </tr> 
 <tr id="tr_tpa" runat="server" >
 <td class="contentbold">Payer/TPA</td>
 <td class="contentbold">:
 <asp:DropDownList ID="DDLTpa" runat="server" CssClass="content" OnSelectedIndexChanged="DDLTpa_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
 </td> 
 </tr>
 <tr id="tr_speciality" runat="server" > <td class="contentbold">Speciality</td>
 <td class="contentbold">: 
 <asp:DropDownList ID="DDLSpeciality" runat="server" CssClass="content" OnSelectedIndexChanged="DDLSpeciality_SelectedIndexChanged" AutoPostBack="true">
 </asp:DropDownList>
 </td> </tr> 
 <tr>
 <td class="contentbold" >
 Diagnostic Test Name </td>
 <td class="contentbold">:
 <asp:TextBox ID="TxtDcTest" runat="server" Width="300px" onblur="return chkSpecialChars('TxtDcTest');" MaxLength="100"></asp:TextBox>
 </td>
 </tr>
 <tr> 
 <td class="contentbold" >
 Description</td>
 <td class="contentbold">:
 <asp:TextBox ID="Txtdescription" runat="server" Width="500px" MaxLength="500"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2">
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td colspan="2">
 <asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="formbutton" Width="100px" OnClick="BtnSave_Click" OnClientClick="return input_validate();" />
 <asp:Button ID="BTNUpdate" runat="server" Text="Update" CssClass="formbutton" Width="100px" OnClick="BTNUpdate_Click" OnClientClick="return input_validate();"/>
 &nbsp; &nbsp;&nbsp;
 <asp:Button ID="BTNCancel" runat="server" Text="Cancel" CssClass="formbutton" Width="100px" OnClick="BTNCancel_Click" />
 </td>
 </tr>
 <tr> <td colspan="2">
 <asp:GridView CssClass="content" ID="Aff_DctestGrid" runat="server" Width="100%"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="DCTESTID,ENTITY_CODE,SPECIALITY_ID" OnSelectedIndexChanged="Aff_DctestGrid_SelectedIndexChanged">
 <Columns>
 <asp:BoundField DataField="ENTITY_CODE" HeaderText="Entity" Visible="false">
 </asp:BoundField>
 <asp:BoundField DataField="DCTESTNAME" HeaderText="Diagnostic Test">
 </asp:BoundField>
 <asp:BoundField DataField="DESCRIPTION" HeaderText="Diagnostic Test Description">
 </asp:BoundField>
 <asp:BoundField DataField="CREATED_BY" HeaderText="CREATED BY">
 </asp:BoundField>
 <asp:BoundField DataField="CREATED_ON" HeaderText="CREATED ON">
 </asp:BoundField>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </td> </tr> 
 </table>
 </div>
 </form>
</body>
</html>
