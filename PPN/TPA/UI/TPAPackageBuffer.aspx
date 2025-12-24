<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TPAPackageBuffer.aspx.cs"
Inherits="PPN_TPA_UI_PackageBuffer" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title>remedinet.com: Claims Validation Rules </title>
<link rel="stylesheet" href="../../../Stylehcon.css" type="text/css" />
<link type="text/css" href="../../../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../../../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
    function ValidateFields() {

        if (document.getElementById('<%=ddlPolicyName.ClientID %>').value == "0") {
            alert("Please Select Policy Name !!");
            document.getElementById('<%=ddlPolicyName.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%=ddlPolicyPeriod.ClientID %>').value == "0") {
            alert("Please Select Policy Period !!");
            document.getElementById('<%=ddlPolicyPeriod.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%=HidPackageCode.ClientID %>').value.length < 1) {
            alert("Please Enter Package Name !!");
            document.getElementById('<%=txtPackage.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%=txtPackage.ClientID %>').value.length < 3) {
            alert("Please Enter Package Name !!");
            document.getElementById('<%=txtPackage.ClientID %>').focus();
            return false;
        }

        /*if (document.getElementById('<%=txtBufferAmt.ClientID %>').value.length < 3) {
            alert("Please Enter valid Buffer Amount !!");
            document.getElementById('<%=txtBufferAmt.ClientID %>').focus();
            return false;
        }*/
        return true;
    }

function SetContextKey(flag)
{ 
var a=document.getElementById('<%=Hidentitycode.ClientID %>').value;
if($find('AutoCompleteBehavior'))
{
$find('AutoCompleteBehavior').set_contextKey(a); 
}
if(flag=='onchange')
{
document.getElementById('<%=txtPackage.ClientID %>').value="";
}
}
var isvalid=false;
function ValidatePackageAval()
{
if(document.getElementById('<%=txtPackage.ClientID %>').value.length < 1)
{
isvalid=false;
}
}
function PackageSelected(source, eventArgs ) 
{
var rates=eventArgs.get_value();
if(rates.length>3)
{
document.getElementById('<%=HidPackageCode.ClientID %>').value=rates;
isvalid=true;
}
else
{
document.getElementById('<%=txtPackage.ClientID %>').value="";
document.getElementById('<%=HidPackageCode.ClientID %>').value="";
isvalid=false;
}
}

function ValidatePackagename()
{
if(document.getElementById('<%=txtPackage.ClientID %>').value.length>0)
{
if(!isvalid)
{
alert('Please Enter valid Package Name !!');
document.getElementById('<%=txtPackage.ClientID %>').value="";
document.getElementById('<%=HidPackageCode.ClientID %>').value="";
return false;
}
if(document.getElementById('<%=HidPackageCode.ClientID%>').value.length<3)
{
alert('Invalid Package Name');
document.getElementById('<%=txtPackage.ClientID %>').value="";
return false;
}
}
}
</script>

<script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>

</head>
<body ondragstart="return false" draggable="false" onload="SetContextKey('onload');">
<form id="form1" runat="server">
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" /> 
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
</ajaxToolkit:ToolkitScriptManager>

<table style="width: 100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr><td colspan="3" class="headerContent" >BSI Setting</td></tr>
    <tr class="content">
        <td style="width: 20%;" class="contentbold">BSI CALCULATED BY CARDNO</td>
        <td style="width: 40%;">
            <asp:TextBox ID="txtBsi_Calc" runat="server" Width="98%"></asp:TextBox>
            <asp:HiddenField ID="hidBsi_Calc" runat="server" />
        </td>
        <td><asp:Button ID="btnBsi_calc" runat="server" CssClass="formbuttonb" Text="Update" OnClick="btnBsi_Calc_Click" Visible="false" /></td>
    </tr>
    <tr class="content">
        <td style="width: 20%;" class="contentbold">BSI BUFFER PACKAGE</td>
        <td style="width: 40%;">
            <asp:DropDownList ID="ddlBsi_Buffer" runat="server" Width="98%">
                  <asp:ListItem Value="AGAINST URN">AGAINST URN</asp:ListItem>
                  <asp:ListItem Value="AGAINST CASE">AGAINST CASE</asp:ListItem>                                 
             </asp:DropDownList>
            <asp:HiddenField ID="hidBsi_Buffer" runat="server" />
        </td>
        <td><asp:Button ID="btnBsi_Buffer" runat="server" CssClass="formbuttonb" Text="Update" OnClick="btnBsi_Buffer_Click" Visible="false" /></td>
    </tr>
</table>

<table style="width: 100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr id="Tr_Head" runat="server">
<td class="headerContent" >
Package Buffer </td>
</tr>
<tr align="right" id="tr_download" runat="server" visible="false">
    <td> <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="formbuttonb" Width="130px"  OnClick="ExcelImageBtn_Click" /> </td>
</tr>
<tr>
<td>
<asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<table style="width: 100%;" class="contents" id="Tr_Buffer" runat="server">
<tr class="content">
<td style="width: 20%;" class="contentbold">
Policy Name <sup>*</sup></td>
<td>
<asp:DropDownList ID="ddlPolicyName" runat="server" OnSelectedIndexChanged="ddlPolicyName_SelectedIndexChanged"
AutoPostBack="True">
</asp:DropDownList></td>
</tr>
<tr class="content">
<td style="width: 20%;" class="contentbold">
Policy Period <sup>*</sup></td>
<td>
<asp:DropDownList ID="ddlPolicyPeriod" runat="server" OnSelectedIndexChanged="ddlPolicyPeriod_SelectedIndexChanged"
AutoPostBack="True">
</asp:DropDownList></td>
</tr>
<tr class="content">
<td class="contentbold">
Package <sup>*</sup></td>
<td>
<asp:TextBox ID="txtPackage" runat="server" MaxLength="300" Width="45%"></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
TargetControlID="txtPackage" WatermarkText="Enter Package Name(Minimum 3 Character)" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior"
runat="server" MinimumPrefixLength="3" ServiceMethod="GetpackageAuto" ServicePath="../../../LabSync/Package.asmx"
OnClientItemSelected="PackageSelected" TargetControlID="txtPackage" UseContextKey="true"
EnableCaching="false"> 
</ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="HidPackageCode" />
<input type="hidden" id="Hidentitycode" runat="server" />
</td>
</tr>
<tr class="content">
<td class="contentbold"> Commitee approval</td>
<td> 
    <!-- <asp:CheckBox ID="ckbIsCommAppReq" runat="server"  />-->
    <asp:RadioButtonList ID="rblCommApp" runat="server" RepeatDirection="Horizontal">
    <asp:ListItem Text="No">
    </asp:ListItem>
    <asp:ListItem Text="Yes" >
    </asp:ListItem>
    
    </asp:RadioButtonList>
    </td>
</tr>

<tr class="content">
<td class="contentbold"> Cmo approval</td>
<td> 
    <asp:RadioButtonList ID="rblCmoApp" runat="server" RepeatDirection="Horizontal">
        <asp:ListItem Text="No"></asp:ListItem>
        <asp:ListItem Text="Yes" ></asp:ListItem>    
    </asp:RadioButtonList>
    </td>
</tr>

<tr class="content">
<td class="contentbold"> Claims Head approval</td>
<td> 
    <asp:RadioButtonList ID="rblCHApp" runat="server" RepeatDirection="Horizontal">
        <asp:ListItem Text="No"></asp:ListItem>
        <asp:ListItem Text="Yes" ></asp:ListItem>    
    </asp:RadioButtonList>
    </td>
</tr>

<tr class="content">
<td class="contentbold">
Buffer Amount <sup>*</sup></td>
<td>
<asp:TextBox ID="txtBufferAmt" runat="server" Width="45%" MaxLength="10"></asp:TextBox>
<ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers,Custom" TargetControlID="txtBufferAmt" ValidChars="">
</ajaxToolkit:FilteredTextBoxExtender></td>
</tr>
<tr class="content">
<td>
</td>
<td>
<asp:Button ID="btnSave" OnClick="btnSave_Click" CssClass="formbuttonb" runat="server"
Text="Submit" OnClientClick="return ValidateFields();" />
</td>
</tr>
<tr>
<td colspan="2" align="center">
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:GridView CssClass="content" ID="GVPackageBuffer" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" DataKeyNames="ProcedureName,PolicyProduct,ProcedureCode,PolicyId,HEALTHSCHEMEID"
HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="true" OnPageIndexChanging="GVPackageBuffer_PageIndexChanging"
 OnRowCommand="GVPackageBuffer_RowCommand" OnRowDataBound="GVPackageBuffer_RowDataBound" PageSize="10">
<Columns>
<asp:BoundField DataField="ProcedureName" HeaderText="Package Name" SortExpression="ProcedureName" ItemStyle-HorizontalAlign="left"/>
<asp:BoundField DataField="IsCmtAppReq" HeaderText="Commitee approval" ItemStyle-HorizontalAlign="Center"  />
<asp:BoundField DataField="IsCmoAppReq" HeaderText="Cmo approval" ItemStyle-HorizontalAlign="Center"  />
<asp:BoundField DataField="IsCHAppReq" HeaderText="Claims Head approval" ItemStyle-HorizontalAlign="Center"  />
<asp:BoundField DataField="BufferAmount" HeaderText="Buffer Amount" ItemStyle-HorizontalAlign="right"/>
<asp:BoundField DataField="UpdatedBy" HeaderText="Updated By" SortExpression="UpdatedBy" />
<asp:BoundField DataField="UpdatedOn1" HeaderText="Update On " SortExpression="UpdatedOn1" />
<asp:TemplateField HeaderText="Status"> 
<ItemTemplate>
<asp:LinkButton ID="lnkIsEnable" runat="server" CommandName="IsEnable" Text='<%# Eval("EnabledVal") %>'></asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Audit Trail">
<ItemTemplate>
<asp:LinkButton ID="lnkAuditTrail" runat="server" CommandName="AuditTrail" Text="Audit Trail" ></asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Center" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GV_PkgBufferTrail" />
<asp:AsyncPostBackTrigger ControlID="btnSave" />
<asp:AsyncPostBackTrigger ControlID="BtnBack" />

</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr id="Tr_Trail" runat="server">
<td align="Left">
<asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<asp:Button ID="BtnBack" runat="server" Text="Back" CssClass="formbutton" OnClick="BtnBack_Click"  /> 
<asp:GridView CssClass="content" ID="GV_PkgBufferTrail" runat="server" Width="100%"
AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
CaptionAlign="Left" AllowPaging="true" PageSize="20" Visible="false" OnPageIndexChanging="GV_PkgBufferTrail_PageIndexChanging">
<Columns>
<asp:BoundField DataField="PolicyProduct" HeaderText="Policy Name" ItemStyle-HorizontalAlign="left"/>
<asp:BoundField DataField="ProcedureName" HeaderText="Package Name" ItemStyle-HorizontalAlign="left"/>
<asp:BoundField DataField="IsCmtAppReq" HeaderText="Commitee approval" />
<asp:BoundField DataField="IsCmoAppReq" HeaderText="Cmo approval" />
<asp:BoundField DataField="IsCHAppReq" HeaderText="CH approval" />
<asp:BoundField DataField="BufferAmount" HeaderText="Buffer Amount" ItemStyle-HorizontalAlign="right"/>
<asp:BoundField DataField="EnabledVal" HeaderText="Status" ItemStyle-HorizontalAlign="left"/>
<asp:BoundField DataField="UpdatedBy" HeaderText="Updated By"/>
<asp:BoundField DataField="UpdatedOn1" HeaderText="Update On " />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GVPackageBuffer" />

</Triggers>
</asp:UpdatePanel>
</td>
</tr>
</table>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
TargetControlID="UpdatePanel2">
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
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
<div class="container">
<div class="header">
Updating...</div>
<div class="body">
<img src="../../../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>
</form>
</body>
</html>
