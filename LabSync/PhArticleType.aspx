<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PhArticleType.aspx.cs" Inherits="PhArticleType" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="stylesheet" href="../Progress.css" type="text/css" />
<title>Pharmacy Article Type Manage</title>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">

function onUpdating()
{
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=200;
var y=50; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() 
{
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 
function Clear()
{
document.getElementById ('<%= TxtArticleType.ClientID %>').value="";
document.getElementById ('<%= LblMsg.ClientID %>').innerHTML="";
document.getElementById('<%= DdlQtyType.ClientID%>').value="N";
return false;
}

</script>
<script type ="text/javascript" language ="javascript">
    function validate1() {
        var txt = document.getElementById("<%=TxtArticleType.ClientID %>");
        if (txt.value.length < 2) {
            alert("Please Enter Article Type With Atleast 3 Characters");
            txt.focus();
            return false;
        }

        if (document.getElementById('<%=TxtArticleType.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtArticleType.ClientID%>").value, "Article Type")) {
                 return false;
             }
        }

        if (!chkSpecialChars()) {
            return false;
        }
        else {
            var grid = document.getElementById("<%=GVArticleType.ClientID %>");
            for (var i = 0; i < grid.rows.length; i++) {
                if (txt.value.toUpperCase() == (grid.rows[i].cells[0].innerHTML)) {
                    document.getElementById('<%= LblMsg.ClientID %>').innerHTML = "";
                    alert("The Pharmacy Article Type Already Exists");
                    txt.focus();
                    return false;
                }
            }
        }
    }

function chkSpecialChars()
{
var input=document.getElementById('<%=TxtArticleType.ClientID %>').value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;"; 
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again.");
document.getElementById('<%=TxtArticleType.ClientID %>').focus();
return false;
}
}
return true;
}

function KeyValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode >= 97 && keyCode <= 122)
{
return true;
}else if(keyCode == 32||keyCode == 8 || keyCode == -1 )
{
return true;
}
else if(keyCode >= 65 && keyCode <= 90)
{
return true;
} 
else if(keyCode >= 48 && keyCode <= 57 || keyCode==45)
{
return true;
}
else
{
return false;
}
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">

 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table class="contents" style="width:100%;" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td class="headerContent" colspan="3">
 Pharmacy Article Type Manage
 </td>
 </tr> 
 <tr class="headerContent2">
 <td style="width:50%;" class="contentbold">Article Type</td>
 <td style="width:20%;" class="contentbold">Quantity Compute Type</td>
 <td style="width:30%;"></td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="TxtArticleType" runat="server" MaxLength="100" Width="98%"></asp:TextBox>
 </td>
 <td>
 <asp:DropDownList ID="DdlQtyType" CssClass="content" runat="server">
 <asp:ListItem Text="Multiple" Value="N" Selected="True"></asp:ListItem>
 <asp:ListItem Text="1" Value="1"></asp:ListItem>
 <asp:ListItem Text="2" Value="2"></asp:ListItem>
 <asp:ListItem Text="3" Value="3"></asp:ListItem>
 <asp:ListItem Text="4" Value="4"></asp:ListItem>
 <asp:ListItem Text="5" Value="5"></asp:ListItem>
 </asp:DropDownList>
 </td>
 <td>
 <asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="formbutton" Width="100px"  OnClick ="BtnSave_OnClick" OnClientClick ="return validate1();"/> &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbutton" Width="100px" OnClientClick ="return Clear()" />
 </td>
 </tr> 
 <tr>
 <td style="height:300px; vertical-align:top;" colspan="3">
 <asp:UpdatePanel id="UpdatePanel1" UpdateMode="Conditional" runat="server">
 <contenttemplate>
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:GridView CssClass="content" ID="GVArticleType" runat="server" Width="100%" CaptionAlign="Left" AllowPaging="true" PageSize="10" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
  OnSelectedIndexChanged ="GVArticleType_OnSelectedIndexChanged" OnRowDataBound="GVArticleType_OnRowDataBound" OnPageIndexChanging="GVArticleType_OnPageIndexChanging" OnSorting="GVArticleType_Sorting">
 <Columns>
 <asp:BoundField DataField="ArticleTYPE" HeaderText="Article Type" SortExpression="ArticleTYPE"  />
 <asp:BoundField DataField="QtyComputeType" HeaderText="Quantity Compute Type" SortExpression="QtyComputeType"  />
 <asp:CommandField ShowSelectButton="True" SelectText="Delete"  />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"   />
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
 <div class="header">Loading...</div>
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