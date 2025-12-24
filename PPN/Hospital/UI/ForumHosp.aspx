
<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="~/PPN/Hospital/UI/ForumHosp.aspx.cs" Inherits="ForumHosp" EnableEventValidation="false" viewStateEncryptionMode ="Never" enableViewStateMac="false"  ValidateRequest="false" %>



<asp:Content ID="preenhance" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <table width="800">
        <tr>
            <td>
               
            </td>
        </tr>
         <tr>
            <td>
           
            </td>
        </tr>
         <tr>
            <td>
           
            </td>
        </tr>
        
        <tr>
            <td>
           <a href="../../../CGHS/FAQ.pdf" target="_blank"><span>Download FAQ Documents</span></a>
                
           
            </td>
        </tr>
        
        
        <tr>
            <td align="right">
             <a href="ForumHospAdd.aspx" ><span>Add New Post</span></a>
           &nbsp;</td>
        </tr>
        
        
<tr>
 <td >
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>

<asp:GridView CssClass="content" ID="gvMyThreads" runat="server" Width="100%" DataSourceID="ObjectDataSource1" 
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" 
AllowPaging="True" OnPageIndexChanging="gvMyThreads_PageIndexChanging" PageSize="20"
    DataKeyNames="ThreadId">
     
 <Columns>
 <asp:BoundField HeaderText="Post Id" DataField="ThreadId" Visible="false">
 <ItemStyle Width="100px" /> 
 </asp:BoundField>
 
 <%--<asp:HyperLinkField DataNavigateUrlFields="ThreadId" DataNavigateUrlFormatString="ForumHospReply.aspx?ThreadId={0}"
                DataTextField="ThreadText" HeaderText="Post Message"    >
     <ItemStyle Width="500px" />


     </asp:HyperLinkField> --%>
 <asp:BoundField HeaderText="Posted Message"    DataField="ThreadText">
 <ItemStyle Width="500px" /> 
 </asp:BoundField>

 <asp:BoundField HeaderText="Posted Date" DataField="CreatedDate">
 <ItemStyle Width="130px" /> 
 </asp:BoundField>

<asp:BoundField HeaderText="No of Replies" Visible="false" DataField="NoOfReplies">
 <ItemStyle Width="100px" /> 
 </asp:BoundField>

 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 <AlternatingRowStyle  HorizontalAlign="Left"
 BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate> 
 <Triggers>
 </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr>        
        <tr><td><asp:Label ID="lblmsg" runat="server" ></asp:Label></td></tr>
    </table>
</asp:Content>
