<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmployerCorporateKeywords.aspx.cs" Inherits="Payer_EmployerCorporateKeywords"  EnableSessionState="ReadOnly"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Employer Corporate Keywords database </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript">

function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=140; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() { 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
pnlPopup.style.display = 'none';
} 
 
function Validate()
{
    document.getElementById('Lblmsg').style.display = 'none';

    if(document.getElementById('<%=txtcorporate.ClientID %>').value.length<3||document.getElementById('<%=txtcorporate.ClientID %>').value=="Enter Employer/Corporate") 
    {
    alert("Please Enter Employer/ Corporate !!");
    document.getElementById('<%=txtcorporate.ClientID %>').focus();
    return false;
    } 
      
    if(document.getElementById('<%=TxtKeyword.ClientID %>').value.length<1)
    {
    alert("Please Enter Employer Keyword !!");
    document.getElementById('<%=TxtKeyword.ClientID %>').focus();
    return false;
    }
}

function setfocus()
{
document.getElementById('<%=txtcorporate.ClientID%>').focus();
}

function CorporateAutoSelected(source, eventArgs ) 
{
     document.getElementById("hidCorporate").value="";
     var corporateID=eventArgs.get_value();
     
     if(corporateID.length>2)
     { 
     document.getElementById("hidCorporate").value=corporateID; 
     }
}

function SetMasterContextKey()
 { 
     if($find('ACBCorporate'))
     {
        $find('ACBCorporate').set_contextKey('test'); 
     }
 }
 
function KeyValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
var returnValue = false;

if ((keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) ||(keyCode==8 || keyCode==32 || keyCode==-1 )||(keyCode >= 48 && keyCode <= 57 ))
{
returnValue = true;
}
else if (keyCode==45 || keyCode==47)
{
returnValue = true;
}

if ( navigator.appName.indexOf('Microsoft') != -1 )
window.event.returnValue = returnValue;
return returnValue;
}

</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form defaultfocus="TxtRoomType" defaultbutton="BtnSave"  id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table style="width:100%">
 <tr>
 <td style="height:500px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent"> Employerr/Corporate Name Keywords Mapping
 </div> 
 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="20%">Employer/ Corporate<sup>*</sup></asp:Label> :
 <asp:TextBox ID="txtcorporate"  runat="server" maxlength="50" style="width: 25%;" />
<ajaxToolkit:AutoCompleteExtender ID="ACECorporate" BehaviorID="ACBCorporate" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCorporate" ServicePath="../CGHS/CorpIDAuto.asmx" TargetControlID="txtcorporate" OnClientItemSelected ="CorporateAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACECorporate" runat="server"  TargetControlID="txtcorporate" WatermarkText="Enter Employer/Corporate" WatermarkCssClass="watermarked" />
 <input type="hidden" runat="server" id="hidCorporate" />
 <br />
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="20%">Key Word<sup>*</sup></asp:Label> :
 <asp:TextBox ID="TxtKeyword" runat="server" MaxLength="50" Width="25%"></asp:TextBox>
 <br />
 <br />
 <asp:Button id="BtnSave" runat="server" CssClass="formbutton" Text="Add New Employer Keyword"   OnClick="BtnSave_Click" OnClientClick="return Validate()" ></asp:Button>
 
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSave" />
  <asp:AsyncPostBackTrigger ControlID="GVItem" />
 </Triggers>
 </asp:UpdatePanel>
 <br /> 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <br />
 <asp:GridView CssClass="content" ID="GVItem" runat="server" AllowPaging="true" PageSize="20" AutoGenerateColumns="False" OnPageIndexChanging="GVItem_OnPageIndexChanging"
 AllowSorting="True" RowHeaderColumn="HOSPITAL" Width="100%" DataKeyNames="KeywordID,CORP" OnSelectedIndexChanged="GVItem_OnSelectedIndexChanged" OnRowDataBound="GVItem_RowDataBound" OnRowCommand="GVItem_OnRowCommand" OnSorting="GVItem_Sorting" >
 <Columns>
 <asp:BoundField HeaderText="Employer/Corporate" DataField="CORPNAME" SortExpression="CORPNAME"/>
 <asp:BoundField HeaderText="Mapping Keyword" DataField="Keyword" SortExpression="Keyword"/>
 <asp:BoundField HeaderText="Updated By" DataField="UPDATEDBY" SortExpression="UPDATEDBY"/>
 <asp:BoundField HeaderText="Update Time" DataField="UPDATETIME" SortExpression="UPDATETIME"/>
 <asp:CommandField ShowSelectButton="True" SelectText="Update"/>
 <asp:ButtonField CommandName="Remove" Text="Delete" ButtonType="Link"  />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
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
