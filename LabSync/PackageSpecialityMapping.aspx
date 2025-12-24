<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PackageSpecialityMapping.aspx.cs" Inherits="LabSync_PackageSpecialityMapping" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Entity Based Package & Speciality Mapping </title>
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
 
 if(document.getElementById('<%=DdlCategory.ClientID%>').value=="0")
 {
     alert("Please Select Speciality  Category");
 document.getElementById("<%=DdlCategory.ClientID%>").focus();
 return false;
 }
 
// if(document.getElementById('<%=DdlSpeciality.ClientID%>').value=="0")
// {
// alert("Please Select Speciality !!");
// document.getElementById("<%=DdlSpeciality.ClientID%>").focus();
// return false;
// } 
 
 }
 
 function ResetFields()
 {
 document.getElementById("<%=DdlSpeciality.ClientID%>").value="0";
 document.getElementById("<%=DdlCategory.ClientID%>").value="0";
 }
 
function MoveToTop()
{
document.getElementById("<%=ddlEntity.ClientID%>").focus();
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
 <form id="form1" runat="server"  autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table style="width:100%" >
 <tr>
 <td style="height:500px;vertical-align:top;"> 
 <div style="width:100%;" class="headerContent"> Entity Based Package, Speciality and Category Mapping Management
 </div>
 <asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="150px">Entity<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="ddlEntity" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlEntity_SelectedIndexChanged" >
 </asp:DropDownList>
 <br /> 

<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <div id="DivPackageMapping"  runat="server" visible="false"> 
 <asp:Label ID="Label" runat="server" CssClass="contentbold" Width="150px">Package<sup>*</sup></asp:Label> :
 <asp:Label ID="LblPackage" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <br />
 <asp:Label ID="Label4" runat="server" CssClass="contentbold" Width="150px">Speciality Category<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="DdlCategory" runat="server" CssClass="content" >
 </asp:DropDownList>
  <br />
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="150px">SubSpeciality</asp:Label> : 
 <asp:DropDownList ID="DdlSpeciality" runat="server" CssClass="content" >
 </asp:DropDownList> 
 <br />
<asp:Button id="BtnSave" runat="server" CssClass="formbutton" Text="Update Mapping" OnClientClick="return ValidateFields();" OnClick="BtnSave_Click" ></asp:Button>
 </div>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="ddlEntity" />
 <asp:AsyncPostBackTrigger ControlID="BtnSave" />
 <asp:AsyncPostBackTrigger ControlID="GridView1" />
 </Triggers>
 </asp:UpdatePanel>
  <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
   <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
     <br />
 <asp:GridView CssClass="content" ID="GridView1" runat="server" AutoGenerateColumns="False" 
 AllowPaging="True" PageSize="50" AllowSorting="True" RowHeaderColumn="HOSPITAL" Width="100%" OnPageIndexChanging="GV_PageIndexChanging" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" 
 DataKeyNames="INSERT_UPDATE,PROCEDURECODE,PROCEDURE_DESCRIPTION" >
 <Columns>
 <asp:BoundField DataField="PROCEDURE_DESCRIPTION" HeaderText="Package Code : Package Name" SortExpression="PROCEDURECODE" />
  <asp:BoundField DataField="PKG_CATEGORY" HeaderText="Speciality Category" SortExpression="PKG_CATEGORY"/>
 <asp:BoundField DataField="SPECIALITY" HeaderText="Category SubSpeciality" SortExpression="SPECIALITY"/>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" /> 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="ddlEntity" />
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
