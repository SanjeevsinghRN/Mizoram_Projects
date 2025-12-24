<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmpanelmentAuthType.aspx.cs" Inherits="LabSync_EmpanelmentAuthType" EnableSessionState="ReadOnly" ValidateRequest="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="EmpanelmentAuthType.aspx.cs" Inherits="LabSync_EmpanelmentAuthType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Authorization Type Master</title>
    <%--    <link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../jquery-1.6.min.js"></script>

    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 100;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>


    <script type="text/javascript" language="javascript">
        function FormFieldValidate() {
            var input = document.getElementById('<%=TxtDocType.ClientID%>').value;
            if (document.getElementById('<%=DdlEntityType.ClientID %>').value == "0") {
                alert("Please Select Entity Type.");
                document.getElementById('<%=DdlEntityType.ClientID %>').focus();
                return false;
            }
            if (input.length < 3) {
                alert('Please Enter Master Type Data.');
                document.getElementById("<%=TxtDocType.ClientID%>").focus();
                return false;
            }
            if (!chkSpecialChars1('TxtDocType')) {
                return false;
            }

            if (document.getElementById('<%=TxtDocType.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocType.ClientID%>").value, "Master Type Data")) {
                    return false;
                }
            }

            return true;
        }

        function chkSpecialChars1(cntrl) {
            var input = document.getElementById(cntrl).value;
            var iChars = "!@#$%^&()+=[]\\\'.{}|\":<>?;";
            for (var i = 0; i < input.length; i++) {
                if (iChars.indexOf(input.charAt(i)) != -1) {
                    alert("Please Remove Special characters And Try Again.");
                    document.getElementById(cntrl).focus();
                    return false;
                }
            }
            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <div class="form-header" id="myHeader">
            <h6>Entity Type Master</h6>
        </div>
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="container-fluid">
            <div id="accordion1">
                <div id="Div_SpecialityDetails" class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Entity Type Based
                            <asp:Label ID="LblMasterType" runat="server"></asp:Label>Master</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <table style="width: 100%">
                                        <tr id="TR_Payerhead" runat="server">
                                            <td class="form-label small" style="width: 50%">Entity Type<sup>*</sup></td>
                                            <td>
                                                <asp:Label ID="LblMasterType1" runat="server" CssClass="form-label small"></asp:Label></td>
                                        </tr>
                                        <tr id="TR_Payerhead1" runat="server">
                                            <td>
                                                <asp:DropDownList ID="DdlEntityType" runat="server" CssClass="form-select small">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="TxtDocType" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                                <input id="HidDocID" runat="server" type="hidden" />
                                            </td>
                                        </tr>
                                        <tr><td colspan="5"><br /></td></tr>
                                        <tr id="TR_PayerSave" runat="server">
                                            <td colspan="5">
                                                <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="btn btn-primary btn-sm" OnClientClick="return FormFieldValidate();" OnClick="BtnSaveUpdate_Click" />
                                                <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="btn btn-primary btn-sm" OnClick="BtnClear_Click" />
                                            </td>
                                        </tr>
                                        <tr><td colspan="5"><br /></td></tr>
                                        <tr>
                                            <td colspan="5" valign="top">
                                                <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                                                <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                                <asp:GridView CssClass="content" ID="GVDocType" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" DataKeyNames="MASTER_TYPE_DATA_ID,ENTITY_TYPE" OnPageIndexChanging="GVDocType_PageIndexChanging"
                                                    HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="true" PageSize="10" OnRowDataBound="GVDocType_RowDataBound" OnSelectedIndexChanged="GVDocType_OnSelectedIndexChanged">
                                                    <Columns>
                                                        <asp:BoundField DataField="ENTITY_CODE" HeaderText="Entity Code" SortExpression="ENTITY_CODE" Visible="False" />
                                                        <asp:BoundField DataField="ENTITYTYPE_DISPLAY" HeaderText="Entity Type" SortExpression="ENTITY_TYPE" />
                                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Authorization Master Type" SortExpression="MASTER_TYPE_DATA" />
                                                        <asp:BoundField DataField="UPDATED_BY" HeaderText="Updated By" SortExpression="UPDATED_BY" />
                                                        <asp:BoundField DataField="UpdateTime1" HeaderText="Update Time " SortExpression="UPDATE_TIME" />
                                                        <asp:CommandField ShowSelectButton="True" SelectText="Update" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                    </table>

                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="BtnSaveUpdate" />
                                    <asp:AsyncPostBackTrigger ControlID="GVDocType" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <table style="width: 100%">
            <tr>
                <td>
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
                    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
                        <div class="container">
                            <div class="header">Updating...</div>
                            <div class="body">
                                <img src="../imagesNew/activity.gif" alt="" />
                            </div>
                        </div>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </body>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
