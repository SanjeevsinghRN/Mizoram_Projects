<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PhMasterProductInbox.aspx.cs" Inherits="LabSync_PhMasterProductInbox" EnableSessionState="ReadOnly" EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server"><title>Pharmacy Master Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 
 <script type="text/javascript" language="javascript">
 function onUpdating()
 { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var x=300;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 pnlPopup.style.display = '';
 }

 function onUpdated() 
 {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
 
function Validatesearch()
{
    if (document.getElementById("<%=TxtSearch.ClientID%>").value != "Enter Product/Article Name/Status to Search") {
        if (document.getElementById('<%=TxtSearch.ClientID %>').value.length < 3) {
            alert("Please Enter Search Input of atleast 3 Character");
            document.getElementById('<%=TxtSearch.ClientID %>').focus();
            return false;
        }

        if (document.getElementById('<%=TxtSearch.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtSearch.ClientID%>").value, "Search Text")) {
                return false;
            }
        }
    }
    else {
        alert("Please Enter Atleast 3 Characters to Start Search !!");
        return false;
    }
    return true;
}
 </script>

</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
 <form id="form1" runat="server" defaultbutton="BtnSearch" defaultfocus="TxtSearch" >
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <div onmouseover="parent.resizeCaller();" style="text-align:center">
 <div class="headerContent" style="width:100%;"> 
  Product Catalog Information &nbsp; &nbsp;  
  <a href="PhMasterNewProduct.aspx" id="a_newitem" runat="server" class="formbutton"> &nbsp; Add New Article &nbsp; </a> &nbsp; 
 </div> 
 <table id="TableId" style="width:100%;">
<tr>
<td align="center">
 <br />
 <asp:TextBox ID="TxtSearch" runat="server" MaxLength="30"  Width="350px" onblur="return chkSpecialChars('TxtSearch')"></asp:TextBox>
 <asp:Button ID="BtnSearch" runat="server" Text="Search" OnClientClick="return Validatesearch();" OnClick="BtnSearch_OnClick" CssClass="formbutton" />
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtSearch"
  WatermarkText="Enter Product/Article Name/Status to Search" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td align="left">
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:ObjectDataSource ID="ODSProduct" runat="server"></asp:ObjectDataSource>
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
  <br />
 <asp:GridView CssClass="content" ID="GVProductCatalog" runat="server" Width="100%" RowStyle-HorizontalAlign="Left"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowDataBound="GVProductCatalog_RowDataBound"
 AllowPaging="True" CellPadding="1" PageSize="30"> 
 <Columns>
 <asp:HyperLinkField DataTextField="AID" HeaderText="Article ID" DataNavigateUrlFields="AID"
 DataNavigateUrlFormatString="PhMasterNewProduct.aspx?aid={0}" SortExpression="AID"/>
 <asp:BoundField DataField="ANAME" HeaderText="Article Name" SortExpression="AID" > 
 <ItemStyle CssClass="bluecontent" />
 </asp:BoundField>
 <asp:BoundField DataField="GNAME" HeaderText="Generic Name" SortExpression="GNAME" />
 <asp:BoundField DataField="DESCRIPTION" HeaderText="Description" />
 <asp:BoundField DataField="LICNO" HeaderText="License No." SortExpression="LICNO" />
 <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>  
  </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSearch" /> 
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
 </form>
</body>
</html>
