<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="TPAProviderGradeChange.aspx.cs" Inherits="PPN_TPA_UI_TPAProviderGradeChange" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>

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
        var pnlLoad = $get('<%= this.pnlPopup.ClientID %>');
        pnlLoad.style.display = 'none';
    }
    </script>

    <script type="text/javascript" language="javascript">


        function SetMasterContextKey() {
            a = '<%=Session["entitycode"]%>';
            if ($find('ACBHosp')) {
                $find('ACBHosp').set_contextKey(a);
            }
        }
        

        function HospcodeSelected(source, eventArgs) {
            var hospcode = eventArgs.get_value();
            if (hospcode.length > 3) {
                document.getElementById('<%=HidHospcode.ClientID%>').value = hospcode;
        }
    }

    function ClearHospcode() {
        var a = '<%=Session["entitycode"]%>';
        if ($find('ACBHosp')) {
            $find('ACBHosp').set_contextKey(a);
        }
        document.getElementById('<%=HidHospcode.ClientID%>').value = "";
    }

    function Finalvaildation() {
        if (document.getElementById('<%=HidHospcode.ClientID%>').value.length == 0) {
        alert("Please Select Provider Name");
        document.getElementById("<%=TxtHospital.ClientID%>").focus();
        return false;
    }
    if (document.getElementById('<%=DDLGrade.ClientID%>').value == "0") {
        alert("Please Select Grade");
        document.getElementById("<%=DDLGrade.ClientID%>").focus();
        return false;
    }
}
    </script>
    <table style="width: 100%">
        <tr>
            <td>
                <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" runat="server">
                    <ContentTemplate>
                        <table style="width: 100%">
                            <tr>
                                <td class="gridheader" colspan="2">Payer Provider Package Grade Change</td>
                            </tr>

                            <tr>
                                <td style="width: 25%" class="contentField">Hospital<sup>*</sup></td>
                                <td style="width: 75%">
                                    <asp:TextBox ID="TxtHospital" runat="server" Width="98%" AutoPostBack="true" OnTextChanged="TxtHospital_TextChanged"></asp:TextBox>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtHospital" WatermarkText="Enter Hospital Name" WatermarkCssClass="watermarked" />
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="ACBHosp" runat="server" MinimumPrefixLength="3" UseContextKey="true" ServiceMethod="GetAffiliatedHospital" ServicePath="../../../hConnect/HospAff.asmx" OnClientItemSelected="HospcodeSelected" TargetControlID="TxtHospital"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="HidHospcode" /></td>
                            </tr>
                            
                            <tr>
                                <td class="contentbold" style="width: 25%">Old Grade</td>
                                <td style="width: 75%"><asp:Label ID="lblOldGrade" runat="server" CssClass="bluecontentbold"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="contentbold" style="width: 25%">New Grade</td>
                                <td style="width: 75%">
                                    <asp:DropDownList ID="DDLGrade" runat="server"></asp:DropDownList></td>
                            </tr>

                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label><br />
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                     <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="Btn_update" />
                    </Triggers>
                </asp:UpdatePanel>
                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel6">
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
        <tr>
            <td>
                <asp:Button ID="Btn_update" runat="server" Text="SAVE" OnClick="Btn_update_Click" OnClientClick="return Finalvaildation();" CssClass="formbutton" />
            </td>
        </tr>
    </table>

    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
        <div class="container">
            <div class="header">Processing...</div>
            <div class="body">
                <img src="../../../imagesNew/activity.gif" alt="" />
            </div>
        </div>
    </asp:Panel>

</asp:Content>

