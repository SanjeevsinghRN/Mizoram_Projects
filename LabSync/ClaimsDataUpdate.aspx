<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsDataUpdate.aspx.cs" Inherits="LabSync_ClaimsDataUpdate" ValidateRequest="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true"
    CodeFile="ClaimsDataUpdate.aspx.cs"
    Inherits="LabSync_ClaimsDataUpdate" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Preauth/Claims File Management </title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <%--<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 50;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }

        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

        function Validatesearch(type) {
            if ((document.getElementById('<%=Textsearch.ClientID%>').value.length < 3) || (document.getElementById('<%=Textsearch.ClientID%>').value == "Enter Ref No.")) {
                alert("Please Enter a Valid Ref No");
                document.getElementById('<%=Textsearch.ClientID%>').focus();
                return false;
            }
            else {
                if (validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>")) == false) {
                    return false;
                }
                else {
                    if (confirm("Are You Sure to Remove " + type + " Details?")) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
            }
        }


    </script>

    <script type="text/javascript">
        if (document.layers) {
            //Capture the MouseDown event.
            document.captureEvents(Event.MOUSEDOWN);

            //Disable the OnMouseDown event handler.
            document.onmousedown = function () {
                return false;
            };
        }
        else {
            //Disable the OnMouseUp event handler.
            document.onmouseup = function (e) {
                if (e != null && e.type == "mouseup") {
                    //Check the Mouse Button which is clicked.
                    if (e.which == 2 || e.which == 3) {
                        //If the Button is middle or right then disable.
                        return false;
                    }
                }
            };
        }

        //Disable the Context Menu event.
        document.oncontextmenu = function () {
            return false;
        };
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <div style="width: 100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
        <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
            <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
                <div class="form-header" id="myHeader">
                    <h6>Claims Process Data Reset</h6>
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
                                            <a href="ClaimsBillAmountUpdate.aspx" id="a_newbranch" class="btn-link small">Claims Bill Update</a>&nbsp; 
                                            <a href="PreAuthMemberDataUpdate.aspx" id="a1" runat="server" class="btn-link small" style="display: none">Member Data Update</a>&nbsp;
                                            <a href="PreAuthClaimsFileUpdate.aspx" id="a3" class="btn-link small">Preauth/Claims File</a>&nbsp;
                                            <a href="TrailClaimsDataReset.aspx" id="a2" class="btn-link small">Audit Trail</a>&nbsp;
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="Textsearch" runat="server" MaxLength="50" ToolTip="Enter Ref ID" CssClass="form-control small"></asp:TextBox>
                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="Textsearch" WatermarkText="Enter Ref No." WatermarkCssClass="form-control small" />
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:Button ID="BtnApprover" runat="server" Text="Reset Approver" CssClass="btn btn-primary btn-sm" Width="120px" OnClientClick="return Validatesearch('Approver');" OnClick="BtnApprover_Click" />
                                            <asp:Button ID="BtnCMO" runat="server" Text="Reset CMO" CssClass="btn btn-primary btn-sm" Width="120px" OnClientClick="return Validatesearch('CMO');" OnClick="BtnCMO_Click" Visible="false" />
                                            <asp:Button ID="BtnHead" runat="server" Text="Reset Claims Head" CssClass="btn btn-primary btn-sm" Width="120px" OnClientClick="return Validatesearch('Claims Head');" OnClick="BtnHead_Click" Visible="false" />
                                            <asp:Button ID="BtnValidator" runat="server" Text="Reset Validator" CssClass="btn btn-primary btn-sm" Width="120px" OnClientClick="return Validatesearch('Validator');" OnClick="BtnValidator_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="container-fluid">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="BtnApprover" />
                            <asp:AsyncPostBackTrigger ControlID="BtnCMO" />
                            <asp:AsyncPostBackTrigger ControlID="BtnHead" />
                            <asp:AsyncPostBackTrigger ControlID="BtnValidator" />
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
                <div class="container-fluid">
                    <br />
                    <br />
                    <br />
                    &nbsp;&nbsp;
                </div>
                </body>
</asp:Content>
