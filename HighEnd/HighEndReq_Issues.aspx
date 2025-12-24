<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HighEndReq_Issues.aspx.cs"
    Inherits="HighEnd_HighEndReq_Issues" %>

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
                        <asp:ListItem Value="highend" Selected="true">Highend</asp:ListItem>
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
                <td style="width: 20%;" class="contentbold">History ID</td>
                <td style="width: 40%;"><asp:TextBox ID="txtHistoryId" runat="server" CssClass="content"></asp:TextBox>
                    <asp:Button ID="btnDelete" runat="server" CssClass="formbuttonb" Text="Delete By History ID" OnClick="btnDelete_Click" />
                </td>               
            </tr>

            <tr class="content">
                <td style="width: 10%;" class="contentbold">From History ID :  <asp:TextBox ID="txtHistoryId_From" runat="server" CssClass="content"></asp:TextBox></td>
                <td style="width: 10%;" class="contentbold">To History ID : <asp:TextBox ID="txtHistoryId_To" runat="server" CssClass="content"></asp:TextBox>
                                <asp:Button ID="btnMove" runat="server" CssClass="formbuttonb" Text="Move Files" OnClick="btnMove_Click" />
                </td> 
            </tr>


            <tr class="content">
                <td colspan="2">
                    <table style="width: 100%;" class="contents">
                        <tr>
                            
                        </tr>
                    </table>
                </td>                
            </tr>

            <tr>
                <td></td>
                 <td><asp:Button ID="btnSearch" runat="server" CssClass="formbuttonb" Text="Search" OnClick="btnSearch_Click" />                     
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
                                        <asp:GridView CssClass="content" ID="GVPackageBuffer" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" DataKeyNames="REFNO,HISTORYID"
                                            HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" 
                                            OnRowCommand="GVPackageBuffer_RowCommand" >
                                            <Columns>
                                                <asp:BoundField DataField="REFNO" HeaderText="RefNo" SortExpression="RefNo" ItemStyle-HorizontalAlign="left" />
                                                <asp:BoundField DataField="HISTORYID" HeaderText="HISTORYID" ItemStyle-HorizontalAlign="Center" />
                                                <asp:BoundField DataField="PACKAGE_PRO" HeaderText="PACKAGE_PRO" ItemStyle-HorizontalAlign="left" />
                                                <asp:BoundField DataField="MEETIND_DATE" HeaderText="MEETIND_DATE" ItemStyle-HorizontalAlign="Center" />                                                
                                                  <asp:TemplateField HeaderText="Update">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkIsEnable" runat="server" CommandName="IsEnable" Text='Create Files' CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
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
