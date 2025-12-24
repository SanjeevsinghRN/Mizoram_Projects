<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RoleBasedAccessAuthorization.aspx.cs" Inherits="LabSync_RoleBasedAccessAuthorization" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
  <title>Claims Payment Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>

 <script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
</script>

<script language="javascript" type="text/javascript">
    function FieldValidate() {
        if (document.getElementById("<%=DDLEntitytype.ClientID%>").value == "0") {
            alert("Please Select Entity Type");
            document.getElementById("<%=DDLEntitytype.ClientID%>").focus();
            return false;
        }
        if (document.getElementById("<%=DDLRole.ClientID%>").value == "Select Role") {
            alert("Please Select Role");
            document.getElementById("<%=DDLRole.ClientID%>").focus();
            return false;
        }
        if (document.getElementById("<%=DDLEntityname.ClientID%>").value == "Select Entity Name") {
            alert("Please Select Entity Name");
            document.getElementById("<%=DDLEntityname.ClientID%>").focus();
            return false;
        }

        if (document.getElementById("<%=DdlWebform.ClientID%>").value == "0") {
            alert("Please Select Webform");
            document.getElementById("<%=DdlWebform.ClientID%>").focus();
            return false;
        }
        if (document.getElementById("<%=DdlControlID.ClientID%>").value == "0") {
            alert("Please Select Control ID");
            document.getElementById("<%=DdlControlID.ClientID%>").focus();
            return false;
        }
        return true;
    }
 
 function Clear()
 {
document.getElementById("<%=Lblmsg.ClientID%>").innerHTML="";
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
  <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">  
  <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
  <div style="width:100%" class="gridheader"> Role Based Access and Authorization
  </div>
  
  <table style="width:100%" class="content">
  <tr>
  <td>
  <asp:UpdatePanel id="UpdatePanel2"  runat="server"  UpdateMode="Conditional">
<contenttemplate>
  <table width="100%" id="TabProviderAcc" runat="server">
  <tr class="headerContent2">
 <td style="width:25%">
 Entity Type<sup>*</sup>
 </td>
 <td style="width:25%">
 Role<sup>*</sup>
 </td>
 <td style="width:50%">
 Entity Name<sup>*</sup>
 </td>

 </tr>
 <tr>
 <td>
 <asp:DropDownList ID="DDLEntitytype" runat="server" AutoPostBack="True" CssClass="content" OnSelectedIndexChanged="DDLEntitytype_SelectedIndexChanged" >
 </asp:DropDownList>
 </td>
 <td>
 <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
 <asp:DropDownList ID="DDLRole" runat="server" Width="98%"  CssClass="content" >
 </asp:DropDownList>
  </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DDLEntitytype" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 <td>
 <asp:UpdatePanel ID="UpdatePanel4" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
 <asp:DropDownList ID="DDLEntityname" runat="server" Width="98%"  CssClass="content" >
 </asp:DropDownList>
   </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DDLEntitytype" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 
 </tr>
  <tr class="headerContent2"> 
   <td>WebForm<sup>*</sup> </td>
  <td >Control ID<sup>*</sup></td>
  <td >Authorization<sup>*</sup></td>
 
  </tr>
   <tr>
   <td  >
 <asp:DropDownList ID="DdlWebform" runat="server" Width="98%"  CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlWebform_OnSelectedIndexChanged" >
 </asp:DropDownList>
 </td>
 <td  >
 
 <asp:DropDownList ID="DdlControlID" runat="server" Width="98%"  CssClass="content" >
 </asp:DropDownList>
 </td>
 <td  >
 <asp:DropDownList ID="DdlAuthorization" runat="server" Width="98%"  CssClass="content" >
 <asp:ListItem Value="V">Visible</asp:ListItem>
 <asp:ListItem Value="I">InVisible</asp:ListItem>
 <asp:ListItem Value="D">Disable</asp:ListItem>
 <asp:ListItem Value="R">ReadOnly</asp:ListItem>
 </asp:DropDownList>
 </td>
   </tr>
  
  <tr>
  <td  colspan="3" align="center">
 <asp:Button ID="BtnUpdate" runat="server" Text="Save" Width="100px" CssClass="formbutton" OnClientClick="return FieldValidate();" OnClick="BtnUpdate_OnClick" />
  </td>
  </tr>
  </table>
</contenttemplate>  
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GVAuthorization" />
 </Triggers>
 </asp:UpdatePanel>
  </td>
  </tr>
  <tr>
  <td  style="height:400px; vertical-align:top;">
  
  <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
   <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
 <asp:GridView CssClass="content" ID="GVAuthorization" runat="server" Width="100%" AllowPaging="true" PageSize="20"
  AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
  CaptionAlign="Left" OnSelectedIndexChanged="GVAuthorization_OnSelectedIndexChanged" OnPageIndexChanging="GVAuthorization_OnPageIndexChanging" DataKeyNames="AUTH_ID,FORMID,CONTROLID,ENTITYCODE,ENTITYTYPE" >
  <Columns>  
  <asp:BoundField DataField="ENTITYTYPEDISPLAY" HeaderText="Entity Type" SortExpression="ENTITYTYPEDISPLAY"/>
  <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity " SortExpression="ENTITYNAME"/>
  <asp:BoundField DataField="USERROLE" HeaderText="Role" SortExpression="USERROLE"/>
  <asp:BoundField DataField="FORMNAME" HeaderText="Webform" SortExpression="FORMNAME"/>
  <asp:BoundField DataField="WEBCONTROLID" HeaderText="Control ID" SortExpression="WEBCONTROLID"/>
  <asp:BoundField DataField="AUTH_STATUS" HeaderText="Authorization" SortExpression="AUTH_STATUS"/>
  
  <asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
  </Columns>
  <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"  />
 </asp:GridView>
 </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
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
</td>
</tr>
</table>
</form>
</body>
</html>
