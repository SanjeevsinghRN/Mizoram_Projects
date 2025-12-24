<%@ Page Title="" Language="C#" MasterPageFile="~/DashBoard/HS_Report_User.master" AutoEventWireup="true" CodeFile="MIS_Zone.aspx.cs" Inherits="DashBoard_MIS_Zone" Culture="hi-IN" %>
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
    <td colspan="4" align="right">
        <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click"  />
    </td>
</tr>

<tr>
    <td colspan="4" align="right">
        <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click"/>
    </td>
</tr>

<tr>
    <td class="contentbold">
       Hosp. City/Location
    </td>
    <td>
        <asp:DropDownList ID="ddlHospCity" CssClass="textbox" runat="server"></asp:DropDownList>
        
    </td>
    <td class="contentbold">

    </td>

    <td>

    </td>
</tr>

<tr>
    <td style="width:25%" class="contentbold">Zone</td>
    <td style="width:25%"><asp:DropDownList ID="ddlDistrict" CssClass="textbox" runat="server"></asp:DropDownList></td>
    <td class="contentbold">RefNo Prefix</td>
    <td><asp:DropDownList ID="ddlRefNoPrefix" runat="server"  CssClass="textbox"></asp:DropDownList></td>   
</tr>

<tr >
    <td class="contentbold">Hospital</td>
    <td><asp:DropDownList ID="DdlProvider" runat="server" CssClass="textbox" ></asp:DropDownList></td>
    <td class="contentbold">Owner Type</td>
    <td> <asp:DropDownList ID="ddlOwnerType" runat="server"  CssClass="textbox"></asp:DropDownList></td>
</tr>
<tr>
     <td class="contentbold">Speciality</td>
    <td>
    <asp:DropDownList ID="Ddlspeciality" runat="server" CssClass="textbox"></asp:DropDownList>
    </td>
    <td class="contentbold">Directorate</td>
    <td>
        <asp:DropDownList ID="ddlServiceType" runat="server" CssClass="textbox">
            <asp:ListItem Text="select" Value="-1" Selected="True"></asp:ListItem>
            <asp:ListItem Text="DME" Value="DME" />
            <asp:ListItem Text="DMS" Value="DMS" />
            <asp:ListItem Text="DPH" Value="DPH" />
            <asp:ListItem Text="OTHERS" Value="OTHERS" />
        </asp:DropDownList>
    </td>
</tr>
<tr>
    <td class="contentbold">Caste</td>
    <td><asp:DropDownList ID="ddlCaste" runat="server" CssClass="textbox"></asp:DropDownList>  </td>
    <td style="width:25%" class="contentbold">Gender</td>
    <td style="width:25%"><asp:DropDownList ID="ddlGender" CssClass="textbox" runat="server"></asp:DropDownList></td>
</tr>

<tr>
    <td style="width:25%" class="contentbold">Package</td>
    <td style="width:25%" ><asp:DropDownList ID="ddlPackage" runat="server" CssClass="textbox" ></asp:DropDownList> </td>
    <td style="width:25%" class="contentbold"></td>
    <td style="width:25%"></td>
</tr>

<tr>
    <td class="contentbold">Module</td>
    <td><asp:DropDownList ID="ddlModule" runat="server" CssClass="textbox">
        <asp:ListItem Value="preauth">Preauth</asp:ListItem>
        <asp:ListItem Value="claims">Claims</asp:ListItem>
        <asp:ListItem Value="dc_preauth">DC Preauth</asp:ListItem>
        <asp:ListItem Value="dc_claims">DC Claims</asp:ListItem>
        </asp:DropDownList></td>
    <td style="width:25%" class="contentbold">Next Report</td>
    <td style="width:25%"><asp:DropDownList ID="ddlNextReportType" runat="server" CssClass="textbox">        
        <asp:ListItem Value="hospital">Hospital Wise</asp:ListItem>
        <asp:ListItem Value="package">Procedure Wise</asp:ListItem>
        <asp:ListItem Value="case">Case Wise</asp:ListItem>
        </asp:DropDownList></td>
</tr>

<tr>
    <td class="contentbold">From Date</td>
    <td><asp:DropDownList ID="ddlDate" runat="server" CssClass="textbox">
        <asp:ListItem Value="">Select</asp:ListItem>
        <asp:ListItem Value="FT">First Submit Time</asp:ListItem>
        <asp:ListItem Value="ST">Submit Time</asp:ListItem>
        <asp:ListItem Value="AT">Authorzied Time</asp:ListItem>
        </asp:DropDownList>        
        <asp:TextBox id="txtFromDate" CssClass="date_format" runat="server" style="width: 121px" maxlength="10" /></td>
    <td class="contentbold">To Date</td>
    <td><asp:TextBox id="txtToDate" CssClass="date_format" runat="server" style="width: 121px" maxlength="10" /></td>
</tr>

<tr>
    <td class="contentbold"></td>
    <td></td>
    <td></td>
    <td><asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" OnClientClick="javascript:$('#divprogress').show();" CssClass="btnsmallstyle" />
        <asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" CssClass="btnsmallstyle" /> 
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
    <td colspan="4" style="width:85%" align ="center"><strong style="font-size:larger"><asp:Label ID="lblReportTitle" runat="server" Text="MIS Report"></asp:Label></strong></td>
</tr>

<tr>
    <td colspan="8">
    <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
    <contenttemplate> 
        <div class="rounded_corners halfWidth" style="width: 100%">
        <asp:GridView CssClass="rounded_corners" ID="gvReport" runat="server" Width="100%" 
              OnRowDataBound="gvReport_RowDataBound"
             AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left"
            HeaderStyle-CssClass="textalign" HeaderStyle-ForeColor="White" RowStyle-BackColor="White" 
             AlternatingRowStyle-BackColor="White"  RowStyle-ForeColor="#3A3A3A" ShowFooter="true"
             RowStyle-Height="35" HeaderStyle-Height="35" FooterStyle-CssClass="footercss" FooterStyle-ForeColor="White" CellPadding="10">
        <Columns>
            <asp:TemplateField>
                <HeaderTemplate>Sr.#</HeaderTemplate>
                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
            </asp:TemplateField>
<%--             <asp:BoundField HeaderText="Zone" DataField="Zone" ></asp:BoundField>
            <asp:HyperLinkField DataTextField="cnt" HeaderText="Count" DataNavigateUrlFields="Zone" 
                        DataNavigateUrlFormatString="MIS_Hospital.aspx?zone={0}" SortExpression="Zone"  DataTextFormatString="{0:n0}" ItemStyle-HorizontalAlign="Right"/>
             <asp:BoundField HeaderText="Approved Amount" DataFormatString="{0:N0}" HtmlEncode="false" DataField="APPROVED_AMOUNT" ></asp:BoundField>--%>
            
             <asp:BoundField HeaderText="Zone" DataField="zone"></asp:BoundField>
            <asp:BoundField HeaderText="Govt Count" DataFormatString="{0:N0}" HtmlEncode="false" DataField="Govt_count" ></asp:BoundField>
            <asp:BoundField HeaderText="Private Count" DataFormatString="{0:N0}" HtmlEncode="false" DataField="Pvt_count" ></asp:BoundField>
            <asp:BoundField HeaderText="Gov Approved Amount" DataFormatString="{0:N0}" HtmlEncode="false" DataField="Govt_amt_count" ></asp:BoundField>
            <asp:BoundField HeaderText="Pvt Approved Amount" DataFormatString="{0:N0}" HtmlEncode="false" DataField="Pvt_amt_count" ></asp:BoundField>
            <asp:BoundField HeaderText="Total Count" DataFormatString="{0:N0}" HtmlEncode="false" DataField="Total_Count" ></asp:BoundField>
            <asp:HyperLinkField DataTextField="Total_Amount" HeaderText="Total Count" DataNavigateUrlFields="Zone" 
              DataNavigateUrlFormatString="MIS_Hospital.aspx?zone={0}" SortExpression="Zone"  DataTextFormatString="{0:n0}" ItemStyle-HorizontalAlign="Right"/>

        </Columns>
        </asp:GridView>
        </div>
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