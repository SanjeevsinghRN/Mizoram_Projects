<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_ClaimsBillAmountUpdate.aspx.cs" Inherits="LabSync_OP_ClaimsDataUpdate" ValidateRequest="false" %>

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
 
function ValidateSearch()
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
 } 
}
function ValidateBillAmt()
{
var billamt=document.getElementById('<%=TxtNewBillamt.ClientID%>').value;
if(billamt.length<1)
 {
  alert("Please Enter New Bill Amount. !!");
  document.getElementById('<%=TxtNewBillamt.ClientID%>').focus();
  return false;
 }
 else
 {
   if(parseInt(billamt,10)<10)
   {
   alert("Bill Amount should be > 10 !!");
   document.getElementById('<%=TxtNewBillamt.ClientID%>').focus();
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
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
  <div style="width:100%;" class="headerContent">Claim Bill Amount Data Management  
 </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return ValidateSearch();" OnClick="Btnsearch_Click"/>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="Textsearch" WatermarkText="Enter Ref No." WatermarkCssClass="watermarked" />
 <br />
 <br />
 <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <table width="100%" style="text-align:left" class="content" id="Tab_MemData" visible="false" runat="server">

 <tr class="headerContent">
 <td  style="width:20%" >
Ref No
</td>
<td  style="width:20%" >
Patient Name</td>
<td  style="width:20%" >
Hospital
</td>
<td  style="width:20%" >
Total Bill Amount</td>
<td  style="width:20%" >
New Bill Amount
</td>
</tr>
<tr>
<td><asp:Label ID="lblrefno" runat="server"  ></asp:Label>
</td>
<td><asp:Label ID="lblpname" runat="server"  ></asp:Label>
</td>
<td >
<asp:Label ID="LblHosp" runat="server"  ></asp:Label>
</td>
<td><asp:Label ID="lblbillamt" runat="server"  ></asp:Label>
</td>
<td ><asp:TextBox ID="TxtNewBillamt" runat="server" MaxLength="12"></asp:TextBox>
</td>
</tr>
 </table>
 <br />
 <asp:Button ID="BtnUpdate" runat="server" Text="Update" CssClass="formbutton" Width="120" Visible="false" OnClientClick="return ValidateBillAmt();" OnClick="BtnUpdate_Click" />
 </ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="Btnsearch" />
</Triggers>
 </asp:UpdatePanel> 
 </div>
 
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
 <div class="header">Searching...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 </form>
</body>
</html>
