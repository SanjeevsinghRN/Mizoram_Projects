<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NewsRoom.aspx.cs" Inherits="LabSync_NewsRoom" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>News Room</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
</head>
<script language="javascript" type="text/javascript">
 function loadNewsDetails(newsid)
{
   dhtmlwindow.open("googlebox", "iframe", "../LabSync/NewsDetails.aspx?newsid="+news_id+"","News Details", "width=900px,height=350px,resize=1,scrolling=1,center=1", "recal")
}
 function ShowPopup()
 {
 $find('MPE1').show(); 
 return false;
 }
</script>

<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">
    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <div style="width:100%" class="headerContent"> News Room</div>
 <div>
 <br /><br />
 <table>
 <tr> <asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label> 
 </tr>
 </table>
 <asp:GridView CssClass="headerContent2" ID="GV_News" runat="server" AutoGenerateColumns="False" CellPadding="1" RowStyle-HorizontalAlign="Left"
  AlternatingRowStyle-BackColor="GhostWhite" Width="100%" AllowPaging="true" AllowSorting="true" PageSize="5" DataKeyNames="NEWS_ID,IS_ACKNOWLEDGE" 
  OnRowCommand="GV_News_RowCommand" OnRowDataBound="GV_News_OnRowDataBound" OnPageIndexChanging="GV_News_PageIndexChanging" DataSourceID="ObjectDataSource1">
 <Columns>
 <asp:BoundField  DataField="TPANAME" HeaderText="Posted By">
 <HeaderStyle Width="10%" />
</asp:BoundField>
<asp:BoundField  DataField="NEWS_TYPE" HeaderText="News Type">
 <HeaderStyle Width="10%" />
</asp:BoundField>
<asp:ButtonField CommandName="News" DataTextField="NEWS_HEADING" HeaderText="News Heading"  ButtonType="Link"  />
 <asp:BoundField DataField="STARTDATE" HeaderText="Start Date" SortExpression="STARTDATE1">
 <HeaderStyle Width="10%" />
 </asp:BoundField>
 <asp:BoundField DataField="ENDDATE" HeaderText="End Date" SortExpression="ENDDATE1">
 <HeaderStyle Width="10%" />
 </asp:BoundField>
<%-- <asp:BoundField DataField="AcknowledgedBy" HeaderText="Acknowledged By" Visible="false">
 <HeaderStyle Width="10%" />
 </asp:BoundField>
 <asp:BoundField DataField="AcknowledgedDate" HeaderText="Acknowledged Date" Visible="false">
 <HeaderStyle Width="10%" />
 </asp:BoundField>--%>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 </asp:GridView>
 <br />
 <asp:HyperLink ID="HLink_Home" NavigateUrl="" runat="server" CssClass="headerContent2" Visible="false">Continue to Preauth</asp:HyperLink>
 
<asp:Panel ID="PanelCardData" runat="server" Style="display: none; width:1000px"  CssClass="modalPopup"> 
 <div class="headerContent1"> 
 News Details 
 </div>
 <br /> 
 <asp:Label ID="LblNewsDetails" runat="server" CssClass="bluecontentbold"></asp:Label>
 <br />
 <input type="hidden" id="HidTarget" runat="server" />
<div style="text-align: center;"> 
<asp:Button Text="Acknowledge" runat="server" ID="BtnAcknowledge" CssClass="formbutton" OnClick="BtnAcknowledge_Click" />
 &nbsp;&nbsp;<asp:Button Text="Close" runat="server" ID="BtnClose" CssClass="formbutton" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="HidTarget" BehaviorID="MPE1" 
 PopupControlID="PanelCardData" CancelControlID="BtnClose" X="150" Y="200" PopupDragHandleControlID="PanelCardData" /> 
  </div>
    </form>
</body>
</html>
