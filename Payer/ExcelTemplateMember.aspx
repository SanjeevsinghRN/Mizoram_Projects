<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ExcelTemplateMember.aspx.cs" Inherits="Payer_ExcelTemplateMember" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Add/Update Member Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
 
    function ValidateEntry() {

        if (document.getElementById('<%=ddlTPA.ClientID%>').value == "0") {
            alert("Please Select a Payer");
            document.getElementById('<%=ddlTPA.ClientID%>').focus();
            return false;
        }
        if (document.getElementById('<%=DdlexcelColumnNo.ClientID%>').value == "0") {
            alert("Please Select a Excel Column No");
            document.getElementById('<%=DdlexcelColumnNo.ClientID%>').focus();
            return false;
        }
        if (document.getElementById('<%=DdlMappedField.ClientID%>').value == "0") {
            alert("Please Select Mapping Field");
            document.getElementById('<%=DdlMappedField.ClientID%>').focus();
            return false;
        }

        if (document.getElementById('<%=TxtHeader.ClientID%>').value.length < 3) {
            alert("Please Enter Excel Column Header Name");
            document.getElementById('<%=TxtHeader.ClientID%>').focus();
            return false;
        }
        if (document.getElementById('<%=TxtHeader.ClientID%>').value.length > 0) {
            return chkSpecialCharsByCntrl(document.getElementById("<%=TxtHeader.ClientID%>").value, "Excel Column Header Name");
        }


        if (document.getElementById('<%=BTNUpdate.ClientID%>').value == "Save") {
            if (document.getElementById('<%=GVExcelTemplate.ClientID%>')) {
                var gridViewCtl = document.getElementById('<%=GVExcelTemplate.ClientID%>');
                var excelfield = document.getElementById('<%=DdlexcelColumnNo.ClientID%>').value;
                var mapfield = document.getElementById('<%=DdlMappedField.ClientID%>').value;
                for (var i = 1; i < gridViewCtl.rows.length; i++) {
                    if (excelfield == gridViewCtl.rows[i].cells[0].innerHTML) {
                        alert("Excel Column Already Exist...Please Update it");
                        document.getElementById('<%=DdlexcelColumnNo.ClientID%>').focus();
                        return false;
                    }
                    if (mapfield == gridViewCtl.rows[i].cells[2].innerHTML) {
                        alert(" Field " + mapfield + " Already Mapped to " + gridViewCtl.rows[i].cells[0].innerHTML + "...Please Update it");
                        document.getElementById('<%=DdlMappedField.ClientID%>').focus();
                        return false;
                    }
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%">
 <tr>
 <td style="height:1000px; vertical-align:top"> 
<div style="width:100%; text-align:center" class="headerContent">Design/Update MemberShip Excel Template </div>

<asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="200px">Payer</asp:Label> : 
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlTPA_SelectedIndexChanged" >
 </asp:DropDownList> 

<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Label2" runat="server" CssClass="contentbold" Width="200px">Member Excel File Column</asp:Label> : 
 <asp:DropDownList ID="DdlexcelColumnNo" runat="server" CssClass="content" > 
 </asp:DropDownList> &nbsp; <span class="contentbold">Column Header Name: </span> &nbsp; <asp:TextBox ID="TxtHeader" runat="server" MaxLength="50"></asp:TextBox><br />
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="200px"> Payer Platform Field Name</asp:Label> : 
 <asp:DropDownList ID="DdlMappedField" runat="server" CssClass="content" > 
 </asp:DropDownList> <br />
<asp:Label ID="Label4" runat="server" CssClass="contentbold" Width="200px"> Mandatory Field<sup>*</sup></asp:Label> : 
  <asp:CheckBox ID="CBMandatory" runat="server" />True <br />
  <asp:Button id="BTNUpdate" runat="server" CssClass="formbutton" Text="Save" OnClick="BTNUpdate_Click" OnClientClick="return ValidateEntry();" ></asp:Button>
  
   &nbsp; <asp:Button id="BtnReset" runat="server" CssClass="formbutton" Text="Reset" OnClick="BtnReset_Click" ></asp:Button>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GVExcelTemplate" /> 
 </Triggers>
 </asp:UpdatePanel>  
 <br />
     
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVExcelTemplate" runat="server" Width="100%" AllowPaging="false"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="ENTITYCODE" OnSelectedIndexChanged="GVExcelTemplate_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="EXCELCOL" HeaderText="Excel File Column" />
  <asp:BoundField DataField="EXCELCOL_HEADER" HeaderText="Excel Column Header" />
 <asp:BoundField DataField="MAPPINGFIELD" HeaderText="Platform Field Name">
 </asp:BoundField>
 <asp:BoundField DataField="MANDATORY" HeaderText="Mandatory" />
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 <asp:AsyncPostBackTrigger ControlID="ddlTPA" />
 <asp:AsyncPostBackTrigger ControlID="BtnReset" />  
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
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 
 </td>
 </tr>
 </table>
 <br />
 
 </form>
</body>
</html>
