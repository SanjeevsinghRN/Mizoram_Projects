<%@ Page Title="" Language="C#" MasterPageFile="~/DashBoard/HS_Report_User.master" AutoEventWireup="true" CodeFile="ZoneWise_ST_SC_PreauthApp.aspx.cs" Inherits="DashBoard_ZoneWise_ST_SC_PreauthApp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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
</script>
<table style="width:100%" class="content trbaccolor" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">

<tr>
    <td style="width:25%" class="contentbold">Zone</td>
    <td style="width:25%"><asp:DropDownList ID="ddlDistrict" CssClass="textbox" runat="server"></asp:DropDownList></td>
    <td style="width:25%" class="contentbold">Gender</td>
    <td style="width:25%"><asp:DropDownList ID="ddlGender" CssClass="textbox" runat="server">
        <asp:ListItem Value="Both">Both</asp:ListItem>
        <asp:ListItem Value="Male">Male</asp:ListItem>
        <asp:ListItem Value="Female">Female</asp:ListItem>
        </asp:DropDownList></td>
</tr>

<tr >
    <td class="contentbold">Hospital</td>
    <td><asp:DropDownList ID="DdlProvider" runat="server" CssClass="textbox" ></asp:DropDownList></td>
    <td class="contentbold">Owner Type</td>
    <td> <asp:DropDownList ID="ddlOwnerType" runat="server" CssClass="textbox"></asp:DropDownList>
    </td>
</tr>

<tr>
   <td class="contentbold">RefNo Prefix</td>
    <td>
        <asp:DropDownList ID="ddlRefNoPrefix" runat="server" CssClass="textbox"></asp:DropDownList>
    </td>
   <td class="contentbold"><asp:Label ID="lblAge" runat="server" Text="Age" Visible="false" /></td>
    <td>
        <asp:DropDownList ID="ddlAge"  CssClass="textbox" runat="server" Visible="false">
        <asp:ListItem Value="All">All</asp:ListItem>
        <asp:ListItem Value="0-5">0-5</asp:ListItem>
        <asp:ListItem Value="6-13">6-13</asp:ListItem>
        <asp:ListItem Value="14-19">14-19</asp:ListItem>
        <asp:ListItem Value="20-60">20-60</asp:ListItem>
        <asp:ListItem Value="61-1000">Above 60</asp:ListItem>
        </asp:DropDownList>
    </td>
</tr>

<tr>
    <td></td>
    <td></td>
    <td></td>
    <td><asp:Button ID="btnSearch" CssClass="btnsmallstyle" runat="server" Text="Search" OnClick="btnSearch_Click" OnClientClick="javascript:$('#divprogress').show();" />
        <asp:Button ID="btnDownload" CssClass="btnsmallstyle" runat="server" Text="Download" OnClick="btnDownload_Click" /> 
    </td>
</tr>

<tr>
<td colspan="4">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
</contenttemplate>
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
</td>

</tr>

<tr class="dashboard_header backcolorgreen forecolore">
    <td colspan="4" style="width:85%" align ="center"><strong style="font-size:larger">Zone Wise SC & ST Beneficiaries Report </strong></td>
</tr>

<tr>
    <td colspan="4">
    <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
    <contenttemplate> 
        <asp:GridView CssClass="content" ID="gvReport" runat="server" Width="100%"
             ShowFooter="True" OnRowDataBound="gvReport_RowDataBound" 
        AutoGenerateColumns="False" HorizontalAlign="Right" CaptionAlign="Right"  HeaderStyle-CssClass="textalign">
        <Columns>
            <asp:TemplateField>
                <HeaderTemplate>Sr.#</HeaderTemplate>
                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
            </asp:TemplateField>
             <asp:BoundField HeaderText="Zone" DataField="ZONE" ></asp:BoundField>            
          
             <asp:TemplateField HeaderText="Total Approved Appr. (Nos.)">
                <ItemTemplate>
                    <asp:Label ID="lblCol3" runat="server" Text='<%#Eval("TotalCount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol3_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right" Font-Bold="true" />
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Total Approved Appr. (Amt.)">
                <ItemTemplate>
                    <asp:Label ID="lblCol4" runat="server" Text='<%#Eval("TotalAmount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol4_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>
	
             <asp:TemplateField HeaderText="SC Appr. (Nos.)">
                <ItemTemplate>
                    <asp:Label ID="lblCol5" runat="server" Text='<%#Eval("SC_TotalCount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol5_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="SC Appr. (Amt.)">
                <ItemTemplate>
                    <asp:Label ID="lblCol6" runat="server" Text='<%#Eval("SC_TotalAmount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol6_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>
            
            <asp:TemplateField HeaderText="SC %">
                <ItemTemplate>
                    <asp:Label ID="lblCol7" runat="server" Text='<%#Eval("SC_Ratio")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol7_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

             <asp:TemplateField HeaderText="ST Appr. (Nos.)">
                <ItemTemplate>
                    <asp:Label ID="lblCol8" runat="server" Text='<%#Eval("ST_TotalCount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol8_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="ST Appr. (Amt.)">
                <ItemTemplate>
                    <asp:Label ID="lblCol9" runat="server" Text='<%#Eval("ST_TotalAmount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol9_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="ST %">
                <ItemTemplate>
                    <asp:Label ID="lblCol10" runat="server" Text='<%#Eval("ST_Ratio")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol10_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

             <asp:TemplateField HeaderText="SC & ST Appr. (Nos.)">
                <ItemTemplate>
                    <asp:Label ID="lblCol11" runat="server" Text='<%#Eval("SC_ST_TotalCount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol11_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="SC & ST Appr. (Amt.)">
                <ItemTemplate>
                    <asp:Label ID="lblCol12" runat="server" Text='<%#Eval("SC_ST_TotalAmount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol12_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="SC & ST %">
                <ItemTemplate>
                    <asp:Label ID="lblCol13" runat="server" Text='<%#Eval("SC_ST_Ratio")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol13_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

        </Columns>
        </asp:GridView>
    </contenttemplate>
    <Triggers>
        <asp:PostBackTrigger ControlID="btnSearch" />
    </Triggers>
    </asp:UpdatePanel>
     <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel2">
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
    </td>
</tr>

</table>
 
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Loading...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>

</asp:Content>

