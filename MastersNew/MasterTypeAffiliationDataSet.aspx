<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MasterTypeAffiliationDataSet.aspx.cs" Inherits="MastersNew_MasterTypeAffiliationDataSet" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
  <title>Master Type Data</title>
 
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 

<script type="text/javascript" language="javascript" src="../jquery-1.6.min.js"></script>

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

 
<script type="text/javascript" language="javascript">
    function FormFieldValidate() {

        if (document.getElementById('<%=DdlMasterType.ClientID %>').value == "Select") {
            alert("Please Select Master Type");
            document.getElementById('<%=DdlMasterType.ClientID%>').focus();
            return false;
        }
        if (document.getElementById('<%=DdlMasterType1.ClientID %>').value == "") {
            alert("Please Select  Sub Master Type");
            document.getElementById('<%=DdlMasterType1.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%=DdlMasterTypeData.ClientID %>').value == "") {
            alert("Please Select Master Type Data");
            document.getElementById('<%=DdlMasterTypeData.ClientID %>').focus();
            return false;
        }

        if (document.getElementById('<%=DdlMasterType1Data.ClientID %>').value == "") {
            alert("Please Select Sub Master Type Data");
            document.getElementById('<%=DdlMasterType1Data.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%=DdlMasterType1Data.ClientID %>').value == document.getElementById('<%=DdlMasterType1.ClientID %>').value) {
            alert("Master Type Data Should not be Affiliated with same Master Type Data");
            document.getElementById('<%=DdlMasterType1Data.ClientID %>').focus();
            return false;
        }
        return true;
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
<table style="width:100%">
<tr> 
<td> 
<div style="width:100%; " class="headerContent">Master Type Affiliation to Create Category & Sub Category Concept
  </div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<table style="width:100%" class="content">
<tr class="headerContent" id="TR_Payerhead"  runat="server">
 <td style="width:25%"> Master Type<sup>*</sup></td>
 <td style="width:25%"> Sub Master Type<sup>*</sup></td>
 <td style="width:25%"> Master Type Data<sup>*</sup></td>
 <td > Sub Master Type Data <sup>*</sup> </td>

 </tr>
 <tr id="TR_Payerhead1"  runat="server">
 <td >   
 <asp:DropDownList ID="DdlMasterType" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlMasterType_OnSelectedIndexChanged">
 </asp:DropDownList>
</td>
<td>
 <asp:DropDownList ID="DdlMasterType1" runat="server" CssClass="content" OnSelectedIndexChanged="DdlMasterType1_OnSelectedIndexChanged" AutoPostBack="true">
 </asp:DropDownList>
 <asp:Label ID="Label1" runat="server" CssClass="bluecontentbold" ></asp:Label>
  </td>
 <td >   
 <asp:DropDownList ID="DdlMasterTypeData" runat="server" CssClass="content" >
 </asp:DropDownList>
</td>
<td>
 <asp:DropDownList ID="DdlMasterType1Data" runat="server" CssClass="content" >
 </asp:DropDownList>
  </td>
 
  </tr>

 <tr  id="TR_PayerSave"  runat="server">
 <td colspan="5" >
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbuttonb" Width="120px" OnClick="BtnSaveUpdate_Click"/> &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbuttonb" Width="120px" OnClick="BtnClear_Click" />

</td>
</tr>
<tr>
 <td colspan="5" style="height:300px" valign="top">
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:GridView CssClass="content" ID="GVDocType" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" DataKeyNames="MDATAFFID" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"  CaptionAlign="Left" AllowPaging="true" PageSize="10"  OnSelectedIndexChanged="GVDocType_OnSelectedIndexChanged"  >
 <Columns>
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code" SortExpression="ENTITYCODE" Visible="False"/>
 <asp:BoundField DataField="MIDDESC" HeaderText="Master Type" SortExpression="MIDDESC"/>
 <asp:BoundField DataField="SUBMIDDESC" HeaderText="Sub Master Type" SortExpression="SUBMIDDESC"/>
  <asp:BoundField DataField="MDATADESC" HeaderText="Master Type Data" SortExpression="MDATADESC"/>
 <asp:BoundField DataField="SUBMDATADESC" HeaderText="Sub Master Type Data" SortExpression="SUBMDATADESC"/>
 <asp:BoundField DataField="UPDATEDBY" HeaderText="Updated By" SortExpression="UPDATEDBY"/>
 <asp:BoundField DataField="UPDATEDON" HeaderText="Update Time " SortExpression="UPDATEDON"/>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
</table>

 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
 <asp:AsyncPostBackTrigger ControlID="GVDocType" /> 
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
</td></tr>
</table>
  </form>
</body>
</html>
