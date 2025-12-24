<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_ClaimDeduction.aspx.cs"
    Inherits="Payer_FM_ClaimDeduction" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>remedinet.com: Claims Validation Rules </title>
    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../../../Progress.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../../../HISClientValidate1.js"></script>
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        function ValidateFields() {

            return true;
        }
    
    </script>

    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>

</head>

<body ondragstart="return false" draggable="false" onload="SetContextKey('onload');">
    <form id="form1" runat="server">
        <%--<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />--%>
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </ajaxToolkit:ToolkitScriptManager>

        <table style="width: 100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <tr>
                <td colspan="2" class="headerContent">E-Payment NetPayable Blank Cases</td>
            </tr>
            <tr class="content">
                <td style="width: 20%;" class="contentbold">Module</td>
                <td style="width: 40%;">
                    <asp:DropDownList ID="ddlModule" runat="server" CssClass="content">
                        <asp:ListItem Value="ip">IP</asp:ListItem>
                        <asp:ListItem Value="op">OP</asp:ListItem>
                    </asp:DropDownList></td>
                <td></td>
            </tr>
            <tr class="content">
                <td style="width: 20%;" class="contentbold">RefNo Prefix</td>
                <td style="width: 40%;"><asp:DropDownList ID="ddlRefNoPrefix" runat="server" CssClass="content"></asp:DropDownList></td>
                <td></td>
            </tr>
            <tr class="content">
                <td style="width: 20%;" class="contentbold">RefNo</td>
                <td style="width: 40%;"><asp:TextBox ID="txtRefNo" runat="server" CssClass="content"></asp:TextBox></td>               
            </tr>
            <tr class="content">
                <td style="width: 20%;" class="contentbold">EftFile ID</td>
                <td style="width: 40%;"><asp:TextBox ID="txtFileID" runat="server" CssClass="content"></asp:TextBox></td>               
            </tr>
            <tr>
                <td></td>
                 <td><asp:Button ID="btnSearch" runat="server" CssClass="formbuttonb" Text="Search" OnClick="btnSearch_Click" />
                     <asp:Button ID="btnUpdateByEft" runat="server" CssClass="formbuttonb" Text="Update by EftFileId" OnClick="btnUpdateByEft_Click" />
                 </td>
            </tr>
        </table>

        <table style="width: 100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <tr>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table style="width: 100%;" class="contents" id="Tr_Buffer" runat="server">

                                <tr>
                                    <td colspan="2" align="center">
                                        <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        <asp:GridView CssClass="content" ID="GVPackageBuffer" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" DataKeyNames="REFNO"
                                            HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" 
                                            OnRowCommand="GVPackageBuffer_RowCommand" >
                                            <Columns>
                                                <asp:BoundField DataField="REFNO" HeaderText="RefNo" SortExpression="RefNo" ItemStyle-HorizontalAlign="left" />
                                                <asp:BoundField DataField="EFTFILEID" HeaderText="EFTFILEID" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="NETPAYBLE" HeaderText="NETPAYBLE" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="PAYABLEAMT" HeaderText="PAYABLEAMT" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="TDS" HeaderText="TDS" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="OTHER_DEDUCTION_AMT" HeaderText="OTHER_DEDUCTION_AMT" ItemStyle-HorizontalAlign="Center" />
                                                 <asp:BoundField DataField="CSEFTCreated" HeaderText="CSEFTCreated" ItemStyle-HorizontalAlign="Center" />
                                                  <asp:TemplateField HeaderText="Update">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkIsEnable" runat="server" CommandName="IsEnable" Text='Update' CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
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
                            <asp:AsyncPostBackTrigger ControlID="btnSearch" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
            TargetControlID="UpdatePanel1">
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
                    Updating...
                </div>
                <div class="body">
                    <img src="../../../imagesNew/activity.gif" alt="" />
                </div>
            </div>
        </asp:Panel>
    </form>
</body>
</html>
