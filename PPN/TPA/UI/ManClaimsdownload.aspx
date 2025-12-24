<%@ Page Language="C#"  MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" enableEventValidation="false" CodeFile="ManClaimsdownload.aspx.cs" Inherits="UI_ManClaimsdownload" Title="MSHCS" %>
<asp:Content ContentPlaceHolderID=ContentPlaceHolder1 ID="claimsdownload" runat=server>

<script language=javascript>
        function back()
        {
        }
        </script>

   <form id="form1" >
   <div  >   

        <table align="center" >
            <tr class=titleborder  >
                <td style="width: 40px;  ;" class="content">SNo</td>
			    <td style="width: 230px;  ;" class="content">Report Name</td>
				<td style="width: 224px;  ;" class="content">PreAuthorization&nbsp;Information</td>
            </tr>
            <tr>
                <td   class="content">
                    1.</td>
                <td style="height: 26px; width: 230px;" class=content>
                    &nbsp;<asp:Label ID="file11" runat="server" ></asp:Label></td>
                <td style="width: 224px; height: 26px;" ><asp:Button ID="btndown11" runat="server" Text="DownLoad"   OnClick="btndown11_Click" /></td>
            </tr>
            <tr>
                <td class="content">
                    2.</td>
                <td style="width: 230px" class=content>
                    <asp:Label ID="file12" runat="server" ></asp:Label></td>
                <td style="width: 224px">
                    <asp:Button ID="btndown12" runat="server" Text="DownLoad"   OnClick="btndown12_Click" /></td>
            </tr>
            <tr>
                <td class="content">
                    3.</td>
                <td style="width: 230px" class=content>
                    <asp:Label ID="file13" runat="server" ></asp:Label></td>
                <td style="width: 224px">
                    <asp:Button ID="btndown13" runat="server" Text="DownLoad"   OnClick="btndown13_Click" /></td>
            </tr>
            <tr>
                <td   class="content">
                    4.</td>
                <td style="height: 21px; width: 230px;" class=content>
                    <asp:Label ID="file14" runat="server" ></asp:Label></td>
                <td style="width: 224px; ">
                    <asp:Button ID="btndown14" runat="server" Text="DownLoad" Width="165px" OnClick="btndown14_Click" /></td>
            </tr>
            <tr>
                <td class="content">
                    5.</td>
                <td style="width: 230px" class=content>
                    <asp:Label ID="file15" runat="server" ></asp:Label></td>
                <td style="width: 224px">
                    <asp:Button ID="btndown15" runat="server" Text="DownLoad" Width="165px" OnClick="btndown15_Click" /></td>
            </tr>
        </table><table   >
            <tr class=titleborder >
                <td style="width: 40px;  ;" class="content" >SNo</td>
                <td style="width: 233px;  ;" class="content">Report Name</td>
                <td style="width: 224px;  ;" class="content"> Medical&nbsp;Information</td>
            </tr>
            <tr>
                <td class="content">
                    1.</td>
                <td style="width: 233px">
                    <asp:Label CssClass=content ID="lblfile21" runat="server" Width="154px"></asp:Label></td>
                <td style="width: 224px" ><asp:Button CssClass="content" ID="btndown21" runat="server" Text="DownLoad" Width="165px" OnClick="btndown21_Click" /></td>
            </tr>
            <tr>
                <td style="height: 12px" class="content">
                    2.</td>
                <td style="height: 12px; width: 233px;" class="content">
                    <asp:Label ID="lblfile22" runat="server" Width="154px" CssClass="content"></asp:Label></td>
                <td style="width: 224px; height: 12px;"><asp:Button ID="btndown22" runat="server" Text="DownLoad" Width="165px" OnClick="btndown22_Click" /></td>
            </tr>
            <tr>
                <td>
                    3.</td>
                <td style="width: 233px" class="content">
                    <asp:Label ID="lblfile23" runat="server" Width="154px" CssClass="content"></asp:Label></td>
                <td style="width: 224px"><asp:Button CssClass="content" ID="btndown23" runat="server" Text="DownLoad" Width="165px" OnClick="btndown23_Click" /></td>
            </tr>
            <tr>
                <td   class="content">
                    4.</td>
                <td style="height: 21px; width: 233px;" >
                    <asp:Label CssClass="content" ID="lblfile24" runat="server" Width="154px"></asp:Label></td>
                <td style="width: 224px; "><asp:Button CssClass="content" ID="btndown24" runat="server" Text="DownLoad" Width="165px" OnClick="btndown24_Click" /></td>
            </tr>
            <tr>
                <td class="content">
                    5.</td>
                <td style="width: 233px">
                    <asp:Label CssClass="content" ID="lblfile25" runat="server" Width="154px"></asp:Label></td>
                <td style="width: 224px" class="content"><asp:Button ID="btndown25" runat="server" Text="DownLoad" Width="165px" OnClick="btndown25_Click" /></td>
            </tr>
        </table>
        <table align="center" >
            <tr class=titleborder>
                <td style="width: 40px; ;" class="content">SNO</td>
                <td style="width: 234px; ;" class="content">Report Name</td>
                <td style="width: 224px; ;" class="content">BillInformation </td>
            </tr>
            <tr>
                <td class="content">
                    1.</td>
                <td style="width: 234px">
                    <asp:Label CssClass="content" ID="lblfile31" runat="server" Width="154px"></asp:Label></td>
                <td style="width: 224px"><asp:Button CssClass="content" ID="btndown31" runat="server" Text="DownLoad" Width="165px" OnClick="btndown31_Click" /></td>
            </tr>
            <tr>
                <td   class="content">
                    2.</td>
                <td style="height: 26px; width: 234px;" class="content">
                    <asp:Label ID="lblfile32" runat="server" Width="154px"></asp:Label></td>
                <td style="width: 224px; height: 26px;" class="content"><asp:Button ID="btndown32" runat="server" Text="DownLoad" Width="165px" OnClick="btndown32_Click" /></td>
            </tr>
            <tr>
                <td class="content">
                    3.</td>
                <td style="width: 234px" class="content">
                    <asp:Label ID="lblfile33" runat="server" Width="154px"></asp:Label></td>
                <td style="width: 224px" class="content"><asp:Button ID="btndown33" runat="server" Text="DownLoad" Width="165px" OnClick="btndown33_Click" /></td>
            </tr>
            <tr>
                <td   class="content">
                    4.</td>
                <td style="height: 21px; width: 234px;" class="content">
                    <asp:Label ID="lblfile34" runat="server" Width="154px"></asp:Label></td>
                <td style="width: 224px; "><asp:Button CssClass="content" ID="btndown34" runat="server" Text="DownLoad" Width="165px" OnClick="btndown34_Click" /></td>
            </tr>
            <tr>
                <td class="content">
                    5.</td>
                <td style="width: 234px">
                    <asp:Label CssClass="content" ID="lblfile35" runat="server" Width="154px"></asp:Label></td>
                <td style="width: 224px"><asp:Button ID="btndown35" runat="server" Text="DownLoad" Width="165px" OnClick="btndown35_Click" /></td>
            </tr>
            <tr>
                <td class="content">
                </td>
                <td style="width: 234px">
                </td>
                <td style="width: 224px">
                    <asp:ImageButton ID="ibtncontinue" runat="server" ImageUrl="../../../images/continue.gif" OnClick="ibtncontinue_Click" /></td>
            </tr>
        </table>
    </div>
    </form>
   

</asp:Content>