<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" ValidateRequest="false" 
 AutoEventWireup="true" CodeFile="SettingPersonal.aspx.cs" Inherits="PPN_Hospital_UI_SettingPersonal"
 Title="MSHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">

function EmailValidCheck()
{
var email1=document.getElementById("<%=EMailTB.ClientID%>").value;
 var emailfilter=/^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
 if(email1.length>0)
 {
 var returnval=emailfilter.test(email1); 
 if (returnval==false)
 {
 alert("Please Enter Valid Email ID !!")
 document.getElementById("<%=EMailTB.ClientID%>").focus();
 return false;
 }
 }  
}
function ValidateFields()
{
if(EmailValidCheck()==false)
{
return false;
}

  if(document.getElementById("<%=SATB.ClientID%>").value.length<3)
  {
 alert("Please Enter Security Answer ");
 document.getElementById("<%=SATB.ClientID%>").focus();
 return false;
  }
}
</script>
  <table style="width: 800px" class="contents">
 <tr>
  <td class="headerContent" >
 Update Personal Setting
  </td>
 </tr>
 <tr>
 <td >

 <table style="width: 800px" class="contents"> 
 
 <tr class="contentBack">
  <td class="contentField" style="width:201px" >
 Name</td>
  <td style="width:400px">
 <asp:TextBox ID="NameTB" runat="server" Enabled="False" Width="300px"></asp:TextBox></td>
  <td style="width:201px" >
  </td>
 </tr>
 <tr>
  <td class="contentField">
 E-Mail</td>
  <td >
 <asp:TextBox ID="EMailTB" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
  <td  >
  </td>
 </tr>
 <tr class="contentBack">
  <td class="contentField">
 Security Question</td>
  <td >
 <asp:TextBox ID="SQTB" runat="server" Enabled="False" MaxLength="60" Width="300px"></asp:TextBox></td>
  <td  >
  </td>
 </tr>
 <tr>
  <td class="contentField">
 Security Answer</td>
  <td >
 <asp:TextBox ID="SATB" runat="server" MaxLength="60" Width="300px"></asp:TextBox></td>
  <td  >
  </td>
 </tr>
 <tr class="contentBack">
  <td class="contentField">
 Role</td>
  <td >
 <asp:TextBox ID="RoleTB" runat="server" Enabled="False" Width="300px"></asp:TextBox></td>
  <td  >
  </td>
 </tr>
 <tr>
  <td class="contentField">
Organization</td>
  <td >
 <asp:TextBox ID="TPATB" runat="server" Enabled="False" Width="300px"></asp:TextBox></td>
  <td  >
  </td>
 </tr>
 <tr class="contentBack">
  <td class="contentField">
 Mobile No.</td>
  <td >
 <asp:TextBox ID="MobileTB" OnKeyPress="return DigitValidate(event)" runat="server" MaxLength="15" Width="300px"></asp:TextBox></td>
  <td  >
  </td>
 </tr>
 <tr>
  <td class="contentField">
 Phone No.</td>
  <td >
 <asp:TextBox ID="PhoneTB" OnKeyPress="return DigitValidate(event)" runat="server" MaxLength="15" Width="300px"></asp:TextBox></td>
  <td  >
  </td>
 </tr>
 <tr class="contentBack">
  <td class="contentField">
 City</td>
  <td >
 <asp:TextBox ID="CityTB" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
  <td  >
  </td>
 </tr>
 <tr>
  <td class="contentField">
 Address</td>
  <td >
 <asp:TextBox ID="AddressTB" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
  <td  >
  </td>
 </tr>
 <tr class="contentBack">
  <td class="contentField">
 Postal Code</td>
  <td >
 <asp:TextBox ID="PostalCodeTB" OnKeyPress="return DigitValidate(event)" runat="server" MaxLength="10" Width="300px"></asp:TextBox></td>
  <td  >
  </td>
 </tr>
 <tr>
  <td class="contentField">
 Country</td>
  <td >
 <asp:TextBox ID="CountryTB" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
  <td  >
  </td>
 </tr> 
 </table>
  
 </td>
 </tr>
 <tr>
  
  <td >
  <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
  <contenttemplate>
  <asp:Label ID="Label1" runat="server"  CssClass="bluecontentbold"></asp:Label>
 </contenttemplate> 
  <Triggers>
 <asp:AsyncPostBackTrigger ControlID="SubmitBTN" /> 
 <asp:AsyncPostBackTrigger ControlID="Cancel" />
  </Triggers>
 </asp:UpdatePanel>
 
 <asp:Button ID="SubmitBTN" runat="server" Text="Update" OnClick="SubmitBTN_Click" OnClientClick="return ValidateFields();" CssClass="formbutton" Width="100px"/>
 &nbsp;
 <asp:Button ID="Cancel" runat="server" Text="Cancel" CssClass="formbutton" Width="100px" Visible="false" /></td>
  
 </tr>
  </table>
 
</asp:Content>
