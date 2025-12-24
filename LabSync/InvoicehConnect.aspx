<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InvoicehConnect.aspx.cs" Inherits="hConnect_HShConBill_Hosp" EnableSessionState="ReadOnly" EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title>hConnect: Hospital Billing </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<style type="text/css">
.break (pagebreak-after: always)
</style>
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
<body ondragstart="return false" draggable="false" style="text-align:center">
 <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
 <table style="width:790px; text-align:left" cellpadding="0" cellspacing="0" class="contents">
<tr >
<td style="border-bottom:1.5px solid #7e9fff;">
<img alt="Remedinet" src="../images/logo.png" />
</td>
<td style="width:720px;border-bottom:1.5px solid #7e9fff;" >
<table style="width:100%;">
<tr >
<td class="headerContent2">
 &nbsp;Platform Usage Bill for Online Appointment Scheduling for Consultation, Health Check and Diagnostics.
</td>
</tr>
</table>
</td>
</tr>

<tr>
<td colspan="2" style="width:100%" >
<br />
<table style="width:100%" class="contents">
<tr>
<td style="width:25%" class="contentbold">
To Finance Manager
</td>
<td style="width:25%">
</td>
<td style="width:25%" class="contentbold">
Business Customer ID
</td>
<td style="width:25%">
<asp:Label ID="LblCustId" runat="server" ></asp:Label>
</td>
</tr>
<tr>
<td colspan="2">
 <asp:Label ID="LblEntityName" runat="server" ></asp:Label> 
 
</td>
 
<td class="contentbold">
Bill ID
</td>
<td>
<asp:Label ID="LblBillId" runat="server" ></asp:Label>
</td>
</tr>
<tr>
<td colspan="2">
<asp:Label ID="LblEntityAddress" runat="server" ></asp:Label>
</td>
<td class="contentbold">
 Bill Date</td>
<td>
<asp:Label ID="LblBillDate" runat="server" ></asp:Label>
</td>
</tr>
 <tr>
 <td>
 <asp:Label ID="LblEntityPhone" runat="server" ></asp:Label> 
 </td>
 <td>
 </td>
 <td class="contentbold">
 Bill Period</td>
 <td>
 <asp:Label ID="LblBillPeriod" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td>
 </td>
 <td>
 </td>
 <td class="contentbold">
 Earlier Due Amount (INR)</td>
 <td>
 <asp:Label ID="LblEarlierDueAmt" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td>
 </td>
 <td>
 </td>
 <td class="contentbold">
 Total Bill Amount (INR)</td>
 <td>
 <asp:Label ID="LblTotalBill" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Remedinet IT PAN No.</td>
 <td>
 AABCH6997H</td>
 <td class="contentbold">
 Service Tax Registration No.</td>
 <td>
 AABCH6997HST001</td>
 </tr>
 <tr class="headerContent2">
 <td colspan="4" style="height:40px" >
 Summary of Usage Charges
 </td>
 </tr>
 <tr class="contentbold">
 <td>
 Appointment Type
 </td>
 <td>
 Usage</td>
 <td>
 Charges</td>
 <td>
 Implementation Fees
 </td>
 </tr>
 <tr>
 <td>
 Consultation
 </td>
 <td>
 <asp:Label ID="LblTotalCons" runat="server" ></asp:Label>
 </td>
 <td>
 <asp:Label ID="LblChargesCons" runat="server" ></asp:Label>
 </td>
 <td>
 <asp:Label ID="LblFeesCons" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td>
 Diagnostics
 </td>
 <td>
 <asp:Label ID="LblTotalDiag" runat="server" ></asp:Label>
 </td>
 <td>
 <asp:Label ID="LblChargesDiag" runat="server" ></asp:Label>
 </td>
 <td>
 <asp:Label ID="LblFeesDiag" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td>
 Health-CheckUp</td>
 <td>
 <asp:Label ID="LblTotalHealth" runat="server" ></asp:Label>
 </td>
 <td>
 <asp:Label ID="LblChargesHealth" runat="server" ></asp:Label>
 </td>
 <td>
 <asp:Label ID="LblFeesHealth" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Service Tax</td>
 <td>
 <asp:Label ID="LblSerTax" runat="server" ></asp:Label>
 </td>
 <td>
 </td>
 <td>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Total Bill Amount</td>
 <td>
 <asp:Label ID="LblTotalBill1" runat="server" ></asp:Label>
 </td>
 <td>
 </td>
 <td>
 </td>
 </tr>
 
 <tr>
 <td colspan="4" align="center" valign="bottom" style="height:200px">
 <hr />
 Remedinet Technologies Private Limited. 
 <br />
 Website: www.remedinet.com;&nbsp; Phone:+91-80-41466566;&nbsp; Email: nithya.k@remedinet.com 
 </td>
 </tr>
</table>

</td>
</tr>
</table>
<br class="break" /> 
<table class="content" style="width:790px; text-align:left">
<tr class="headerContent2">
 <td style="width:100%; height:40px">
 
 Bill Break-Up 
 </td>
 </tr>
<tr class="headerContent2">
<td style="height:40px">
Consultation: Total Charge: <asp:Label ID="LblChargesCons1" runat="server" ></asp:Label> 
</td>
</tr>
<tr>
<td>
<asp:GridView CssClass="content" ID="MisGridView" runat="server" Width="100%"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" >
 <Columns> 
 <asp:BoundField HeaderText="Consultant" DataField="consultantid" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField HeaderText="Total Cases" DataField="healthchk_pkgname" />
 <asp:BoundField HeaderText="Reported Cases" DataField="DIAGNOSTICTEST" >
 </asp:BoundField> 
 <asp:BoundField HeaderText="Cancelled" DataField="STATUS" SortExpression="STATUS" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField HeaderText="Total Charge" DataField="healthchk_pkgname" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 </asp:GridView>
</td>
</tr>
<tr class="headerContent2">
<td style=" height:40px">
 
Diagnostic: Total Charge: <asp:Label ID="LblChargesDiag2" runat="server" ></asp:Label> 
</td>
</tr>
<tr>
<td>
<asp:GridView CssClass="content" ID="GridView1" runat="server" Width="100%"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" >
 <Columns>
 
 <asp:BoundField HeaderText="Diagnostic Test" DataField="consultantid" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField HeaderText="Total Cases" DataField="healthchk_pkgname" />
 <asp:BoundField HeaderText="Reported Cases" DataField="DIAGNOSTICTEST" >
 </asp:BoundField>
 
 <asp:BoundField HeaderText="Cancelled" DataField="STATUS" SortExpression="STATUS" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField HeaderText="Total Charge" DataField="healthchk_pkgname" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 
 </asp:GridView>
</td>
</tr>
<tr class="headerContent2">
<td style="height:40px"> 
Health-CheckUp: Total Charge: <asp:Label ID="LblChargesHealth1" runat="server" ></asp:Label> 
</td>
</tr>
<tr>
<td>
<asp:GridView CssClass="content" ID="GridView2" runat="server" Width="100%"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" >
 <Columns>
 
 <asp:BoundField HeaderText="Health-CheckUp" DataField="consultantid">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField HeaderText="Total Cases" DataField="healthchk_pkgname" />
 <asp:BoundField HeaderText="Reported Cases" DataField="DIAGNOSTICTEST" >
 </asp:BoundField>
 
 <asp:BoundField HeaderText="Cancelled" DataField="STATUS" SortExpression="STATUS" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField HeaderText="Total Charge" DataField="healthchk_pkgname" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 </asp:GridView>
</td>
</tr>
</table>
 </form>
</body>
</html>
