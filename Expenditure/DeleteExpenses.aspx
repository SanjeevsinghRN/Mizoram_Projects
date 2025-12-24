<%@ Page Title="Upload Delete Expenses Excel Template" Language="C#" MasterPageFile="~/Expenditure/HS_Expenditure_User.master" AutoEventWireup="true" CodeFile="DeleteExpenses.aspx.cs" Inherits="Expenditure_DeleteExpenses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language="javascript" type="text/javascript">
        function Validateinfo() {

            if (document.getElementById('<%=FileUpload1.ClientID %>').value.length < 5) {
                alert("Please Select an Excel File");
                return false;
            }
            var regexpr = /(.xlsx|.XLSX)$/;
            if (document.getElementById("<%=FileUpload1.ClientID%>").value.length > 3) {
                if (document.getElementById("<%=FileUpload1.ClientID%>").value.search(regexpr) == -1) {
                    alert("Only xlsx Files are Allowed to Upload");
                    return false;
                }
            }
        }
    </script>

    <table style="width: 100%">
        <tr class="headerContent">
            <td style="width: 35%">Upload Delete Expenses Excel Template</td>
            <td style="width: 65%">
                <asp:Button ID="btnDownloadTemp" runat="server" Text="Download template" OnClick="btnDownloadTemp_Click" CssClass="formbutton" />
            </td>
        </tr>

        <tr>
            <td class="bluecontentbold" style="width: 35%">Delete Expenses Template Excel File<br />
            </td>
            <td class="content">
                <asp:FileUpload ID="FileUpload1" runat="server" />&nbsp;&nbsp;<asp:Button ID="UploadBTN"
                    runat="server" Text="Upload" OnClick="UploadBTN_Click" CssClass="formbutton" OnClientClick="return Validateinfo();" />
                <br />
            </td>
        </tr>

        <tr>
            <td colspan="2" align="center">
                <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label><br />
                <br />
            </td>
        </tr>
    </table>

</asp:Content>
