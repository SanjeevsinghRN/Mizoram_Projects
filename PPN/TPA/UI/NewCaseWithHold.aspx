<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="NewCaseWithHold.aspx.cs" Inherits="PPN_TPA_NewCaseWithHold" Title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" language="javascript" src="../../../ClaimTPA.js"></script>
<script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = ''; 
 var x=400;
 var y=140; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
 
 
 function FormFieldValidate() 
 {
     var IsValid = true;
     if (IsValid && document.getElementById('<%=txtRefno.ClientID %>').value.length < 3)
     {
         alert('Please Enter Refno');
         IsValid = false;
     }
     if (IsValid && document.getElementById('<%=txtRefno.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRefno.ClientID%>").value, "Refno");
     }
     <%--if (IsValid && document.getElementById('<%=txtCaseStatus.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCaseStatus.ClientID%>").value, "Case Type");
     }--%>
     if (IsValid && document.getElementById('<%=ddlCaseType.ClientID %>').value == "0") {
        alert("Please Select the Case Type");
        document.getElementById('<%=ddlCaseType.ClientID %>').focus();
        IsValid = false;
    }
     if (IsValid && document.getElementById('<%=txtRemarks.ClientID %>').value.length < 3)
     {
         alert('Please Enter Remarks');
         IsValid = false;
     }
     if (IsValid && document.getElementById('<%=txtRemarks.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRemarks.ClientID%>").value, "Remarks");
     }
     if (!IsValid) {
         return false;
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
<div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <table width="100%" class="content"  autocomplete="off" oncontextmenu="return false">
 <tr>
 <td colspan="4" class="gridheader" width="100%">
New Case Withhold
 </td>

 </tr>
 <tr class="gridheader">
 <td style=" width:25%;" class="contentbold">Ref.No<sup>*</sup></td>
 <td style="width:28%;"  class="contentbold">Case Type</td>
 <td style="width:25%;"  class="contentbold">Remarks<sup>*</sup></td>
 <td style="width:22%;"></td>
 </tr>
  <tr>
 <td style=" width:25%;"><asp:TextBox ID="txtRefno" runat="server" MaxLength="50" OnTextChanged="txtRefno_TextChanged" AutoPostBack="true"></asp:TextBox></td>
 <td style="width:28%;"  class="contentbold">   
     <asp:DropDownList ID="ddlCaseType" runat="server" Width="100px">
         <asp:ListItem Value="0">Select</asp:ListItem>
         <asp:ListItem Value="PreAuth">Preauth</asp:ListItem>
         <asp:ListItem Value="Claims">Claims</asp:ListItem>
         <asp:ListItem Value="DC PreAuth">DC Preauth</asp:ListItem>
         <asp:ListItem Value="DC Claims">DC Claims</asp:ListItem>
     </asp:DropDownList>
  </td>
 <td style="width:25%;"><asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" MaxLength="400"></asp:TextBox></td>
 <td style="width:22%;"></td>
 </tr>
 <tr>
 <td colspan="4"><asp:Button ID="btnLock" runat="server" Text="Case WithHold" OnClick="btnLock_Click" OnClientClick="return FormFieldValidate();"/>
 &nbsp;&nbsp;<asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold" ></asp:Label></td></tr>
 
 </table>
 </contenttemplate>
 </asp:UpdatePanel> 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
 <Animations>
 <OnUpdating>
 <Parallel duration="0">
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
 </Animations>
 </ajaxToolkit:UpdatePanelAnimationExtender> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../../../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </div>
</asp:Content>

