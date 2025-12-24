<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master"
 EnableEventValidation="false" AutoEventWireup="true" CodeFile="SettingPassword.aspx.cs"
 Inherits="PPN_Hospital_UI_SettingPassword" Title="MSHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 
 <table style="width: 800px">
  <tr>
 <td class="headerContent">
 Change Password
 </td>
  </tr>
  <tr>
  <td >
  <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
  <contenttemplate>
  <table style="width: 800px" >
  
  <tr class="contentBack">
 <td class="contentField" width="201">
 Old Password</td>
 <td  width="251">
 <asp:TextBox ID="OldPasswordTB" runat="server" TextMode="Password"></asp:TextBox></td>
 <td width="351">
 <asp:RequiredFieldValidator ID="RFVOldPassword" runat="server" ControlToValidate="OldPasswordTB"
  CssClass="content" ErrorMessage="Current Password Required"></asp:RequiredFieldValidator></td>
  </tr>
  <tr >
 <td  class="contentField">
 New Password</td>
 <td >
 <asp:TextBox ID="NewPasswordTB" runat="server" TextMode="Password"></asp:TextBox></td>
 <td >
 <asp:RequiredFieldValidator ID="RFVNewPassword" runat="server" ControlToValidate="NewPasswordTB"
  CssClass="content" ErrorMessage="New Password Required"></asp:RequiredFieldValidator></td>
  </tr>
  <tr class="contentBack">
 <td class="contentField">
 Confirm Password</td>
 <td >
 <asp:TextBox ID="ConfirmPasswordTB" runat="server" TextMode="Password"></asp:TextBox></td>
 <td >
 <asp:RequiredFieldValidator ID="RFVConfirmPassword" runat="server" ControlToValidate="ConfirmPasswordTB"
  CssClass="content" ErrorMessage="Confirm Password Required"></asp:RequiredFieldValidator></td>
  </tr>
  <tr>
 
 <td colspan="3" style="text-align:center;">
 <asp:Label ID="LBLMsg" runat="server" ForeColor="Red"></asp:Label></td>
 
  </tr>
  </table>
  
  </contenttemplate>  
  <Triggers>
 <asp:AsyncPostBackTrigger ControlID="SubmitBTN" />  
 
 </Triggers>
 </asp:UpdatePanel>
  </td>
  </tr>
  <tr>
  
 <td > 
 <asp:Button ID="SubmitBTN" runat="server" Text="Submit" OnClick="SubmitBTN_Click" CssClass="formbutton" Width="100px"/>
 &nbsp; &nbsp;
 <input id="Reset1" type="reset" value=" Reset " class="formbutton" style="width:100px"/>
 </td>
  
 
  </tr>
  
  
  
 </table>
 
</asp:Content>
