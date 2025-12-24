<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FieldDoctorAff.aspx.cs" Inherits="Payer_FieldDoctorAff" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="FieldDoctorAff.aspx.cs" Inherits="Payer_FieldDoctorAff" Title="Case WithHeld" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <title>Affiliate Camp Doctor to Hospitals</title>
    <script language="javascript" type="text/javascript">

        function ValidateDDl() {
            if (document.getElementById("<%=DdlGroup.ClientID%>").value == " Select Camp Doctor") {
                alert("Please Select a Camp Doctor");
                return false;
            }
        }

        function SelectAllCheckboxes(spanChk) {
            var oItem = spanChk.children;
            var theBox = (spanChk.type == "checkbox") ?
                spanChk : spanChk.children.item[0];
            xState = theBox.checked;
            elm = theBox.form.elements;
            for (i = 0; i < elm.length; i++)
                if (elm[i].type == "checkbox" &&
                    elm[i].id != theBox.id) {
                    if (elm[i].checked != xState)
                        elm[i].click();
                }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div style="width: 100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="form-header" id="myHeader">
                <h6>
                    <asp:Label ID="lblHead" runat="server" Text=" Affiliate Providers to a Camp Doctor "></asp:Label></h6>
            </div>
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1"></a>
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-12 text-end"><a href="FieldDocProviderAff.aspx" id="a_fdaff" class="btn btn-primary btn-sm">Provider Affiliation</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Camp Doctor</label>
                                        <asp:DropDownList ID="DdlGroup" runat="server" AutoPostBack="true" CssClass="form-select small" OnSelectedIndexChanged="DdlGroup_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3 mt-auto">
                                        <asp:Button ID="BtnUpdate" runat="server" Text="Update" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateDDl();" OnClick="BtnUpdate_Click" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="gridView" ID="Affiliation" runat="server" Width="100%"
                                                    AutoGenerateColumns="False" HorizontalAlign="Left" DataKeyNames="ENTITYCODE"
                                                    CaptionAlign="Left">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                <input id="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" type="checkbox" />
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkSelect" runat="server" />
                                                            </ItemTemplate>

                                                            <ItemStyle HorizontalAlign="Center" />
                                                            <HeaderStyle Width="35px" HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" SortExpression="ENTITYNAME"></asp:BoundField>
                                                        <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code" SortExpression="ENTITYCODE"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Location" DataField="LOC" SortExpression="Location" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="form-label small" />
                                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                                </asp:GridView>

                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="DdlGroup" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="container-fluid">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Label ID="Lblmsg" runat="server" CssClass="form-label small"></asp:Label>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
                    </Triggers>
                </asp:UpdatePanel>
                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
            </div>
        </div>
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
