<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MasterTypeData.aspx.cs" Inherits="MastersNew_MasterTypeData" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
  <title>Master Type Data</title>
 
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
        var input = document.getElementById('<%=TxtDocType.ClientID%>').value;

        if (document.getElementById('<%=DdlMasterType.ClientID %>').value == "Select") {
            alert("Please Select Master Type");
            document.getElementById('<%=DdlMasterType.ClientID%>').focus();
            return false;
        }
        if (input.length < 1) {
            alert('Please Enter Master Type Data');
            document.getElementById("<%=TxtDocType.ClientID%>").focus();
            return false;
        }
        if (document.getElementById('<%=TxtDocType.ClientID%>').value.length > 0) {
            var input = document.getElementById("<%=TxtDocType.ClientID%>").value;
            var str = new Array("'", "--", ";", "<", "/>", "/*", "*/", "__", ">");
            for (i = 0; i < 9; i++) {
                if (input.indexOf(str[i]) >= 0) {
                    alert("Please Remove Special Characters < ' -- ; /> /* */ __ > in " + errorMsg);
                    return false;
                }
            }
        }
        if (!chkSpecialChars1('TxtDocType')) {
            return false;
        }
        return true;
    }

function chkSpecialChars1(cntrl)
{
   var input=document.getElementById(cntrl).value;
   var iChars = "!@#$%^&()+=[]\\\'.{}|\":<>?;";
       for (var i = 0; i < input.length; i++)
       {
           if (iChars.indexOf(input.charAt(i)) != -1)
           {
            alert ("Please Remove Special characters And Try Again.!!");
            document.getElementById(cntrl).focus();
            return false;
           }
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
<div style="width:100%; " class="headerContent">Master Type Based Master Data
  </div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<table style="width:100%" class="content">
<tr class="headerContent" id="TR_Payerhead"  runat="server">
 <td style="width:50%"> Master Type<sup>*</sup></td>
 <td > Master Data <sup>*</sup> </td>

 </tr>
 <tr id="TR_Payerhead1"  runat="server">
 <td >   
 <asp:DropDownList ID="DdlMasterType" runat="server" CssClass="content" >
 </asp:DropDownList>
</td>
 
<td>
  <asp:TextBox ID="TxtDocType" runat="server" MaxLength="100" Width="98%"></asp:TextBox>
 
  </td>
 
  </tr>

 <tr  id="TR_PayerSave"  runat="server">
 <td colspan="2" >
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbuttonb" Width="120px" OnClientClick="return FormFieldValidate();" OnClick="BtnSaveUpdate_Click"/> &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbuttonb" Width="120px" OnClick="BtnClear_Click" />

</td>
</tr>
<tr>
 <td colspan="2" style="height:300px" valign="top">
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:GridView CssClass="content" ID="GVDocType" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" DataKeyNames="MASTER_TYPE_CODE,MASTER_TYPE_DATA_ID" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"  CaptionAlign="Left" AllowPaging="true" PageSize="10"  OnSelectedIndexChanged="GVDocType_OnSelectedIndexChanged"  >
 <Columns>
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code" SortExpression="ENTITYCODE" Visible="False"/>
 <asp:BoundField DataField="MASTER_TYPE_DESC" HeaderText="Master Type" SortExpression="MASTER_TYPE_DESC"/>
 <asp:BoundField DataField="MASTER_DATA" HeaderText="Master Data" SortExpression="MASTER_DATA"/>
 <asp:BoundField DataField="UPDATE_BY" HeaderText="Updated By" SortExpression="UPDATE_BY"/>
 <asp:BoundField DataField="UPDATE_TIME1" HeaderText="Update Time " SortExpression="UPDATE_TIME1"/>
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
