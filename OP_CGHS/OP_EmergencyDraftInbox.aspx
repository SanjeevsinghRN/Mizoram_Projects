<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_EmergencyDraftInbox.aspx.cs" Inherits="OP_CGHS_OP_EmergencyDraftInbox" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hConnect: Claims  Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 var gridView = $get('<%= this.GridDraft.ClientID %>'); 
 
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
 var gridViewId = '<%=GridDraft.ClientID%>';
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
 alert("This Claim  is Already Canceled");
 return false;
 } 
 
 switch(btn_name)
 { 
 case "cancel": 
 message="Are You Sure to Cancel "+cus_name+"'s Draft";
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
 alert("Please Select a Draft");
 return false;
 } 
}

function Validatesearch()
{
    if (document.getElementById("<%=Textsearch.ClientID%>").value.length < 3) {
        alert("Please enter search input with minimum 3 characters");
        document.getElementById("<%=Textsearch.ClientID%>").focus();
        return false;
    }
    if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search Input")) {
            return false;
        }
    }
 return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
}

function validateCancel()
{
    if (document.getElementById('<%=TxtCancelremarks.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCancelremarks.ClientID%>").value, "Cancellation Remarks")) {
            return false;
        }
    }
if(document.getElementById("<%=TxtCancelremarks.ClientID%>").value.length<3)
{
alert("Please Enter Cancellation Remarks");
document.getElementById("<%=TxtCancelremarks.ClientID%>").focus();
return false;
}
else
{
return true;
}
}
 </script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch" autocomplete="off" >
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center"  onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
  <table style="width:100%">
  <tr>
  <td> 
 <div style="width:100%;" class="headerContent">Emergency PreAuth Drafts</div>
  <br />
  <asp:TextBox ID="Textsearch" runat="server" Width="300px"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClick="Btnsearch_Click" OnClientClick="return Validatesearch();"/>
 <br />
 <br />
 <br />
  
 <asp:DropDownList ID="DDLtpaZone" runat="server" Width="120px" CssClass="content" AutoPostBack="True" Visible="false" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged">
 </asp:DropDownList>&nbsp;
 <asp:DropDownList ID="ddltpa" runat="server" Width="120px" CssClass="content" OnSelectedIndexChanged="DDLentity_SelectedIndexChanged" AutoPostBack="True">
 </asp:DropDownList>&nbsp;
 <asp:Button ID="BtnEditDraft" runat="server" Text="Edit Draft" CssClass="formbutton" Width="125px"  OnClientClick="return AppmtSelectedOrNot();" OnClick="BtnEditDraft_Click"/>&nbsp; 
 <asp:Button ID="BtnCancel" runat="server" Text="Cancel Draft" CssClass="formbutton" Width="105px" OnClientClick="return Confirmation('cancel');" />&nbsp; 
 <asp:Button ID="BtnProcessed" runat="server" Text="Processed" CssClass="formbutton" Width="105px" OnClick="BtnProcessed_Click" />&nbsp;
 <asp:Button ID="BtnUnProcessed" runat="server" Text="UnProcessed" CssClass="formbutton" Width="105px" OnClick="BtnUnProcessed_Click"  />&nbsp; 
  <br />
 <br />

 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GridDraft" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" DataKeyNames="REFNO" OnPageIndexChanging="GridDraft_PageIndexChanging" OnRowDataBound="GridDraft_RowDataBound" OnRowCommand="GridDraft_OnRowCommand">
 <Columns>
  <asp:TemplateField HeaderText="Lock" >
 <ItemTemplate>
 <asp:ImageButton runat="server" ID="ImgLock"/>
 <asp:HyperLink NavigateUrl="" id="HlinkBlock" runat="server" ForeColor="red"  Visible="false" Target="_blank" ></asp:HyperLink>
 <asp:Button id="lnkUnLock" text="UnLock" runat="server"   Visible="false" CommandName="UnLock"  CssClass="formbutton" Width="55px"></asp:Button> 
 </ItemTemplate>
 <ItemStyle HorizontalAlign="Center" />
 <HeaderStyle HorizontalAlign="Center" />
 </asp:TemplateField>
 <asp:TemplateField HeaderText="Select">
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
 </ItemTemplate>
 <HeaderTemplate>
 </HeaderTemplate>
 <ItemStyle HorizontalAlign="Center"  />
 <HeaderStyle Width="20px" />
 </asp:TemplateField>
 <asp:HyperLinkField DataTextField="REFNO" HeaderText="Ref ID" DataNavigateUrlFields="REFNO,CURRENT_STATUS"
 DataNavigateUrlFormatString="OP_Emergency_PreauthDraft.aspx?refno={0}&DraftStatus={1}"  SortExpression="refno" />
 <asp:BoundField DataField="PATIENT_NAME" HeaderText="Patient" SortExpression="PATIENT_NAME" />
 <asp:BoundField DataField="hosp_name" HeaderText="Hospital Name" SortExpression="hosp_name" />
 <asp:BoundField DataField="PAYER_ZONE" HeaderText="Zone" SortExpression="PAYER_ZONE" />
 <asp:BoundField DataField="pr_tpaid" HeaderText="Payer Member ID" SortExpression="pr_tpaid"/>
 <asp:BoundField DataField="CURRENT_STATUS" HeaderText="Status" SortExpression="CURRENT_STATUS">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="SUBMIT_DATE1" HeaderText="Submit Time" SortExpression="SUBMIT_DATE"/>
  <asp:BoundField DataField="CREATED_BY" HeaderText="Submitted By" />
 <asp:BoundField DataField="PROCESSED_TIME1" HeaderText="Process Time" SortExpression="PROCESSED_TIME"/>
 <asp:BoundField DataField="PROCESSED_BY" HeaderText="Processed By" />
  <asp:BoundField DataField="CANCEL_REMARKS" HeaderText="Cancelled Remark" />
  
 <asp:HyperLinkField Text="AudiTrial" DataNavigateUrlFields="refno"
 DataNavigateUrlFormatString="../OP_CGHS/OP_EmergencyPreauthAuditrial.aspx?refno={0}"
 HeaderText="AudiTrial" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
 </asp:GridView>
 
  <asp:Panel ID="PanelCancel" runat="server" Style="display: none" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="Panel4" runat="server" CssClass="headerContent">
 Are You Sure to Cancel <asp:Label id="LblCusName" runat="server" ></asp:Label>'s Claim? 
 </asp:Panel> 
 Please Enter Cancellation Remarks: <br /><asp:TextBox ID="TxtCancelremarks" runat="server" Width="90%" MaxLength="500"></asp:TextBox>
 </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnCancelYes" runat="server" Text="OK" Width="80" CssClass="formbutton" OnClientClick="return validateCancel();" OnClick="BtnCancelYes_Click"/>&nbsp;&nbsp;
 <asp:Button ID="BtnCancelNo" runat="server" Width="80" Text="Cancel" CssClass="formbutton"/> 
 <input type="hidden" id="HidTarget" runat="server" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="HidTarget" BehaviorID="MPE2" 
 PopupControlID="PanelCancel" 
 CancelControlID="BtnCancelNo" PopupDragHandleControlID="Panel4" />
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
 <asp:asyncPostBackTrigger ControlID="BtnCancelYes" />
 <asp:asyncPostBackTrigger ControlID="BtnProcessed" />
 <asp:asyncPostBackTrigger ControlID="BtnUnProcessed" />
 <asp:asyncPostBackTrigger ControlID="DDLtpaZone" />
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
