<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Claims.aspx.cs" Inherits="hConnect_Claims" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hConnect: Claims  Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" src="../HISClientValidate.js"> </script>
 <script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 var gridView = $get('<%= this.ClaimsGrid.ClientID %>'); 
 
 pnlPopup.style.display = '';	 
 var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
 var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);
 
 var x=gridViewBounds.x;
 var y=gridViewBounds.y+50; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 
 pnlPopup.style.display = 'none';
 } 
 </script>
 <script language="javascript" type="text/javascript">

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
var rowindex=0;

function Confirmation(btn_name)
{
 if(AppmtSelectedOrNot())
 {
 var gridViewId = '<%=ClaimsGrid.ClientID%>';
 var gridViewCtl = document.getElementById(gridViewId);
 var cus_name =gridViewCtl.rows[rowindex].cells[2].innerHTML;
 var sched_status;
 var iscancel=false;
 if(document.getElementById("<%=DDLtpaZone.ClientID%>"))
 {
    sched_status=gridViewCtl.rows[rowindex].cells[9].innerHTML;
    iscancel=false;
 }
 else
 {
    sched_status=gridViewCtl.rows[rowindex].cells[10].innerHTML;
    iscancel=true;
 } 
 if(sched_status=="CANCELLED")
 {
 alert("This Claim  is Already Canceled!!");
 return false;
 } 
 
 switch(btn_name)
 { 
 case "cancel":
 if(sched_status=="APPROVED")
 {
 alert("This Claim  is Approved... You Cannot Cancel!!");
 return false;
 } 
 if(sched_status=="DENIED")
 {
 alert("This Claim  status is Denied... You Cannot Cancel!!");
 return false;
 } 
 if((sched_status=="NEED MORE INFO")&&(!iscancel))
 {
 alert("This Claim  status is Need More Info... You Cannot Cancel!!");
 return false;
 } 
 message="Are You Sure to Cancel "+cus_name+"'s Claim !!";
 break; 
 }
 
 if(btn_name=="cancel")
 { 
 document.getElementById("<%=TxtCancelremarks.ClientID%>").value="";
 document.getElementById("<%=LblCusName.ClientID%>").innerHTML=cus_name;
 
 $find('MPE2').show(); 
 return false;
 } 
 else
 {
 if(confirm(message))
 {
 return true; 
 }
 else
 {
 return false;
 }
 } 
 }
 else
 { 
 return false;
 }
 
}

function AppmtSelectedOrNot()
{
 all=document.getElementsByTagName("input");
 flag=false;
 count=0;
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 { 
 count++;
 if(all[i].checked==true)
 { 
 flag=true;
 break;
 }
 }
 } 
 if(flag)
 {
 rowindex=count;
 return true;
 }
 else
 {
 alert("Please Select a Claim !!");
 return false;
 } 
}

function Validatesearch()
{
if(document.getElementById("<%=Textsearch.ClientID%>").value.length<3)
{
    alert("Please Enter Atleast 3 Characters to Start Search !!"); 
    document.getElementById("<%=Textsearch.ClientID%>").focus();
    return false;
}
}


 </script>
</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center"  onmouseover="parent.resizeCaller();">
  <table style="width:100%">
  <tr>
  <td> 
 <div style="width:100%;" class="headerContent">Claim  Re-Imbursement Management </div>
  <br />
  <asp:TextBox ID="Textsearch" runat="server" Width="300px"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClick="Btnsearch_Click" OnClientClick="return Validatesearch();"/>
 <br />
 <br />
 <br />
 <asp:DropDownList ID="DDLtpaZone" runat="server" Width="110px" CssClass="content" AutoPostBack="True" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged">
 </asp:DropDownList>&nbsp;
 <asp:Button ID="BtnNewClaimIP" runat="server" Text="New Claim (IP)" CssClass="formbutton" Width="105px" OnClick="BtnNewClaimIP_Click"  />&nbsp;
 <asp:Button ID="BtnNewClaimOP" runat="server" Text="New Claim (OP)" CssClass="formbutton" Width="105px" OnClick="BtnNewClaimOP_Click"  />&nbsp;
 <asp:Button ID="BtnFollow" runat="server" Text="FollowUp Claim" CssClass="formbutton" Width="105px"  OnClientClick="return AppmtSelectedOrNot();" OnClick="BtnFollow_Click"/>&nbsp; 
 <asp:Button ID="BtnEditClaim" runat="server"  CssClass="formbutton" Width="125px"  OnClientClick="return AppmtSelectedOrNot();" OnClick="BtnEditClaim_Click"/>&nbsp; 
 <asp:Button ID="BtnCancel" runat="server" Text="Cancel Claim" CssClass="formbutton" Width="105px" OnClientClick="return Confirmation('cancel');" OnClick="BtnCancel_Click"/>&nbsp; 
 <asp:Button ID="BtnProcessed" runat="server" Text="Processed" CssClass="formbutton" Width="105px" OnClick="BtnProcessed_Click" />&nbsp;
 <asp:Button ID="BtnUnProcessed" runat="server" Text="UnProcessed" CssClass="formbutton" Width="105px" OnClick="BtnUnProcessed_Click"  />&nbsp; 
 <asp:Button ID="BtnIP" runat="server" Text="IP Claims" CssClass="formbutton" Width="105px" OnClick="BtnIP_Click" /> 
 <asp:Button ID="BtnOP" runat="server" Text="OP Claims" CssClass="formbutton" Width="105px" OnClick="BtnOP_Click" /> 
 <asp:Button ID="BtnClaimCredit" runat="server" Text="Buy Claim Credit" CssClass="formbutton" Width="105px"  Visible="false" OnClick="BtnClaimCredit_Click" />
 <br />
 <br />

 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="ClaimsGrid" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="25" OnPageIndexChanging="ClaimsGrid_PageIndexChanging" DataKeyNames="PR_MOBILE">
 <Columns>
 <asp:TemplateField HeaderText="Select">
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
 </ItemTemplate>
 <HeaderTemplate>
 </HeaderTemplate>
 <ItemStyle HorizontalAlign="Center"  />
 <HeaderStyle Width="20px" />
 </asp:TemplateField>
 <asp:BoundField DataField="refno" HeaderText="Ref Id" SortExpression="refno" />
 <asp:BoundField DataField="pr_name" HeaderText="Patient" SortExpression="pr_name" />
 <asp:BoundField DataField="hospname" HeaderText="Hospital" SortExpression="hospname" />
 <asp:BoundField DataField="pr_tpa" HeaderText="Payer" SortExpression="pr_tpa" />
 <asp:BoundField DataField="tpazone" HeaderText="Zone" SortExpression="tpazone" />
 <asp:BoundField DataField="PR_TPAID" HeaderText="Patient Payer Id" SortExpression="PR_TPAID"/>
 <asp:BoundField DataField="CLAIMTYPE" HeaderText="Claim Type" SortExpression="CLAIMTYPE" />
 <asp:BoundField DataField="TREATMENTCOST" HeaderText="Bill Amt." SortExpression="TREATMENTCOST"/>
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App. Amt." SortExpression="TOTALAPPAMOUNT" />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Status" SortExpression="CLAIMSTATUS">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="REQTIME" HeaderText="Submit Time" SortExpression="DATEORDER1"/>
 <asp:BoundField DataField="AUTHORIZEDTIME" HeaderText="Process Time" SortExpression="DATEORDER2"/>
 <asp:BoundField DataField="APPROVEDBY" HeaderText="Processed By" />
<asp:BoundField DataField="VREMARKS" HeaderText="Validation"  SortExpression="VREMARKS" >
 <ItemStyle ForeColor="DarkGreen" />
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
 <asp:asyncPostBackTrigger ControlID="BtnCancel" />
 <asp:asyncPostBackTrigger ControlID="BtnProcessed" />
 <asp:asyncPostBackTrigger ControlID="BtnUnProcessed" />
 <asp:asyncPostBackTrigger ControlID="BtnIP" /> 
 <asp:asyncPostBackTrigger ControlID="BtnOP" /> 
 <asp:asyncPostBackTrigger ControlID="DDLtpaZone" />
 </Triggers>
 </asp:UpdatePanel>  
  
 <asp:Panel ID="PanelCancel" runat="server" Style="display: none" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="Panel4" runat="server" CssClass="headerContent">
 Are You Sure to Cancel <label id="LblCusName" runat="server" ></label> 's Claim? 
 </asp:Panel> 
 Please Enter Cancellation Remarks: <br /><asp:TextBox ID="TxtCancelremarks" runat="server" Width="90%" MaxLength="500"></asp:TextBox>
 </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnCancelYes" runat="server" Text="OK" Width="80" CssClass="formbutton" OnClick="BtnCancelYes_Click"/>&nbsp;&nbsp;
 <asp:Button ID="BtnCancelNo" runat="server" Width="80" Text="Cancel" CssClass="formbutton"/> 
 <input type="hidden" id="HidTarget" runat="server" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="HidTarget" BehaviorID="MPE2" 
 PopupControlID="PanelCancel" 
 CancelControlID="BtnCancelNo" PopupDragHandleControlID="Panel4" /> 
 
 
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
</td>
  </tr>
  </table>
    </div>
  <br />
  <br />
    </form>
</body>
</html>
