<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ICRReport.aspx.cs" Inherits="Dashboard_ICRReport" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>TNCMCHIS-14H Period ICR</title>
    <style>
        table {
            border-collapse: collapse;
            width: 100%;
        }
        th, td {
            border: 1px solid black;
            text-align: center;
            padding: 4px;
        }
        th {
            background-color: #f2f2f2;
        }
        .repeater-table {
    border-collapse: collapse;
    width: 100%;
    font-family: Arial, sans-serif;
    font-size: 13px;
    table-layout: fixed; /* Keeps columns fixed-width and aligned */
}

/* Header cells */
.repeater-table th {
    background-color: deepskyblue;
    border: 1px solid white;
    padding: 6px 8px;
    text-align: center;
    vertical-align: middle;
    font-weight: bold;
    white-space: nowrap;
}

/* Data cells */
.repeater-table td {
    border: 1px solid #bbb;
    padding: 6px 8px;
    vertical-align: middle;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

/* Alternate row colors */
.repeater-table tr:nth-child(even) {
    background-color: #fafafa;
}

/* Numeric column alignment */
.repeater-table td.num {
    text-align: right;
}

/* First column left-aligned */
.repeater-table td:first-child {
    text-align: left;
}

/* Hover effect */
.repeater-table tr:hover {
    background-color: deepskyblue;
}

/* Column widths (optional) */
.repeater-table th:nth-child(1),
.repeater-table td:nth-child(1) { width: 50px; }
.repeater-table th:nth-child(2),
.repeater-table td:nth-child(2) { width: 120px; }

.my-button {
    background: linear-gradient(135deg, #4CAF50, #45a049);
    color: white;
    border: none;
    padding: 10px 20px;
    font-size: 15px;
    border-radius: 6px;
    cursor: pointer;
    transition: all 0.3s ease;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.my-button:hover {
    background: linear-gradient(135deg, #45a049, #3e8e41);
    box-shadow: 0 6px 8px rgba(0, 0, 0, 0.15);
    transform: translateY(-2px);
}

.my-button:active {
    transform: translateY(0);
    box-shadow: 0 3px 5px rgba(0, 0, 0, 0.2);
}
.styledDDL {
    width: 250px;          /* Custom width */
    padding: 6px;          /* Space inside */
    border: 2px solid #4CAF50;
    border-radius: 6px;    /* Rounded corners */
    font-size: 14px;
    background-color: #f8f8f8;
    color: #333;
    transition: 0.3s ease;
}

.styledDDL:hover {
    border-color: #2E8B57;
    background-color: #fff;
}

.styledDDL:focus {
    outline: none;
    border-color: #1E90FF;
    background-color: #f0f8ff;
}
.custom-grid {
    border-collapse: collapse;
    width: 100%;
    font-family: Arial, sans-serif;
    font-size: 12px;
    text-align: center;
}

.custom-header {
    background-color: deepskyblue;
    color: white;
    border: 1px solid #ccc;
    padding: 5px;
    font-weight: bold;
    white-space: normal;
}

.custom-grid td {
    border: 1px solid #ccc;
    padding: 4px;
}

.custom-grid td.numeric {
    text-align: right;
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2 style="text-align:center;">TNCMCHIS-14H Period ICR as on 12-08-2025</h2>
        <h3 style="text-align:center;">Without PMJAY</h3>
        <div style="float:left"><asp:DropDownList ID="ddlreports" CssClass="styledDDL" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlreports_SelectedIndexChanged">
        <asp:ListItem Text="ICR REPORT 100%" Value="ICR100"></asp:ListItem>
    <asp:ListItem Text="ICR REPORT 90%" Value="ICR90"></asp:ListItem>
    <asp:ListItem Text="Summery" Value="Summery"></asp:ListItem>
</asp:DropDownList> &nbsp; <asp:Label ID="ldlreport" runat="server" Text=""></asp:Label></div>
        <div style="float:right;"><asp:Button ID="btnexport" CssClass="my-button" OnClick="btnexport_Click" runat="server" Text="Export Excel" /></div>
              <div id="repter1" runat="server" style="display:none">  <table class="repeater-table" >            
            <thead>
                
                <tr>
                    <th rowspan="2">Sl.#</th>
                    <th rowspan="2">Payer Zone</th>
                    <th rowspan="2">New TPA</th>
                    <th rowspan="2">Families</th>
                    <%--<th rowspan="2">Total Premium</th>
                    <th rowspan="2">Gross Premium</th>--%>
                    <th colspan="3">Premium</th>
                    <th colspan="3">With Preauth OS</th>
                    <th colspan="3">Without Preauth OS</th>
                    <th colspan="3">Only Settled</th>
                </tr>
                <tr>
                    <th>Total</th>
                    <th>Gross</th>
                    <th>214 Days</th>
                    <th>No's.</th>
                    <th>Amt.</th>
                    <th>ICR%</th>
                    <th>No's.</th>
                    <th>Amt.</th>
                    <th>ICR%</th>
                    <th>No's.</th>
                    <th>Amt.</th>
                    <th>ICR%</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptICR" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("Sno") %></td>
                            <td><%# Eval("PayerZone") %></td>
                            <td><%# Eval("NewTPA") %></td>
                            <td><%# Eval("Families") %></td>
                            <td><%# Eval("TotalPremium") %></td>
                            <td><%# Eval("GrossPremium") %></td>
                            <td><%# Eval("Premium129Days") %></td>
                            <td><%# Eval("PreauthAppCount") %></td>
                            <td><%# Eval("PreauthAppAmt") %></td>
                            <td><%# Eval("ICRPreauth") %></td>
                            <td><%# Eval("ClaimAppCount") %></td>
                            <td><%# Eval("ClaimAppAmt") %></td>
                            <td><%# Eval("ICRClaim") %></td>
                            <td><%# Eval("SettCount") %></td>
                            <td><%# Eval("SettAmt") %></td>
                            <td><%# Eval("ICRSett") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table></div> 
        <div id="divgrid" style="visibility:hidden; overflow:scroll" runat="server">
         <asp:GridView ID="gvReport"  runat="server" AutoGenerateColumns="False" 
    CssClass="custom-grid" ShowHeader="false" OnRowCreated="gvReport_RowCreated" OnRowDataBound="gvReport_RowDataBound" >
             <Columns>
     <asp:BoundField DataField="sno"  HeaderText="sno" />
                 <asp:BoundField DataField="PayerZone"  HeaderText="PayerZone" />
                  <asp:BoundField DataField="TPA"  HeaderText="TPA" />
                  <asp:BoundField DataField="Families"  HeaderText="Families" />
                  <asp:BoundField DataField="Share"  HeaderText="Share" />
                  <asp:BoundField DataField="Population"  HeaderText="Population" />
                 <asp:BoundField DataField="TotalPremium"  HeaderText="TotalPremium" />
                 <asp:BoundField DataField="GrossPremium"  HeaderText="GrossPremium" />
                  <asp:BoundField DataField="EarnedPremium_REF"  HeaderText="EarnedPremium" />
                 <asp:BoundField DataField="Preauth_app_Count"  HeaderText="PreauthNos" />
                  <asp:BoundField DataField="Preauth_app_AMT"  HeaderText="PreauthAmt" />
                  <asp:BoundField DataField="ClaimRECCount"  HeaderText="ClaimsNos" />
                 <asp:BoundField DataField="ClaimRECAmt"  HeaderText="ClaimsAmt" />
                 <asp:BoundField DataField="DCNO"  HeaderText="DCNO" />
                 <asp:BoundField DataField="DCAMT"  HeaderText="DCAMT" />
                 <asp:BoundField DataField="DCPreauthappCount"  HeaderText="DCPreauthappCount" />
                  <asp:BoundField DataField="DcPreauthAppAmt"  HeaderText="DcPreauthAppAmt" />
                 <asp:BoundField DataField="DCClaimRecNo"  HeaderText="DCClaimRecNo" />
                 <asp:BoundField DataField="DCClaimRecAmt"  HeaderText="DCClaimRecAmt" />
                  <asp:BoundField DataField="UNUtilDCNo"  HeaderText="UNUtilDCNo" />
                  <asp:BoundField DataField="UNUtilDCAmt"  HeaderText="UNUtilDCAmt" />
                  <asp:BoundField DataField="ClaimOsNo"  HeaderText="ClaimOsNo" />
                 <asp:BoundField DataField="ClaimOSAmt"  HeaderText="ClaimOSAmt" />
                 <asp:BoundField DataField="ClaimSettledNo"  HeaderText="ClaimSettledNo" />
                 <asp:BoundField DataField="ClaimSettledAmt"  HeaderText="ClaimSettledAmt" />
                 <asp:BoundField DataField="DCClaimOSNo"  HeaderText="DCClaimOSNo" />
                 <asp:BoundField DataField="DCClaimOSAmt"  HeaderText="DCClaimOSAmt" />
                 <asp:BoundField DataField="DCSettledNO"  HeaderText="DCSettledNO" />
                 <asp:BoundField DataField="DCSettledAmt"  HeaderText="DCSettledAmt" />
                  <asp:BoundField DataField="AllSettledNo"  HeaderText="AllSettledNo" />
                   <asp:BoundField DataField="AllsettledAmt"  HeaderText="AllsettledAmt" />
                  <asp:BoundField DataField="PreauthNMINo"  HeaderText="PreauthNMINo" />
                   <asp:BoundField DataField="PreauthNMIAmt"  HeaderText="PreauthNMIAmt" />
                   <asp:BoundField DataField="DCPreauthNMINo"  HeaderText="DCPreauthNMINo" />
                  <asp:BoundField DataField="DCPreauthNMIAmt"  HeaderText="DCPreauthNMIAmt" />
                    <asp:BoundField DataField="AllOSNo"  HeaderText="AllOSNo" />
                  <asp:BoundField DataField="AllOSAmt"  HeaderText="AllOSAmt" />
                 <asp:BoundField DataField="TotalIncuredWithOSNo"  HeaderText="TotalIncuredWithOSNo" />
                 <asp:BoundField DataField="TotalIncuredWithOSAmt"  HeaderText="TotalIncuredWithOSAmt" />
                 <asp:BoundField DataField="ICRwithPending"  HeaderText="ICRwithPending" />
                  <asp:BoundField DataField="TotalIncuredwithoutOSNo"  HeaderText="TotalIncuredwithoutOSNo" />
                  <asp:BoundField DataField="TotalIncuredwithoutOSAmt"  HeaderText="TotalIncuredwithoutOSAmt" />
                     <asp:BoundField DataField="ICRwithoutPending"  HeaderText="ICRwithoutPending" />
                 </Columns>
  </asp:GridView>
        </div>
    </form>
</body>
</html>