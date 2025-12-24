<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_ClaimsDataUpdate.aspx.cs" Inherits="LabSync_OP_ClaimsDataUpdate" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Preauth/Claims File Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = '';	  
 var x=400;
 var y=50; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 } 
 
function Validatesearch(type)
{
if((document.getElementById('<%=Textsearch.ClientID%>').value.length<3)||(document.getElementById('<%=Textsearch.ClientID%>').value=="Enter Ref No."))
 {
  alert("Please Enter a Valid Ref No");
  document.getElementById('<%=Textsearch.ClientID%>').focus();
  return false;
 } 
 else
 {
  if(validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"))==false)
  { 
  return false;
  }
  else
  {
  if(confirm("Are You Sure to Remove "+type+" Details?"))
    {
    return true;
    }
    else
    {
    return false;
    }    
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
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="BtnApprover" defaultfocus="Textsearch" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <table style="width:100%">
 <tr>
 <td> 
  
 <div style="width:100%; text-align:center" class="headerContent">Claims Process Data Reset &nbsp;
 <a href="OP_ClaimsBillAmountUpdate.aspx" id="a_newbranch" class="formbutton"> &nbsp; Claims Bill Update &nbsp; </a> 
 &nbsp; <a href="OP_PreAuthMemberDataUpdate.aspx" id="a1" runat="server" class="formbutton" style="display:none"> &nbsp; Member Data Update &nbsp; </a>
 &nbsp; <a href="../LabSync/PreAuthClaimsFileUpdate.aspx?DC=DC" id="a3" class="formbutton"> &nbsp; Preauth/Claims File &nbsp; </a>
 &nbsp; <a href="OP_TrailClaimsDataReset.aspx" id="a2" class="formbutton"> &nbsp; Audit Trail &nbsp; </a>
  &nbsp; 
  </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50" ToolTip="Enter Ref ID"></asp:TextBox> <br /> <br />
 <asp:Button ID="BtnApprover" runat="server" Text="Reset Approver" CssClass="formbutton" Width="120px" OnClientClick="return Validatesearch('Approver');" OnClick="BtnApprover_Click"  />
 <asp:Button ID="BtnCMO" runat="server" Text="Reset CMO" CssClass="formbutton" Width="120px" OnClientClick="return Validatesearch('CMO');" OnClick="BtnCMO_Click" Visible="false" />
<asp:Button ID="BtnHead" runat="server" Text="Reset Claims Head" CssClass="formbutton" Width="120px" OnClientClick="return Validatesearch('Claims Head');" OnClick="BtnHead_Click" Visible="false" />
<asp:Button ID="BtnValidator" runat="server" Text="Reset Validator" CssClass="formbutton" Width="120px" OnClientClick="return Validatesearch('Validator');" OnClick="BtnValidator_Click"  />
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="Textsearch" WatermarkText="Enter Ref No." WatermarkCssClass="watermarked" />
 <br />
 <br />
 <br />
 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnApprover" /> 
  <asp:asyncPostBackTrigger ControlID="BtnCMO" /> 
  <asp:asyncPostBackTrigger ControlID="BtnHead" /> 
  <asp:asyncPostBackTrigger ControlID="BtnValidator" /> 
 </Triggers>
 </asp:UpdatePanel> 
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
 </td>
 </tr>
 </table>
 
 </div>
 </form>
</body>
</html>
