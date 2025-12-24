<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_TpaHospPackageData.aspx.cs" Inherits="OP_PPN_OP_TpaHospPackageData" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Payer ProviderPackage Rates</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<script type="text/javascript" src="../HISClientValidate.js"> </script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
function validation() {
       var IsValid = true;
       if (document.getElementById('<%=Textsearch.ClientID %>').value.length < 3) {
            alert("Please Enter min 3 characters");
            document.getElementById('<%=Textsearch.ClientID %>').focus();
            IsValid = false;
        }
        if (IsValid && document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search");
        }
        return IsValid;
        }
        function FinalValidation() {
            var IsValid = true;
            if (IsValid && document.getElementById('<%=PackageRateGW.ClientID%>')) {
                 if (IsValid && document.getElementById('<%=PackageRateGW.ClientID%>').value.length > 0) {
                     IsValid = isDouble(document.getElementById("<%=PackageRateGW.ClientID%>"), "Package Rate (General Ward)");
                 }
            }
            if (IsValid && document.getElementById('<%=PackageRateSP.ClientID%>')) {
                 if (IsValid && document.getElementById('<%=PackageRateSP.ClientID%>').value.length > 0) {
                     IsValid = isDouble(document.getElementById("<%=PackageRateSP.ClientID%>"), "Package Rate (Semi-Private)");
                 }
            }
            if (IsValid && document.getElementById('<%=PackageRateP.ClientID%>')) {
                 if (IsValid && document.getElementById('<%=PackageRateP.ClientID%>').value.length > 0) {
                     IsValid = isDouble(document.getElementById("<%=PackageRateP.ClientID%>"), "Package Rate (Private)");
                 }
            }
            if (!IsValid) {
                return false;
            }
        }
</script>
<script type="text/javascript" language="javascript">

function validate_checkbox(rdo)
{
all=document.getElementsByTagName("input");
count=0;

for(i=0;i<all.length;i++)
{
if(all[i].type=="checkbox")
{

if(all[i].checked==true)
{
count++;
}
}
}

if(count>1)
{
for(i=0;i<all.length;i++)
{
if(all[i].type=="checkbox")
{
all[i].checked=false; 
} 
}
}
if(count!=0)
{
rdo.checked=true;
}

} 
function Cancel_all()
{ 
document.getElementById('<%=BtnSave.ClientID%>').style.visibility='hidden';
document.getElementById('<%=BTN_Cancel.ClientID%>').style.visibility='hidden';
document.getElementById('<%=PackageRateTable.ClientID%>').style.visibility='hidden';
} 
function ValidateFile()
{
if(document.getElementById('<%=FileUpload1.ClientID %>').value.length<5)
{
alert("Please Select a Valid Excel File");
return false;
} 
    //var regexpr=/(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
    var regexpr = /(.XLS|.CSV|.xls|.csv)$/;
        var control=new Array("<%=FileUpload1.ClientID%>");
        var flag=true; 
        // added by karthi 28/04/2014
        var upload_size = '<%=ViewState["upload_size"]%>';
        var upload_size_mb = Math.floor(upload_size/1024);
        upload_size_mb = Math.floor(upload_size_mb/1024);
       for(i=0;i<1;i++)
       { 
           if (IsValid && document.getElementById(control[i]))
          {
               if (IsValid && document.getElementById(control[i]).value.length > 3)
             {
                   if (IsValid && document.getElementById(control[i]).value.search(regexpr) == -1)
               {
                 flag=false;
                 break;
               }
               // added by karthi 28/04/2014 
                   if (IsValid && parseInt(document.getElementById(control[i]).files[0].size) > upload_size)
                {
                 alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                 IsValid = false;
                 break;
                }
            }
            var upload_filelength = '<%=ViewState["upload_filelength"]%>';
               if (IsValid && parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                   alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                   IsValid = false;
      	    }
          }
        } 
     if(!flag)
     {
         alert("Only xls or csv Files are Allowed to Upload");
         IsValid = false;
     }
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
<form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
<table  style="width:100%" class="content">
<tr>
<td class="headerContent" colspan="2">
<%--Package Rates By Payer:--%>
<asp:Label ID="LblHeaderName" runat="server"></asp:Label>
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
</td>
</tr>
<tr >
<td align="center" colspan="2" id="TR_PackageSearch" runat="server" visible="false">
<asp:TextBox ID="Textsearch" runat="server" Width="30%" MaxLength="50"></asp:TextBox>&nbsp;
<asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="Formbutton" OnClientClick="return validation();" OnClick="BtnSearch_Click" />
</td>
</tr>
<tr id="TR_PackageUpload" runat="server" visible="false">
<td class="contentbold" style="width:50%;">
Upload New Package Rate Excel File</td>
<td >
<asp:FileUpload ID="FileUpload1" runat="server" /> 
<asp:Button ID="UploadBTN" runat="server" Text="Upload" OnClick="UploadBTN_Click" CssClass="formbutton" OnClientClick="return ValidateFile();" />
&nbsp;&nbsp;&nbsp;<asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" CssClass="formbutton" />
</td>
</tr>
<tr id="TR_PackageUpdate" runat="server" visible="false">
<td colspan="2" style="background-color:#f8f8ff">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="PackageRateTable" runat="server">
<tr class="headerContent" >
<td style="width:34%">
Name Of Investigation / Treatment Procedure</td>
<td style="width:22%">
Package Rate (General Ward)</td>
<td style="width:22%">
Package Rate (Semi-Private)</td>
<td style="width:22%">
Package Rate (Private)</td> 
</tr>
<tr>
<td >
<asp:Label ID="ProcedureLBL" runat="server" CssClass="bluecontentbold" ></asp:Label>
</td> 
<td >
<asp:TextBox ID="PackageRateGW" runat="server" MaxLength="10" Width="150px"></asp:TextBox>
<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="PackageRateGW"
ErrorMessage="Enter No" ValidationExpression="^[0-9]*(\.)?[0-9]+$" Font-Size="XX-Small">Enter Rate in Numbers</asp:RegularExpressionValidator>
</td>
<td >
<asp:TextBox ID="PackageRateSP" runat="server" MaxLength="10" Width="150px"></asp:TextBox>
<asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="PackageRateSP"
ErrorMessage="Enter No" ValidationExpression="^[0-9]*(\.)?[0-9]+$" Font-Size="XX-Small">Enter Rate in Numbers</asp:RegularExpressionValidator>
</td>
<td >
<asp:TextBox ID="PackageRateP" runat="server" MaxLength="10" Width="150px"></asp:TextBox>
<asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="PackageRateP"
ErrorMessage="Enter No" ValidationExpression="^[0-9]*(\.)?[0-9]+$" Font-Size="XX-Small">Enter Rate in Numbers</asp:RegularExpressionValidator>
</td>
</tr>
<tr>
<td align="center" class="contentbold" colspan="4" style="background-color:#f8f8ff"> 
<asp:Button ID="BtnSave" runat="server" Text="Update" OnClick="BtnSave_Click" OnClientClick="return FinalValidation();" CssClass="formbutton" />
&nbsp; &nbsp; 
<input type="button" id="BTN_Cancel" value="Cancel" onclick="Cancel_all()" runat="server" class="formbutton" />
</td> 
</tr>
</table>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GridViewUploadPaymentFileListing" /> 
</Triggers> 
</asp:UpdatePanel> 
</td>
</tr>
<tr>
<td colspan="2" style="height:500px; vertical-align:top">
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView ID="GridViewUploadPaymentFileListing" runat="server" 
AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" CaptionAlign="Left"
CssClass="content" HorizontalAlign="Left" 
Width="100%" OnSelectedIndexChanged="GridViewUploadPaymentFileListing_SelectedIndexChanged" DataKeyNames="PROCEDURE_CODE" OnRowDataBound="GridViewUploadPaymentFileListing_RowDataBound" 
AllowPaging="true" OnPageIndexChanging="GridViewUploadPaymentFileListing_PageIndexChanging" PageSize="20" >
<Columns>
<asp:BoundField DataField="PROCEDURE_DESCRIPTION" HeaderText="Name Of Investigation / Treatment Procedure" ></asp:BoundField>
<asp:BoundField DataField="Rate_GeneralWard" HeaderText="Package Rate (General Ward)" />
<asp:BoundField DataField="Rate_SemiPvt" HeaderText="Package Rate (Semi-Private)" />
<asp:BoundField DataField="Rate_Pvt" HeaderText="Package Rate (Private)" />
 <asp:BoundField DataField="UPDATEDBY" HeaderText="Created By" /> 
 <asp:BoundField DataField="UPDATEDON" HeaderText="Created On" /> 
<asp:CommandField ShowSelectButton="True" SelectText="Update" /> 
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnSave" /> 
</Triggers> 
</asp:UpdatePanel> 
</td> </tr>
</table>
</form>
</body>
</html>
