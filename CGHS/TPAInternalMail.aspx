<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TPAInternalMail.aspx.cs" Inherits="CGHS_TPAInternalMail" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Payer Internal Mail/Message Management </title>
    <%--<link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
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

        function FieldValidate() {
            if (document.getElementById("<%=TxtSub.ClientID%>").value.length < 3) {
                alert("Please Enter Message Subject");
                document.getElementById("<%=TxtSub.ClientID%>").focus();
                return false;
            }
            if (document.getElementById("<%=TxtNews.ClientID %>").value.length < 3) {
                alert("Please Enter Message Content ");
                document.getElementById("<%=TxtNews.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=TxtNews.ClientID%>').value.length > 1000) {
                alert("Message Content should not exceed more than 1000 character !!!");
                document.getElementById('<%=TxtNews.ClientID%>').focus();
                return false;
            }

            if (document.getElementById("<%=TxtSub.ClientID%>").value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtSub.ClientID%>").value, "Message Subject")) {
                    return false;
                }
            }

            if (document.getElementById("<%=TxtNews.ClientID%>").value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtNews.ClientID%>").value, "Message Content")) {
                    return false;
                }
            }

            document.getElementById('<%=BtnSubmit.ClientID%>').style.visibility = 'hidden';
            setTimeout("document.getElementById('<%=BtnSubmit.ClientID%>').style.visibility='visible';", 5000);

        }


        function ClearFields() {
            document.getElementById('<%=TxtSub.ClientID%>').value = "";
            document.getElementById('<%=TxtNews.ClientID%>').value = "";
            document.getElementById('<%=BtnSubmit.ClientID%>').style.visibility = 'visible';
            return false;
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
</head>
<body ondragstart="return false" draggable="false" oncontextmenu="return false">
    <form id="form1" runat="server" defaultfocus="TxtSub" defaultbutton="BtnSubmit" autocomplete="off">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        <div class="form-header" id="myHeader">
            <h6>Message</h6>
        </div>
        <div class="container-fluid">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Manage Messages for Ref ID :
            <asp:Label ID="LblRefID_PatientName" runat="server"></asp:Label></a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div id="TabAddNews" runat="server" class="card-body">
                            <div class="row">
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Message Subject<sup style="color:red;">*</sup></label>
                                    <asp:TextBox ID="TxtSub" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                </div>
                                </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Message Content<sup style="color:red;">*</sup></label>
                                    <asp:TextBox ID="TxtNews" runat="server" CssClass="form-control small" TextMode="MultiLine" MaxLength="1000" Rows="4"> </asp:TextBox> 
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 mt-auto text-center">                                   
                                    <asp:Button ID="BtnSubmit" runat="server" Text="Save" Width="100px" OnClientClick="return FieldValidate();" CssClass="btn btn-primary btn-sm" OnClick="BtnSubmit_Click" />
                                    <asp:Button ID="BtnCancel" runat="server" Text="Clear" Width="100px" OnClientClick="return ClearFields();" CssClass="btn btn-primary btn-sm" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div style="width: 100%" class="container-fluid">
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                    <br />
                    <br />
                    <asp:Label ID="LblPreauth" runat="server" CssClass="bluecontentbold"></asp:Label><br />
                    <asp:GridView ID="NewsGridView" runat="server" AutoGenerateColumns="False" CssClass="content" AlternatingRowStyle-BackColor="GhostWhite" Width="100%" EnableViewState="false" OnSelectedIndexChanged="NewsGridView_SelectedIndexChanged">
                        <Columns>
                            <asp:BoundField HeaderText="Subject" DataField="SUBJECT">
                                <HeaderStyle Width="26%" />
                                <ItemStyle CssClass="contentField" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Message" DataField="Message">
                                <HeaderStyle Width="28%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Posted By" DataField="POSTEDBY"></asp:BoundField>
                            <asp:BoundField HeaderText="User Role" DataField="USERROLE"></asp:BoundField>
                            <asp:BoundField HeaderText="Posted On" DataField="POSTEDON1"></asp:BoundField>
                            <asp:CommandField SelectText="Edit" HeaderText="Edit" Visible="false" />
                        </Columns>
                        <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                    </asp:GridView>
                    <br />
                    <br />
                    &nbsp;<asp:Label ID="LblClaim" runat="server" CssClass="bluecontentbold"></asp:Label><br />
                    <asp:GridView ID="GridViewclaim" runat="server" AutoGenerateColumns="False" CssClass="content" AlternatingRowStyle-BackColor="GhostWhite" Width="100%" EnableViewState="false" OnSelectedIndexChanged="NewsGridView_SelectedIndexChanged">
                        <Columns>
                            <asp:BoundField HeaderText="Subject" DataField="SUBJECT">
                                <HeaderStyle Width="26%" />
                                <ItemStyle CssClass="contentField" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Message" DataField="Message">
                                <HeaderStyle Width="28%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="POSTEDBY" HeaderText="Posted By" />
                            <asp:BoundField DataField="USERROLE" HeaderText="User Role" />
                            <asp:BoundField DataField="POSTEDON1" HeaderText="Posted On" />
                            <asp:CommandField SelectText="Edit" HeaderText="Edit" Visible="false" />
                        </Columns>
                        <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                    </asp:GridView>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="BtnSubmit" />
                </Triggers>
            </asp:UpdatePanel>
            <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel2">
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
    </form>
</body>
</html>
