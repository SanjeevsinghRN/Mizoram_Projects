<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="~/PPN/Hospital/UI/ForumHospAdd.aspx.cs" Inherits="ForumHospAdd" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>


<asp:Content ID="preenhance" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">

    <table style="width: 100%">
        <tr>
            <td colspan="4">
                <div class="form-header1" id="myHeader">
                    <h6>Post New Message</h6>
                </div>
            </td>
        </tr>
        <tr>
            <td style="width:25%;">
                <label for="DdlProvider" class="form-label small">TPA/Payer <sup>*</sup>:</label><br />
                <asp:DropDownList ID="DdlProvider" CssClass="form-select small" runat="server" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                </td>
                <td style="width:25%;">
                <label for="ddlAVDM" class="form-label small">Subject<sup>*</sup>:</label><br />
                <asp:DropDownList ID="ddlForumSubject" CssClass="form-select small" runat="server"></asp:DropDownList>
            </td>
            <td style="width:25%;"></td>
            <td style="width:25%;"></td>
        </tr>
        <tr>
            <td colspan="4">
                <label for="DdlProvider" class="form-label small">Message<sup>*</sup>:</label><br />
                <asp:TextBox ID="Message_entry" runat="server" CssClass="form-control small" Height="50px" Rows="3"
                    MaxLength="1000" TextMode="MultiLine"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan="4"><br /></td>
        </tr>
        <tr>
            <td colspan="4" class="text-center"><asp:ImageButton ID="submitbutton" runat="server" ImageUrl="~/images/submit.gif"                OnClick="submitbutton_Click" />
                                <asp:ImageButton ID="cancelbutton" runat="server" ImageUrl="~/images/back.gif" OnClick="cancelbutton_Click" /></td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Label ID="lblmsg" runat="server"></asp:Label></td>
        </tr>
    </table>
</asp:Content>
