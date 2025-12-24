<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="HospTPAPackageFileData.aspx.cs" Inherits="PPN_TPA_UI_TPAEFT" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        function Validatesearch() {
            if (document.getElementById('<%=Textsearch.ClientID %>').value.length < 3) {
                alert("Please Enter Search Input of atleast 3 Character");
                document.getElementById('<%=Textsearch.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search Text")) {
                    return false;
                }
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <table width="100%">
        <tr>
            <td class="form-header">Package Rates By Payer:
 <asp:Label ID="LblPayerName" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td style="padding: 5px">
                <label for="" class="form-label small">SearchInput</label><br />
                <asp:TextBox ID="Textsearch" runat="server" Width="50%" CssClass="form-control small"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="text-center">
                <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="BtnSearch_Click" OnClientClick="return Validatesearch();" />
            </td>
        </tr>
        <tr>
            <td>
                <%--<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>--%>
                <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label>
                <asp:GridView ID="GridViewUploadPaymentFileListing" runat="server"
                    AutoGenerateColumns="False" CaptionAlign="Left"
                    CssClass="gridView" HorizontalAlign="Left"
                    Width="100%" DataKeyNames="procedurecode" AllowPaging="true" OnPageIndexChanging="GridViewUploadPaymentFileListing_PageIndexChanging" PageSize="20">
                    <Columns>

                        <asp:BoundField DataField="PKG_CATEGORY" HeaderText="Category"></asp:BoundField>
                        <asp:BoundField DataField="procedure_description" HeaderText="Name Of Investigation / Treatment Procedure"></asp:BoundField>
                        <asp:BoundField DataField="PROVIDER_GRADE" HeaderText="Package Grade" />
                        <asp:BoundField DataField="GRADE_RATES" HeaderText="Package Rate " />
                    </Columns>
                    <HeaderStyle CssClass="form-label small" />
                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                </asp:GridView>
                <%-- </contenttemplate>
<Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSearch" /> 
</Triggers> 
</asp:UpdatePanel> --%>
            </td>
        </tr>
    </table>
    <div class="container-fluid">&nbsp;<br />
        <br />
        <br />
    </div>
</asp:Content>

