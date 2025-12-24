<%@ Page Title="" Language="C#" MasterPageFile="~/DashBoard/HS_Report_User.master" AutoEventWireup="true" CodeFile="Dailysis_PreauthApp.aspx.cs" Inherits="DashBoard_Dailysis_PreauthApp" %>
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
<table style="width:100%" class="content trbaccolor table" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">


<tr>
    <td style="width:25%" class="contentbold">Zone</td>
    <td style="width:25%"><asp:DropDownList ID="ddlDistrict" CssClass="textbox" runat="server"></asp:DropDownList></td>
    <td class="contentbold" style="width:25%"><asp:Label ID="lblAge" runat="server" Text="Age" Visible="false" /></td>
    <td style="width:25%">
        <asp:DropDownList ID="ddlAge" runat="server" Visible="false" CssClass="textbox">
        <asp:ListItem Value="All">All</asp:ListItem>
        <asp:ListItem Value="0-5">0-5</asp:ListItem>
        <asp:ListItem Value="6-13">6-13</asp:ListItem>
        <asp:ListItem Value="14-19">14-19</asp:ListItem>
        <asp:ListItem Value="20-60">20-60</asp:ListItem>
        <asp:ListItem Value="61-1000">Above 60</asp:ListItem>
        </asp:DropDownList>
    </td>   
</tr>

<tr >
    <td class="contentbold">Hospital</td>
    <td><asp:DropDownList ID="DdlProvider" runat="server" CssClass="textbox" ></asp:DropDownList></td>
    <td class="contentbold">Owner Type</td>
    <td> <asp:DropDownList ID="ddlOwnerType" runat="server"  CssClass="textbox"></asp:DropDownList></td>
</tr>

<tr>
    <td class="contentbold">Caste</td>
    <td><asp:DropDownList ID="ddlCaste" runat="server" CssClass="textbox"></asp:DropDownList>  </td>
    <td style="width:25%" class="contentbold">Gender</td>
    <td style="width:25%"><asp:DropDownList ID="ddlGender" CssClass="textbox" runat="server"></asp:DropDownList></td>
</tr>

<tr>
    <td class="contentbold">Report Type</td>
    <td><asp:DropDownList ID="ddlReportType" runat="server"  CssClass="textbox">
        <asp:ListItem Value="zone">Zone Wise</asp:ListItem>
        <asp:ListItem Value="hospital">Hospital Wise</asp:ListItem>
       </asp:DropDownList></td>
   <td class="contentbold">RefNo Prefix</td>
   <td><asp:DropDownList ID="ddlRefNoPrefix" runat="server"  CssClass="textbox"></asp:DropDownList></td>
</tr>

<tr>
    <td class="contentbold">From Date</td>
    <td><asp:TextBox id="txtFromDate" CssClass="date_format" runat="server" style="width: 121px" maxlength="10" /></td>
    <td class="contentbold">To Date</td>
    <td><asp:TextBox id="txtToDate" CssClass="date_format" runat="server" style="width: 121px" maxlength="10" /></td>
</tr>

<tr>
    <td class="contentbold"></td>
    <td></td>
    <td></td>
    <td><asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" OnClientClick="javascript:$('#divprogress').show();" CssClass="btnsmallstyle"/>
        <asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" CssClass="btnsmallstyle"/> 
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
    <td colspan="4" style="width:85%" align ="center"><strong style="font-size:larger">Dialysis Preauth Report </strong></td>
</tr>

<tr>
    <td colspan="4">
    <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
    <contenttemplate> 
        <asp:GridView CssClass="content" ID="gvReport" runat="server" Width="100%" 
             ShowFooter="True" OnRowDataBound="gvReport_RowDataBound"
        AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" >
        <Columns>
            <asp:TemplateField>
                <HeaderTemplate>Sr.#</HeaderTemplate>
                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
            </asp:TemplateField>
             <asp:BoundField HeaderText="Name" DataField="Name" ></asp:BoundField>
            
             <asp:TemplateField HeaderText="Total Approved Nos.">
                <ItemTemplate>
                    <asp:Label ID="lblCol3" runat="server" Text='<%#Eval("Total_App_Count")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol3_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right" Font-Bold="true" />
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Total Approved Amount">
                <ItemTemplate>
                    <asp:Label ID="lblCol4" runat="server" Text='<%#Eval("Total_App_Amount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol4_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

             <asp:TemplateField HeaderText="DME Institutions Nos.">
                <ItemTemplate>
                    <asp:Label ID="lblCol5" runat="server" Text='<%#Eval("DME_App_Count")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol5_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="DME Institutions Amount">
                <ItemTemplate>
                    <asp:Label ID="lblCol6" runat="server" Text='<%#Eval("DME_App_Amount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol6_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>
            
            <asp:TemplateField HeaderText="DMS Institutions Nos.">
                <ItemTemplate>
                    <asp:Label ID="lblCol7" runat="server" Text='<%#Eval("DMS_App_Count")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol7_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

             <asp:TemplateField HeaderText="DMS Institutions Amount">
                <ItemTemplate>
                    <asp:Label ID="lblCol8" runat="server" Text='<%#Eval("DMS_App_Amount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol8_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Private Health Facilities Nos.">
                <ItemTemplate>
                    <asp:Label ID="lblCol9" runat="server" Text='<%#Eval("PVT_App_Count")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol9_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Private Health Facilities Amount">
                <ItemTemplate>
                    <asp:Label ID="lblCol10" runat="server" Text='<%#Eval("PVT_App_Amount")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol10_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>
            
             <asp:TemplateField HeaderText="DME %">
                <ItemTemplate>
                    <asp:Label ID="lblCol11" runat="server" Text='<%#Eval("DME_Ration")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol11_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="DMS %">
                <ItemTemplate>
                    <asp:Label ID="lblCol12" runat="server" Text='<%#Eval("DMS_Ration")%>'></asp:Label>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label runat="server" ID="lblCol12_Footer" Text=""></asp:Label>
                </FooterTemplate>
                <ItemStyle HorizontalAlign="Right" />
                <FooterStyle HorizontalAlign="Right"  Font-Bold="true"/>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="PVT %">
                <ItemTemplate>
                    <asp:Label ID="lblCol13" runat="server" Text='<%#Eval("PVT_Ration")%>'></asp:Label>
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