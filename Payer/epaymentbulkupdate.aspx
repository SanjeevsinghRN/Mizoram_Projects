<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="epaymentbulkupdate.aspx.cs" Inherits="Payer_epaymentbulkupdate" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="epaymentbulkupdate.aspx.cs" Inherits="Payer_epaymentbulkupdate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>E-payment Bulk Confirmation Of Eft Payment</title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        function BulkFileUpload() {
            if (document.getElementById('<%=FileUpload1.ClientID%>').value == null || document.getElementById('<%=FileUpload1.ClientID%>').value == '') {
                alert("Please select File.");
                return false;
            }
            else {
                return true;
            }
        }
    </script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = document.body.scrollHeight - 100;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="form-header" id="myHeader">
            <h6>E-payment Bulk Confirmation Of Eft Payment</h6>
        </div>
        <div>
            <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="container-fluid">
                        <div id="accordion1">
                            <div class="card">
                                <div class="card-header">
                                    <a data-bs-toggle="collapse" href="#collapse1"></a>
                                </div>
                                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                                    <div class="card-body">
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <label for="FileUpload1" class="form-label small">Upload E-payment Bulk Confirmation File</label>
                                                <asp:FileUpload ID="FileUpload1" runat="server" class="form-control small" />
                                            </div>
                                            <div class="col-sm-6 mt-auto">
                                                <asp:Button ID="UploadBTN" runat="server" Text=" UpDate " OnClick="UploadBTN_Click" CssClass="btn btn-primary btn-sm" OnClientClick="return BulkFileUpload();" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="container-fluid">
                        <br />
                        <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label>
                        <asp:GridView ID="GridViewUploadPaymentFileListing" runat="server" AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="true" CaptionAlign="Left" CssClass="gridView" HorizontalAlign="Left">
                            <HeaderStyle CssClass="form-label small" />
                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                        </asp:GridView>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="UploadBTN" />
                </Triggers>
            </asp:UpdatePanel>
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
                        <div class="header">Saving...</div>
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
