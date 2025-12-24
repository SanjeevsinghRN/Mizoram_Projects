<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FieldDoctorManage.aspx.cs" Inherits="Payer_FieldDoctorManage" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="FieldDoctorManage.aspx.cs" Inherits="Payer_FieldDoctorManage" Title="Case WithHeld" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Camp Doctor Management MIS </title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <%--<link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            var gridView = $get('<%= this.GridApplicant.ClientID %>');

            pnlPopup.style.display = '';
            var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
            var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);

            var x = gridViewBounds.x;
            var y = gridViewBounds.y + 150;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }

        function onUpdated() {

            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');

            pnlPopup.style.display = 'none';
        }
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
            return true;
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div style="width: 100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="form-header" id="myHeader">
                <h6>Camp Doctor Management</h6>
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
                                    <div class="col-sm-12 text-end">
                                        <a href="fieldDoctorNew.aspx" id="a_newbranch" runat="server" class="btn btn-primary btn-sm">Add New Camp Doctor</a>
                                        <a href="FieldDoctorAff.aspx" id="a_fdaff" class="btn btn-primary btn-sm">Manage Affiliation</a>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Input Text</label>
                                        <asp:TextBox ID="Textsearch" runat="server"  MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3 mt-auto">
                                        <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                                <asp:Label ID="Lblmsg" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:GridView CssClass="gridView" ID="GridApplicant" runat="server" Width="100%" EnableViewState="false" OnRowDataBound="GridApplicant_RowDataBound"
                                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                                    CaptionAlign="Left" AllowPaging="true" PageSize="20" RowStyle-HorizontalAlign="Left" OnPageIndexChanging="GridApplicant_PageIndexChanging">
                                                    <Columns>
                                                        <asp:HyperLinkField DataTextField="DOCNAME" HeaderText="Camp Doctor" DataNavigateUrlFields="FIELDDOCID"
                                                            DataNavigateUrlFormatString="FieldDoctorNew.aspx?FIELDDOCID={0}" SortExpression="DOCNAME" />
                                                        <asp:BoundField HeaderText="Mobile" DataField="MOBILE" />
                                                        <asp:BoundField HeaderText="Contact Phone" DataField="PHONE" />
                                                        <asp:BoundField HeaderText="Email Id" DataField="EMAIL" SortExpression="EMAIL" />
                                                        <asp:BoundField DataField="CITY" HeaderText="City" SortExpression="CITY" />
                                                        <asp:BoundField DataField="DOC_MGR" HeaderText="Camp Doctor Manager" SortExpression="DOC_MGR" />
                                                        <asp:BoundField DataField="STATUS" HeaderText="Active" SortExpression="STATUS" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="form-label small" />
                                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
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
                        <div class="header">Searching...</div>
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
