<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HEM_MOU_Details.aspx.cs" Inherits="HospEmpanel_HEM_MOU_Details" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master"
    MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Entity Empanelment Management </title>
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.css" />
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.min-custom.css" />
    <link type="text/css" rel="stylesheet" href="../Content/Custom_TMS.css" />
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>

    <script type="text/javascript" src="../jquery-1.8.2.js"></script>
    <script type="text/javascript" src="../mfs100.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" src="../js/jquery-1.12.4.js"></script>
    <script type="text/javascript" src="../js/jquery-ui.js"></script>

    <link rel="stylesheet" href="../Js/jquery-ui.css" />
   
    <script type="text/javascript" language="javascript">
        //jQuery(function ($) {
        //    var dateOptions = {
        //        dateFormat: 'dd/mm/yy',
        //        changeMonth: true,
        //        changeYear: true
        //    };

        //    $('#ctl00_CPB_TxtstartDate').datepicker(dateOptions);
        //    $('#ctl00_CPB_TxtendDate').datepicker(dateOptions);

        //    $('#imgTxtstartDate').on('click', function () {
        //        $('#ctl00_CPB_TxtstartDate').datepicker('show');
        //    });

        //    $('#imgTxtendDate').on('click', function () {
        //        $('#ctl00_CPB_TxtendDate').datepicker('show');
        //    });
        //});

        jQuery(function ($) {
            var dateOptions = {
                dateFormat: 'dd/mm/yy',
                changeMonth: true,
                changeYear: true
            };

            // START DATE PICKER
            $('#ctl00_CPB_TxtstartDate').datepicker($.extend({}, dateOptions, {
                
                onSelect: function (selectedDate) {
                    $('#<%= TxtstartDate.ClientID %>').val(selectedDate);
                    debugger
                    // Parse selected date to JS Date object
                    var parts = selectedDate.split('/');
                    var startDate = new Date(parts[2], parts[1] - 1, parts[0]); // yyyy, mm-1, dd

                    // Set min date for end date
                    var minEndDate = new Date(startDate);
                    minEndDate.setDate(startDate.getDate() + 1);

                    // Configure END DATE picker
                    $('#ctl00_CPB_TxtendDate')
                        .datepicker('option', 'minDate', minEndDate)
                        .val('')  // Reset end date value
                        .prop('disabled', false);
                }
            }));

            // END DATE PICKER
            $('#ctl00_CPB_TxtendDate').datepicker($.extend({}, dateOptions, {
                onSelect: function (selectedDate) {
                    debugger
                    $('#<%= TxtendDate.ClientID %>').val(selectedDate);
                }
            })).prop('disabled', true);

            // Show START DATE picker on calendar icon click
            $('#imgTxtstartDate').on('click', function () {
                $('#ctl00_CPB_TxtstartDate').datepicker('show');
            });

            // Show END DATE picker on calendar icon click
            $('#imgTxtendDate').on('click', function () {
                if (!$('#ctl00_CPB_TxtendDate').prop('disabled')) {
                    $('#ctl00_CPB_TxtendDate').datepicker('show');
                }
            });
        });


    </script>

    <script type="text/javascript" language="javascript">
        function NumValidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
                returnValue = true;
            if (navigator.appName.indexOf('Microsoft') != -1)
                window.event.returnValue = returnValue;
            return returnValue;
        }

        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 450;
            var y = 500;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

        function PayerSchemeCode() {

        }
        function TalukAutoSelected(sender, e) {

        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <div id="form1" runat="server" autocomplete="off" />
    <div class="content" style="overflow-x: auto; padding-top: 20px;">
        <div id="modalOverlay" class="modal-overlay">
        </div>
        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>

        <div id="divmessage" runat="server" style="width: 100%">
            <asp:Label ID="Lbldemographic" runat="server" CssClass="form-label small"></asp:Label>
            <asp:HiddenField ID="hidBasicInfo" runat="server"></asp:HiddenField>
        </div>

        <div class="card-header">
            <a>Hospital/Provider Empanelment Request (MOU)</a>
        </div>
        <div class="card-body">
            <div class="card-header">
                <a data-bs-toggle="collapse" href="#collapseOne">Basic Details</a>
            </div>
            <div id="collapseOne" class="collapse show" data-bs-parent="#accordion">
                <div class="card-body">
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="txtPayerName" class="form-label small">Payer<sup style="color: red">*</sup></label>
                            <asp:TextBox ID="txtPayerName" runat="server" CssClass="form-control small"></asp:TextBox>
                            <input type="hidden" runat="server" id="HidPayerCode" />
                            <input type="hidden" runat="server" id="HidPayer" />
                            <input type="hidden" runat="server" id="HidEtityCheck" />
                        </div>
                        <div class="col-sm-3">
                            <label for="TxtPayerScheme" class="form-label small">Payer Scheme<sup style="color: red">*</sup></label>
                            <asp:TextBox ID="TxtPayerScheme" runat="server" CssClass="form-control small" onkeyup="SetContextKey();"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                TargetControlID="TxtPayerScheme" WatermarkText="Enter Payer Scheme Name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" MinimumPrefixLength="3"
                                ServiceMethod="GetPayerSchemeCode" ServicePath="AutoPayerSchemeCode.asmx" OnClientItemSelected="PayerSchemeCode"
                                OnClientItemOver="PayerSchemeCode"
                                UseContextKey="true" TargetControlID="TxtPayerScheme" BehaviorID="PackageBehavior1"
                                EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                            <input type="hidden" runat="server" id="hidpayerscheme" />
                        </div>
                        <div class="col-sm-3">
                            <label for="TxtEntityname" class="form-label small">Hospital/Provider Entity Name<sup style="color: red">*</sup></label>
                            <asp:TextBox ID="TxtEntityname" runat="server" MaxLength="50" CssClass="form-control" Enabled="false"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
                                TargetControlID="TxtEntityname" WatermarkText="Enter Payer Scheme Name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server" MinimumPrefixLength="3"
                                ServiceMethod="GetPayerSchemeCode" ServicePath="AutoPayerSchemeCode.asmx" OnClientItemSelected="PayerSchemeCode"
                                OnClientItemOver="PayerSchemeCode"
                                UseContextKey="true" TargetControlID="TxtEntityname" BehaviorID="PackageBehavior1"
                                EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                        </div>
                        <div class="col-sm-3">
                            <label for="DdlProvOwnership" class="form-label small">Hospital/Provider Ownership</label>
                            <asp:DropDownList ID="DdlProvOwnership" runat="server" CssClass="form-select small" Enabled="false">
                                <asp:ListItem Value="06">Private </asp:ListItem>
                                <asp:ListItem Value="07">Public </asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="DdlHospitalSpeciality" class="form-label small">Hospital Speciality<sup style="color: red">*</sup></label>
                            <asp:DropDownList ID="DdlHospitalSpeciality" runat="server" CssClass="form-select small" Enabled="false"></asp:DropDownList>
                        </div>
                        <div class="col-sm-3">
                            <label for="DdlHospitaltype" class="form-label small">Hospital/Diagnostic/Autism Treating Center<sup style="color: red">*</sup></label>
                            <asp:DropDownList ID="DdlHospitaltype" runat="server" CssClass="form-select small" AutoPostBack="true" Enabled="false">
                                <asp:ListItem Value="H">HOSPITAL</asp:ListItem>
                                <asp:ListItem Value="D">DIAGNOSTIC CENTER</asp:ListItem>
                                <asp:ListItem Value="A">AUTISM TREATING CENTER</asp:ListItem>
                                <asp:ListItem Value="R">EAELY INTERVENTION CENTRE/DAY CARE CENTRE/SPECIAL SCHOOLS/REHABILITATION HOMES/OTHERS</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-3">
                            <label for="TxtAddress" class="form-label small">Address (Site, Street, Area)<sup style="color: red">*</sup></label>
                            <asp:TextBox ID="TxtAddress" runat="server" MaxLength="100" Rows="2" Columns="20" TextMode="MultiLine" CssClass="form-control" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="" class="form-label small">Hospital Type<sup style="color: red">*</sup></label>
                            <asp:DropDownList ID="ddlHospSubType" runat="server" CssClass="form-select small" Enabled="false">
                                <asp:ListItem Value="0">Select</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="TxtCity" class="form-label small">City/Location<sup style="color: red">*</sup></label>
                            <asp:TextBox ID="TxtCity" runat="server" MaxLength="50" CssClass="form-control" onkeyup="SetMasterContextKey();" Enabled="false"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="ACBTaluk" BehaviorID="ACBTaluk" UseContextKey="true"
                                runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx"
                                TargetControlID="TxtCity" OnClientItemSelected="TalukAutoSelected">
                            </ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="TxtCity"
                                WatermarkText="Enter City Name" WatermarkCssClass="watermarked" />
                        </div>
                        <div class="col-sm-3">
                            <label for="Txtpincode" class="form-label small">Pincode<sup style="color: red">*</sup></label>
                            <asp:TextBox ID="Txtpincode" runat="server" MaxLength="6" CssClass="form-control" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="ddlState" class="form-label small">State<sup style="color: red">*</sup></label>
                            <asp:DropDownList ID="ddlState" runat="server" CssClass="form-select small" AutoPostBack="true" Enabled="false"></asp:DropDownList>
                        </div>
                        <div class="col-sm-3">
                            <label for="TxtLandmark" class="form-label small">Landmark</label>
                            <asp:TextBox ID="TxtLandmark" runat="server" MaxLength="200" CssClass="form-control" Enabled="false"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="ddlDistrict" class="form-label small">District<sup style="color: red">*</sup></label>
                            <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select small" Enabled="false"></asp:DropDownList>
                        </div>
                        <div class="col-sm-3">
                            <label for="Txtcountry" class="form-label small">Country</label>
                            <asp:TextBox ID="Txtcountry" runat="server" MaxLength="50" CssClass="form-control" Text="INDIA" Enabled="false"></asp:TextBox>
                        </div>

                        <div class="col-sm-3">
                            <label for="TxtEntityphone" class="form-label small">Telephone<sup style="color: red">*</sup></label>
                            <asp:TextBox ID="TxtEntityphone" runat="server" MaxLength="15" CssClass="form-control" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="TxtEntitymobile" class="form-label small">Mobile</label>
                            <asp:TextBox ID="TxtEntitymobile" runat="server" MaxLength="10" CssClass="form-control" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="TxtEntityfax" class="form-label small">Fax</label>
                            <asp:TextBox ID="TxtEntityfax" runat="server" MaxLength="15" CssClass="form-control" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="TxtEntityemail" class="form-label small">Email<sup style="color: red">*</sup></label>
                            <asp:TextBox ID="TxtEntityemail" runat="server" MaxLength="50" CssClass="form-control" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="TxtAltContactno" class="form-label small">Alternate Contact No.</label>
                            <asp:TextBox ID="TxtAltContactno" runat="server" MaxLength="15" CssClass="form-control" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="TxtAltEmail" class="form-label small">Alternate Email Id</label>
                            <asp:TextBox ID="TxtAltEmail" runat="server" MaxLength="50" CssClass="form-control" Enabled="false"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="TxtAltAddress" class="form-label small">Alternate Communication Address</label>
                            <asp:TextBox ID="TxtAltAddress" runat="server" MaxLength="100" CssClass="form-control" Rows="2" Columns="20" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="TxtWeb" class="form-label small">Web Address</label>
                            <asp:TextBox ID="TxtWeb" runat="server" CssClass="form-control" MaxLength="100" Enabled="false"></asp:TextBox>
                        </div>
                    </div>
                    <br />
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="lbl_start_date" class="form-label small">MOU Start Date (dd/MM/yyyy)<sup style="color: red">*</sup></label><br />
                            <asp:TextBox ID="TxtstartDate" CssClass="date_format form-control small" runat="server" MaxLength="10" AutoPostBack="true" onpaste="JavaScript:return false;" />

                            <%--<asp:TextBox ID="TxtstartDate" CssClass="date_format form-control small" runat="server" MaxLength="10" onpaste="JavaScript:return false;" ReadOnly="true" Style="background-color: #ffffff !important;" />
                            <img id="imgTxtstartDate" src="../images/calendar.jpg" alt="Calendar Icon" class="datepicker-icon" onclick="$('#<%= TxtstartDate.ClientID %>').datepicker('show');" style="width: 25px; height: 25px; margin-left: 285px; margin-top: -52px;" />
                        --%></div>
                        <div class="col-sm-3">
                            <label for="lbl_end_date" class="form-label small">MOU End Date (dd/MM/yyyy)<sup style="color: red">*</sup></label><br />
                            <asp:TextBox ID="TxtendDate" CssClass="date_format form-control small" runat="server" MaxLength="10" onpaste="JavaScript:return false;"  ReadOnly="true" />
                            <img id="imgTxtendDate" src="../images/calendar.jpg" alt="Calendar Icon" class="datepicker-icon" onclick="$('#<%= TxtendDate.ClientID %>').datepicker('show');" style="width: 25px; height: 25px; margin-left: 285px; margin-top: -52px;" />
                        </div>
                        <div class="col-sm-3">
                            <label for="lbl_Mou_file" class="form-label small">MOU File Upload </label>
                            <asp:FileUpload ID="FileuploadMou" runat="server" CssClass="form-control small" /><br />
                            <asp:LinkButton ID="LnkFileMou" runat="server" CssClass="btn-link small" />
                        </div>
                        <div class="col-sm-3">
                            <label for="LblMouRemarks" class="form-label small">MOU Remarks</label>
                            <asp:TextBox ID="txtMOURemarks" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-12 text-center">
                            <asp:Button ID="Btn_MOU_Update" runat="server" Text="Update MOU" CssClass="btn btn-primary btn-sm" OnClick="MOU_Update_Click" OnClientClick="onUpdating();" />
                        </div>
                    </div>
                    <div class="row" style="overflow-x: auto !important; height: 250px; overflow-y: scroll; margin-top: 10px;">
                        <asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold" Visible="false"></asp:Label>

                        <asp:GridView ID="Grid_MOU_Saved_Details" runat="server" CssClass="custom-grid display" Width="100%"
                            PageSize="10"
                            AllowPaging="True"
                            AllowSorting="True"
                            AutoGenerateColumns="False"
                            CaptionAlign="Left"
                            HorizontalAlign="Left"
                            OnRowDataBound="MOUSaved_RowDataBound"
                            OnPageIndexChanging="MOUSaved_PageIndexChanging"
                            OnPageIndexChanged="MOUSaved_PageIndexChanged" AlternatingRowStyle-BackColor="GhostWhite">

                            <Columns>
                                <asp:TemplateField HeaderText="SL No">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>

                              <%--  <asp:TemplateField HeaderText="MOU Start Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMOUStartDate" runat="server"
                                            Text='<%# Eval("MOU_SDATE", "{0:dd-MM-yyyy}") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:HyperLinkField HeaderText="MOU Start Date" DataTextField="MOU_SDATE" />
                                <asp:BoundField HeaderText="MOU End Date" DataField="MOU_ENDDATE" DataFormatString="{0:dd-MM-yyyy}" />
                                <asp:BoundField HeaderText="MOU File Upload" DataField="MOUFILE" />
                                <asp:BoundField HeaderText="MOU Remarks" DataField="MOUREMARKS" />
                                <asp:TemplateField HeaderText="Update">
                                    <ItemTemplate>
                                        <asp:Button ID="Btn_MOU_Update" runat="server"
                                            Text="Update"
                                            CommandName="UpdateMOU"
                                            CssClass="btn btn-primary"
                                            OnClick="BtnMOUUpdate_Click" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:Button ID="Btn_MOU_Delete" runat="server"
                                            Text="Delete"
                                            CommandName="DeleteMOU"
                                            CssClass="btn btn-primary"
                                            OnClick="BtnMOUDelete_Click" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>

                          <%--  <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
                            <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            <PagerTemplate>
                                <div class="pager">
                                    <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page" class="form-label small" CommandArgument="First" Text="«" Font-Bold="true" />
                                    <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page" class="form-label small" CommandArgument="Prev" Text="‹" Font-Bold="true" />
                                    <asp:Label ID="lblPageInfo" runat="server" class="form-label small"
                                        Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
                                    <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page" class="form-label small" CommandArgument="Next" Text="›" Font-Bold="true" />
                                    <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page" class="form-label small" CommandArgument="Last" Text="»" Font-Bold="true" />
                                </div>
                            </PagerTemplate>
                        </asp:GridView>
                    </div>

                    <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
                        <div class="modal-fullscreen">
                            <div class="d-flex justify-content-center align-items-center vh-100">
                                <div class="container-wrapper ">
                                    <div class="body">
                                        <span style="color: white;">Loading...</span>
                                        <br />
                                        <img src="../imagesNew/ajax2.gif" height="25" width="25" alt="" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
            <br />
        </div>
    </div>
</asp:Content>

