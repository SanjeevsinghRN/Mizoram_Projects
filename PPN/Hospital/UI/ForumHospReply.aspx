<%@ Page AutoEventWireup="true" CodeFile="ForumHospReply.aspx.cs" EnableEventValidation="false"
    EnableViewStateMac="false" Inherits="ForumHospReply" Language="C#" MasterPageFile="~/PPN/MasterPages/Hospital/HS_Hosp_User.master"
    ViewStateEncryptionMode="Never" %>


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
            <td>
           
                &nbsp;</td>
        </tr>
        
        
<tr>
 <td >
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>

<asp:GridView CssClass="content" ID="gvMyThreads" runat="server" Width="100%" DataSourceID="ObjectDataSource1" 
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" 
AllowPaging="True" OnPageIndexChanging="gvMyThreads_PageIndexChanging" PageSize="10"
    DataKeyNames="ThreadId">
     
 <Columns>
 <asp:BoundField HeaderText="SerialNo" DataField="SerialNo">
 <ItemStyle Width="100px" /> 
 </asp:BoundField>

 <asp:BoundField HeaderText="Post Message" DataField="ThreadText">
 <ItemStyle Width="500px" /> 
 </asp:BoundField>

<asp:BoundField HeaderText="Posted Date" DataField="CreatedDate">
 <ItemStyle Width="130px" /> 
 </asp:BoundField>

     <asp:BoundField HeaderText="Owner Type" DataField="OwnerType">
 <ItemStyle Width="100px" /> 
 </asp:BoundField>
     

 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 <AlternatingRowStyle  HorizontalAlign="Left"
 BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="submitbutton" /> 
 </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr> 
             
        <tr>
            <td>
                <fieldset>
                    <legend class="gridheader">Reply Post Message</legend>
                    <table style="width: 600px">
                        <tr>
                             <td class="bluecontentbold">TPA/Payer <sup>*</sup>:</td>
                            <td><asp:DropDownList ID="DdlProvider" runat="server" ></asp:DropDownList></td>
                        </tr>
                        <tr>
                            <td class="bluecontentbold">Subject<sup>*</sup>:</td>
                            <td><asp:DropDownList ID="ddlForumSubject" runat="server"></asp:DropDownList></td>
                        </tr>
                        <tr>
                            <td class="bluecontentbold" style="height: 100px" width="100">
                                Message<sup>*</sup>:</td>
                            <td style="height: 100px" width="500">
                                <asp:TextBox ID="Message_entry" runat="server" BackColor="GhostWhite" Height="150px"
                                    MaxLength="1000" TextMode="MultiLine" Width="500px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td style="height: 26px" width="100">
                            </td>
                            <td style="height: 26px" width="500">
                                &nbsp;<asp:ImageButton ID="submitbutton" runat="server" ImageUrl="~/images/submit.gif"
                                    OnClick="submitbutton_Click" />
                                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                <asp:ImageButton ID="cancelbutton" runat="server" ImageUrl="~/images/back.gif" OnClick="cancelbutton_Click" /></td>
                        </tr>
                    </table>
                </fieldset>
                </td>
        </tr>
        <tr>
            
            <td><asp:Label ID="lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>

             
            </td>

        </tr>
    </table>
</asp:Content>
