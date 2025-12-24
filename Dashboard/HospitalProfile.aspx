<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HospitalProfile.aspx.cs" Inherits="Dashboard_HospitalProfile" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Claims Payment Management Platform </title>
    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");
    </script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 100;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>

    <script language="javascript" type="text/javascript">
        function Validatesearch() {
            if (document.getElementById("<%=txtSearch.ClientID%>").value.length < 3) {
            alert("Please Enter Search Text and proceed");
            return false;
        }
        if (document.getElementById('<%=txtSearch.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtSearch.ClientID%>").value, "Search Text")) {
                    return false;
                }
            }
        }
    </script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server" autocomplete="off">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>
        <table style="width: 100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <tr>
                <td style="width: 100%" class="gridheader">Hospital Profile</td>
                <td style="width: 100%" class="gridheader"></td>
            </tr>

            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server"> Hospital : </asp:Label><asp:TextBox ID="txtSearch" runat="server" Width="300px"></asp:TextBox>
                    <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
                    &nbsp;
                    <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="formbutton" Width="130px" OnClick="ExcelImageBtn_Click" />
                </td>
            </tr>

            <tr>
                <td  colspan="2">
                    <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="conditional" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="Label2" runat="server" CssClass="bluecontentbold"></asp:Label>

                            <asp:GridView CssClass="content" ID="GVhospProfile" runat="server" Width="100%" AllowPaging="true" PageSize="20"
                                AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                CaptionAlign="Left" DataKeyNames="HospID">
                                <Columns>
                                    <asp:BoundField DataField="ColumnName" HeaderText="ColumnName" ItemStyle-Width="50%" />
                                    <asp:BoundField DataField="ColumnValue" HeaderText="ColumnValue" />
                                </Columns>
                                <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                            </asp:GridView>
                        </ContentTemplate>                       
                    </asp:UpdatePanel>
                </td>
            </tr>

            <tr>
                <td colspan="2">

                    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>

                            <asp:GridView CssClass="content" ID="GVhopCases" runat="server" Width="100%" AllowPaging="true" PageSize="20"
                                AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                CaptionAlign="Left" DataKeyNames="SNO">
                                <Columns>
                                    <asp:BoundField DataField="TITLE" HeaderText="TITLE" ItemStyle-Width="50%" />
                                    <asp:BoundField DataField="CNT" HeaderText="CNT" />
                                </Columns>
                                <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                            </asp:GridView>
                        </ContentTemplate>                       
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
                    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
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
