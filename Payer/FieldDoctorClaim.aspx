<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FieldDoctorClaim.aspx.cs" Inherits="CGHS_FieldDoctorClaim" ValidateRequest="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="FieldDoctorClaim.aspx.cs" Inherits="CGHS_FieldDoctorClaim" Title="Case WithHeld" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>hConnect: Claims Management Platform </title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            var gridView = $get('<%= this.ClaimsGrid.ClientID %>');

            pnlPopup.style.display = '';
            var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
            var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);

            var x = gridViewBounds.x;
            var y = gridViewBounds.y + 50;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }

        function onUpdated() {

            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');

            pnlPopup.style.display = 'none';
        }

        function Validatesearch() {
            return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
        }
        function ValidateReport() {

            if (document.getElementById("<%=DdlFieldDoctor.ClientID%>").value == "Select Field Doctor") {
                alert("Please Select a Field Doctor !!");
                document.getElementById("<%=DdlFieldDoctor.ClientID%>").focus();
                return false;
            }
            var regexpr = /(.DOC|.PDF|.doc|.pdf)$/;
            var fileCtrl = document.getElementById("<%=fileReport.ClientID%>");


            if (fileCtrl) {
                if (fileCtrl.value.length > 3) {
                    if (fileCtrl.value.search(regexpr) == -1) {
                        alert("Only pdf and doc File Format is Allowed !!");
                        return false;
                    }
                }
                else if (document.getElementById("<%=TxtFieldRem.ClientID%>").value.length < 3) {
                    alert('Please Select Report File or Enter Field Doctor Remarks !!');
                    document.getElementById("<%=TxtFieldRem.ClientID%>").focus();
                    return false;
                }

            }

        }


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div style="width: 100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="form-header" id="myHeader">
                <h6>Claims Field Reports Management</h6>
            </div>
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1"></a>
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body" id="tr_ClaimResettlement" runat="server">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Input Text</label>
                                        <asp:TextBox ID="Textsearch" runat="server" CssClass="form-control small" MaxLength="50"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3 mt-auto">
                                        <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="Btnsearch_Click" OnClientClick="return Validatesearch();" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Zone</label>
                                        <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small" AutoPostBack="True" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Hospital</label>
                                        <asp:DropDownList ID="ddlHosp" runat="server" CssClass="form-select small" AutoPostBack="True" OnSelectedIndexChanged="ddlHosp_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-6 mt-auto">
                                        <asp:Button ID="BtnProcessed" runat="server" Text="Processed" CssClass="btn btn-primary btn-sm" Width="105px" OnClick="BtnProcessed_Click" />
                                        <asp:Button ID="BtnUnProcessed" runat="server" Text="UnProcessed" CssClass="btn btn-primary btn-sm" Width="105px" OnClick="BtnUnProcessed_Click" />
                                        <input id="hidType" type="hidden" runat="server" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table style="width: 100%" id="Tab_FieldReport" class="gridView" runat="server" visible="false">
                                                    <thead>
                                                        <tr>
                                                            <th style="width: 15%">Patient</th>
                                                            <th style="width: 15%">Hospital</th>
                                                            <th style="width: 15%">Field Doctor</th>
                                                            <th style="width: 30%">Field Doctor Remarks</th>
                                                            <th style="width: 25%">Field Doctor Report (PDF/DOC)</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="LblPatient" CssClass="bluecontentbold" runat="server"></asp:Label></td>
                                                            <td>
                                                                <asp:Label ID="LblHosp" CssClass="bluecontentbold" runat="server"></asp:Label></td>
                                                            <td>
                                                                <asp:DropDownList ID="DdlFieldDoctor" runat="server" CssClass="form-control1"></asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="TxtFieldRem" runat="server" MaxLength="1000" CssClass="form-control1" TextMode="MultiLine" Width="100%"></asp:TextBox></td>
                                                            <td>
                                                                <asp:FileUpload ID="fileReport" runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="5">
                                                                <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="btn btn-primary btn-sm" Width="120px" OnClientClick="return ValidateReport();" OnClick="BtnSaveUpdate_Click" />
                                                                &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="btn btn-primary btn-sm" Width="120px" OnClick="BtnClear_Click" />
                                                                <br />
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>

                                                <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                                                <asp:GridView ID="ClaimsGrid" CssClass="gridView" runat="server" Width="100%" AutoGenerateColumns="False" AllowPaging="true" PageSize="20"
                                                    HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowSorting="True" DataKeyNames="FIELD_REMARKS1,HID,hospcode,CLAIMRESPSTATUS"
                                                    OnSelectedIndexChanged="ClaimsGrid_SelectedIndexChanged" OnPageIndexChanging="ClaimsGrid_OnPageIndexChanging" OnRowDataBound="ClaimsGrid_OnRowDataBound">
                                                    <Columns>

                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="REFNO" HeaderText="Ref Id" SortExpression="REFNO" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PR_NAME" HeaderText="Patient" SortExpression="PR_NAME" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PR_TPAID" HeaderText="Patient Payer Id" SortExpression="PR_TPAID" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="HOSPNAME" HeaderText="Hospital" SortExpression="HOSPNAME" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TPAZONE" HeaderText="Zone" SortExpression="TPAZONE" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CLAIMSTATUS" HeaderText="Status" SortExpression="CLAIMSTATUS">
                                                            <ItemStyle ForeColor="RoyalBlue" />
                                                        </asp:BoundField>
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CLAIMSUBTIME" HeaderText="Request Time" SortExpression="CLAIMSUBTIME1" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="REPORTTIME" HeaderText="Report Time" SortExpression="REPORTTIME1" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="Assigned Doctor" SortExpression="ASSIGNED_DOCTOR" DataField="ASSIGNED_DOCTOR" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="field_doctor" HeaderText="Field Doctor" SortExpression="field_doctor" />
                                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="FIELD_REMARKS" HeaderText="Doctor Remarks">
                                                            <ItemStyle ForeColor="DarkGreen" />
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="Field Report">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lbReport" OnCommand="lbReport_OnCommand" Text='<%# Eval("FIELD_REPORT") %>' CommandName='<%# Eval("FIELD_REPORT") %>' runat="server"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:CommandField ShowSelectButton="True" SelectText="Update Report" />

                                                    </Columns>
                                                    <HeaderStyle CssClass="form-label small" />
                                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="BtnSaveUpdate" />
                                                <asp:AsyncPostBackTrigger ControlID="ClaimsGrid" />
                                                <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                                                <asp:AsyncPostBackTrigger ControlID="BtnProcessed" />
                                                <asp:AsyncPostBackTrigger ControlID="BtnUnProcessed" />
                                                <asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlHosp" />
                                                <asp:AsyncPostBackTrigger ControlID="BtnClear" />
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
