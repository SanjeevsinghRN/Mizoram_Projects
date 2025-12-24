<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true"
    CodeFile="OP_PatientDemographicInfoEditTrail.aspx.cs" Inherits="OP_PPN_OP_PatientDemographicInfoEditTrail" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>DC Edit Patient Demographic Information Audit Trail</title>
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
        }

        function validation() {
            var IsValid = true;
            if (document.getElementById('<%=txtSearch.ClientID %>').value.length < 3) {
                alert("Please Enter min 3 characters");
                document.getElementById('<%=txtSearch.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtSearch.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtSearch.ClientID%>").value, "Search");
            }
            return IsValid;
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
    <body ondragstart="return false" draggable="false">
        <div class="form-header" id="myHeader">
            <h6>DC Edit Patient Demographic Information</h6>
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
                                <div class="col-sm-5">
                                    <asp:TextBox ID="txtSearch" CssClass="form-control small" runat="server" ToolTip="Enter refno to Search"></asp:TextBox>
                                </div>
                                <div class="col-sm-7">
                                    <asp:Button ID="btnSearch" Text="Search" runat="server" OnClientClick="return validation();" CssClass="btn btn-primary btn-sm" OnClick="btnSearch_Click" />
                                    <asp:Button ID="btnExcel" runat="server" Text="Download" OnClick="btnExcel_Click" CssClass="btn btn-primary btn-sm" />
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label ID="lblMsg" runat="server" CssClass="form-label small"></asp:Label>

                                            <asp:GridView CssClass="gridView" ID="GVFillPatientDemoInfoDraft" runat="server" AllowPaging="true" PageSize="20"
                                                AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                                CaptionAlign="Left"
                                                OnPageIndexChanging="GVFillPatientDemoInfoDraft_PageIndexChanging">
                                                <Columns>
                                                    <asp:BoundField DataField="REFNO" HeaderText="Refno" />
                                                    <asp:BoundField DataField="HID" HeaderText="HID" />
                                                    <asp:BoundField DataField="PayerZone" HeaderText="Payer Zone" />
                                                    <asp:BoundField DataField="URN" HeaderText="URN" />
                                                    <asp:BoundField DataField="CardType" HeaderText="Card Type" />
                                                    <asp:BoundField DataField="FamilyCardNo" HeaderText="Card No" />
                                                    <asp:BoundField DataField="UpdateBy" HeaderText="Updated By" />
                                                    <asp:BoundField DataField="UpdatedOn" HeaderText="Updated On" />
                                                </Columns>
                                                <HeaderStyle CssClass="form-label-smallgrid small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="btnSearch" />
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
                        <img src="../../../imagesNew/activity.gif" alt="" />
                    </div>
                </div>
            </asp:Panel>
        </div>
    </body>
</asp:Content>
