<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HEM_RegistrationDetails.aspx.cs" Inherits="HospEmpanel_HEM_RegistrationDetails"  MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master"
    MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Entity Empanellment Management </title>
    <link type="text/css" rel="stylesheet" runat="server" id="hConStyle" />
   <%-- <link type="text/css" rel="stylesheet" href="../../../NewUI_V4/css/sidebar.css" />
    <link type="text/css" rel="stylesheet" href="../../../Content/bootstrap.css" />
    <link type="text/css" rel="stylesheet" href="../../../Content/bootstrap.min-custom.css" />
    <link type="text/css" rel="stylesheet" href="../../../Content/Custom.css" />--%>
   <script src='<%= ResolveUrl("~/NewUI_V4/js/jquery-3.5.1.slim.min.js") %>'></script>
    <%--<script src='<%= ResolveUrl("~/NewUI_V4/js/popper.min.js") %>'></script>
    <script src='<%= ResolveUrl("~/NewUI_V4/js/sidebar.js") %>'></script>--%>
    <%--<script type="text/javascript" src="../../../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../../../Scripts/bootstrap.bundle.js"></script>
    <script type="text/javascript" src="../../../Scripts/bootstrap.min.js"></script>
    <script type="text/javascript" src="../../../Scripts/bootstrap.min.4.5.2.js"></script>--%>
  
    <style>
        .form-label,
        .gridView tr td,
        .form-control,
        .form-select,
        .btn,
        .headerContent2 {
            font-size: 0.9em !important;
        }

        /*#ctl00_CPB_pnlPopup {
            display: none;
            position: fixed;
            z-index: 9999;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(255,255,255,0.7);
            display: flex;*/ /* Make sure this is a flex container */
            /*align-items: center;*/ /* Vertically center the content */
            /*justify-content: center;*/ /* Horizontally center the content */
        /*}

            #ctl00_CPB_pnlPopup .container {
                display: flex;
                justify-content: center;
                align-items: center;
                height: 100%;*/ /* Ensure it takes the full height */
                /*width: 100%;
            }*/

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
        //function NumValidate(eventRef) {
        //    var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
        //    var returnValue = false;
        //    if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
        //        returnValue = true;
        //    if (navigator.appName.indexOf('Microsoft') != -1)
        //        window.event.returnValue = returnValue;
        //    return returnValue;
        //}

        function validateRemarks()
        {
            debugger
            var remarks = document.getElementById('<%= TxtRemarks.ClientID %>').value.trim();

            if (remarks === "") {
                alert("Remarks are mandatory for proceeding with this action.");
                return false;
            }
           
            return true;
        }
        function PayerSchemeCode(sender, e)
        {

        }

        function TalukAutoSelected(sender, e)
        {
      
        }
    </script>

    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            var gridView = $get('<%= this.GV_Employee.ClientID %>'); 
            pnlPopup.style.display = '';

            if (gridView) {
                var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
                var x = gridViewBounds.x;
                var y = gridViewBounds.y + 70;
                Sys.UI.DomElement.setLocation(pnlPopup, x, y);
            } else {
                // fallback: center popup
                Sys.UI.DomElement.setLocation(pnlPopup, window.innerWidth / 2 - 50, window.innerHeight / 2 - 50);
            }

        }
        function onUpdated() {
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
                <a>Hospital/Provider Empanelment Request</a>
            </div>
            <div class="card-body">
                <div class="card-header">
                    <a data-bs-toggle="collapse" >Registration Verfication</a>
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
                                    <asp:ListItem Value="06">Private</asp:ListItem>
                                    <asp:ListItem Value="07">Public</asp:ListItem>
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
                                <asp:TextBox ID="Txtpincode" runat="server" MaxLength="6" CssClass="form-control"  OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="ddlState" class="form-label small">State<sup style="color: red">*</sup></label>
                                <asp:DropDownList ID="ddlState" runat="server" CssClass="form-select" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" AutoPostBack="true" Enabled="false"></asp:DropDownList>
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
                                <asp:TextBox ID="TxtEntityphone" runat="server" MaxLength="15" CssClass="form-control"  OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="TxtEntitymobile" class="form-label small">Mobile</label>
                                <asp:TextBox ID="TxtEntitymobile" runat="server" MaxLength="10" CssClass="form-control"  OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="TxtEntityfax" class="form-label small">Fax</label>
                                <asp:TextBox ID="TxtEntityfax" runat="server" MaxLength="15" CssClass="form-control"  OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="TxtEntityemail" class="form-label small">Email<sup style="color: red">*</sup></label>
                                <asp:TextBox ID="TxtEntityemail" runat="server" MaxLength="50" CssClass="form-control" Enabled="false"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="TxtAltContactno" class="form-label small">Alternate Contact No.</label>
                                <asp:TextBox ID="TxtAltContactno" runat="server" MaxLength="15" CssClass="form-control"  OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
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
                            <div class="col-sm-3" style="display:none;">
                                <label for="optNABH_GOI_Standard" class="form-label small">NABH/GOI Standard</label>
                                <asp:RadioButtonList ID="optNABH_GOI_Standard" runat="server" RepeatDirection="Horizontal" Enabled="False" CssClass="form-check small">
                                    <asp:ListItem Selected="True" Value="Y">Yes</asp:ListItem>
                                    <asp:ListItem Value="N">No</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <br />
                        <div class="row">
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
                                                <asp:TextBox ID="txtEmpMobile" runat="server" MaxLength="10" CssClass="form-control"  OnPaste="javascript:return false;" Enabled="false"></asp:TextBox>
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

                                <label for="TxtRemarks" class="form-label small">Remarks<sup style="color: red">*</sup></label>
                                <asp:TextBox ID="TxtRemarks" runat="server" MaxLength="100" Rows="2" Columns="20" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <div class="row">
                            <div class="col-sm-12 text-center">
                                <!-- Approve Button -->
                                <asp:Button ID="BtnApprove"
                                    runat="server"
                                    Text="Approve"
                                    CommandName="Approve"
                                    CssClass="btn btn-primary btn-sm"
                                    OnCommand="BtnCommand_Click"
                                    OnClientClick="return validateRemarks();" />

                                <!-- Spacer -->
                                <span class="mx-2"></span>

                                <!-- Reject Button -->
                                <asp:Button ID="BtnReject"
                                    runat="server"
                                    Text="Reject"
                                    CommandName="Reject"
                                    CssClass="btn btn-primary btn-sm"
                                    OnCommand="BtnCommand_Click"
                                    OnClientClick="return validateRemarks();" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>         
        </div>
        <div class="bodydiv" data-spy="scroll" data-target=".navbar" data-offset="100">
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
<asp:Content ID="Content3" runat="server" ContentPlaceHolderID="CPF">
    <br />
    <br />
</asp:Content>

