<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TaDraftInbox.aspx.cs" Inherits="CGHS_TaDraftInbox" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hConnect: Claims  Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">
     function onUpdating() {
         var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
     var gridView = $get('<%= this.GridDraft.ClientID %>');

     pnlPopup.style.display = '';
     var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
     var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);

     var x = gridViewBounds.x;
     var y = gridViewBounds.y + 50;
     Sys.UI.DomElement.setLocation(pnlPopup, x, y);
 }

 function onUpdated() {

     var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');

     pnlPopup.style.display = 'none';
 }

 function validate_checkbox(rdo) {
     all = document.getElementsByTagName("input");
     count = 0;

     for (i = 0; i < all.length; i++) {
         if (all[i].type == "checkbox") {

             if (all[i].checked == true) {
                 count++;
             }
         }
     }

     if (count > 1) {
         for (i = 0; i < all.length; i++) {
             if (all[i].type == "checkbox") {
                 all[i].checked = false;
             }
         }
     }
     if (count != 0) {
         rdo.checked = true;
     }

 }
 var rowindex = 0;

 function Confirmation(btn_name) {
     if (AppmtSelectedOrNot()) {
         var gridViewId = '<%=GridDraft.ClientID%>';
     var gridViewCtl = document.getElementById(gridViewId);
     var cus_name = gridViewCtl.rows[rowindex].cells[2].innerHTML;
     var sched_status;
     var iscancel = false;
     if (document.getElementById("<%=DDLtpaZone.ClientID%>")) {
     sched_status = gridViewCtl.rows[rowindex].cells[9].innerHTML;
     iscancel = false;
 }
 else {
     sched_status = gridViewCtl.rows[rowindex].cells[10].innerHTML;
     iscancel = true;
 }
 if (sched_status == "CANCELLED") {
     alert("This Claim  is Already Canceled.");
     return false;
 }

 switch (btn_name) {
     case "cancel":
         message = "Are You Sure to Cancel " + cus_name + "'s Draft.";
         break;
 }

 if (btn_name == "cancel") {
     var freeze_refno = gridViewCtl.rows[rowindex].cells[2].getElementsByTagName("a")[0].innerHTML;

     if (freeze_refno.length > 0) {
         var freeze_setting = '<%=ViewState["freeze_cases"]%>';

        var freeze = freeze_setting.split(',');
        for (var i = 0; i < freeze.length; i++) {
            var s = freeze[i];
            if (freeze_refno.startsWith(s)) {
                document.getElementById("<%=BtnCancelYes.ClientID%>").style.visibility = "hidden";
                    break;
                }
            }
        }
    }

    if (btn_name == "cancel") {
        document.getElementById("<%=TxtCancelremarks.ClientID%>").value = "";
     document.getElementById("<%=LblCusName.ClientID%>").innerHTML = cus_name;

     $find('MPE2').show();
     return false;
 }
 else {
     if (confirm(message)) {
         return true;
     }
     else {
         return false;
     }
 }
}
else {
    return false;
}

}

function AppmtSelectedOrNot() {
    all = document.getElementsByTagName("input");
    flag = false;
    count = 0;
    for (i = 0; i < all.length; i++) {
        if (all[i].type == "checkbox") {
            count++;
            if (all[i].checked == true) {
                flag = true;
                break;
            }
        }
    }
    if (flag) {
        rowindex = count;
        return true;
    }
    else {
        alert("Please Select a Draft.");
        return false;
    }
}

function Validatesearch() {
    var IsValid = false;
    if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
             IsValid = true;
         }
         if (document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
             IsValid = true;
         }
         if (document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
             IsValid = true;
         }

         if (document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
             IsValid = true;
         }
         if (document.getElementById('<%=ddltpa.ClientID%>').value != '  All ') {
             IsValid = true;
         }

         if (!IsValid) {
             alert("Please Enter correct value for search");
         }

         if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0 && document.getElementById('<%=txtUrnNo.ClientID %>').value.length != 22) {
             alert("Please Enter URN (22 digit)");
             IsValid = false;
         }

         if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0) {
             IsValid = isNumeric(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
         }

         if (IsValid && document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRefNo.ClientID%>").value, "RefNo");
         }
         if (IsValid && document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Name");
         }
         if (IsValid && document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
         }
         if (IsValid && document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCardNo.ClientID%>").value, "Card No");
         }

         return IsValid;
     }

     function validateCancel() {
         if (document.getElementById('<%=TxtCancelremarks.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCancelremarks.ClientID%>").value, "Cancellation Remarks")) {
            return false;
        }
    }
    if (document.getElementById("<%=TxtCancelremarks.ClientID%>").value.length < 3) {
        alert("Please Enter Cancellation Remarks.");
        document.getElementById("<%=TxtCancelremarks.ClientID%>").focus();
return false;
}
else {
    return true;
}
}
 </script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch" autocomplete="off">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <asp:Timer runat="server" id="UpdateTimer" interval="120000" ontick="UpdateTimer_Tick" />

 <div style="width:100%;"  onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
  <table style="width:100%;">
      <tr>
          <td colspan="4">
               <div style="width:100%;" class="headerContent">PreAuth Drafts Management</div>
          </td>
      </tr>
    <tr>
    <td style="width:25%;" class="contentbold"><asp:Label ID="Label3" runat="server" >Ref No.</asp:Label></td>
    <td style="width:25%;"><input id="txtRefNo" type="text" runat="server" style="width:98%" maxlength="30" /></td>
    <td style=" width:25%;" class="contentbold"><asp:Label ID="LblSearchH" runat="server" >Name</asp:Label></td>
    <td style="width:25%;"><input id="txtname" type="text" runat="server" style="width:98%" maxlength="30" /></td>
    </tr>

    <tr>
    <td style=" width:25%;" class="contentbold"><asp:Label ID="Label1" runat="server" >TA URN No.</asp:Label></td>
    <td style="width:25%;"><input id="txtUrnNo" type="text" runat="server" style="width:98%" maxlength="22" /></td>
    <td style="width:25%;" class="contentbold"><asp:Label ID="Label2" runat="server" >Card No.</asp:Label></td>
    <td style="width:25%;"><input id="txtCardNo" type="text" runat="server" style="width:98%" maxlength="30" /></td>
    </tr>

    <tr>
        <td></td>
        <td><asp:TextBox ID="Textsearch" runat="server" Width="300px" Visible="false"></asp:TextBox> </td>
        <td></td>
        <td> <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClick="Btnsearch_Click" OnClientClick="return Validatesearch();"/></td>
    </tr>

    
  <tr style="text-align:center">
  <td colspan="4"> 
     <asp:DropDownList ID="DDLtpaZone" runat="server" Width="120px" CssClass="content" AutoPostBack="True" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged"></asp:DropDownList>&nbsp;
     <asp:DropDownList ID="ddltpa" runat="server" Width="120px" CssClass="content" OnSelectedIndexChanged="DDLentity_SelectedIndexChanged" ></asp:DropDownList>&nbsp;
     <asp:Button ID="BtnEditDraft" runat="server" Text="Edit Draft" CssClass="formbutton" Width="125px"  OnClientClick="return AppmtSelectedOrNot();" OnClick="BtnEditDraft_Click"/>&nbsp; 
     <asp:Button ID="BtnCancel" runat="server" Text="Cancel Draft" CssClass="formbutton" Width="105px" OnClientClick="return Confirmation('cancel');" />&nbsp; 
     <asp:Button ID="BtnProcessed" runat="server" Text="Processed" CssClass="formbutton" Width="105px" OnClick="BtnProcessed_Click" />&nbsp;
     <asp:Button ID="BtnUnProcessed" runat="server" Text="UnProcessed" CssClass="formbutton" Width="105px" OnClick="BtnUnProcessed_Click"  />&nbsp; 
     <asp:UpdatePanel runat="server" id="TimedPanel" updatemode="Conditional" RenderMode="Inline">
      <ContentTemplate>
        <asp:Button ID="BtnEmergency" runat="server" Text="Emergency" CssClass="formbutton" Width="105px" OnClick="BtnEmergency_Click"/>&nbsp; 
      </ContentTemplate>
      <Triggers>
        <asp:AsyncPostBackTrigger controlid="UpdateTimer" eventname="Tick" />
      </Triggers>
     </asp:UpdatePanel> 
  </td>
</tr>

 <tr>
  <td colspan="4"> 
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
 <asp:HyperLinkField DataTextField="REFNO" HeaderText="Ref ID" DataNavigateUrlFields="REFNO,CURRENT_STATUS,IsEmergency"
 DataNavigateUrlFormatString="TAPreAuthReqY.aspx?refno={0}&DraftStatus={1}&IsEmergency={2}"  SortExpression="refno" Target="_blank"  />
 <asp:BoundField DataField="PATIENT_NAME" HeaderText="Patient" SortExpression="PATIENT_NAME" />
 <asp:BoundField DataField="TPANAME" HeaderText="Payer" SortExpression="TPANAME" />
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
 <asp:AsyncPostBackTrigger ControlID="BtnEmergency" />
     <asp:AsyncPostBackTrigger ControlID="UpdateTimer" />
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
