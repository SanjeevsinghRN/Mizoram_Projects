<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="CaseWithHeld.aspx.cs" Inherits="PPN_TPA_UI_CaseWithHeld" Title="Case WithHeld" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../../../ClaimTPA.js"></script>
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
        }
        function Validatesearch() {
            if (document.getElementById('<%=Textsearch.ClientID %>').value.length <= 2) {
                alert("Please Enter minimum 3 characters to Serach");
                return false;
            }
            if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
                return chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search input");
            }
      //return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));

        }

        function ShowCnacelAuthPanel(e) {
            $find('MPE3').show();
            var pnlPopup = $get('<%= this.PanelCancelAuth.ClientID %>');
            var x = 200;
            var y = document.body.scrollTop + 300;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
            document.getElementById('<%=TxtCancelRemarks.ClientID %>').focus();
            return false;
        }
        //function ShowPopup()
        // {
        //     $find('MPE3').show(); 
        //     return false;
        // } 
        //function clospopup()
        //{
        //$find('MPE3').hide();
        //}

        function ValidateCloseRem() {
            if (document.getElementById('<%=TxtCancelRemarks.ClientID %>').value.length < 3) {
                alert("Please Enter Remarks");
                document.getElementById('<%=TxtCancelRemarks.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtCancelRemarks.ClientID%>').value.length > 0) {
                return chkSpecialCharsByCntrl(document.getElementById("<%=TxtCancelRemarks.ClientID%>").value, "Remarks");
            }

            document.getElementById('<%=BtnCancelPreauth1.ClientID%>').style.visibility = 'hidden';
            setTimeout("document.getElementById('<%=BtnCancelPreauth1.ClientID%>').style.visibility='visible';", 20000);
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
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <div class="form-header" id="myHeader">
            <h6>Case Withhold\Release</h6>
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
                                    <asp:Button ID="btnNewCaseWithHold" runat="server" CssClass="btn btn-primary btn-sm" Text="New Case Withhold" OnClick="btnNewCaseWithHold_Click" />&nbsp;&nbsp;
                                            <asp:Button ID="btnAuditTrail" runat="server" Text="AuditTrail" OnClick="btnAuditTrail_Click" CssClass="btn btn-primary btn-sm" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <asp:TextBox ID="Textsearch" runat="server" CssClass="form-control small" MaxLength="50"></asp:TextBox>
                                </div>
                                <div class="col-sm-6">
                                    <asp:Button ID="Btnsearch" runat="server" CssClass="btn btn-primary btn-sm" Text="Search" OnClick="Btnsearch_Click" OnClientClick="return Validatesearch();"></asp:Button>
                                    <asp:Button ID="ExcelImageBtn" runat="server" Text="Download EXCEL" CssClass="btn btn-primary btn-sm" Width="130px" OnClick="ExcelImageBtn_Click" Visible="false" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="container-fluid">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>

                    <asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                    <asp:GridView CssClass="gridview" ID="GVLock" runat="server" Width="100%" CaptionAlign="Left" HorizontalAlign="Left"
                        AutoGenerateColumns="False" AllowSorting="True" OnRowDataBound="GVLock_RowDataBound" AllowPaging="True" PageSize="20" DataKeyNames="refno" OnRowCommand="GVLock_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Ref ID">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkbtnRefNO" runat="server" Text='<%#Eval("Refno") %>' CommandName="RefID"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Case Type" DataField="CASETYPE" SortExpression="CASETYPE" />
                            <asp:BoundField HeaderText="Remarks" DataField="LOCKEDREMARKS" SortExpression="LOCKEDREMARKS" />
                            <asp:BoundField HeaderText="Withheld By" DataField="LOCKEDBY" SortExpression="LOCKEDBY" />
                            <asp:BoundField HeaderText="Withheld Time" DataField="LOCKEDTIME1" SortExpression="LOCKEDTIME1" />
                            <asp:BoundField HeaderText="Released By" DataField="UNLOCKEDBY" SortExpression="UNLOCKEDBY" Visible="false" />
                            <asp:BoundField HeaderText="Released Remarks" DataField="UNLOCKEDREMARKS" SortExpression="UNLOCKEDREMARKS" Visible="false" />
                            <asp:BoundField HeaderText="Released Time" DataField="UNLOCKEDTIME1" SortExpression="UNLOCKEDTIME1" Visible="false" />
                            <asp:TemplateField HeaderText="Release">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkbtnLock" runat="server" Text="Lock" ToolTip='<%#Eval("LOCKENABLE") %>' CommandName="Unlock"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />                        <AlternatingRowStyle BackColor="GhostWhite" />

                    </asp:GridView>
                    <asp:Panel ID="PanelCancelAuth" runat="server" Style="display: none; width: 700px;" CssClass="modalPopup">
                        <div class="form-header">
                            Release the Case
                        </div>
                        <br />
                        <span class="contentField">Remarks</span><sup>*</sup>
                        <asp:TextBox ID="TxtCancelRemarks" CssClass="form-control1" runat="server" MaxLength="200" Width="90%"></asp:TextBox>
                        <br />
                        <input type="hidden" id="Hidden2" runat="server" />
                        <div style="text-align: center;">
                            <asp:Button Text="Release" runat="server" ID="BtnCancelPreauth1" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateCloseRem();" OnClick="BtnCancelPreauth1_Click" />
                            &nbsp; 
 <asp:Button Text="Close" runat="server" ID="BtnCancel1" CssClass="btn btn-primary btn-sm" />
                        </div>
                    </asp:Panel>
                    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground"
                        TargetControlID="Hidden2" BehaviorID="MPE3" RepositionMode="None"
                        PopupControlID="PanelCancelAuth" CancelControlID="BtnCancel1" PopupDragHandleControlID="PanelCancelAuth" />
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                    <asp:AsyncPostBackTrigger ControlID="btnAuditTrail" />
                    <asp:AsyncPostBackTrigger ControlID="GVLock" />
                </Triggers>
            </asp:UpdatePanel>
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
                    <div class="header">Loading...</div>
                    <div class="body">
                        <img src="../../../imagesNew/activity.gif" alt="" />
                    </div>
                </div>
            </asp:Panel>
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

