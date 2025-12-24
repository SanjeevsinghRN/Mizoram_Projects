<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HospitalPreauthInbox.aspx.cs"
    MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" EnableEventValidation="false"
    Inherits="UI_Preauthinbox" Title="MUCHS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <%--<script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
    <script type="text/javascript" src="../../../dhtmlwindow/dhtmlwindow.js"></script>

    <link rel="stylesheet" type="text/css" href="path/to/dhtmlwindow.css">
    <script type="text/javascript" src="path/to/dhtmlwindow.js"></script>--%>
    <script src="../../../js/jquery-1.12.4.js"></script>
    <%-- <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>--%>
    <style type="text/css">
        body {
            font-size: 12px !important;
        }

        .form-check label {
            padding-left: 7px !important;
            /* font-weight: 500 !important; */
        }
    </style>
    <script language="javascript" type="text/javascript">
        function showMessage(message) {
            //alert(message);
            document.getElementById('<%= Lblmsg.ClientID %>').innerText = message;
            setTimeout(function () {
                $('.modal-backdrop').remove();
                var modal = new bootstrap.Modal(document.getElementById('alertModal'));
                modal.show();
            }, 200);

            return false;
        }
        function HideMessage() {
            // Hide the modal
            $('#alertModal').modal('hide');
        }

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

        function ShowPopup() {
            $find('MyMPE').show();
            return false;

        }


        function NumValidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
                returnValue = true;
            if (navigator.appName.indexOf('Microsoft') != -1)
                window.event.returnValue = returnValue;
            return returnValue;
        }
        function loadOTNotePreauth(refno, Patientname)
        //function loadOTNotePreauth(url1)
        {
            var Url1View = '<%=ViewState["Url1View"]%>';
            // Define the URL for the iframe
            var url = "../../../CGHS/OTNotes_Preauth.aspx?refno=" + encodeURIComponent(refno) + "&Patientname=" + encodeURIComponent(Patientname);

            // Create the popup window
            var myWindow = dhtmlwindow.open("googlebox", "iframe", url, "Upload OT Notes", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal");


            //dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/OTNotes_Preauth.aspx?refno=" + refno + "&Patientname=" + Patientname + "", "Upload OT Notes ", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal")
            //dhtmlwindow.open("googlebox", "iframe", url1, "Upload OT Notes ", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal")
            // return false;
        }
        function loadPreauthDischargdate(refno, Patientname)
        //function loadPreauthDischargdate(url2)
        {
            var Url2View = '<%=ViewState["Url2View"]%>';
            // Define the URL for the iframe
            var url = "../../../CGHS/OTNotes_Preauth.aspx?refno=" + encodeURIComponent(refno) + "&Patientname=" + encodeURIComponent(Patientname);

            // Create the popup window
            var myWindow = dhtmlwindow.open("googlebox", "iframe", url, "Upload OT Notes", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal");

            //dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/DischargeDateUpdate.aspx?refno=" + refno + "&Patientname=" + Patientname + "", "Update Discharg Date", "width=890px,height=350px,resize=1,scrolling=1,center=1", "recal")
            //dhtmlwindow.open("googlebox", "iframe", url2, "Update Discharg Date", "width=890px,height=350px,resize=1,scrolling=1,center=1", "recal")
            // return false;
        }

        function Validatesearch() {
            var IsValid = false;
            if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 6) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=ddltpa.ClientID%>').value != ' All ') {
                IsValid = true;
            }
            if (!IsValid) {
                alert("Please Enter correct value/Minimum 7 Charcters for search");
            }
            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0 && document.getElementById('<%=txtUrnNo.ClientID %>').value.length < 10) {
                alert("Please Enter MUHCS ID");
                IsValid = false;
            }
            <%--if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
            }--%>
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
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCardNo.ClientID%>").value, "Card No");
            }
            return IsValid;
        }



    </script>
    <script>

        $(document).ready(function () {
            $.getJSON('//jsonip.com/?callback=?', function (data) {
                document.getElementById('<%=hidipadd.ClientID%>').value = data.ip;
                //alert(data.ip);
            });
        });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">

    <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px;">
        <div class="container-fluid justify-content-center" style="width: 100%;">
            <div class="formheader-mizoram">
                <h3 style="font-weight: 700;">PreAuth Inbox</h3>
            </div>
        </div>

    </header>
    <br />
    <br />

    <div class="container-fluid">
          <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
            <div class="modal-fullscreen">
                <div class="d-flex justify-content-center align-items-center vh-100">
                    <div class="container-wrapper ">
                        <div class="body">
                            <span style="color: white;">Loading...</span>
                            <br />                           
                            <img src="../../../imagesNew/ajax2.gif" height="25" width="25" alt="" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <div id="accordion1">
            <div class="card">
                <div id="RefID" <%--class="card-header"--%>>
                </div>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">

                        <div class="container-fluid">
                            <div class="d-flex justify-content-center">
                                <div class="row mb-2 w-100" style="max-width: 1200px;">
                                    <div class="row mb-2">
                                        <div class="col-md-3">
                                            <label for="txtRefNo" class="text-secondary text-uppercase fw-semibold label-colour">Ref No.</label>
                                            <input id="txtRefNo" type="text" runat="server" class="form-control small" />
                                        </div>

                                        <div class="col-md-3">
                                            <label for="txtname" class="text-secondary text-uppercase fw-semibold label-colour">Name.</label>
                                            <input id="txtname" type="text" runat="server" class="form-control small" />
                                            <asp:Label ID="lbltotal" CssClass="content" runat="server" Visible="False"></asp:Label>
                                        </div>

                                        <div class="col-md-3">
                                            <label for="txtUrnNo" class="text-secondary text-uppercase fw-semibold label-colour">MUHCS ID.</label>
                                            <input id="txtUrnNo" type="text" runat="server" class="form-control small" maxlength="12" onfocus="this.removeAttribute('readonly');" readonly="readonly" />
                                        </div>

                                        <div class="col-md-3 mt-auto">
                                            <asp:Button ID="BTNSearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClientClick="return Validatesearch();" OnClick="btnsearch_ServerClick" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row mb-3">
                                <div class="col-12 text-center">
                                    <asp:Button ID="BTNUnProcessed" runat="server" Text="UnProcessed" CssClass="btn btn-primary btn-sm" OnClick="BTNUnProcessed_Click" />
                                    <input class="btn btn-primary btn-sm" id="btnreceived" type="button" value="Processed" runat="server" onserverclick="btnreceived_ServerClick" />
                                    <input class="btn btn-primary btn-sm" id="btnall" type="button" value="All Transaction" runat="server" onserverclick="btnall_ServerClick" />
                                </div>
                            </div>

                            <div class="row mb-3" style="display: none;">
                                <div class="col-md-3">
                                    <label for="txtCardNo" class="text-secondary text-uppercase fw-semibold label-colour">Card No.</label>
                                    <input id="txtCardNo" type="text" runat="server" class="form-control small" />
                                </div>

                                <div class="col-md-3">
                                    <label for="txtCardNo" class="text-secondary text-uppercase fw-semibold label-colour">Payer.</label>
                                    <asp:DropDownList ID="ddltpa" runat="server" CssClass="form-control small">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-12">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
                                            <asp:GridView ID="dgrdsearch" runat="server" CssClass="custom-grid display" Width="100%" PageSize="8"
                                                OnRowDataBound="dgrdsearch_RowDataBound" OnRowCreated="OnRowCreated" DataSourceID="ObjectDataSource1"
                                                DataKeyNames="PREAUTHSTATUS,CLAIMSTATUS,EXPECTED_DATE_SURGERY,TREATMENT_TYPE,refno"
                                                OnPageIndexChanging="dgrdsearch_PageIndexChanging" AllowPaging="True" CaptionAlign="Left"
                                                HorizontalAlign="Left" AllowSorting="True" AutoGenerateColumns="False" OnRowCommand="dgrdsearch_onRowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Mail">
                                                        <ItemTemplate>
                                                            <asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="" CommandName="" CommandArgument="" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno" SortExpression="refno" />
                                                    <asp:BoundField HeaderText="Patient" DataField="pr_name" SortExpression="pr_name" />
                                                    <asp:BoundField HeaderText="TPA" DataField="tpaname" SortExpression="tpaname" />
                                                    <asp:BoundField HeaderText="Process Time" DataField="AUTHORIZEDTIME" SortExpression="dateorder" />
                                                    <asp:BoundField HeaderText="Preauth Status" DataField="status" SortExpression="status" />
                                                    <asp:BoundField HeaderText="App Amt." DataField="APPAMOUNT" SortExpression="APPAMOUNT" />
                                                    <asp:BoundField DataField="mailstatus" Visible="False" />
                                                    <asp:BoundField DataField="lastpostedby" Visible="False" />
                                                    <asp:BoundField DataField="PROTIME_AGING" HeaderText="Process Time Aging" />
                                                    <asp:TemplateField HeaderText="Upload Files">
                                                        <ItemTemplate>
                                                            <asp:HyperLink ID="lnkUploadFiles" runat="server" Text='<%# Eval("FILENAMES")%>' NavigateUrl="" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Update Discharge Date">
                                                        <ItemTemplate>
                                                            <asp:HyperLink ID="lnkUpdateDischargeDate" runat="server" Text='<%# Eval("DDATE")%>' NavigateUrl="" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="HMIS Remarks">
                                                        <ItemTemplate>
                                                            <asp:Image ID="ImgYes" runat="server" />
                                                            <asp:Image ID="imgNo" runat="server" />
                                                            <asp:Image ID="ImgYes1" runat="server" />
                                                            <asp:Image ID="imgNo1" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Actions">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="lnkDelete" ToolTip="Delete" runat="server" Visible="false" ImageUrl="../../../NewUI_V4/img/Delete.png" CommandName="DeleteRow" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="ISREVOKE" Visible="False" />
                                                </Columns>
                                                <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                                                <PagerTemplate>
                                                    <div class="pager">
                                                        <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page" class="text-secondary text-uppercase fw-semibold label-colour" CommandArgument="First" Text="«" Font-Bold="true" />
                                                        <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page" class="text-secondary text-uppercase fw-semibold label-colour" CommandArgument="Prev" Text="‹" Font-Bold="true" />
                                                        <asp:Label ID="lblPageInfo" runat="server" class="text-secondary text-uppercase fw-semibold label-colour"
                                                            Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
                                                        <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page" class="text-secondary text-uppercase fw-semibold label-colour" CommandArgument="Next" Text="›" Font-Bold="true" />
                                                        <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page" class="text-secondary text-uppercase fw-semibold label-colour" CommandArgument="Last" Text="»" Font-Bold="true" />
                                                    </div>
                                                </PagerTemplate>
                                            </asp:GridView>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BTNUnProcessed"></asp:AsyncPostBackTrigger>
                                            <asp:AsyncPostBackTrigger ControlID="btnreceived"></asp:AsyncPostBackTrigger>
                                            <asp:AsyncPostBackTrigger ControlID="btnall"></asp:AsyncPostBackTrigger>
                                            <asp:AsyncPostBackTrigger ControlID="BTNSearch"></asp:AsyncPostBackTrigger>
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>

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

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%--  <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
  <ContentTemplate>
   <asp:Panel Style="display: none; width: 500px" ID="pnlUpdateDischargeDate" runat="server"
 CssClass="modalPopup">
 <div class="contents">
  <asp:Panel ID="Panel5" runat="server" CssClass="headerContent">
   Update Discharge Date</asp:Panel>
  Discharge Date:<sup>*</sup>
  <br />
  <input style="width: 121px" id="txtDischargeDate" type="text" maxlength="10" runat="server"
   enableviewstate="true" />
  <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtDischargeDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
   <img alt="" src="../../../images/calendar.jpg" /></a>
  <div style="visibility: hidden; position: absolute; background-color: #f8f8ff" id="testdiv1"
   ondeactivate="date1()">
  </div>
  <br />
  <div style="text-align: center">
   <asp:Button ID="btnUpdateDischargeDate" runat="server" CssClass="btn btn-primary btn-sm" Text="Update"
 Width="80" OnClick="btnUpdateDischargeDate_Click" OnClientClick="return ValidateDate();">
   </asp:Button>
   <asp:Button ID="btnCancelDischargeDate" runat="server" CssClass="btn btn-primary btn-sm" Text="Cancel"
 Width="80"></asp:Button>
   <input id="hdnTargetDischargeDate" type="hidden" runat="server" />
  </div>
 </div>
   </asp:Panel>
   <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="hdnTargetDischargeDate"
 PopupDragHandleControlID="Panel5" CancelControlID="btnCancelDischargeDate" PopupControlID="pnlUpdateDischargeDate"
 BehaviorID="MPE2" BackgroundCssClass="modalBackground">
   </ajaxToolkit:ModalPopupExtender>
  </ContentTemplate>
 </asp:UpdatePanel>--%>
    <asp:UpdatePanel ID="Upl_Message" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="modal fade" id="alertModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-dialog-centered" role="document">
                    <!-- Notice modal-dialog-centered -->
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title label_head textAlignCenter fontWeightBold" style="float: left; color: #BA4A00">
                                <b>Message</b>
                            </h5>
                            <button type="button" class="align-content-end" data-dismiss="modal" onclick="HideMessage();" style="background: none; border: none; font-weight: bold; color: red; float: right;">❌</button>
                        </div>
                        <div class="modal-body">
                            <div id="Div_AlertSuccess" runat="server" class="alert alert-success"></div>
                            <div id="Div_AlertInfo" runat="server" class="alert alert-info">
                                <strong>Info!</strong> Indicates a neutral informative change or action.
                            </div>
                            <div id="Div_AlertWarning" runat="server" class="alert alert-warning"></div>
                            <div id="Div_AlertDanger" runat="server" class="alert alert-danger"></div>
                            <div id="divmessage" runat="server" style="display: none;">
                                <i class="fa fa-info-circle" style="padding-top: -1%;"></i>
                                <asp:Label ID="Lblmsg" CssClass="text-secondary text-uppercase fw-semibold label-colour" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <input type="hidden" id="hidPayer" runat="server" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
        </Triggers>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hidipadd" runat="server" />
</asp:Content>
