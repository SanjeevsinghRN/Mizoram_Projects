<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserNumbersManagement.aspx.cs" Inherits="LabSync_UserNumbersManagement" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> MSHCS : Pre-Paid Subscription Management </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script language="javascript" type="text/javascript" src="../HISClientValidate1.js">
 
 </script>

<script type="text/javascript" language="javascript">

function FormFieldValidate()
{
if(document.getElementById('<%=DDLEntitytype.ClientID%>').value == "Select")
{
alert('Please Select Entity Type !!');
document.getElementById("<%=DDLEntitytype.ClientID%>").focus();
return false;
}
else if (document.getElementById('<%=DdlEntity.ClientID%>').value == "Select")
{
alert('Please Select Entity !!');
document.getElementById("<%=DdlEntity.ClientID%>").focus();
return false;
}
else if (document.getElementById('<%=DdlPlatform.ClientID%>').value == "0")
{
alert('Please Select Online Platform !!');
document.getElementById("<%=DdlPlatform.ClientID%>").focus();
return false;
}

else if(document.getElementById('<%=TxtVolume.ClientID%>').value.length<1)
{
alert('Please Enter Time Period in Months !!');
document.getElementById('<%=TxtVolume.ClientID%>').focus();
return false;
}
}  

function SearchValidate()
{
if(document.getElementById('<%=DDLEntitytype.ClientID%>').value == "Select" && document.getElementById('<%=DdlEntity.ClientID%>').value == "Select" && document.getElementById('<%=DdlPlatform.ClientID%>').value == "0")
{
alert('Please Select Atlest One Search Criteria [ Entity Type / Entity / Online Platform ] !!');

return false;
}
return true;
}
</script>
 
<script type="text/javascript" language="javascript">

function onUpdating()
{
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=130; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() 
{
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 
</script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td> 
 <div style="width:100%;" class="headerContent"> # User Subscription Management</div>
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 
 <asp:Label ID="LblEntityType" runat="server" CssClass="contentbold" Width="250px">Entity Type<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="DDLEntitytype" runat="server" OnSelectedIndexChanged="DDLEntitytype_OnSelectedIndexChanged" AutoPostBack="True" CssClass="content" Width="200px" >
 </asp:DropDownList>
 <br /> 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LblEntity" runat="server" CssClass="contentbold" Width="250px">Entity<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="DdlEntity" runat="server" CssClass="content" >
 </asp:DropDownList>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DDLEntitytype" />
 </Triggers>
 </asp:UpdatePanel>
 <asp:Label ID="LblPlatform" runat="server" CssClass="contentbold" Width="250px">Online Platform<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="DdlPlatform" runat="server" CssClass="content" Width="200px" >
 </asp:DropDownList>
 <br />
 <asp:Label ID="LblUserCnt" runat="server" CssClass="contentbold" Width="250px"># Maximum Users (in Numbers)<sup>*</sup></asp:Label> : 
 <asp:TextBox ID="TxtVolume" runat="server" MaxLength="10"></asp:TextBox>
 <br /><br />
 <asp:Button id="BtnSave" runat="server" CssClass="formbutton" Text="Save" OnClick="BtnSave_OnClick" Width="100px"></asp:Button> &nbsp; 
 <asp:Button id="BtnClear" runat="server" CssClass="formbutton" Text="Clear" OnClick="BtnClear_OnClick" Width="100px"></asp:Button> &nbsp;  
 <asp:Button id="BtnEnable" runat="server" CssClass="formbutton" OnClick="BtnEnable_OnClick" Text="Enable" Visible="false" Width="100px"></asp:Button>
 <%--<input id="HidRemVol" type="hidden" runat="server" />
 --%>  
 <asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Panel ID="PanelDisable" runat="server" Style="display: none" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="PanelDisable1" runat="server" CssClass="headerContent">
 <asp:Label ID="LblDisMsg" runat="server" ></asp:Label> 
 </asp:Panel> 
 <asp:Label ID="LblDisRemark" runat="server" ></asp:Label> 
 <asp:TextBox ID="TxtDisRemarks" runat="server" Width="90%" MaxLength="500"></asp:TextBox>
 </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnOK" runat="server" Text="OK" Width="80" CssClass="formbutton" OnClick="BtnOK_OnClick" />&nbsp;&nbsp;
 <asp:Button ID="BtnCancel" runat="server" Text="Cancel" Width="80" OnClientClick="$find('MPED').hide();" CssClass="formbutton"/> 
 <input id="HidTarget" type="hidden" runat="server" />
 </div> 
 </asp:Panel>
 <ajaxToolkit:ModalPopupExtender ID="MPEDisable" runat="server" BackgroundCssClass="modalBackground" TargetControlID="HidTarget" 
  BehaviorID="MPED" PopupControlID="PanelDisable" PopupDragHandleControlID="PanelDisable1" />  
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnEnable" /> 
 </Triggers>
 </asp:UpdatePanel> 
 
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="GVServModel" /> 
 </Triggers> 
 </asp:UpdatePanel>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="UpdatePanel3">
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
 <br />
 <asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Button id="BtnAll" runat="server" CssClass="formbutton" Text="Show All" OnClick="BtnAll_OnClick" Width="120px"></asp:Button> &nbsp; &nbsp; 
 <asp:Button id="BtnSearch" runat="server" CssClass="formbutton" Text="Search" Width="120px" OnClick="BtnSearch_OnClick" ></asp:Button> &nbsp; &nbsp; 
 <asp:Button id="BtnRemEmail" runat="server" CssClass="formbutton" Text="Reminder Email" OnClientClick="return confirm('Are You Sure, You Want to Send Email to PrePaid Model Customers within Expired/Renewal Period ?')" Width="120px"></asp:Button> &nbsp; &nbsp; 
 <asp:Button id="BtnRemSMS" runat="server" CssClass="formbutton" Text="Reminder SMS" OnClientClick="return confirm('Are You Sure, You Want to Send SMS to PrePaid Model Customers within Expired/Renewal Period ?')" Width="120px"></asp:Button>
 </contenttemplate> 
 </asp:UpdatePanel>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <br />
 <asp:GridView CssClass="content" ID="GVServModel" runat="server" AutoGenerateColumns="False" 
 AllowPaging="True"  PageSize="20" AllowSorting="True" Width="100%" DataKeyNames="ENTITYCODE,ENTITYTYPE,STATUS,USERCOUNT" OnSelectedIndexChanged="GVServModel_OnSelectedIndexChanged" >
 <Columns>
  <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" /> 
 <asp:BoundField DataField="ENTITYTYPE_DISPLAY" HeaderText="Entity Type" />
 <asp:BoundField DataField="PLATFORM" HeaderText="Platform" />
 <asp:HyperLinkField DataTextField="USERCOUNT" HeaderText="# Maximum Users" DataNavigateUrlFields="ENTITYCODE,PLATFORM,ENTITYNAME"
 DataNavigateUrlFormatString="UserNumbersEntity.aspx?entitycode={0}&platform={1}&entityname={2}" Target="_blank"/>
 <asp:BoundField DataField="STATUS" HeaderText="Active" />
 <asp:CommandField ShowSelectButton="true" HeaderText="Modify" SelectText="Update" />
  

 
 </Columns>
 <HeaderStyle CssClass="headerContent" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView> 
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSave" />
 <asp:AsyncPostBackTrigger ControlID="BtnAll" />
 <asp:AsyncPostBackTrigger ControlID="BtnSearch" /> 
 <asp:AsyncPostBackTrigger ControlID="BtnRemEmail" /> 
 <asp:AsyncPostBackTrigger ControlID="BtnRemSMS" /> 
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
 <br />
 </td>
 </tr>
 </table>
 </form>
</body>
</html>
