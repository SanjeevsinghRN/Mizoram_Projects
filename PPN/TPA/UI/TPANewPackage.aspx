<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="TPANewPackage.aspx.cs" Inherits="PPN_TPA_UI_TPAEFT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" src="../../../HISClientValidate.js"> </script>
<script type="text/javascript" language="javascript">

    function SetMasterContextKey() {
        a = '<%=Session["entitycode"]%>';
         if ($find('ACBHosp')) {
             $find('ACBHosp').set_contextKey(a);
         }
    }

    function HospcodeSelected(source, eventArgs) {
        var hospcode = eventArgs.get_value();
        if (hospcode.length > 3) {
            document.getElementById('<%=HidHospcode.ClientID%>').value = hospcode;     
            }
        }

        function ClearHospcode() {
            var a = '<%=Session["entitycode"]%>';
        if ($find('ACBHosp')) {
            $find('ACBHosp').set_contextKey(a);
        }
        document.getElementById('<%=HidHospcode.ClientID%>').value = "";
        }

function Cancel_all()
{ 
document.getElementById('<%=BtnSave.ClientID%>').style.visibility='hidden';
document.getElementById('<%=BTN_Cancel.ClientID%>').style.visibility='hidden';
document.getElementById('<%=PackageRateTable.ClientID%>').style.visibility='hidden';
} 
function SelectAllCheckboxes(spanChk){

var oItem = spanChk.children;
var theBox= (spanChk.type=="checkbox") ? 
spanChk : spanChk.children.item[0];
xState=theBox.checked;
elm=theBox.form.elements;

for(i=0;i<elm.length;i++)
if(elm[i].type=="checkbox" && 
elm[i].id!=theBox.id)
{

if(elm[i].checked!=xState)
elm[i].click();

}
}

function CheckSelectedOrNot()
{
    all=document.getElementsByTagName("input");
    flag=false;
    count=0;
    for(i=0;i<all.length;i++)
    {
    if(all[i].type=="checkbox")
        {
            count++;
            if(all[i].checked==true)
            {
                flag=true;
                break;
            }
        }
    }
    if(flag)
    {
        rowindex=count;
        return true;
    }
    else
    {
        alert("Please Select Atleast 1 Package");
        return false;
    }
}

function allownumbers(e) {
    var a = e.charCode;
    if (a == 0) { return; }
    return ((a >= 48 && a <= 57));
}

function Finalvaildation()
{
if(document.getElementById('<%=HidHospcode.ClientID%>').value.length=="0")
{
    alert("Please Select Provider Name");
    document.getElementById("<%=HidHospcode.ClientID%>").focus();
    return false;
} 
if(document.getElementById('<%=DDLGrade.ClientID%>').value=="0")
{
    alert("Please Select Grade");
    document.getElementById("<%=DDLGrade.ClientID%>").focus();
    return false;
}
CheckSelectedOrNot();
}

function CheckSelectedOrNotCategory()
{
 all=document.getElementsByTagName("input");
 flag=false;
 count=0;
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 count++;
 if(all[i].checked==true)
 {
 flag=true;
 break;
 }
 }
 }
 if(flag)
 {
 rowindex=count;
 return true;
 }
 else
 {
 alert("Please Select a Speciality");
 return false;
 }
}

function FinalValidation_Upate() {

    if (document.getElementById('<%=PackageRate.ClientID %>').value.length < 3) {
        alert("Please Enter Package Rate");
        document.getElementById('<%=PackageRate.ClientID %>').focus();
        return false;
    }

    if (document.getElementById('<%=PackageRate.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=PackageRate.ClientID%>").value, "Package Rate")) {
            return false;
        }
    }

    return true;
}
</script>
<table  style="width:100%">
<tr>
<td class="gridheader" colspan="4" >
Payer Provider Package Affiliation</td>
</tr>
<tr>
<td class="contentbold" style="width:25%" >
Provider Name</td>
<td style="width:25%">
<%--<asp:DropDownList ID="HospitalDDL" runat="server" CssClass="content" Width="98%" OnSelectedIndexChanged="HospitalDDL_SelectedIndexChanged" AutoPostBack="true">
</asp:DropDownList>--%>
<asp:TextBox ID="TxtHospital" runat="server" Width="98%"></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtHospital" WatermarkText="Enter Hospital Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="ACBHosp" runat="server" MinimumPrefixLength="3" UseContextKey="true" ServiceMethod="GetAffiliatedHospital" ServicePath="../../../hConnect/HospAff.asmx" OnClientItemSelected="HospcodeSelected" TargetControlID="TxtHospital"></ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="HidHospcode" />
</td>
<td class="contentbold" style="width:25%" >
Grade</td>
<td style="width:25%" >
<asp:DropDownList ID="DDLGrade" runat="server" OnSelectedIndexChanged="DDLGrade_SelectedIndexChanged" AutoPostBack="true">
</asp:DropDownList></td>

</tr>

<tr id="TR_ProcFilter" runat="server" visible="false">
    <td class="contentbold">Procedure Starts From</td>
    <td><asp:DropDownList ID="ddlProcFilter" runat="server" OnSelectedIndexChanged="ddlProcFilter_SelectedIndexChanged" AutoPostBack="true">
         <asp:ListItem Value="">All</asp:ListItem>
         <asp:ListItem Value="TN">TN</asp:ListItem>
         <asp:ListItem Value="FP">FP</asp:ListItem>
         <asp:ListItem Value="CM">CM</asp:ListItem>
         <asp:ListItem Value="FUP">FUP</asp:ListItem>
        <asp:ListItem Value="DP">DP</asp:ListItem>
        <asp:ListItem Value="CMU">CMU</asp:ListItem>
</asp:DropDownList></td>
</tr>
<tr id="Tr_specialities" runat="server">
<td>
<%--<asp:UpdatePanel id="UpdatePanel11" runat="server" UpdateMode="Conditional">
<contenttemplate>--%>
<asp:GridView CssClass="content" ID="GV_Specialities" runat="server" Width="95%"  
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" OnRowDataBound="GV_Specialities_OnRowDataBound"  DataKeyNames="PKG_CATEGORY">
 <Columns>
 <asp:TemplateField>
 <HeaderTemplate></HeaderTemplate>
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect1" runat="server" EnableViewState="true" />
 </ItemTemplate>
 <HeaderStyle  Width="35px" />
 </asp:TemplateField>
 <asp:BoundField DataField="PKG_CATEGORY" HeaderText="Specialities" HeaderStyle-Width="50%">
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView> 
 <asp:Button ID="Btnnext" runat="server" Text="Next" OnClick="Btnnext_Click" OnClientClick="return CheckSelectedOrNotCategory();" CssClass="formbutton"/>
 <%--</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="DDLGrade" /> 
</Triggers> 
</asp:UpdatePanel> --%>

</td>
</tr>
<tr>
<td colspan="4" style="background-color:#f8f8ff">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="PackageRateTable" runat="server" >
<tr class="gridheaders" >
<td style="width:50%">
Name Of Investigation / Treatment Procedure</td>
<td style="width:50%">
Package Rate </td>
</tr>

<tr>
<td >
<asp:Label ID="ProcedureLBL" runat="server" CssClass="bluecontentbold" ></asp:Label>
</td> 
<td >
<asp:TextBox ID="PackageRate" runat="server" MaxLength="10" Width="150px"></asp:TextBox>
<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="PackageRate"
ErrorMessage="Enter No" ValidationExpression="^[0-9]*(\.)?[0-9]+$" Font-Size="XX-Small">Enter Rate in Numbers</asp:RegularExpressionValidator>
</td>

</tr>
<tr>
<td align="center" class="contentbold" colspan="4" style="background-color:#f8f8ff"> 
<asp:Button ID="BtnSave" runat="server" Text="Update" OnClick="BtnSave_Click" CssClass="formbutton" OnClientClick="return FinalValidation_Upate();" />
&nbsp; &nbsp; 
<input type="button" id="BTN_Cancel" value="Cancel" onclick="Cancel_all()" runat="server" class="formbutton" />
</td> 
</tr>
</table>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GridViewPackageFileListing" /> 
</Triggers> 
</asp:UpdatePanel> 
</td>
</tr>
<tr>
<td colspan="4" >
<asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TblPackageRateAuditrial" runat="server" visible="false">
<tr >
<td style="width:50%">
<asp:GridView ID="GridPackageRateAuditrial" runat="server"  AlternatingRowStyle-BackColor="GhostWhite"
AutoGenerateColumns="False" CaptionAlign="Left"
CssClass="content" HorizontalAlign="Left"  Width="100%" >
<Columns>
<%--<asp:BoundField HeaderText="HID" DataField="hid" />--%>
<asp:TemplateField>
<HeaderTemplate>
Sr.#
</HeaderTemplate>
<ItemTemplate>
<%# Container.DataItemIndex + 1 %>
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField HeaderText="PROCEDURECODE" DataField="PROCEDURECODE" />
<asp:BoundField HeaderText="Name Of Investigation / Treatment Procedure" DataField="PROCEDURE_DESCRIPTION" />
<asp:BoundField HeaderText="Package Rate" DataField="GRADE_RATES" />
<asp:BoundField HeaderText="Update By" DataField="CREATEDBY" />
<asp:BoundField HeaderText="Update On" DataField="CREATEDON1" />
</Columns>
<HeaderStyle CssClass="gridheaders" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite"  />
</asp:GridView>
</td>
</tr>
</table>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GridViewPackageFileListing" /> 
</Triggers> 
</asp:UpdatePanel> 
</td>
</tr>

<tr>
<td colspan="4">
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:GridView ID="GridViewPackageFileListing" runat="server" 
AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" CaptionAlign="Left"
CssClass="content" HorizontalAlign="Left"  Width="100%"  DataKeyNames="PROCEDURECODE" OnSelectedIndexChanged="GridViewPackageFileListing_SelectedIndexChanged"
OnRowCommand="GridViewPackageFileListing_RowCommand" OnRowDataBound="GridViewPackageFileListing_OnRowDataBound" >
<Columns> 
<asp:TemplateField>
<HeaderTemplate>
<input id="chkAll" runat="server" enableviewstate="true" onclick="javascript:SelectAllCheckboxes(this);"
type="checkbox" />
</HeaderTemplate>
<ItemTemplate>
<asp:CheckBox ID="chkSelect" runat="server" EnableViewState="true"  ToolTip='<%#Eval("Available")%>' />
</ItemTemplate>
<HeaderStyle  Width="35px" />
</asp:TemplateField>
<asp:BoundField HeaderText="Speciality" DataField="PKG_CATEGORY" />
<asp:BoundField HeaderText="PROCEDURECODE" DataField="PROCEDURECODE" />
<asp:BoundField DataField="PROCEDURE_DESCRIPTION" HeaderText="Name Of Investigation / Treatment Procedure" />
<asp:BoundField HeaderText="Package Rate" DataField="GRADE_RATES"/>
<asp:CommandField ShowSelectButton="True" SelectText="Edit" HeaderText="Edit"/>

<asp:TemplateField HeaderText="AudiTrial">
<ItemTemplate>
<asp:LinkButton ID="lnkBtnEnable" runat="server" CommandName="AudiTrial" Text="AudiTrial"  ToolTip='<%#Eval("PROCEDURECODE")%>'></asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>
<%--<asp:CommandField ShowSelectButton="True" SelectText="AudiTrial" HeaderText="AudiTrial" />--%>
</Columns>
<HeaderStyle CssClass="gridheaders" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite"  />
</asp:GridView>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnSave"/> 
<asp:AsyncPostBackTrigger ControlID="Btn_update"/>
</Triggers> 
</asp:UpdatePanel> 
</td>  </tr>
<tr>
<td colspan="2">
<asp:Button ID="Btn_update" runat="server" Text="SAVE" OnClick="Btn_update_Click" OnClientClick="return Finalvaildation();" CssClass="formbutton" Visible="false"/>
</td>
</tr>
</table>

</asp:Content>

