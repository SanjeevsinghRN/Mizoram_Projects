<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageExpenditureAff.aspx.cs"  Inherits="LabSync_ManageExpenditureAff" EnableSessionState="ReadOnly" EnableEventValidation="false" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Expenditure Affilation </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.GridAff.ClientID %>'); 
 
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
function SelectAllCheckboxes(spanChk){
 
 var oItem = spanChk.children;
 var theBox= (spanChk.type=="checkbox") ? 
 spanChk : spanChk.children.item[0];
 xState=theBox.checked;
 elm=theBox.form.elements;

 for(i=0;i<elm.length;i++)
 if(elm[i].type=="checkbox" && 
 elm[i].id!=theBox.id)
 {
 
 if(elm[i].checked!=xState)
 elm[i].click();
 
 }
 }
 
 function ValidateFields()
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
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
 <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 
 <table style="width:100%;" onmouseover="parent.resizeCaller();" >
 <tr>
 <td  style="width:100%; text-align:center" > 
 <div   style="width:100%;" class="headerContent">Expenditure Affiliation Management </div>
 <%--<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
 <ContentTemplate>--%>
       <br />
      
 <span class="contentbold">User ID : </span> 
     &nbsp;
     <asp:TextBox ID="Textsearch" runat="server" MaxLength="50" Width="300px"></asp:TextBox>
     &nbsp;&nbsp;&nbsp;&nbsp;
     <asp:Button ID="Btnsearch" runat="server" CssClass="formbutton" OnClick="Btnsearch_Click" OnClientClick="return ValidateFields();" Text="Search" />
      
<%-- </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="Textsearch" />
 </Triggers>
 </asp:UpdatePanel>--%>
  &nbsp;&nbsp;
     <asp:Button ID="BtnReset" runat="server" CssClass="formbutton"  Text="Reset" OnClick="BtnReset_Click" />
  <br />
     <br />
     </td>
      </tr>
   <tr>
      <td> 
<%-- <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate>  --%>
 <asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left"  DataKeyNames="available" OnRowDataBound="GridAff_OnRowDataBound"  >
 <Columns>
 <asp:TemplateField>
 <HeaderTemplate>
 <input id="chkAll" runat="server" enableviewstate="true" onclick="javascript:SelectAllCheckboxes(this);"
 type="checkbox" />
 </HeaderTemplate>
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server" EnableViewState="true" />
 </ItemTemplate>
 <HeaderStyle  Width="35px" />
 </asp:TemplateField>
 <asp:BoundField DataField="name" HeaderText="District">
 </asp:BoundField>
 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 
 <%--</contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="Textsearch" /> 
 </Triggers>
 </asp:UpdatePanel> --%>
 <br />
 </td>
 </tr>
<tr>
 <td> 
<%--  <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>--%> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<%-- </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="Updatebtn" />
<asp:AsyncPostBackTrigger ControlID="Textsearch" />
 </Triggers>
 </asp:UpdatePanel> --%>
 <br />
 <asp:Button ID="Updatebtn" runat="server" Text="Update" Visible="false"  Width="120px" CssClass="formbutton" OnClientClick="return  ValidateFields();" OnClick="Updatebtn_Click"/>
 <br /> 
<%-- <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
 </ajaxToolkit:UpdatePanelAnimationExtender> --%>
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
 </form>
</body>
</html>
