<%@ Page Language="C#" AutoEventWireup="true" CodeFile="entityMemberDistrict.aspx.cs" Inherits="LabSync_entityMemberDistrict" ValidateRequest="false" EnableEventValidation="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> Entity Based Member District Master database </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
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
 
 function ValidateFields()
 {
     if(document.getElementById('<%=ddlEntity.ClientID%>').value=="0")
     {
     alert("Please Select Entity");
     document.getElementById("<%=ddlEntity.ClientID%>").focus();
     return false;
     }  
     if(document.getElementById('<%=TxtDistrict.ClientID%>').value.length<3)
     {
     alert("Please Enter District");
     document.getElementById("<%=TxtDistrict.ClientID%>").focus();
     return false;
     } 
 
     if(isSpclChar(document.getElementById("<%=TxtDistrict.ClientID%>").value)==false)
     {
     alert ("Please Enter a Valid District");
     document.getElementById("<%=TxtDistrict.ClientID%>").focus();
     return false;
     }
     if ( document.getElementById('<%=TxtDistrict.ClientID%>').value.length > 0) {
     return chkSpecialCharsByCntrl(document.getElementById("<%=TxtDistrict.ClientID%>").value, "District");
    }
     return true;
 }
 
 function ResetFields()
 {
 document.getElementById("<%=TxtDistrict.ClientID%>").value="";
 }
 
function isSpclChar(input)
  {
    var iChars = "!@#$%^&*()+=[]\\\';/{}|\":<>?";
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
 <table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td> 
 <div style="width:100%;" class="headerContent"> Entity Based Member District Database Management
 </div>
 <asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="150px">Entity<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="ddlEntity" runat="server" CssClass="content" >
 </asp:DropDownList>
 <br /> 
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="150px">District<sup>*</sup></asp:Label> :
 <asp:TextBox ID="TxtDistrict" runat="server" MaxLength="50"></asp:TextBox>
 <br />
<asp:Button id="BtnSave" runat="server" CssClass="formbutton" Text="Add New District"  OnClick="BtnSave_Click" OnClientClick="return ValidateFields();"></asp:Button>
 <br /> 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
     <br />
 <asp:GridView CssClass="content" ID="GridView1" runat="server" AutoGenerateColumns="False" 
 AllowPaging="True" PageSize="50" AllowSorting="True" RowHeaderColumn="HOSPITAL" Width="100%" OnPageIndexChanging="GV_PageIndexChanging" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowDataBound="GV_OnRowDataBound">
 <Columns>
 <asp:BoundField DataField="entityname" HeaderText="Entity Name" />
 <asp:BoundField DataField="entitycode" HeaderText="Entity Code" />
 <asp:BoundField DataField="District" HeaderText="District" />
 <asp:CommandField ShowSelectButton="True" SelectText="Delete" /> 
 </Columns>
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSave" />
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
