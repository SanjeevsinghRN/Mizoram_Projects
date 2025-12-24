<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HEM_Incentive_Scoring_Details.aspx.cs" Inherits="HospEmpanel_HEM_Incentive_Scoring_Details"
    MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master"
    MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Entity Empanellment Management </title>
    <!-- Minimized and fixed CSS/JS imports -->
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/bootstrap.min.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" rel="stylesheet">
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.2.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
    <script type="text/javascript" src="../js/google_jsapi.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script src="../jquery-1.8.2.js"></script>
    <script src="../mfs100.js"></script>
    <style>
        .form-label,
        .gridView tr td,
        .form-control,
        .form-select,
        .btn,
        .headerContent2 {
            font-size: 0.9em !important;
        }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(datepicker);
            datepicker();
        });
        function datepicker() {
            $("input[type=text][id*=TxtEffectiveDate]").datepicker({ dateFormat: 'dd/mm/yy' });
        }
    </script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="Script1">
        var cal1x = new CalendarPopup("testdiv1");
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

        function setActiveTab(tabId) {

            var tab = document.getElementById(tabId);
            alert(tab);
            var tabContent = document.querySelector(tab.getAttribute('href'));

            tab.classList.add('active');
            tabContent.classList.add('show');
            tabContent.classList.add('active');
        }
        function PayerSchemeCode() {

        }

        function validateIncentiveUpdate() {
            debugger
            var category = document.getElementById('<%= IncentiveCategory.ClientID %>');

            if (category.value === "" || category.selectedIndex === 0) {
                alert("Please select a category.");
                category.focus();
                return false;
            }

            return true;
        }

        function onUpdating() {
            debugger

            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 450;
            var y = 500;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            debugger

            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <div id="form1" runat="server" autocomplete="off">
        <div class="content" style="overflow-x: auto; padding-top: 20px;">
            <div id="modalOverlay" class="modal-overlay"></div>
            <div id="divmessage" runat="server" style="width: 100%">
                <asp:Label ID="Lbldemographic" runat="server" CssClass="form-label small"></asp:Label>
                <asp:HiddenField ID="hidBasicInfo" runat="server"></asp:HiddenField>
            </div>

            <div class="card-header">
                <a>Hospital/Provider Empanelment Request (Incentive Scoring)</a>
            </div>
            <div class="card-body" style="height:550px;">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapseOne">Incentive Scoring</a>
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
                                <asp:DropDownList ID="DdlHospitalSpeciality" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="DdlHospitaltype" class="form-label small">Hospital/Diagnostic/Autism Treating Center<sup style="color: red">*</sup></label>
                                <asp:DropDownList ID="DdlHospitaltype" runat="server" CssClass="form-select" AutoPostBack="true" Enabled="false">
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
                                <asp:DropDownList ID="ddlHospSubType" runat="server" CssClass="form-select" Enabled="false">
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
                                <asp:DropDownList ID="ddlState" runat="server" CssClass="form-select" AutoPostBack="true" Enabled="false"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="TxtLandmark" class="form-label small">Landmark</label>
                                <asp:TextBox ID="TxtLandmark" runat="server" MaxLength="200" CssClass="form-control" Enabled="false"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="ddlDistrict" class="form-label small">District<sup style="color: red">*</sup></label>
                                <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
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
                          <%--  <div class="col-sm-3">
                                <label for="optNABH_GOI_Standard" class="form-label small">NABH/GOI Standard</label>
                                <asp:RadioButtonList ID="optNABH_GOI_Standard" runat="server" RepeatDirection="Horizontal" Enabled="False" CssClass="form-check small">
                                    <asp:ListItem Selected="True" Value="Y">Yes</asp:ListItem>
                                    <asp:ListItem Value="N">No</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>--%>
                        </div>
                        <br />
                      <%--  <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="gridView" ID="GV_Employee" runat="server" AutoGenerateColumns="False"
                                    AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_Employee_RowDeleting">
                                    <Columns>
                                        <asp:BoundField ItemStyle-CssClass="form-label small" DataField="RowNumber" HeaderText="Row Number" ItemStyle-HorizontalAlign="Center" />
                                        <asp:TemplateField HeaderText="Designation">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlEmpDesignation" runat="server" CssClass="form-select" Width="200px" AppendDataBoundItems="true" Enabled="false">
                                                    <asp:ListItem Value="-1">Select Designation</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Department">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpDept" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Name">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpName" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Mobile">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpMobile" runat="server" MaxLength="10" CssClass="form-control" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Email">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpEmail" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle CssClass="form-label small" />
                                </asp:GridView>
                            </div>
                        </div>--%>


                        <div class="row">
                            <div class="col-sm-3">
                                <label for="IncentiveCategory" class="form-label small">Incentive Category</label>
                                <asp:DropDownList ID="IncentiveCategory" runat="server" CssClass="form-select" OnSelectedIndexChanged="IncentiveCategory_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="IncentivePercentage" class="form-label small">Incentive Percentage</label>
                                <asp:DropDownList ID="IncentivePercentage" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3" id="div_RF" runat="server">
                                <label for="RF_Amt" class="form-label small">Revolving Fund</label>
                                <asp:TextBox ID="txtRF_amt" runat="server" CssClass="form-control" Text='0' Enabled="false"></asp:TextBox>
                            </div>

                            <div class="col-sm-3"></div>
                        </div>
                    </div>
                </div>
                
            <br />
            <div class="row">
                <div class="col-sm-12 text-center">
                    <!-- Update Incentive Button -->
                    <asp:Button ID="BtnUpdateIncentive"
                        runat="server"
                        Text="Update Incentive Percentage"
                        CommandName="UpdateIncentive"
                        CssClass="btn btn-primary btn-sm"
                        OnCommand="BtnCommand_Click"
                        OnClientClick="return validateIncentiveUpdate();" />

                    <!-- Spacer -->
                    <span class="mx-2"></span>
                </div>
            </div>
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
</asp:Content>
