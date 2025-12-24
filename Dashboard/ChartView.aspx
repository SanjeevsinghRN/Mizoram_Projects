<%@ Page Title="" Language="C#" MasterPageFile="~/DashBoard/HS_Report_User.master" AutoEventWireup="true" CodeFile="ChartView.aspx.cs" Inherits="DashBoard_ChartView" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script src="DashboardJs/Chart.min.js" type="text/javascript"></script>  

<table style="width:100%;background:white" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">

<tr class="chart_head" style="display:none">
    <td colspan="2">PREAUTH SUBMITTED</td>
    <td colspan="2">PREAUTH APPROVED</td>
    <td colspan="2">CLAIMS SUBMITTED</td>
    <td colspan="2">CLAIMS APPROVED</td>
    <td colspan="2">CLAIMS PAID</td>
</tr>

<tr class="chart_subhead" style="display:none">
    <td style="width:9%">Total<br />26893153</td>
    <td style="width:9%">25-05-2020<br />7896</td>
    <td style="width:9%">Total<br />26893153</td>
    <td style="width:9%">25-05-2020<br />7896</td>
    <td style="width:9%">Total<br />26893153</td>
    <td style="width:9%">25-05-2020<br />7896</td>
    <td style="width:9%">Total<br />26893153</td>
    <td style="width:9%">25-05-2020<br />7896</td>
    <td style="width:9%">Total<br />26893153</td>
    <td style="width:9%">25-05-2020<br />7896</td>
</tr>

<tr class="chart_subhead">
    <td style="width:9%"></td>
    <td style="width:9%"></td>
    <td style="width:9%"></td>
    <td style="width:9%"></td>
    <td style="width:9%"></td>
    <td style="width:9%"></td>
    <td style="width:9%"></td>
    <td style="width:9%"></td>
    <td style="width:9%"></td>
    <td style="width:9%"></td>
</tr>

<tr>
    <td colspan="4" valign="top"><asp:Literal ID="ltChart_HospitalOWnerType" runat="server"></asp:Literal></td>
    <td colspan="6" valign="top"><asp:Literal ID="ltChart_OwnerType_PreauthApproved" runat="server"></asp:Literal></td>
</tr>

<tr>
    <td colspan="4" valign="top"><asp:Literal ID="ltChart_PreauthStaus" runat="server"></asp:Literal></td>
    <td colspan="6" valign="top"><asp:Literal ID="ltChart_PreauthStaus_bar" runat="server"></asp:Literal></td>
</tr>

<tr style="display:none">
    <td colspan="4" valign="top"><asp:Literal ID="ltChart" runat="server"></asp:Literal></td>
    <td colspan="6" valign="top"><asp:Literal ID="ltChartPrauth" runat="server"></asp:Literal></td>
</tr>

<tr>
    <td colspan="4" valign="top"><asp:Literal ID="ltChartPreauthZoneOwnerType" runat="server"></asp:Literal></td>
    <td colspan="6" valign="top"><asp:Literal ID="ltChartPreauthZoneServiceType" runat="server"></asp:Literal></td>
</tr>

<tr>
    <td colspan="4" valign="top"><asp:Literal ID="ltChartSpeciality" runat="server"></asp:Literal></td>
    <td colspan="6" valign="top"><asp:Literal ID="ltChartTNPopulation" runat="server"></asp:Literal></td>
</tr>


<tr>
    <td colspan="4" valign="top"><asp:Literal ID="ltChartSample" runat="server"></asp:Literal></td>
    <td colspan="6" valign="top"><asp:Literal ID="ltChartSpecialityPie" runat="server"></asp:Literal></td>
</tr>

    

</table>


</asp:Content>