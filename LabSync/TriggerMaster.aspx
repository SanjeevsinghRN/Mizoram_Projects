<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TriggerMaster.aspx.cs" Inherits="LabSync_TriggerMaster" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Mandatory Field Master</title>
    <link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link rel="stylesheet" href="../Stylehcon.css?v1.2" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
</head>
<body onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">

        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        <table style="width: 100%" class="content">
            <tr>
                <td style="height: 150px; vertical-align: top">
                    <div style="width: 100%;" class="headerContent">Software Triggers Master </div>
                    <div style="display:none;"><br />
                    <span class="contentbold">Trigger Type/Name : </span>
                    <asp:TextBox ID="txtTriggername" runat="server" AutoPostBack="true" CssClass="content" Style="width: 15%;">
                    </asp:TextBox>

                    <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="formbutton" OnClick="btnAdd_Click" />
                    <br />
                    <br />
                        </div>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div style="text-align:center;">
                            <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label></div>
                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
                            <asp:GridView CssClass="content" ID="grdTrigger" runat="server" Width="100%"  AllowPaging="true" PageSize="15"
                                AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                CaptionAlign="Left" DataKeyNames="TRIGGERID" OnRowDataBound="grdTrigger_RowDataBound" OnRowCommand="grdTrigger_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="TRIGGERID" HeaderText="Trigger ID" SortExpression="TRIGGERID" Visible="false" />
                                    <asp:BoundField DataField="TRIGGER_NAME" HeaderText="Trigger Name" SortExpression="TRIGGER_NAME" />
                                    
                                    <asp:BoundField DataField="Trigger Input" HeaderText="Trigger Input" SortExpression="Trigger Input" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" SortExpression="Description" />
                                    <asp:BoundField DataField="Trigger output" HeaderText="Trigger Output" SortExpression="Trigger output" />
                                    <asp:BoundField DataField="UPDATEDBY" HeaderText="Updated By" />
                                    <asp:BoundField DataField="UPDATETIME" HeaderText="Update Time" DataFormatString="{0:dd-MMM-yyyy HH:mm:ss}" />
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkmandaotory" runat="server" CommandName="Mandatory_Enable" Text="Enable"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                            </asp:GridView>

                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtTriggername" />
                            <asp:AsyncPostBackTrigger ControlID="grdTrigger" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <br />

                    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
                            <div class="header">Searching...</div>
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
