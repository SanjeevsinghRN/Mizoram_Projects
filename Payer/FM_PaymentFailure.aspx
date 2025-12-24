<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_PaymentFailure.aspx.cs" Inherits="Payer_FM_PaymentFailure" EnableSessionState="ReadOnly" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="FM_PaymentFailure.aspx.cs" Inherits="Payer_FM_PaymentFailure" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Online Payment Failure Management Platform </title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.offsetX = -300;
        cal1x.offsetY = -340;
        var today = new Date();
        var thisYear = today.getFullYear();
        var thisMonth = today.getMonth();
        var thisDay = today.getDate();
        var disablemonth = new Date(thisYear, thisMonth, thisDay - 7);
        cal1x.addDisabledDates(null, formatDate(disablemonth, "MM/dd/yyyy"));
    </script>

    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            var gridView = $get('<%= this.GridEFTData.ClientID %>');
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
    </script>

    <script language="javascript" type="text/javascript">
        var rowindex = 0;
        function validate_checkbox(rdo) {
            all = document.getElementsByTagName("input");
            count = 0;
            for (i = 0; i < all.length; i++) {
                if (all[i].type == "checkbox") {
                    if (all[i].checked == true) {
                        count++;
                    }
                }
            }
            if (count > 1) {
                for (i = 0; i < all.length; i++) {
                    if (all[i].type == "checkbox") {
                        all[i].checked = false;
                    }
                }
            }
            if (count != 0) {
                rdo.checked = true;
            }
        }

        function Confirmation(btn_name) {
            if (EFTSelectedOrNot()) {
                var gridViewId = '<%=GridEFTData.ClientID%>';
                var gridViewCtl = document.getElementById(gridViewId);
                var eftfile = gridViewCtl.rows[rowindex].cells[1].innerHTML;
                document.getElementById('<%=LblEftfile.ClientID%>').innerHTML = eftfile;
                if (btn_name == "confirm") {
                    $find('MPE1').show();
                    return false;
                }
                else if (btn_name == "cancel") {
                    $find('MPE2').show();
                    return false;
                }
            } //if EFT selected
            else {
                return false;
            }
        }

        function EFTSelectedOrNot() {
            all = document.getElementsByTagName("input");
            flag = false;
            count = 0;
            for (i = 0; i < all.length; i++) {
                if (all[i].type == "checkbox") {
                    count++;
                    if (all[i].checked == true) {
                        flag = true;
                        break;
                    }
                }
            }
            if (flag) {
                rowindex = count;
                return true;
            }
            else {
                alert("Please Select the Ref No. Create Claims Payment Failure Details !");
                return false;
            }
        }

        function Validatesearch() {
            return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
        }

        function FinalValidation_Search() {

            var userName = document.getElementById('<%=txtname.ClientID%>').value;
            var refno = document.getElementById('<%=txtRefNo.ClientID%>').value;
            var urnNo = document.getElementById('<%=txtUrnNo.ClientID%>').value;
            var Provider = document.getElementById('<%=DdlProvider.ClientID%>').value;
            var Zone = document.getElementById('<%=ddlZone.ClientID%>').value;
            var eftFileId = document.getElementById('<%=txtEftFileId.ClientID%>').value;
            var eftFileName = document.getElementById('<%=txtEftFileName.ClientID%>').value;
            var createdBy = document.getElementById('<%=txtCreatedBy.ClientID%>').value;
            var confirmBy = document.getElementById('<%=txtCreatedBy.ClientID%>').value;
            var paymentStatus = document.getElementById('<%=ddlPaymentStatus.ClientID%>').value;
            var failureStatus = document.getElementById('<%=ddlFailureStatus.ClientID%>').value;

            var IsValid = false;

            if (userName.length > 2) {
                IsValid = true;
            }
            if (refno.length > 2) {
                IsValid = true;
            }
            if (urnNo.length > 2) {
                IsValid = true;
            }
            if (eftFileId.length > 2) {
                IsValid = true;
            }
            if (eftFileName.length > 2) {
                IsValid = true;
            }
            if (createdBy.length > 2) {
                IsValid = true;
            }
            if (confirmBy.length > 2) {
                IsValid = true;
            }
            if (Provider != "0") {
                IsValid = true;
            }
            if (Zone != "0") {
                IsValid = true;
            }
            if (paymentStatus != "0") {
                IsValid = true;
            }
            if (failureStatus != "0") {
                IsValid = true;
            }
            if (!IsValid) {
                alert("Please enter search input with minimum 3 characters or Select Zone or Hospital or Payment Status or Failure Status");
                return false;
            }

            if (refno.Length > 0) {
                if (!chkSpecialCharsByCntrl(refno.value, "RefNo")) {
                    return false;
                }
            }

            if (userName.Length > 0) {
                if (!chkSpecialCharsByCntrl(userName.value, "Name")) {
                    return false;
                }
            }

            if (urnNo.Length > 0) {
                if (!chkSpecialCharsByCntrl(urnNo.value, "urnNo")) {
                    return false;
                }
            }

            return true;
        }

        function validateConfirmPayment() {
            if (document.getElementById('<%=TxtEFTID.ClientID%>').value.length < 3) {
                alert("Please Enter Informed By.");
                document.getElementById('<%=TxtEFTID.ClientID%>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtEFTID.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtEFTID.ClientID%>").value, "Informed By")) {
                    return false;
                }
            }

            if (document.getElementById('<%=txtFromDate.ClientID%>').value.length != 10) {
                alert("Please Enter Information Date Time.");
                document.getElementById('<%=txtFromDate.ClientID%>').focus();
                return false;
            }
            if (isDate1(document.getElementById('<%=txtFromDate.ClientID%>').value) == false) {
                document.getElementById('<%=txtFromDate.ClientID%>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtConfRem.ClientID%>').value.length < 3) {
                alert("Please Enter Payment Failure Reason.");
                document.getElementById('<%=TxtConfRem.ClientID%>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtConfRem.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtConfRem.ClientID%>").value, "Payment Failure Reason")) {
                    return false;
                }
            }

            return true;
        }

        function validateCancelPayment() {
            if (document.getElementById('<%=TxtCancelremarks.ClientID%>').value.length < 3) {
                alert("Please Enter Cancellation Remarks.");
                document.getElementById('<%=TxtCancelremarks.ClientID%>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtCancelremarks.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCancelremarks.ClientID%>").value, "Cancellation Remarks")) {
                    return false;
                }
            }

            return true;
        }
        function ValidateMinute() {
            var Min = document.getElementById('<%=TxtMin.ClientID%>').value;
            if (parseInt(Min) > 59) {
                document.getElementById('<%=TxtMin.ClientID%>').value = "59";
            }
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="form-header" id="myHeader">
            <h6>Claims Payment Failure Details Management</h6>
            <input type="hidden" id="pid_hidden" runat="server" />
        </div>
        <div style="width: 100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1">Payment Failure Details</a>
                            <input type="hidden" id="Hidden2" runat="server" />
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label id="lblRefNo" runat="server" for="txtRefNo" class="form-label small">Ref No.</label>
                                        <input id="txtRefNo" type="text" runat="server" class="form-control small" maxlength="100" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblName" runat="server" for="txtname" class="form-label small">Name</label>
                                        <input id="txtname" type="text" runat="server" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblUrnNo" runat="server" for="txtUrnNo" class="form-label small">URN No.</label>
                                        <input id="txtUrnNo" type="text" runat="server" class="form-control small" maxlength="22" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblEftFileId" runat="server" for="txtEftFileId" class="form-label small">EFT File Id</label>
                                        <input id="txtEftFileId" type="text" runat="server" class="form-control small" maxlength="100" />
                                    </div>
                                </div>
                                <div class="row" style="display: none">
                                    <div class="col-sm-3">
                                        <label id="lblEftFileName" runat="server" for="txtEftFileName" class="form-label small">EFT File Name</label>
                                        <input id="txtEftFileName" type="text" runat="server" class="form-control small" maxlength="100" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblCreatedBy" runat="server" for="txtCreatedBy" class="form-label small">Created By</label>
                                        <input id="txtCreatedBy" type="text" runat="server" class="form-control small" maxlength="100" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblConfirmBy" runat="server" for="txtConfirmBy" class="form-label small">Confirm By</label>
                                        <input id="txtConfirmBy" type="text" runat="server" class="form-control small" maxlength="100" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label id="lblZone" runat="server" for="ddlZone" class="form-label small">Zone</label>
                                        <asp:DropDownList ID="ddlZone" runat="server" class="form-select small"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="lblProvider" runat="server" for="DdlProvider" class="form-label small">Provider</label>
                                        <asp:DropDownList ID="DdlProvider" runat="server" class="form-select small">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="Label1" runat="server" for="ddlPaymentStatus" class="form-label small">Payment Status</label>
                                        <asp:DropDownList ID="ddlPaymentStatus" runat="server" class="form-select small">
                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                            <asp:ListItem Value="UNPAID">UnPaid</asp:ListItem>
                                            <asp:ListItem Value="PAID">Paid</asp:ListItem>
                                            <asp:ListItem Value="CANCELLED">NEFT Return</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label id="Label2" runat="server" for="ddlFailureStatus" class="form-label small">Failure Status</label>
                                        <asp:DropDownList ID="ddlFailureStatus" runat="server" class="form-select small">
                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                            <asp:ListItem Value="FAILED">FAILED</asp:ListItem>
                                            <asp:ListItem Value="UNPAID">UNPAID</asp:ListItem>
                                            <asp:ListItem Value="CANCELLED">CANCELLED</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-sm-12 text-center">
                                        <asp:Button ID="btnCashelessSearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="btnCashelessSearch_Click" OnClientClick="return FinalValidation_Search();" />
                                        <asp:TextBox ID="Textsearch" runat="server" Width="300px" Visible="false"></asp:TextBox>
                                        <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" Visible="false" />
                                        <asp:Button ID="BtnEFT" runat="server" Text="Add/Edit Payment Failure" CssClass="btn btn-primary btn-sm" OnClientClick="return Confirmation('confirm');" />
                                        <asp:Button ID="BtnCancelled" runat="server" Text="Cancel Failure Data" CssClass="btn btn-primary btn-sm" OnClientClick="return Confirmation('cancel');" />
                                        <asp:Button ID="BtnFailedPayment" runat="server" Text="Failed Payments" CssClass="btn btn-primary btn-sm" OnClick="BtnCancelled_Click" Visible="false" />
                                        <asp:Button ID="BtnExcel" runat="server" Text="Excel MIS" CssClass="btn btn-primary btn-sm" OnClick="BtnExcel_Click" Visible="false" />
                                        <asp:Button ID="BtnReprocess" runat="server" Text="Reprocess" CssClass="btn btn-primary btn-sm" OnClick="BtnReprocess_Click" />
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
                        <div style="width: 100%">
                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                            <asp:GridView CssClass="gridView" ID="GridEFTData" runat="server" Width="100%" OnRowDataBound="GridEFTData_OnRowDataBound"
                                AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="HOSPCODE"
                                CaptionAlign="Left" AllowPaging="true" PageSize="20">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="refno" HeaderText="Ref Id" SortExpression="refno" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="HISTORYID" HeaderText="History Id" SortExpression="HISTORYID" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PR_NAME" HeaderText="Patient" SortExpression="PR_NAME" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ENTITYNAME" HeaderText="Provider" SortExpression="ENTITYNAME" />

                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CLAIMAPPAMOUNT" HeaderText="App Amt." SortExpression="CLAIMAPPAMOUNT" />
                                    <asp:HyperLinkField DataNavigateUrlFields="EFTFILEID" DataTextField="EFTFILEID" HeaderText="EFT File Id" DataNavigateUrlFormatString="FM_EFT_Data.aspx?EFTFILEID={0}" Target="_blank" SortExpression="EFTFILEID" />

                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="BILLTOT" HeaderText="Payable Amt" SortExpression="BILLTOT" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="INFORMBY" HeaderText="Informed By" SortExpression="INFORMBY" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="INFORMTIME" HeaderText="Information Time" SortExpression="INFORMTIME1" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="FAILURE_REASON" HeaderText="Payment Failure Reason" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="FAILURECANCELREM" HeaderText="Failure Cancellation Reason" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="FAILURE_ENTRYBY" HeaderText="Entered By" SortExpression="FAILURE_ENTRYBY" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="FAILURE_ENTRYBYTIME" HeaderText="Entry Time" SortExpression="FAILURE_ENTRYBYTIME1" />
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="FAILURESTATUS" HeaderText="Status" SortExpression="FAILURESTATUS">
                                        <ItemStyle ForeColor="RoyalBlue" />
                                    </asp:BoundField>
                                    <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TPAZONE" HeaderText="Zone" SortExpression="TPAZONE" />
                                </Columns>
                                <HeaderStyle CssClass="form-label small" />
                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                        <asp:AsyncPostBackTrigger ControlID="BtnEFT" />
                        <asp:AsyncPostBackTrigger ControlID="BtnCancelled" />
                        <asp:AsyncPostBackTrigger ControlID="BtnFailedPayment" />
                        <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                        <asp:AsyncPostBackTrigger ControlID="BtnExcel" />
                        <asp:AsyncPostBackTrigger ControlID="BtnConfYes" />
                        <asp:AsyncPostBackTrigger ControlID="BtnCancelYes" />
                    </Triggers>
                </asp:UpdatePanel>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Panel ID="PanelCancel" runat="server" Style="display: none; width: 500px" CssClass="modalPopup">
                            <div class="contents" style="width: 100%">
                                <asp:Panel ID="Panel4" runat="server" CssClass="headerContent">
                                    Are You Sure to Cancel Payment Failure Data for
                                            <asp:Label ID="LblEftFile1" runat="server"></asp:Label>
                                    ? 
                                </asp:Panel>
                                Please Enter Cancellation Remarks:<sup style="color: red">*</sup>
                                <br />
                                <asp:TextBox ID="TxtCancelremarks" runat="server" Width="95%" MaxLength="500"></asp:TextBox>
                            </div>
                            <br />
                            <div style="text-align: center;">
                                <asp:Button ID="BtnCancelYes" runat="server" Text="OK" Width="80" CssClass="btn btn-primary btn-sm" OnClientClick="return validateCancelPayment();" OnClick="BtnCancelYes_Click" />&nbsp;&nbsp;
 <asp:Button ID="BtnCancelNo" runat="server" Width="80" Text="Cancel" CssClass="btn btn-primary btn-sm" />
                                <input type="hidden" id="HidTarget" runat="server" />
                            </div>
                        </asp:Panel>
                        <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground"
                            TargetControlID="HidTarget" BehaviorID="MPE2"
                            PopupControlID="PanelCancel"
                            CancelControlID="BtnCancelNo" PopupDragHandleControlID="Panel4" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Panel ID="PanelConfirm" runat="server" Style="display: none; width: 900px" CssClass="modalPopup">
                            <div class="contents">
                                <asp:Panel ID="Panel2" runat="server" CssClass="headerContent">
                                    Are You Sure to Confirm Ref ID
                                            <asp:Label ID="LblEftfile" runat="server"></asp:Label>
                                    's Claim Payment Failure? 
                                </asp:Panel>
                                <table style="width: 100%" class="content">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtEFTID" class="form-label small" runat="server">Informed By<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtEFTID" runat="server" CssClass="form-control small" MaxLength="50"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="txtFromDate" class="form-label small" runat="server">Information Date Time<sup style="color: red">*</sup></label>
                                            <div class="input-group">
                                                <input id="txtFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                                <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                                    <img alt="" src="../images/calendar.jpg" /></a>
                                                <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff"></div>
                                                <asp:DropDownList ID="ddlhour" runat="server" class="form-select small">
                                                    <asp:ListItem>01</asp:ListItem>
                                                    <asp:ListItem>02</asp:ListItem>
                                                    <asp:ListItem>03</asp:ListItem>
                                                    <asp:ListItem>04</asp:ListItem>
                                                    <asp:ListItem>05</asp:ListItem>
                                                    <asp:ListItem>06</asp:ListItem>
                                                    <asp:ListItem>07</asp:ListItem>
                                                    <asp:ListItem>08</asp:ListItem>
                                                    <asp:ListItem>09</asp:ListItem>
                                                    <asp:ListItem>10</asp:ListItem>
                                                    <asp:ListItem>11</asp:ListItem>
                                                    <asp:ListItem>12</asp:ListItem>
                                                </asp:DropDownList><asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" CssClass="form-control small"></asp:TextBox>
                                                <asp:DropDownList ID="ddlampm" runat="server" CssClass="form-select small">
                                                    <asp:ListItem>AM</asp:ListItem>
                                                    <asp:ListItem>PM</asp:ListItem>
                                                </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" />
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtConfRem" class="form-label small" runat="server">Payment Failure Reason<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtConfRem" runat="server" class="form-control small" MaxLength="500"></asp:TextBox>
                                        </div>
                                    </div>
                                </table>
                            </div>
                            <br />
                            <div style="text-align: center;">
                                <asp:Button ID="BtnConfYes" runat="server" Text="Confirm" Width="100" CssClass="btn btn-primary btn-sm" OnClientClick="return validateConfirmPayment();" OnClick="BtnConfYes_Click" />&nbsp;&nbsp;
 <asp:Button ID="BtnConfNo" runat="server" Width="100" Text="Cancel" CssClass="btn btn-primary btn-sm" />
                                <input type="hidden" id="HidEftId" runat="server" />
                            </div>
                        </asp:Panel>
                        <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground"
                            TargetControlID="HidEftId" BehaviorID="MPE1"
                            PopupControlID="PanelConfirm"
                            CancelControlID="BtnConfNo" PopupDragHandleControlID="Panel2" />
                    </ContentTemplate>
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
