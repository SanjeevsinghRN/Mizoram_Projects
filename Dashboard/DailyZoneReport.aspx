<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DailyZoneReport.aspx.cs" Inherits="Dashboard_DailyZoneReport" Culture="hi-IN" %>

<!DOCTYPE html>
<html>
<head>
    <title></title>
    <link href="DashboardJs/dashboard.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

        window.addEventListener('load', function () {
            var yes = new Date(new Date());
            yes.setDate(yes.getDate() - 1);
            yes.toISOString().slice(0, 10);
            var prevDate = yes.toISOString().slice(0, 10).split('-').reverse().join('-').toString();

            var prevDateCol = document.querySelectorAll('.prevDate');
            for (var i = 0, len = prevDateCol.length; i < len; i++) {
                prevDateCol[i].innerHTML = prevDate;
            }
        })

    </script>

</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">
        <table style="width: 100%; text-align: left" class="contents" cellpadding="0" cellspacing="0">

             <tr>
                <td style="width: 20%" class="headerContent2">
                    <img alt="" src="../images_hcon/tamilnadu5.gif" id="hconlogo1" />
                </td>
                <td class="headerContent2 headertext "  style="width: 100%" align="center">Chief Minister's Comprehensive Health Insurance Scheme
                </td>
            </tr>

              <tr class="dashboard_header backcolorgreen forecolore">
                <td colspan="2" style="width: 85%" align="center"><strong style="font-size: larger">
                Policy Period From 11-01-2012 as On Cummulative Totals:<span class="prevDate"></span>
                 </strong></td>
            </tr>

            <tr class="dashboard_header1 backcolorgreen">
                <td colspan="2" style="width: 85% ; padding:1.5rem 0rem;" align="center"><strong style="font-size: larger ; color: white">Zone Summary</strong></td>
            </tr>

             <tr>
                <td colspan="2">
                    <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                </td>
            </tr>

            <tr>

                <td colspan="2">
                    <table style="width: 100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">

                        <tr>
                            <td>

                                <div class="rounded_corners" style="width: 100%">
                                    <asp:GridView CssClass="rounded_corners" HeaderStyle-CssClass="textalign" ID="gvReport" runat="server" Width="100%"
                                        AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" 
                                        HeaderStyle-ForeColor="White" RowStyle-BackColor="white"
                                        AlternatingRowStyle-BackColor="White" RowStyle-ForeColor="#3A3A3A"
                                        RowStyle-Height="35" HeaderStyle-Height="35" OnRowDataBound="gvReport_RowDataBound" ShowFooter="true"
                                        FooterStyle-CssClass="footercss" FooterStyle-ForeColor="White" CellPadding="10" >
                                        <Columns>
                                            <asp:TemplateField>
                                                <HeaderTemplate>Sr.#</HeaderTemplate>
                                                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="ZONE" DataField="Zone"></asp:BoundField>

                                            <asp:BoundField HeaderText="Total No. Of PreAuth" DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Right" DataField="Current_TotalPreauth"></asp:BoundField>
                                            <asp:BoundField HeaderText="Total No of PreAuth Approved" DataFormatString="{0:n0}" ItemStyle-HorizontalAlign="Right" DataField="Current_TotalPreauthApp"></asp:BoundField>
                                            <asp:BoundField HeaderText="Total No of Claims" DataFormatString="{0:n0}" ItemStyle-HorizontalAlign="Right" DataField="Current_totalsubmmitclaim"></asp:BoundField>
                                            <asp:BoundField HeaderText="Total No of Claims Approved" DataFormatString="{0:n0}" ItemStyle-HorizontalAlign="Right" DataField="Current_totalCLAIMAPP"></asp:BoundField>
                                            


                                            <asp:BoundField HeaderText="Total No. Of PreAuth Cumulative" DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Right" DataField="Cumulative_TotalPreauth"></asp:BoundField>
                                            <asp:BoundField HeaderText="Total No of PreAuth Approved Cumulative" DataFormatString="{0:n0}" ItemStyle-HorizontalAlign="Right" DataField="Cumulative_TotalPreauthApp"></asp:BoundField>
                                            <asp:BoundField HeaderText="Total No of Claims Cumulative" DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Right" DataField="Cumulative_totalsubmmitclaim"></asp:BoundField>
                                            <asp:BoundField HeaderText="Total No of Claims Approved Cumulative" DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Right" DataField="Cumulative_totalCLAIMAPP"></asp:BoundField>

                                            <asp:BoundField HeaderText="Total Claims Approved Amt" DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Right" DataField="Current_totalCLAIMAPPAMT"></asp:BoundField>
                                            <asp:BoundField HeaderText="Total Claims Approved Amt Cumulative" DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Right" DataField="Cumulative_totalCLAIMAPPAMT"></asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                            </td>
                        </tr>

                    </table>
                </td>
            </tr>


        </table>

        <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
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
