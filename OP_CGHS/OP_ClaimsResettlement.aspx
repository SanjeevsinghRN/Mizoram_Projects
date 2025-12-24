<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_ClaimsResettlement.aspx.cs" Inherits="OP_CGHS_OP_ClaimsResettlement" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="OP_ClaimsResettlement.aspx.cs" Inherits="OP_CGHS_OP_ClaimsResettlement" Title="Case WithHeld" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <title>Online Insurance Claims Resettlement </title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <!--<script type="text/javascript" src="../dhtmlwindow/dhtmlwindow.js"></script>-->
    <script type="text/javascript" src="../dhtmlwindow/dhtmlwindow_1.js"></script>
    <link rel="stylesheet" href="../dhtmlwindow/dhtmlwindow.css" type="text/css" />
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
        function ShowPopup() {
            $find('MPE1').show();
            return false;
        }
        function diaplayClaimResettlement(refno) {
            dhtmlwindow.open("googlebox", "iframe", "../OP_CGHS/OP_ClaimsResettlementProcess.aspx?refno=" + refno + "", "OP Claims Resettlement Process", "width=1000px,height=450px,resize=1,scrolling=1,center=1", "recal")
            // return false;
        }
        function HospSelected1(source, eventArgs) {
            document.getElementById('<%=TxtHospCode1.ClientID%>').value = eventArgs.get_value();
        }

        function Validatesearch() {
            var IsValid = false;
            if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtname.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtCardNo.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (document.getElementById('<%=DDLtpaZone.ClientID%>').value != 'All') {
                IsValid = true;
            }
            if (document.getElementById('<%=TxtHospCode1.ClientID%>').value.length > 2) {
                IsValid = true;
            }
            if (!IsValid) {
                alert("Please Enter correct value for search");
            }

            if (IsValid && document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRefNo.ClientID%>").value, "RefNo");
            }
            if (IsValid && document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Name");
            }
            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
            }
            if (IsValid && document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Card No");
            }
            if (IsValid && document.getElementById('<%=txtProvider.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtProvider.ClientID%>").value, "Hospital");
            }
            return IsValid;
        }

    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="form-header" id="myHeader">
            <h6>Claims Resettlement</h6>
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
                                    <asp:Label CssClass="form-label small" ID="Label3" runat="server">Ref No.</asp:Label>
                                    <input id="txtRefNo" type="text" runat="server" class="form-control small" maxlength="100" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label1" runat="server">Name</asp:Label>
                                    <input id="txtname" type="text" runat="server" class="form-control small" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label2" runat="server">URN No.</asp:Label>
                                    <input id="txtUrnNo" type="text" runat="server" class="form-control small" maxlength="100" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="Label4" runat="server">Card No.</asp:Label>
                                    <input id="txtCardNo" type="text" runat="server" class="form-control small" maxlength="100" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">TPA Zone</label>
                                    <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Hospital</label>
                                    <asp:TextBox ID="txtProvider" runat="server" CssClass="form-control small"></asp:TextBox>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtProvider" WatermarkText="Enter Hospital" WatermarkCssClass="form-control small" />
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCompletionListHospital" ServicePath="../PPN/TPA/UI/HospitalAutoComplete.asmx" OnClientItemSelected="HospSelected1" TargetControlID="txtProvider"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="TxtHospCode1" />
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Date From</label>
                                    <div class="input-group">
                                        <input id="txtFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" onkeypress="return false" />
                                        <a id="a1" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'a1','dd/MM/yyyy'); return false;">
                                            <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                        <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff;padding-left:-938px; top: -199px;"></div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">To</label>
                                    <div class="input-group">
                                        <input id="txtToDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" onkeypress="return false" />
                                        <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                            <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-left: -1150px; margin-top: -175px;"></div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-primary btn-sm" Text="Search" Width="120px" OnClick="btnSearch_Click" OnClientClick="return Validatesearch();"></asp:Button>
                                    <asp:Button ID="btnUnSubmitted" runat="server" CssClass="btn btn-primary btn-sm" Text="UnSubmitted" Visible="false" Width="120px" OnClick="btnUnSubmitted_Click"></asp:Button>
                                    <asp:Button ID="btnUnProcessed" runat="server" CssClass="btn btn-primary btn-sm" Text="UnProcessed" Width="120px" OnClick="btnUnProcessed_Click"></asp:Button>
                                    <asp:Button ID="btnProcessed" runat="server" CssClass="btn btn-primary btn-sm" Text="Processed" Width="120px" OnClick="btnProcessed_Click"></asp:Button>
                                    <asp:Button ID="btnDownloadExcel" runat="server" CssClass="btn btn-primary btn-sm" Text="Download Excel" Width="120px" OnClick="btnDownloadExcel_Click" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label CssClass="form-label small" ID="lblMsg" runat="server"></asp:Label>
                                            <asp:GridView ID="gdvClaimResettlement" CssClass="gridview" runat="server" Width="100%" RowStyle-HorizontalAlign="Center"
                                                AutoGenerateColumns="False" OnRowDataBound="gdvClaimResettlement_RowDataBound">
                                                <Columns>
                                                    <asp:HyperLinkField DataTextField="REFNO" HeaderText="Ref No" NavigateUrl="" />
                                                    <asp:BoundField DataField="PR_NAME" HeaderText="Patient Name" />
                                                    <asp:BoundField DataField="CARDNO" HeaderText="Card No" />
                                                    <asp:BoundField DataField="IP_OPNO" HeaderText="IP/OP No" />
                                                    <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" />
                                                    <asp:BoundField DataField="APPAMOUNT" HeaderText="Preauth Approved Amt." />
                                                    <asp:BoundField DataField="BILLTOT" HeaderText="Claim Bill Amt." />
                                                    <asp:BoundField DataField="CH_APPAMT" HeaderText="Claim Approved Amt." />
                                                    <asp:BoundField DataField="BALAMOUNT" HeaderText="Balance Amt." />
                                                    <asp:BoundField DataField="RESETTLEMENT_AMT" HeaderText="Resettlement Amt." />
                                                    <asp:BoundField DataField="RE_PAYMENTSTATUS" HeaderText="Payment Status" />
                                                    <asp:BoundField DataField="RESETTLEMENTREMARKS" HeaderText="Resettlement Remarks" />
                                                </Columns>
                                                <HeaderStyle CssClass="form-label small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="btnSearch" />
                                            <asp:AsyncPostBackTrigger ControlID="btnUnSubmitted" />
                                            <asp:AsyncPostBackTrigger ControlID="btnUnProcessed" />
                                            <asp:AsyncPostBackTrigger ControlID="btnProcessed" />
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
                        <img src="../imagesNew/activity.gif" alt="" />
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
