
<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="HospTPAPackageInfo.aspx.cs" Inherits="PPN_TPA_UI_TPAEFT" EnableEventValidation="false" viewStateEncryptionMode ="Never" enableViewStateMac="false"  ValidateRequest="false" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" Runat="Server">
    <table width="100%">
        <tr>
            <td class="form-header">Package Rates</td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label>
                <asp:GridView ID="GridViewPackage" runat="server" OnRowDataBound="GridViewPackage_RowDataBound"
                    AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" CaptionAlign="Left"
                    CssClass="gridView" HorizontalAlign="Left" Width="100%">
                    <Columns>
                        <asp:HyperLinkField DataNavigateUrlFields="tpacode,tpaname" DataTextField="tpaname" HeaderText="Payer Package" DataNavigateUrlFormatString="HospTPAPackageFileData.aspx?Providercode={0}&amp;tpaname={1}" />
                        <asp:BoundField DataField="grade" HeaderText="Provider Grade" />
                    </Columns>
                    <HeaderStyle CssClass="gridheader-sub" />
                    <AlternatingRowStyle BackColor="GhostWhite" />
                </asp:GridView>
            </td>
        </tr>
    </table>
</asp:Content>

