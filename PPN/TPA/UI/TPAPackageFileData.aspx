<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="TPAPackageFileData.aspx.cs" Inherits="PPN_TPA_UI_TPAEFT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" src="../../../HISClientValidate.js"> </script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        function validation() {
            if (document.getElementById('<%=Textsearch.ClientID %>').value.length < 3) {
                alert("Please Enter min 3 characters");
                document.getElementById('<%=Textsearch.ClientID %>').focus();
               return false;
            }
            if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search")) {
                    return false;
                }
            }
            return true;
        }
</script>
 <script type="text/javascript" language="javascript">

function validate_checkbox(rdo)
{
 all=document.getElementsByTagName("input");
 count=0;

 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 
 if(all[i].checked==true)
 {
 count++;
 }
 }
 }

 if(count>1)
 {
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 all[i].checked=false; 
 } 
 }
 }
 if(count!=0)
 {
 rdo.checked=true;
 }
 
} 
 
 </script> 
 <script type="text/javascript">
     if (document.layers) {
         //Capture the MouseDown event.
         document.captureEvents(Event.MOUSEDOWN);

         //Disable the OnMouseDown event handler.
         document.onmousedown = function () {
             return false;
         };
     }
     else {
         //Disable the OnMouseUp event handler.
         document.onmouseup = function (e) {
             if (e != null && e.type == "mouseup") {
                 //Check the Mouse Button which is clicked.
                 if (e.which == 2 || e.which == 3) {
                     //If the Button is middle or right then disable.
                     return false;
                 }
             }
         };
     }

     //Disable the Context Menu event.
     document.oncontextmenu = function () {
         return false;
     };
</script>
<table  style="width:100%" class="content" autocomplete="off" oncontextmenu="return false">

 <tr>
 <td class="gridheader" colspan="2" >
 Package Rates for Provider:
 <asp:Label ID="LblProviderName" runat="server"></asp:Label></td>
 </tr>
<%-- <tr id="tr_Upload" runat="server">
 <td class="contentbold" style="width:30%;">
 Upload New Package Rate Excel File</td>
 <td >
 <asp:FileUpload ID="FileUpload1" runat="server" /> 
 <asp:Button ID="UploadBTN" runat="server" Text="Upload" OnClick="UploadBTN_Click" CssClass="formbutton" OnClientClick="return ValidateFile();" />
 <asp:Button ID="btnDOwnload" runat="server" Text="Download Excel" OnClick="btnDOwnload_Click" CssClass="formbutton" />
 </td>
 </tr>--%>
 
 <%--<tr>
 <td colspan="2" style="background-color:#f8f8ff">
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <table width="100%" id="PackageRateTable" runat="server">
 <tr class="gridheaders" >
 <td style="width:32%">
 Name Of Investigation / Treatment Procedure</td>
 <td style="width:22%">
 Package Rate (General Ward)</td>
 <td style="width:22%">
 Package Rate (Semi-Private)</td>
 <td style="width:22%">
 Package Rate (Private)</td> 
 </tr>
 <tr>
 <td >
 <asp:Label ID="ProcedureLBL" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </td> 
 <td >
 <asp:TextBox ID="PackageRateGW" runat="server" MaxLength="10" Width="150px"></asp:TextBox>
 <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="PackageRateGW"
 ErrorMessage="Enter No" ValidationExpression="^[0-9]*(\.)?[0-9]+$" Font-Size="XX-Small">Enter Rate in Numbers</asp:RegularExpressionValidator>
 </td>
 
 <td >
 <asp:TextBox ID="PackageRateSP" runat="server" MaxLength="10" Width="150px"></asp:TextBox>
 <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="PackageRateSP"
 ErrorMessage="Enter No" ValidationExpression="^[0-9]*(\.)?[0-9]+$" Font-Size="XX-Small">Enter Rate in Numbers</asp:RegularExpressionValidator>
 </td>
 <td >
 <asp:TextBox ID="PackageRateP" runat="server" MaxLength="10" Width="150px"></asp:TextBox>
 <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="PackageRateP"
 ErrorMessage="Enter No" ValidationExpression="^[0-9]*(\.)?[0-9]+$" Font-Size="XX-Small">Enter Rate in Numbers</asp:RegularExpressionValidator>
 </td>
 
 </tr>
 <tr>
 <td align="center" class="contentbold" colspan="4" style="background-color:#f8f8ff"> 
 <asp:Button ID="BtnSave" runat="server" Text="Update" OnClick="BtnSave_Click" CssClass="formbutton" />
 &nbsp; &nbsp; 
 <input type="button" id="BTN_Cancel" value="Cancel" onclick="Cancel_all()" runat="server" class="formbutton" />
 </td> 
 </tr>
 </table>
 </contenttemplate>
<Triggers>
 <asp:AsyncPostBackTrigger ControlID="GridViewUploadPaymentFileListing" /> 
</Triggers> 
 </asp:UpdatePanel> 
 </td>
 </tr>--%>
 
<tr>
 <td align="center">
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50" ></asp:TextBox>&nbsp;<asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="formbutton"  OnClientClick="return validation();" OnClick="BtnSearch_Click" />
 <asp:Button ID="btnDOwnload" runat="server" Text="Download Excel" OnClick="btnDOwnload_Click" CssClass="formbutton" Visible="false"/>
 </td>
 </tr>
<tr>
<td colspan="2">
<%--<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
--%>
<asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView ID="GridViewUploadPaymentFileListing" runat="server" 
 AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" CaptionAlign="Left"
 CssClass="content" HorizontalAlign="Left" 
 Width="100%" DataKeyNames="procedurecode" 
 AllowPaging="true" OnPageIndexChanging="GridViewUploadPaymentFileListing_PageIndexChanging" PageSize="20" >
 <Columns>
 
 <asp:BoundField DataField="PKG_CATEGORY" HeaderText="Category" >
 </asp:BoundField>
 <asp:BoundField DataField="procedure_description" HeaderText="Name Of Investigation / Treatment Procedure" >
 </asp:BoundField>
 <asp:BoundField DataField="PROVIDER_GRADE" HeaderText="Package Grade" />
 <asp:BoundField DataField="GRADE_RATES" HeaderText="Package Rate" />
 </Columns>
 
 <HeaderStyle CssClass="gridheaders" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 
<%--</contenttemplate>
<Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSave" /> 
</Triggers> 
 </asp:UpdatePanel> --%>
</td> </tr>

</table>

</asp:Content>

