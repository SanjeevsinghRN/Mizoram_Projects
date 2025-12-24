<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PenaltyMaster.aspx.cs" Inherits="Payer_PenaltyMaster" EnableSessionState="ReadOnly" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Penalty  Management </title>
<style type="text/css">
    .hiddencol
    {
        display:none;
    }

</style>

<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=150; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
</script>


<script type="text/javascript" language="javascript">
function FormFieldValidate()
{



if(document.getElementById('<%=TxtDelayStart.ClientID%>').value.length< 1)
{
 alert('Please Enter Claim Submit Delay Start Range in Days !!');
 document.getElementById("<%=TxtDelayStart.ClientID%>").focus();
 return false;
}
if(document.getElementById('<%=TxtDelayEnd.ClientID%>').value.length< 1)
{
 alert('Please Enter Claim Submit Delay End Range in Days !!');
 document.getElementById("<%=TxtDelayEnd.ClientID%>").focus();
 return false;
}
else
{
var start = parseFloat(document.getElementById('<%=TxtDelayStart.ClientID%>').value)
var end = parseFloat(document.getElementById('<%=TxtDelayEnd.ClientID%>').value)
if(start > end)
{
 alert('Delay End Range Should be More Than Start Range !!');
 document.getElementById("<%=TxtDelayEnd.ClientID%>").focus();
  return false;
}

}

if(document.getElementById('<%=TxtPenalty.ClientID%>').value.length< 1)
{
 alert('Please Enter Penalty Percentage !!');
 document.getElementById("<%=TxtPenalty.ClientID%>").focus();
  return false;
}
else
{
var no = parseFloat(document.getElementById('<%=TxtPenalty.ClientID%>').value)
if(no > parseFloat(100))
{
 alert('Please Enter Penalty Percentage Less Than 100 !!');
 document.getElementById("<%=TxtPenalty.ClientID%>").focus();
  return false;
}
else 
{
var str = no;
    var re = /^[-]?\d*\.?\d*$/;
    str = str.toString();
    if (!str.match(re)) {
        alert("Enter only numbers into the field.");
        return false;
    }
    else
    {
    return true;
    }
}

}

document.getElementById('<%=BtnSaveUpdate.ClientID%>').style.visibility='hidden';
setTimeout("document.getElementById('<%=BtnSaveUpdate.ClientID%>').style.visibility='visible';",20000);
return true;
} 

 function NumValidate(eventRef)
{
 var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
 var returnValue = false;
 if((keyCode >= 48 && keyCode <= 57)||(keyCode == 8))
 returnValue = true;
 if ( navigator.appName.indexOf('Microsoft') != -1 )
 window.event.returnValue = returnValue;
 return returnValue;
}
 
function FloatValidate(eventRef)
{
if(event.keyCode < 46 || event.keyCode > 57 || event.keyCode == 47 ) {
  event.returnValue = false;
 }
}



</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%" >
<tr> <td style="height:500px; vertical-align:top"> 
<div style="width:100%; " class="headerContent">Claim Submit Delay related Penalty  Management  
</div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<table style="width:100%" class="content">
<tr class="headerContent">
 <td style="width:30%"> Policy Product</td>
  <td style="width:40%">Claim Submit Delay Range (Days)<sup>*</sup></td>
 <td style="width:30%"> Penalty (%)<sup>*</sup></td>
 </tr>
 <tr>
 <td><asp:DropDownList ID="DdlPolicy" runat="server" CssClass="content" Width="98%" ></asp:DropDownList></td>
 <td>  
 <asp:TextBox ID="TxtDelayStart" runat="server" MaxLength="3" Width="47%"></asp:TextBox> - 
 <asp:TextBox ID="TxtDelayEnd" runat="server" MaxLength="3" Width="47%"></asp:TextBox>
 </td>
 
 <td><asp:TextBox ID="TxtPenalty" runat="server" MaxLength="5" Width="98%"></asp:TextBox></td>
 
 </tr>
 
 <tr>
 <td colspan="3" style="height:150px" valign="top">
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbuttonb"  Width="120px" OnClientClick="return FormFieldValidate();" OnClick="BtnSaveUpdate_Click" /> &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbuttonb"  Width="120px" OnClick="BtnClear_Click" />

<br />
<br />

 <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="GridPenalty" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" AllowPaging="true" PageSize="10" OnPageIndexChanging="GridPenalty_OnPageIndexChanging" OnSorting="GridPenalty_Sorting" OnRowCommand="GridPenalty_OnRowCommand"
 HorizontalAlign="Left" OnSelectedIndexChanged="GridPenalty_OnSelectedIndexChanged" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" DataKeyNames="POLICYID" OnRowDataBound="GridPenalty_OnRowDataBound"  >
 <Columns> 
 <asp:BoundField DataField="POLICYID"   HeaderText="Policy ID" Visible="false" SortExpression="" />
 <asp:BoundField DataField="POLICYNAME" HeaderText="Policy Product" SortExpression="POLICYNAME" />
 <asp:BoundField DataField="DELAYSTARTRANGE" HeaderText="Delay Range (Days): Start" SortExpression="DELAYSTARTRANGE" />
 <asp:BoundField DataField="DELAYENDRANGE" HeaderText="End Range" SortExpression="DELAYENDRANGE" />
 <asp:BoundField DataField="PENALTY" HeaderText="Penalty %" SortExpression="PENALTY" />
 <asp:BoundField DataField="UPDATEDBY" HeaderText="Updated By" SortExpression="UPDATEDBY" />
 <asp:BoundField DataField="UPDATEDTIME" HeaderText="Update Time " SortExpression="UPDATEDTIME" />
 <asp:CommandField ShowSelectButton="True"  SelectText="Update" />
 <asp:ButtonField CommandName="Remove" Text="Delete" ButtonType="Link"  />
 
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
</table>

 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
 <asp:asyncPostBackTrigger ControlID="GridPenalty" /> 
 </Triggers>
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
</td></tr></table>
    </form>
</body>
</html>
