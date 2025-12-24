<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsValidationRules.aspx.cs" Inherits="LabSync_ClaimsValidationRules" ValidateRequest="false" EnableSessionState="ReadOnly"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>remedinet.com: Claims Validation Rules </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
  <link type="text/css" href="../Progress.css" rel="stylesheet" />
  <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=130; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 }
 
     function validateFields() {
         var IsValid = true;
         if (IsValid && isSpclChar(document.getElementById("<%=TxtRule.ClientID%>").value) == false) {
             alert("Please Enter a Valid Rule Name");
             document.getElementById("<%=TxtRule.ClientID%>").focus();
             return false;
         }
         if (document.getElementById('<%=TxtRule.ClientID%>').value.length < 3) {
             alert("Please Enter Rule Name");
             document.getElementById("<%=TxtRule.ClientID%>").focus();
             return false;
         }
         if (IsValid && document.getElementById('<%=TxtRule.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtRule.ClientID%>").value, "Rule Name");
         }

         if (document.getElementById('<%=TxtRuleDesc.ClientID%>').value.length < 5) {
             alert("Please Enter Rule Description");
             document.getElementById("<%=TxtRuleDesc.ClientID%>").focus();
             return false;
         }
         if (IsValid && document.getElementById('<%=TxtRuleDesc.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtRuleDesc.ClientID%>").value, "Rule Description");
         }
         if (document.getElementById('<%=Ddltabname.ClientID%>').value == "Select Table Name") {
             alert("Please Select a Table Name");
             document.getElementById('<%=Ddltabname.ClientID%>').focus();
             return false;
         }
         if (document.getElementById("listfield").value == "") {
             alert("Please Select a Field Name");
             return false;
         }
          //if (IsValid && document.getElementById("listfield").value.length > 0) {
          //    IsValid = chkSpecialCharsByCntrl(document.getElementById("listfield").value, "Field Name");
          //}
          if (!IsValid) {
              return false;
          }
         document.getElementById('<%=BTNUpdate.ClientID%>').style.display = 'none';
         setTimeout('ShowButton()', 10000);
     }

function ShowButton() 
{
document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
}
 
function FloatValidate(eventRef)
{
if(DigitValidate(eventRef)==false)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode == 46)
{ return true; }else{ return false; }
}else{ return true; }}


function isSpclChar(input)
  {
    var iChars = "!@#$%^&*()+=[]\\\';{}|\":<>?";
    for (var i = 0; i < input.length; i++) {
  	if (iChars.indexOf(input.charAt(i)) != -1) {
  	return false;
  	}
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
</head>

<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td  class="headerContent">
 Claims Validation/Alerts Rules
 </td>
 </tr>
 <tr>
 <td > 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
 <table style="width:100%;"  class="content"> 
 <tr id="TR_payer" runat="server">
 <td style="width:20%" class="contentbold">
 Rule Name<sup>*</sup></td>
 <td style="width:80%" >
 <asp:TextBox ID="TxtRule" runat="server" Width="98%" MaxLength="200"></asp:TextBox> 
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Rule Description<sup>*</sup></td>
 <td >
  <asp:TextBox ID="TxtRuleDesc" runat="server" Width="98%" MaxLength="300"></asp:TextBox> 
 
 </td>
 </tr>
  <tr class="headerContent2">
 <td>Table Name<sup>*</sup></td>
 <td>Field Name<sup>*</sup>
 </td>
 </tr>
 <tr>
 <td>
 <asp:DropDownList ID="Ddltabname" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlexcelColumnNo_OnSelectedIndexChanged" > 
 </asp:DropDownList>
 </td>
 <td>
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
<contenttemplate>
 <asp:ListBox ID="listfield" runat="server" SelectionMode="Multiple" ></asp:ListBox>
 </contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="Ddltabname"></asp:AsyncPostBackTrigger>
</Triggers> 
</asp:UpdatePanel>
 </td>
 
 </tr>
 </table> 
 
 <asp:Button ID="BTNUpdate" runat="server" Width="100px" Text="Save" CssClass="formbutton" OnClientClick="return validateFields();" OnClick="BTNUpdate_Click" />

 </contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GV1"></asp:AsyncPostBackTrigger>
</Triggers> 
</asp:UpdatePanel>
 </td>
</tr>
<tr>
<td>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" ID="GV1" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="true" PageSize="25" DataKeyNames="RULEID" OnSelectedIndexChanged="GV1_SelectedIndexChanged" OnPageIndexChanging="GV1_PageIndexChanging" >
 <Columns>
 <asp:BoundField DataField="RULEID" HeaderText="Rule ID" SortExpression="RULEID" />
 <asp:BoundField DataField="RULENAME" HeaderText="Rule Name" SortExpression="RULENAME" />
 <asp:BoundField DataField="RULEDESC" HeaderText="Rule Description" SortExpression="RULEDESC" />
 <asp:BoundField DataField="" HeaderText="Policy Section" SortExpression="" Visible="false" />
 <asp:BoundField DataField="TABLENAME" HeaderText="Table" SortExpression="TABLENAME" />
 <asp:BoundField DataField="FIELDNAME1" HeaderText="Fields" SortExpression="FIELDNAME1" />
 <asp:CommandField ShowSelectButton="True"  SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 

 </Triggers>
 </asp:UpdatePanel> 
 
 
 </td>
 </tr>
 </table>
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </form>
</body>
</html>
