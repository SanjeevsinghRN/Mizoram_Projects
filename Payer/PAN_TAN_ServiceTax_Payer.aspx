<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PAN_TAN_ServiceTax_Payer.aspx.cs" Inherits="Payer_PAN_TAN_ServiceTax_Payer" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>
<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="PAN_TAN_ServiceTax_Payer.aspx.cs" Inherits="Payer_PAN_TAN_ServiceTax_Payer" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Claims Payment Management Platform </title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>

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

        function ValidateFields() {
            if (document.getElementById('<%=TxtPanNo.ClientID%>').value.length < 9) {
                alert("Please Enter Proper PAN Number");
                document.getElementById("<%=TxtPanNo.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=TxtTanNo.ClientID%>').value.length < 9) {
                alert("Please Enter Proper TAN Number");
                document.getElementById("<%=TxtTanNo.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=TxtServiceTRegNo.ClientID%>').value.length < 9) {
                alert("Please Enter Proper Service Tax Registration Number");
                document.getElementById("<%=TxtServiceTRegNo.ClientID%>").focus();
                return false;
            }
            if (!chkSpecialChars1('TxtPanNo')) {
                return false;
            }
            if (!chkSpecialChars1('TxtTanNo')) {
                document.getElementById("<%=TxtTanNo.ClientID%>").focus();
                return false;
            }
            if (!chkSpecialChars1('TxtServiceTRegNo')) {
                document.getElementById("<%=TxtServiceTRegNo.ClientID%>").focus();
                return false;
            }

            if (document.getElementById('<%=TxtPanNo.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtPanNo.ClientID%>").value, "PAN No")) {
                    return false;
                }
            }

            if (document.getElementById('<%=TxtTanNo.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtTanNo.ClientID%>").value, "TAN No")) {
                    return false;
                }
            }

            if (document.getElementById('<%=TxtServiceTRegNo.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtServiceTRegNo.ClientID%>").value, "Service Tax Reg. No")) {
                    return false;
                }
            }

            return true;
        }

    </script>

    <script language="javascript" type="text/javascript">
        function txtvalidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            if (keyCode >= 97 && keyCode <= 122) {
                return true;
            }
            else if (keyCode >= 48 && keyCode <= 57) {
                return true;
            }
            else if (keyCode >= 65 && keyCode <= 90) {
                return true;
            }
            else if ((keyCode == 95) || (keyCode == -1) || (keyCode == 8) || (keyCode == 47) || (keyCode == 45)) {
                return true;
            }
            else {
                return false;
            }
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </ajaxToolkit:ToolkitScriptManager>--%>
        <div class="form-header" id="myHeader">
            <h6>Manage Payer Tax IDs: PAN, TAN and Service Tax Reg. No.</h6>
        </div>
        <div style="width: 100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1"></a>
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="TxtPanNo" class="form-label small">PAN <sup>*</sup></label>
                                        <asp:TextBox ID="TxtPanNo" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="TxtTanNo" class="form-label small">TAN<sup>*</sup></label>
                                        <asp:TextBox ID="TxtTanNo" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="TxtServiceTRegNo" class="form-label small">Service Tax Reg. No.<sup>*</sup></label>
                                        <asp:TextBox ID="TxtServiceTRegNo" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 text-center">
                                        <asp:Button ID="BtnSaveUpdate" runat="server" Text="Update" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFields();" OnClick="BtnSaveUpdate_Click" />
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="BtnSaveUpdate" />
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
                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
                    TargetControlID="UpdatePanel1">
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
                        <div class="header">
                            Updating...
                        </div>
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