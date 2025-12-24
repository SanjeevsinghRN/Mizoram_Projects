<%@ Page Title="" Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="TriggerReport.aspx.cs" Inherits="CGHS_TriggerReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <link type="text/css" href="../Content/bootstrap.css?v1.2" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css?v1.6" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphFilterSideBar" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPB" Runat="Server">
    
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 

    <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
     <asp:GridView CssClass="gridview" ID="gvTriggerLogs" runat="server" AutoGenerateColumns="False">
        <Columns>
            <asp:BoundField DataField="Id" HeaderText="ID" Visible="false" />
            <asp:BoundField DataField="TriggerType" HeaderText="Trigger Type" />
            <asp:BoundField DataField="Module" HeaderText="Module" />
            <asp:BoundField DataField="EntityCode" HeaderText="Entity Code" Visible="false" />
            <asp:BoundField DataField="RefNo" HeaderText="Reference No" />
            <asp:BoundField DataField="ProcedureName" HeaderText="Procedure Name" Visible="false" />
            <asp:BoundField DataField="UserId" HeaderText="User ID" />
            <asp:BoundField DataField="TriggerMsg" HeaderText="Trigger Message" />
            <asp:BoundField DataField="TriggerName" HeaderText="Trigger Name" />
            <asp:BoundField DataField="MessageCount" HeaderText="Trigger Count" />
            <asp:BoundField DataField="CreatedAt" HeaderText="Created At" DataFormatString="{0:dd-MMM-yyyy HH:mm:ss}" />
        </Columns>
    </asp:GridView>
      </contenttemplate>
 <Triggers>
<asp:PostBackTrigger ControlID="btnDownloadExcel" />
 </Triggers>
     </asp:UpdatePanel>
     <div style="text-align: center;">
    <asp:Button ID="btnDownloadExcel" CssClass="btn btn-primary btn-sm" runat="server" Text="Download as Excel" OnClick="btnDownloadExcel_Click" />
         </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="CPF" Runat="Server">
</asp:Content>

