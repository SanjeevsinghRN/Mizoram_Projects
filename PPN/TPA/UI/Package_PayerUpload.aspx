<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Package_PayerUpload.aspx.cs" Inherits="PPN_TPA_UI_Package_PayerUpload" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Upload Package Excel Template</title>
<link rel="stylesheet" href="" type="text/css" runat="server" id="hConStyle" />
<link type="text/css" href="../../../Progress.css" rel="stylesheet" />
<link rel="stylesheet" href="../../../Stylehcon.css" type="text/css" />
<script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script language="javascript" type="text/javascript">
function Validateinfo()
{

if(document.getElementById('<%=FileUpload1.ClientID %>').value.length<5)
{
alert("Please Select an Excel File");
return false;
} 
var regexpr =/(.XLS|.CSV|.xls|.csv|.xlsx|.XLSX)$/;
if(document.getElementById("<%=FileUpload1.ClientID%>").value.length>3)
{
if(document.getElementById("<%=FileUpload1.ClientID%>").value.search(regexpr)==-1) 
{  
alert("Only xlsx or xls or csv Files are Allowed to Upload"); 
return false;
}
}
}
    function allownumbers(e) {
        var a = e.charCode;
        if (a == 0) { return; }
        return ((a >= 48 && a <= 57));
    }

    function FinalValidation() {
        if (document.getElementById('<%=txtPackageName.ClientID %>').value.length < 3) {
            alert("Please Enter Package Name");
            document.getElementById('<%=txtPackageName.ClientID %>').focus();
            return false;
        }

        if (document.getElementById('<%=txtCategory.ClientID %>').value.length < 3) {
            alert("Please Enter Category");
            document.getElementById('<%=txtCategory.ClientID %>').focus();
            return false;
        }

        if (document.getElementById('<%=txtA.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=txtA.ClientID%>").value, "A1 Rate")) {
                return false;
            }
        }

        if (document.getElementById('<%=txtB.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=txtB.ClientID%>").value, "A2 Rate")) {
                return false;
            }
        }

        if (document.getElementById('<%=txtC.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=txtC.ClientID%>").value, "A3 Rate")) {
                return false;
            }
        }

        if (document.getElementById('<%=txtD.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=txtD.ClientID%>").value, "A4 Rate")) {
                return false;
            }
        }

        if (document.getElementById('<%=txtE.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=txtE.ClientID%>").value, "A5 Rate")) {
                return false;
            }
        }

        if (document.getElementById('<%=txtF.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=txtF.ClientID%>").value, "A6 Rate")) {
                return false;
            }
        }

        if (document.getElementById('<%=txtG.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=txtG.ClientID%>").value, "S1 Rate")) {
                return false;
            }
        }

        if (document.getElementById('<%=txtH.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=txtH.ClientID%>").value, "S2 Rate")) {
                return false;
            }
        }

        if (document.getElementById('<%=txtI.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=txtI.ClientID%>").value, "A1 + 10% Rate")) {
                return false;
            }
        }

        if (document.getElementById('<%=txtJ.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=txtJ.ClientID%>").value, "A1 + 20% Rate")) {
                return false;
            }
        }

        return true;
    }
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" autocomplete="off">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%">
<tr class="headerContent">
<td   style="width:35%" >
Upload Package Excel Template
</td>
<td style="width:35%"> 
<asp:Button ID="btnDownloadTemp"  runat="server" Text="Download template" OnClick="btnDownloadTemp_Click" CssClass="formbutton" />
</td>
<td style="width:30%"> 
<asp:Button ID="btnAudiTrail" runat="server" Text="Audit Trail" OnClick="btnAudiTrail_Click" CssClass="formbutton" />
&nbsp;<asp:Button ID="ExcelImageBtn" runat="server" Text="Download EXCEL" CssClass="formbutton" Width="130px" OnClick="ExcelImageBtn_Click" Visible="false" /> 

</td>

</tr>

<tr  class="contentBack">
    <td class="contentbold">Mode of Package Template</td>
    <td><asp:DropDownList ID="ddlMode" runat="server" CssClass="content" Width="25%">
         <asp:ListItem Value="New" Enabled="false">New</asp:ListItem>
         <asp:ListItem Value="Existing">Existing</asp:ListItem></asp:DropDownList>
    </td>
</tr>

<tr>
<td  class="bluecontentbold" style="width:35%">
Upload Package Template Excel File <br /></td>
<td class="content">
<asp:FileUpload ID="FileUpload1" runat="server" />&nbsp;&nbsp;<asp:Button ID="UploadBTN" 
runat="server" Text="Upload" OnClick="UploadBTN_Click" CssClass="formbutton" OnClientClick="return Validateinfo();"/> 
    <asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" CssClass="formbutton" /> 
<br />
</td> 
</tr>
<tr >
<td colspan="3" align="center"><asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label><br /><br /></td>
</tr>

<tr class="headerContent2">
<td colspan="3">
<table style="width:100%" runat="server" id="tbPkgedit">
<tr class="headerContent">
<td colspan="2">Package Grade Value Edit </td>
</tr>
<tr>
<td style="width:20%; height: 76px;" rowspan="2" valign="top">
<table>
<tr>
<td>Package Name<sup>*</sup></td>
</tr>
<tr >
<td >
<asp:TextBox ID="txtPackageName" runat="server" Width="200px"></asp:TextBox> 
</td>
</tr>
<tr><td>Category<sup>*</sup></td></tr>
<tr>
<td><asp:TextBox ID="txtCategory" runat="server" Width="200px"></asp:TextBox> 
</td>
</tr>
</table>
</td>
<td style="width:80%; height: 76px;"> 
<table>
<tr>
<td style="width:10%"> A1 </td>
<td style="width:10%"> A2</td>
<td style="width:10%"> A3 </td>
<td style="width:10%"> A4 </td>
<td style="width:10%"> A5</td>
<td style="width:10%"> A6 </td>
<td style="width:10%"> S1</td>
<td style="width:10%"> S2 </td>
<td style="width:10%"> A1 + 10% </td>
<td style="width:10%"> A1 + 20%</td>
</tr>
<tr>
<td style="width:10%"> <asp:TextBox ID="txtA" runat="server" Width="70px" MaxLength="10"></asp:TextBox> </td>
<td style="width:10%"> <asp:TextBox ID="txtB" runat="server" Width="70px" MaxLength="10"></asp:TextBox> </td>
<td style="width:10%"> <asp:TextBox ID="txtC" runat="server" Width="70px" MaxLength="10"></asp:TextBox></td>
<td style="width:10%"> <asp:TextBox ID="txtD" runat="server" Width="70px" MaxLength="10"></asp:TextBox> </td>
<td style="width:10%"> <asp:TextBox ID="txtE" runat="server" Width="70px" MaxLength="10"></asp:TextBox> </td>
<td style="width:10%"> <asp:TextBox ID="txtF" runat="server" Width="70px" MaxLength="10"></asp:TextBox></td>
<td style="width:10%"> <asp:TextBox ID="txtG" runat="server" Width="70px" MaxLength="10"></asp:TextBox> </td>
<td style="width:10%"> <asp:TextBox ID="txtH" runat="server" Width="70px" MaxLength="10"></asp:TextBox></td>
<td style="width:10%"> <asp:TextBox ID="txtI" runat="server" Width="70px" MaxLength="10"></asp:TextBox> </td>
<td style="width:10%"> <asp:TextBox ID="txtJ" runat="server" Width="70px" MaxLength="10"></asp:TextBox></td>
</tr>
<tr>
<%--<td style="width:10%"> K </td>
<td style="width:10%"> L</td>
<td style="width:10%"> M </td>
<td style="width:10%"> N </td>
<td style="width:10%"> O</td>
<td  colspan="5"></td>--%>
</tr>
<tr>
<td style="width:10%"> <asp:TextBox ID="txtK" runat="server" Visible="false" Width="70px"></asp:TextBox> </td>
<td style="width:10%"> <asp:TextBox ID="txtL" runat="server"  Visible="false" Width="70px"></asp:TextBox> </td>
<td style="width:10%"> <asp:TextBox ID="txtM" runat="server" Visible="false" Width="70px"></asp:TextBox></td>
<td style="width:10%"> <asp:TextBox ID="txtN" runat="server" Visible="false" Width="70px"></asp:TextBox> </td>
<td style="width:10%"> <asp:TextBox ID="txtO" runat="server" Visible="false"  Width="70px"></asp:TextBox> </td>
<td colspan="5"></td>
</tr>
<tr>
<td><asp:Button ID="btnUpdate" runat="server" Text="Update"  CssClass="formbutton" OnClick="btnUpdate_Click" OnClientClick="return FinalValidation()" /> </td> 
<td><asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="formbutton" OnClick="btnCancel_Click" /></td>
<td colspan="8"></td>
</tr>
</table>
</td>
</tr>

</table>
</td>
 </tr>
 <tr>
 <td colspan="3" > 
 <asp:Label ID="lblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
</td>
 </tr>
 <tr>
 <td colspan="3" class="headerContent">Package Grade Value </td>
 </tr>
 <tr>
 <td colspan="3">
 <asp:GridView id="GVPackageEdit" runat="server" OnRowCommand="GVPackageEdit_RowCommand" 
 Width="100%" HorizontalAlign="Left" CssClass="content" CaptionAlign="Left" AutoGenerateColumns="False" 
 AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="PROCEDURECODE">
<Columns> 

<asp:BoundField DataField="PROCEDURE_DESCRIPTION" HeaderText="Package Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left"></asp:BoundField> 
<asp:BoundField DataField="PKG_CATEGORY" HeaderText="Category" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left"></asp:BoundField> 
<asp:BoundField DataField="A1" HeaderText="A1" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A2" HeaderText="A2" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A3" HeaderText="A3" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A4" HeaderText="A4" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A5" HeaderText="A5" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A6" HeaderText="A6" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="S1" HeaderText="S1" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="S2" HeaderText="S2" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A1 + 10%" HeaderText="A1 + 10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A1 + 20%" HeaderText="A1 + 20%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> <%--
<asp:BoundField DataField="K" HeaderText="K" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="L" HeaderText="L" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="M" HeaderText="M" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="N" HeaderText="N" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ></asp:BoundField> 
<asp:BoundField DataField="O" HeaderText="O" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> --%>
<asp:TemplateField HeaderText="Edit" HeaderStyle-Width="5%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"> 
 <ItemTemplate>
 <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditPack"  CommandArgument='<%# Eval("PROCEDURECODE")%>' Text="Edit" ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>

 <ASP:HYPERLINKFIELD HeaderText="Audit Trail" HeaderStyle-Width="8%"  HeaderStyle-HorizontalAlign="Center" text="Audit Trail" Target="_blank" datanavigateurlfields="PROCEDURECODE" datanavigateurlformatstring="PackageGradeEditAuditrail.aspx?procode={0}"></ASP:HYPERLINKFIELD>         
 
 <asp:TemplateField HeaderText="Govt Procedure" HeaderStyle-Width="5%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"> 
 <ItemTemplate>
 <asp:LinkButton ID="lnkGovtProc" runat="server" CommandName="GovtProc"  CommandArgument='<%# Eval("PROCEDURECODE")%>' Text='<%# Eval("GOVTPROC")%>' ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>

</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left"  />
<AlternatingRowStyle BackColor="GhostWhite"  />
</asp:GridView>
 </td> 
 </tr>

</table>
</form>
</body>
</html>
