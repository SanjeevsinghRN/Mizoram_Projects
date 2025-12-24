<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsResettlementProcess.aspx.cs" Inherits="CGHS_ClaimsResettlementProcess" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Online Insurance Claims Resettlement</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<!--<script type="text/javascript" src="../dhtmlwindow/dhtmlwindow.js"></script>-->
<script type="text/javascript" src="../dhtmlwindow/dhtmlwindow_1.js"></script>
<link rel="stylesheet" href="../dhtmlwindow/dhtmlwindow.css" type="text/css" />
<script type="text/javascript" src="../HISClientValidate.js"> </script>
<script type="text/javascript" src="../LoginValidate.js"> </script>
<script type="text/javascript" language="javascript">
    function DonotKeyPress(eventRef) {
        var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
        return false;
    }

    function DonotKeyDown(eventRef) {
        var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;

        if (keyCode == 8 || keyCode == 46)
            return false;
    }

    function validate(thisObject) {
        var inputAppAmount = thisObject.value;
        if (inputAppAmount.length > 0) {
            var additionalAmount = 0;
            if (document.getElementById('<%=lblAdditionalPercentage.ClientID%>').innerHTML.length > 0) {
                var percentage = document.getElementById('<%=lblAdditionalPercentage.ClientID%>').innerHTML;
                additionalAmount = parseInt(parseInt(inputAppAmount, 10) * (parseInt(percentage, 10) / 100), 10);
                document.getElementById('<%=lblAdditionalAmount.ClientID %>').value = additionalAmount;
            }
            document.getElementById('<%=txtResetAmt.ClientID%>').value = parseInt(inputAppAmount, 10) + parseInt(additionalAmount, 10);
            var input = document.getElementById('<%=txtResetAmt.ClientID%>').value;

            if (input.length <= 0) {
                document.getElementById('<%=txtResetAmt.ClientID%>').value = "";
                document.getElementById('<%=lblAdditionalAmount.ClientID %>').value = "";
            }
        }
    }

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
    function FinalValidate() {

        var appAmt_ch = document.getElementById('<%=TxtAmount_CH.ClientID%>').value;
        if (appAmt_ch.length == 0) {
            alert("Please Enter Resettlement Amount");
            return false;
        }
        if (appAmt_ch.length > 0) {
            if (!isNumeric(appAmt_ch, "Resettlement Amount")) {
                return false;
            }
        }
        if (appAmt_ch <= 0) {
            alert("Claim Resettlement Amount should be greater than 0 ");
            return false;
        }

        var appAmt = document.getElementById('<%=txtResetAmt.ClientID%>').value;
        if (appAmt.length == 0) {
            alert("Please Enter Resettlement Amount");
            return false;
        }

        if (appAmt.length > 0) {
            if (!isNumeric(appAmt, "Resettlement Amount")) {
                return false;
            }
        }
        if (appAmt <= 0) {
            alert("Claim Resettlement Amount should be greater than 0 ");
            return false;
        }

        var dblBalAmount = document.getElementById('<%=lblBalanceAmt.ClientID %>').innerHTML;
        var hdnallow = document.getElementById('<%=hddnallow.ClientID %>').value;
        if (hdnallow == "0" || hdnallow == "") {
            if (isNumeric(dblBalAmount, "Balance Amount")) {
                if (parseInt(appAmt_ch) > parseInt(dblBalAmount)) {
                    alert("Claim Resettlement Amount should be less than or equal to " + dblBalAmount);
                    return false;
                }
            }
        }

        var result = document.getElementById('<%=lblclaimBillAmt.ClientID%>').innerHTML;
        if (isNumeric(result, "Claim Bill Amount")) {

            var billamt_new = 0;
            if (parseInt(percentage, 10) > 0) {
                billamt_new = parseInt(billamt, 10) + (parseInt(billamt, 10) * (parseInt(percentage, 10) / 100));
            }
            else {
                billamt_new = billamt;
            }

            if (parseInt(appAmt) > parseInt(billamt_new)) {
                alert("Claim Resettlement Amount cannot Exceed the Requested Amount");
                return false;
            }
        }

        var balamt = document.getElementById('<%=lblPkgBuffer.ClientID%>').innerHTML;
        if (isNumeric(balamt, "Remaining Sum Assured")) {
            if (parseInt(appAmt) > parseInt(balamt)) {
                lblMsg.Text = "Claim Resettlement Amount cannot Exceed the Remaining Amount !!!";
                return false;
            }
        }

        var preauthamt = document.getElementById('<%=lblPreauthAppAmt.ClientID%>').innerHTML;
        var appFile = document.getElementById('<%=lnkCommteAppFile.ClientID%>').innerHTML;
        if (isNumeric(preauthamt, "Preauth Approved Amount")) {

            var preauthamt_new = 0;
            if (parseInt(percentage, 10) > 0) {
                preauthamt_new = parseInt(preauthamt, 10) + (parseInt(preauthamt, 10) * (parseInt(percentage, 10) / 100));
            }
            else {
                preauthamt_new = preauthamt;
            }

            if (parseInt(preauthamt_new) > 0 && parseInt(appAmt) > 0 && appFile.Length == 0 && parseInt(appAmt) > parseInt(preauthamt_new)) {
                lblMsg.Text = "Claim Resettlement Amount Cannot Exceed The Preauth Amount !!!";
                return false;
            }
        }

        if (document.getElementById('<%=txtAppRemarks.ClientID%>').value.length < 3) {
            alert("Please Enter Remarks");
            return false;
        }
        if (document.getElementById('<%=txtAppRemarks.ClientID %>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById('<%=txtAppRemarks.ClientID %>').value, "Remarks")) {
                return false;
            }
        }

        if (document.getElementById("<%=fileApprovedDocs.ClientID%>").value.length == 0) {
            alert("Please Upload Resettlement Approved Document");
            return false;
        }

        ValidateFileExt();

        document.getElementById('<%=btnProcess.ClientID%>').style.visibility = 'hidden';
        timeoutid = setTimeout("document.getElementById('<%=btnProcess.ClientID%>').style.visibility='visible';", 60000);
        return true;
    }
function ValidateFileExt()
{
//var regexpr=/(.JPG|.JPEG|.DOC|.DOCX|.jpeg|.jpg|.doc|.docx)$/;
var regexpr=/(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
var fileEmpty='';
if (document.getElementById("<%=fileApprovedDocs.ClientID%>").value.length > 2)
{
if (document.getElementById("<%=fileApprovedDocs.ClientID%>").value.search(regexpr)==-1) 
{
 alert("Only jpeg,jpg and pdf File Format is Allowed !!");
 document.getElementById("<%=fileApprovedDocs.ClientID%>").value='';
 document.getElementById("<%=fileApprovedDocs.ClientID%>").focus();
 return false;
}
}

// added by karthi 28/04/2014
var upload_size = '<%=ViewState["upload_size"]%>';
var upload_size_mb = Math.floor(upload_size/1024);
upload_size_mb = Math.floor(upload_size_mb/1024);
if(parseInt(document.getElementById("<%=fileApprovedDocs.ClientID%>").files[0].size )>upload_size)
{
 alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed ... ');
 return false;
}
}

    function HideButton() {

        document.getElementById('<%=btnProcess.ClientID%>').style.visibility = 'hidden';
        timeoutid = setTimeout("document.getElementById('<%=btnProcess.ClientID%>').style.visibility='visible';", 60000);
        return true;
    }

</script>
</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" autocomplete="off">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table  width="100%" class="content">
<tr  class="headerContent">
<td style="width: 100%;" colspan="4">Claims Resettlement For &nbsp<asp:Label ID="lblRefno" runat="server"></asp:Label></td>
</tr>
<tr>
<td style="width: 25%;" class="contentField">Patient Name</td>
<td style="width: 25%;"><asp:Label ID="lblPatientName" runat="server"></asp:Label></td>
<td class="contentField" style="width: 25%;">Hospital</td>
<td style="width: 25%;"><asp:Label ID="lblHospital" runat="server"></asp:Label></td>
</tr>
<tr>
<td  class="contentField">Card No</td>
<td ><asp:Label ID="lblCardNo" runat="server"></asp:Label></td>
<td class="contentField">Zone</td>
<td><asp:Label ID="lblZone" runat="server"></asp:Label></td>
</tr>

<tr>
<td  class="contentField">Urn No <asp:HiddenField ID="hddnallow" runat="server" /></td>
<td ><asp:Label ID="lblUrnNo" runat="server"></asp:Label></td>
<td class="contentField">Commite Approved File</td>
<td><asp:LinkButton ID="lnkCommteAppFile" runat="server"></asp:LinkButton></td>
</tr>

<tr>
<td  class="contentField">Preauth Approved Amount</td>
<td ><asp:Label ID="lblPreauthAppAmt" runat="server"></asp:Label></td>
<td class="contentField">Claim Bill Amount</td>
<td><asp:Label ID="lblclaimBillAmt" runat="server"></asp:Label></td>
</tr>

<tr>
<td  class="contentField">Claim Approved Amount</td>
<td ><asp:Label ID="lblClaimAppAmt_Actual" runat="server"></asp:Label></td>
<td class="contentField">Balance Amount</td>
<td><asp:Label ID="lblBalanceAmt" runat="server" CssClass="bluecontentbold"></asp:Label></td>
</tr>

<tr>
<td  class="contentField">Final Claim Approved Amount</td>
<td ><asp:Label ID="lblClaimAppAmt" runat="server"></asp:Label></td>
<td class="contentField"></td>
<td></td>
</tr>

<tr class="contentBack">
<td class="contentField">First Submission Time</td>
<td><asp:Label ID="lblFirstSubmitTime" runat="server"></asp:Label>&nbsp;&nbsp;<asp:CheckBox ID="chkFirstSubmitTime" runat="server" Text="Verified" /></td>
<td class="contentField"></td>
<td></td>
</tr>

<tr class="gridheader" runat="server" id="TR_PackageBuffer">
<td width="10%">Package Buffer<asp:Label ID="lblCmoBuffer" runat="server"></asp:Label><asp:Label ID="lblCHBuffer" runat="server" ></asp:Label></td>
<td width="35%">Policy Sum Assured / Max Buffer</td>
<td width="45%">Total Claimed Amount / Requested Amount</td>
<td width="10%">Remaining Sum Assured</td>
</tr>
<tr runat="server" id="TR72" class="blueContentbold">
<td><asp:Label ID="lblIsPkgBuffer" runat="server" ></asp:Label><asp:Label ID="lblIsCmoBuffer" runat="server" ></asp:Label>
    <asp:Label ID="lblIsCHBuffer" runat="server" ></asp:Label></td>
<td><asp:Label ID="lblPolicySum" runat="server"></asp:Label>
<input type="hidden" id="Hidden3" runat="server" />
</td>
<td><asp:Label ID="lblTotalClaimed" runat="server"></asp:Label><asp:HiddenField ID="hidTotalClaimed" runat="server"/><asp:HiddenField ID="hidPackageRateBuffer" runat="server" /></td>
<td><asp:Label ID="lblPkgBuffer" runat="server"></asp:Label></td>
</tr>

<tr>
    <td class="contentField">Resettlement Amount <sup>*</sup></td>
    <td><asp:TextBox ID="TxtAmount_CH" runat="server" MaxLength="12" onkeyup="return validate(this);" ></asp:TextBox></td>
    <td class="contentField">
        <asp:Label runat="server" ID="lblAdditionalPercentageHead"  CssClass="bluecontentbold" Text=""></asp:Label>  
        <asp:Label runat="server" ID="lblAdditionalPercentage"  CssClass="bluecontentbold" Text=""></asp:Label>
        <asp:HiddenField runat="server" ID="lblHospOwnerType"  Value=""></asp:HiddenField>
    </td>
    <td><asp:TextBox runat="server" ID="lblAdditionalAmount" Visible="false"></asp:TextBox></td>
</tr>

<tr>
<td class="contentField">Final Resettlement Amount <sup>*</sup></td>
<td><asp:TextBox ID="txtResetAmt" runat="server" Width="95%" MaxLength="12"></asp:TextBox></td>
<td class="contentField">Resettlement Approved Document<sup>*</sup></td>
<td><asp:FileUpload ID="fileApprovedDocs" runat="server" onchange="return ValidateFileExt();"/></td>
</tr>
<tr>
<td class="contentField">Remarks<sup>*</sup></td>
<td colspan="3"><textarea id="txtAppRemarks" runat="server" rows="4" cols="3" style="width: 98%;"></textarea></td>
</tr>
<tr>
<td colspan="4" align="center">
<asp:Button ID="btnProcess" CssClass="formbutton" Text="Process" runat="server" Width="120px" OnClick="btnProcess_Click" Visible="false"/>
</td>
</tr>
<tr>
<td colspan="4" align="center">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional"> 
<contenttemplate> 
<asp:Label ID="lblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
</contenttemplate>
<Triggers> 
<asp:PostBackTrigger ControlID="btnProcess" />
</Triggers> 
</asp:UpdatePanel> 
<asp:GridView ID="gdvResettlement" CssClass="contents" runat="server" Width="100%" RowStyle-HorizontalAlign="Center"
AutoGenerateColumns="False" OnRowCommand="gdvResettlement_RowCommand">
<AlternatingRowStyle BackColor="GhostWhite" />
<Columns>
<asp:BoundField DataField="RESET_REFNO" HeaderText="Ref No" />
<asp:BoundField DataField="RESETTLEMENT_AMT" HeaderText="Resettlement Amt." />
<asp:BoundField DataField="PAYMENTSTATUS" HeaderText="Payment Status" />
<asp:BoundField DataField="REMARKS" HeaderText="Remarks" />
<asp:BoundField DataField="CREATEDBY" HeaderText="Created By" />
<asp:BoundField DataField="CREATEDON" HeaderText="Created On" />
<asp:TemplateField HeaderText="Uploaded File">
<ItemTemplate>
<asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" CommandArgument='<%# Eval("RESETTLEMENT_FILE")%>'
Text='<%# Eval("RESETTLEMENT_FILE")%>'></asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>
</Columns>
<HeaderStyle CssClass="headerContent" />
</asp:GridView>

</td>
</tr>
</table>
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
</form>
</body>
</html>
