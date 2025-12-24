<%@ Page Title="" Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="PayerMemberApproval.aspx.cs" Inherits="Payer_PayerMemberApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
#ctl00_CPB_Pnl_EnrollmentDtls {
        z-index: 1050 !important;
      
    }        .switch {
            position: relative;
            display: inline-block;
            width: 100px;
            height: 24px;
        }

            .switch .slider {
                position: absolute;
                cursor: pointer;
                top: 0;
                left: 0;
                right: 0;
                bottom: 0;
                background-color: #ccc;
                transition: 0.4s;
                border-radius: 50px;
            }

                .switch .slider.round {
                    border-radius: 50px;
                }

        .switch-text {
            position: absolute;
            top: 50%;
            left: 45%;
            transform: translate(-50%, -50%);
            color: #fff;
            font-size: 8px !important;
            transition: 0.3s;
        }

        input:checked + .slider .switch-text {
            content: "Enable"; /* Change text when checked */
            color: #fff; /* Change text color when checked */
        }


        .switch input {
            opacity: 0;
        }

        .slider {
            position: absolute;
            cursor: pointer;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background-color: #ccc;
            -webkit-transition: .4s;
            transition: .4s;
        }

            .slider:before {
                position: absolute;
                content: "";
                height: 16px;
                width: 16px;
                left: 4px;
                bottom: 4px;
                background-color: white;
                -webkit-transition: .4s;
                transition: .4s;
            }

        input:checked + .slider {
            background-color: #2196F3;
        }

        input:focus + .slider {
            box-shadow: 0 0 1px #2196F3;
        }

        input:checked + .slider:before {
            -webkit-transform: translateX(75px);
            -ms-transform: translateX(75px);
            transform: translateX(75px);
        }

        Rounded sliders
        .slider.round {
            border-radius: 34px;
        }

        .slider.round:before {
            border-radius: 50%;
        }
    </style>
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="ajaxtabs/tabcontent.js"></script>
    <script type="text/javascript" src="ajaxtabs/tabcontent.js"></script>
    <script language="javascript" type="text/javascript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript">

        function openPopup(url) {
            window.open(url, 'popupWindow', 'height=600,width=800,left=200,top=100,resizable=yes,scrollbars=yes,toolbar=no,menubar=no,location=no,directories=no,status=yes');
        }
        function openInNewTab(url) {
            window.open(url, '_blank');
        }
        //debugger
        function EnrollmentToggleChanged() {
            var Chk_Tgl_Name = document.getElementById('<%= Chk_Tgl_Name.ClientID %>');
            var Chk_Tgl_FatherName = document.getElementById('<%= Chk_Tgl_FatherName.ClientID %>');
            var Chk_Tgl_Gender = document.getElementById('<%= Chk_Tgl_Gender.ClientID %>');
            var Chk_Tgl_DOB = document.getElementById('<%= Chk_Tgl_DOB.ClientID %>');
            var Chk_Tgl_Address = document.getElementById('<%= Chk_Tgl_Address.ClientID %>');
            var Chk_Tgl_Photo = document.getElementById('<%= Chk_Tgl_Photo.ClientID %>');
            if (Chk_Tgl_Name.checked) {
                document.getElementById('<%= switchText_Tgl_Name.ClientID %>').innerText = "Enrollment";
                document.getElementById('<%= Lbl_Name_Verification.ClientID %>').innerText = document.getElementById('<%= Rb_Name_Enroll.ClientID %>').innerText;
                document.getElementById('<%= Hdn_Name_Verification.ClientID %>').value = document.getElementById('<%= Rb_Name_Enroll.ClientID %>').innerText;
            }
            else {
                document.getElementById('<%= switchText_Tgl_Name.ClientID %>').innerText = "Aadhaar";
                document.getElementById('<%= Lbl_Name_Verification.ClientID %>').innerText = document.getElementById('<%= Rb_Name_Aadhaar.ClientID %>').innerText;
                document.getElementById('<%= Hdn_Name_Verification.ClientID %>').value = document.getElementById('<%= Rb_Name_Aadhaar.ClientID %>').innerText;
            }
            if (Chk_Tgl_FatherName.checked) {
                document.getElementById('<%= switchText_Tgl_FatherName.ClientID %>').innerText = "Enrollment";
                document.getElementById('<%= Lbl_FatherName_Verification.ClientID %>').innerText = document.getElementById('<%= Rb_FatherName_Enroll.ClientID %>').innerText;
                document.getElementById('<%= Hdn_FatherName_Verification.ClientID %>').value = document.getElementById('<%= Rb_FatherName_Enroll.ClientID %>').innerText;
            }
            else {
                document.getElementById('<%= switchText_Tgl_FatherName.ClientID %>').innerText = "Aadhaar";
                document.getElementById('<%= Lbl_FatherName_Verification.ClientID %>').innerText = document.getElementById('<%= Rb_FatherName_Aadhaar.ClientID %>').innerText;
                document.getElementById('<%= Hdn_FatherName_Verification.ClientID %>').value = document.getElementById('<%= Rb_FatherName_Aadhaar.ClientID %>').innerText;
            }
            if (Chk_Tgl_Gender.checked) {
                document.getElementById('<%= switchText_Tgl_Gender.ClientID %>').innerText = "Enrollment";
                document.getElementById('<%= Lbl_Gender_Verification.ClientID %>').innerText = document.getElementById('<%= Rb_Gender_Enroll.ClientID %>').innerText;
                document.getElementById('<%= Hdn_Gender_Verification.ClientID %>').value = document.getElementById('<%= Hdn_Gender_Enroll.ClientID %>').value;
            }
            else {
                document.getElementById('<%= switchText_Tgl_Gender.ClientID %>').innerText = "Aadhaar";
                document.getElementById('<%= Lbl_Gender_Verification.ClientID %>').innerText = document.getElementById('<%= Rb_Gender_Aadhaar.ClientID %>').innerText;
                document.getElementById('<%= Hdn_Gender_Verification.ClientID %>').value = document.getElementById('<%= Hdn_Gender_Aadhaar.ClientID %>').value;
            }
            if (Chk_Tgl_DOB.checked) {
                document.getElementById('<%= switchText_Tgl_DOB.ClientID %>').innerText = "Enrollment";
                document.getElementById('<%= Lbl_DOB_Verification.ClientID %>').innerText = document.getElementById('<%= Rb_DOB_Enroll.ClientID %>').innerText;
                document.getElementById('<%= Hdn_DOB_Verification.ClientID %>').value = document.getElementById('<%= Rb_DOB_Enroll.ClientID %>').innerText;
            }
            else {
                document.getElementById('<%= switchText_Tgl_DOB.ClientID %>').innerText = "Aadhaar";
                document.getElementById('<%= Lbl_DOB_Verification.ClientID %>').innerText = document.getElementById('<%= Rb_DOB_Aadhaar.ClientID %>').innerText;
                document.getElementById('<%= Hdn_DOB_Verification.ClientID %>').value = document.getElementById('<%= Rb_DOB_Aadhaar.ClientID %>').innerText;
            }
            if (Chk_Tgl_Address.checked) {
                document.getElementById('<%= switchText_Tgl_Address.ClientID %>').innerText = "Enrollment";
                document.getElementById('<%= Lbl_Address_Verification.ClientID %>').innerText = document.getElementById('<%= Rb_Address_Enroll.ClientID %>').innerText;
                document.getElementById('<%= Hdn_Address_Verification.ClientID %>').value = document.getElementById('<%= Rb_Address_Enroll.ClientID %>').innerText;
            }
            else {
                document.getElementById('<%= switchText_Tgl_Address.ClientID %>').innerText = "Aadhaar";
                document.getElementById('<%= Lbl_Address_Verification.ClientID %>').innerText = document.getElementById('<%= Rb_Address_Aadhaar.ClientID %>').innerText;
                document.getElementById('<%= Hdn_Address_Verification.ClientID %>').value = document.getElementById('<%= Rb_Address_Aadhaar.ClientID %>').innerText;
            }
            if (Chk_Tgl_Photo.checked) {
                document.getElementById('<%= switchText_Tgl_Photo.ClientID %>').innerText = "Enrollment";
                document.getElementById('<%= imgPhoto_Verification.ClientID %>').src = document.getElementById('<%= imgPhoto_Enrollment.ClientID %>').src;
            }
            else {
                document.getElementById('<%= switchText_Tgl_Photo.ClientID %>').innerText = "Aadhaar";
                document.getElementById('<%= imgPhoto_Verification.ClientID %>').src = document.getElementById('<%= imgPhoto_Aadhaar.ClientID %>').src;
            }
        }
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
        function AppmtSelectedOrNot() {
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
                alert("Please Select a Member");
                return false;
            }
        }
        function SetMasterContextKey() {

            if ($find('ACBVillage')) {

                var Payer = document.getElementById('hidPayer').value;

                $find('ACBVillage').set_contextKey(Payer);
            }
        }
        function validateAdvSeachControl() {
            var IsValid = false;
            <%--if (document.getElementById('<%=txtEnrollment_ID.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtURN.ClientID%>').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('<%=txtRationCard.ClientID%>').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('<%=txtName.ClientID%>').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('<%=ddlGender.ClientID%>').value != '0') {
                IsValid = true;
            }


            if (document.getElementById('<%=txtMobile.ClientID%>').value.length == 10) {
                IsValid = true;
            }

            if (document.getElementById('<%=ddlDistrict.ClientID%>').value != '0') {
                IsValid = true;
            }

            if (document.getElementById('<%=ddlVillage.ClientID%>').value != '0') {
                IsValid = true;
            }

            if (document.getElementById('<%=ddlTaluk.ClientID%>').value != '0') {
                IsValid = true;
            }
            if (document.getElementById('<%=txtPincode.ClientID%>').value.length == 6) {
                IsValid = true;
            }--%>
            if (!IsValid) {
                alert("Please Enter correct value for search");
            }

            <%--if (IsValid && document.getElementById('<%=txtURN.ClientID %>').value.length < 12) {
                alert("Please Enter Valid Member ID");
                IsValid = false;
            }--%>

            <%--if (IsValid && document.getElementById('<%=txtURN.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtURN.ClientID%>").value, "URN");
            }
            if (IsValid && document.getElementById('<%=txtRationCard.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRationCard.ClientID%>").value, "RationCard");
            }
            if (IsValid && document.getElementById('<%=txtName.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtName.ClientID%>").value, "Name");
            }--%>

            return IsValid;
        }
        function ShowHide_MemberPopup(type) {
            if (type == "S") {
                $('.modal-backdrop').remove();
                $('#Model_AddMember').modal("show");
            }
            else if (type == "H") {
                $('#Model_AddMember').modal("hide");
                $('.modal-backdrop').remove();
            }
            return false;
        }
        function hideAlert() {
            var alertElement = document.getElementById('FormAlert');
            //alert(alertElement.style.display);
            alertElement.style.display = 'none'; // Hide the alert
        }
        function showMessage(message) {
            document.getElementById('<%= Lblmsg.ClientID %>').innerText = message;
            $('.modal-backdrop').remove();
            $('#alertModal').modal('show');
            return false;
        }
        function HideMessage() {
            // Hide the modal
            $('#alertModal').modal('hide');
        }
        function handleRadioButtonClick() {
            alert(1);
        // Check if the radio button is checked
            <%--var oRb_Name_Aadhaar = document.getElementById('<%= Rb_Name_Aadhaar.ClientID %>');
            var oRb_Name_Enroll = document.getElementById('<%= Rb_Name_Enroll.ClientID %>');


            var oLbl_Name_Verification = document.getElementById('<%= Lbl_Name_Verification.ClientID %>');
            if (oRb_Name_Aadhaar.checked) {
                oRb_Name_Enroll.checked = false;
                oLbl_Name_Verification.value = oRb_Name_Aadhaar.value;
            } --%>


        }
        document.addEventListener("DOMContentLoaded", function () {
            var tabItems = document.querySelectorAll("#inboxtabs li");

            // Define a color mapping based on the id of the tab
            var colorMap = {
                "li_searchtab1": "bg-green_Comp",
                "li_searchtab4": "bg-prim"
            };

            tabItems.forEach(function (tab) {
                tab.addEventListener("click", function () {
                    // Remove color classes from all tabs
                    tabItems.forEach(item => {
                        Object.values(colorMap).forEach(className => {
                            item.classList.remove(className);
                        });
                    });

                    // Get the id of the clicked tab
                    var tabId = this.id;

                    // Add the specific color class based on the id of the clicked tab
                    if (colorMap[tabId]) {
                        this.classList.add(colorMap[tabId]);
                    }
                });
            });
        });
    </script>

     <script type="text/javascript" language="javascript">
         function onUpdating() {
             var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
      
             pnlPopup.style.display = '';
             var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
             var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);
             var x = gridViewBounds.x;
             var y = gridViewBounds.y + 70;
             Sys.UI.DomElement.setLocation(pnlPopup, x, y);

         }
         function HideMessage() {
             $('#alertModal').modal('hide');
         }
        

         function onUpdated() {
             var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
         pnlPopup.style.display = 'none';
     }
    

    
     </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <%--  <header class="navbar navbar-default navbar-fixed-top input-group-row" style="margin-top: 50px; padding-bottom: 0px !important; box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);">
        <div class="form-header-navbar" style="text-align: center; align-self: end; width: 10%; border-bottom-right-radius: 50px;">
          &nbsp;
            <asp:ImageButton ID="Btn_HeaderRefresh" runat="server" ToolTip="Click here for refresh the page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Refresh-40.png" Height="20" OnClick="BtnReset_Click" />
        </div>
        <div style="background: #f6f6f6; width: 90%;">
            <div class="formheader-mizoram">Member Approval Form - BIS</div>
        </div>

    </header>--%>
    <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px;">
        <div class="container-fluid justify-content-center" style="width: 100%;">
            <div class="formheader-mizoram">
                <h3>Member Approval Form - BIS</h3>
            </div>
        </div>
    </header>
    <asp:UpdatePanel ID="Upl_Message" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="modal fade" id="alertModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
                <div class="modal-dialog" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title label_head textAlignCenter fontWeightBold" style="float: left; color: #BA4A00">
                                <%--<i class="fa fa-exclamation-triangle" aria-hidden="true"></i>--%>
                                <b>Message</b>
                            </h5>
                            <button type="button" class="align-content-end" data-dismiss="modal" onclick="HideMessage();" style="background: none; border: none; font-weight: bold; color: red; float: right;">❌</button>
                        </div>

                        <%--<div class="modal-header alert-dismissible">
                            <i class="fa fa-exclamation-triangle" aria-hidden="true"></i>
                            <h5 class="modal-title label_head textAlignCenter fontWeightBold" style="float: left; color: #BA4A00" id="exampleModalLabel">Alert</h5>
                            <button type="button" data-dismiss="modal" style="font-weight: bold; color: red; float: right;" onclick="HideMessage();">❌</button>
                        </div>--%>
                        <div class="modal-body">
                            <div id="Div_AlertSuccess" runat="server" class="alert alert-success">
                                <%--<strong>Success!</strong> Indicates a successful or positive action.--%>
                            </div>
                            <div id="Div_AlertInfo" runat="server" class="alert alert-info">
                                <strong>Info!</strong> Indicates a neutral informative change or action.
                            </div>

                            <div id="Div_AlertWarning" runat="server" class="alert alert-warning">
                                <%--<strong>Warning!</strong> Indicates a warning that might need attention.--%>
                            </div>

                            <div id="Div_AlertDanger" runat="server" class="alert alert-danger">
                                <%--<strong>Danger!</strong> Indicates a dangerous or potentially negative action.--%>
                            </div>
                            <div id="divmessage" runat="server" style="display: none;">
                                <i class="fa fa-info-circle" style="padding-top: -1%;"></i>
                                <asp:Label ID="Lblmsg" CssClass="form-label small" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <%--<button type="button" class="btn btn-secondary small" data-dismiss="modal" onclick="HideMessage();">Close</button>--%>
                            <input type="hidden" id="hidPayer" runat="server" />
                        </div>
                    </div>
                </div>
            </div>
            <%--<div id="divmessage" runat="server" class="alert alert-warning alert-dismissible fade show" role="alert">
                <asp:Label ID="Lblmsg" CssClass="form-label small" runat="server"></asp:Label>
                <input type="hidden" id="hidPayer" runat="server" />
                <button id="BtnAlert_Close" type="button" class="close" data-dismiss="alert" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>--%>
            <%--                <asp:Label ID="Lblmsg" CssClass="form-label small" runat="server"></asp:Label>
                <input type="hidden" id="hidPayer" runat="server" />--%>
        </ContentTemplate>
        <Triggers>
        </Triggers>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="Upl_MemberModel" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel ID="Pnl_EnrollmentDtls" runat="server" CssClass="modelpopup w40p" HorizontalAlign="Left" Style="display: none; height: auto; left: 10% !important; width: 80%; top: 5%; position: absolute; z-index: 1060 !important; border: none;">
                <div id="Div_EnrollmentDtls" runat="server" visible="true" class="container-fluid" style="overflow-y: auto !important;">
                    <%--<asp:Label ID="Lbl_Message_MemberModel" runat="server" CssClass="form-label text-danger"></asp:Label>--%>
                    <div class="container-fluid" style="padding-block: 10px">
                        <%--<button type="button" class="close" data-dismiss="modal">&times;</button>--%>
                        <h4 class="modal-title">Enrollment Details (<asp:Label ID="Lbl_Member_Reg_No" runat="server"></asp:Label>)
                                &nbsp;&nbsp;&nbsp;<asp:Label ID="Lbl_Score" runat="server"></asp:Label>
                            <asp:HiddenField ID="Hdn_Score" runat="server" Value="0.00"></asp:HiddenField>
                        </h4>
                    </div>
                    <table class="gridView">
                        <thead>
                            <tr>
                                <th style="width: 10%;">Attributes</th>
                                <th style="width: 25%;">Enrollment Details</th>
                                <th style="width: 25%;">Aadhaar Details</th>
                                <th style="width: 15%; display: none;" colspan="2">Data Selection</th>
                                <th style="width: 25%;">MUHCS Details</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td class="form-label small" style="width: 10%;">Name</td>
                                <td class="form-label small" style="width: 25%;">
                                    <asp:Label ID="Rb_Name_Enroll" runat="server" CssClass="form-label small" /></td>
                                <td class="form-label small" style="width: 25%;" rowspan="6">
                                    <table style="width: 100%; border: none;">
                                        <tr>
                                            <td>Aadhaar Number
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Lbl_Aadhaar_No_eKYC" runat="server" CssClass="form-label-value small"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Aadhaar Card (Front Side)
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:HyperLink ID="Lbtn_Aadhaar_Front_eKYC" runat="server" CssClass="btn btn-link small" Target="_blank"></asp:HyperLink>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Aadhaar Card (Back Side)
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:HyperLink ID="Lbtn_Aadhaar_Back_eKYC" runat="server" CssClass="btn btn-link small" Target="_blank"></asp:HyperLink>
                                            </td>
                                        </tr>
                                    </table>
                                    <asp:Label ID="Rb_Name_Aadhaar" runat="server" CssClass="form-label small" Visible="false" /></td>
                                <td style="text-align: center; width: 10%; display: none;">
                                    <label class="switch">
                                        <asp:CheckBox ID="Chk_Tgl_Name" runat="server" Checked="false" AutoPostBack="false" OnClick="EnrollmentToggleChanged();" />
                                        <span class="slider round"></span>
                                        <span class="switch-text" id="switchText_Tgl_Name" runat="server">Aadhaar</span>
                                    </label>
                                </td>
                                <td style="text-align: center; width: 5%; display: none;">
                                    <asp:Image ID="Img_Tgl_Name" runat="server" ImageUrl="~/images/ICONS/Icon_Red_Tick.svg"></asp:Image>
                                </td>
                                <td class="form-label small" style="width: 25%;">
                                    <asp:Label ID="Lbl_Name_Verification" runat="server"></asp:Label>
                                    <asp:HiddenField ID="Hdn_Name_Verification" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td class="form-label small">Father Name</td>
                                <td class="form-label small">
                                    <asp:Label ID="Rb_FatherName_Enroll" runat="server" CssClass="form-label small" /></td>
                                <td class="form-label small" style="display: none;">
                                    <asp:Label ID="Rb_FatherName_Aadhaar" runat="server" CssClass="form-label small" /></td>
                                <td style="text-align: center; display: none;">
                                    <label class="switch">
                                        <asp:CheckBox ID="Chk_Tgl_FatherName" runat="server" Checked="false" AutoPostBack="false" OnClick="EnrollmentToggleChanged();" />
                                        <span class="slider round"></span>
                                        <span class="switch-text" id="switchText_Tgl_FatherName" runat="server">Aadhaar</span>
                                    </label>
                                </td>
                                <td style="text-align: center; width: 5%; display: none;">
                                    <asp:Image ID="Img_Tgl_FatherName" runat="server" ImageUrl="~/images/ICONS/Icon_Red_Tick.svg"></asp:Image>
                                </td>
                                <td class="form-label small">
                                    <asp:Label ID="Lbl_FatherName_Verification" runat="server"></asp:Label>
                                    <asp:HiddenField ID="Hdn_FatherName_Verification" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td class="form-label small">Gender</td>
                                <td class="form-label small">
                                    <asp:Label ID="Rb_Gender_Enroll" runat="server" CssClass="form-label small" />
                                    <asp:HiddenField ID="Hdn_Gender_Enroll" runat="server" />
                                </td>
                                <td class="form-label small" style="display: none;">
                                    <asp:Label ID="Rb_Gender_Aadhaar" runat="server" CssClass="form-label small" />
                                    <asp:HiddenField ID="Hdn_Gender_Aadhaar" runat="server" />
                                </td>
                                <td style="text-align: center; display: none;">
                                    <label class="switch">
                                        <asp:CheckBox ID="Chk_Tgl_Gender" runat="server" Checked="false" AutoPostBack="false" OnClick="EnrollmentToggleChanged();" />
                                        <span class="slider round"></span>
                                        <span class="switch-text" id="switchText_Tgl_Gender" runat="server">Aadhaar</span>
                                    </label>
                                </td>
                                <td style="text-align: center; width: 5%; display: none;">
                                    <asp:Image ID="Img_Tgl_Gender" runat="server" ImageUrl="~/images/ICONS/Icon_Red_Tick.svg"></asp:Image>
                                </td>
                                <td class="form-label small">
                                    <asp:Label ID="Lbl_Gender_Verification" runat="server"></asp:Label>
                                    <asp:HiddenField ID="Hdn_Gender_Verification" runat="server"></asp:HiddenField>
                                </td>
                            </tr>
                            <tr>
                                <td class="form-label small">Date of Birth</td>
                                <td class="form-label small">
                                    <asp:Label ID="Rb_DOB_Enroll" runat="server" CssClass="form-label small" /></td>
                                <td class="form-label small" style="display: none;">
                                    <asp:Label ID="Rb_DOB_Aadhaar" runat="server" CssClass="form-label small" /></td>
                                <td style="text-align: center; display: none;">
                                    <label class="switch">
                                        <asp:CheckBox ID="Chk_Tgl_DOB" runat="server" Checked="false" AutoPostBack="false" OnClick="EnrollmentToggleChanged();" />
                                        <span class="slider round"></span>
                                        <span class="switch-text" id="switchText_Tgl_DOB" runat="server">Aadhaar</span>
                                    </label>
                                </td>
                                <td style="text-align: center; width: 5%; display: none;">
                                    <asp:Image ID="Img_Tgl_DOB" runat="server" ImageUrl="~/images/ICONS/Icon_Red_Tick.svg"></asp:Image>
                                </td>
                                <td class="form-label small">
                                    <asp:Label ID="Lbl_DOB_Verification" runat="server"></asp:Label>
                                    <asp:HiddenField ID="Hdn_DOB_Verification" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td class="form-label small">Address</td>
                                <td class="form-label small">
                                    <asp:Label ID="Rb_Address_Enroll" runat="server" CssClass="form-label small" /></td>
                                <td class="form-label small" style="display: none;">
                                    <asp:Label ID="Rb_Address_Aadhaar" runat="server" CssClass="form-label small" /></td>
                                <td style="text-align: center; display: none;">
                                    <label class="switch">
                                        <asp:CheckBox ID="Chk_Tgl_Address" runat="server" Checked="false" AutoPostBack="false" OnClick="EnrollmentToggleChanged();" />
                                        <span class="slider round"></span>
                                        <span class="switch-text" id="switchText_Tgl_Address" runat="server">Aadhaar</span>
                                    </label>
                                </td>
                                <td style="text-align: center; width: 5%; display: none;">
                                    <asp:Image ID="Img_Tgl_Address" runat="server" ImageUrl="~/images/ICONS/Icon_Red_Tick.svg"></asp:Image>
                                </td>
                                <td class="form-label small">
                                    <asp:Label ID="Lbl_Address_Verification" runat="server"></asp:Label>
                                    <asp:HiddenField ID="Hdn_Address_Verification" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td class="form-label small">Photo</td>
                                <td class="form-label small">
                                    <asp:Image ID="imgPhoto_Enrollment" runat="server" Width="50" Height="50" ImageUrl="~/images/ICONS/Icon_User1.png" />
                                </td>
                                <td class="form-label small" style="display: none;">
                                    <asp:Image ID="imgPhoto_Aadhaar" runat="server" Width="50" Height="50" ImageUrl="~/images/ICONS/Icon_User1.png" />
                                </td>
                                <td style="text-align: center; display: none;">
                                    <label class="switch">
                                        <asp:CheckBox ID="Chk_Tgl_Photo" runat="server" Checked="false" AutoPostBack="false" OnClick="EnrollmentToggleChanged();" />
                                        <span class="slider round"></span>
                                        <span class="switch-text" id="switchText_Tgl_Photo" runat="server">Aadhaar</span>
                                    </label>
                                </td>
                                <td style="text-align: center; width: 5%; display: none;">
                                    <asp:Image ID="Image1" runat="server" ImageUrl="~/images/ICONS/Icon_Red_Tick.svg"></asp:Image>
                                </td>
                                <td class="form-label small">
                                    <asp:Image ID="imgPhoto_Verification" runat="server" Width="50" Height="50" ImageUrl="~/images/ICONS/Icon_User1.png" />
                                    <%--<asp:HiddenField ID="HiddenField1" runat="server" />--%>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
                <div class="row" id="Div_ISA_Details" runat="server">
                    <div class="col-sm-6">
                        <label for="Lbl_ISAComments" class="form-label small">ISA BIS Remarks</label>
                        <asp:Label ID="Lbl_ISAComments" runat="server" CssClass="form-label-value small"></asp:Label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-3">
                        <label for="Ddl_ApproverStatus" class="form-label small">Status<sup style="color: red;">*</sup></label>
                        <asp:DropDownList ID="Ddl_ApproverStatus" runat="server" Width="98%" CssClass="form-select small">
                            <asp:ListItem Value="" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="A" Text="Approve"></asp:ListItem>
                            <asp:ListItem Value="R" Text="Reject"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-sm-3">
                    </div>
                    <div class="col-sm-6">
                        <label for="Txt_ApproverComments" class="form-label small">Remarks<sup style="color: red;">*</sup></label>
                        <asp:TextBox ID="Txt_ApproverComments" runat="server" CssClass="form-control-multi small" onkeyup="showMe(this,event)" MaxLength="250" TextMode="MultiLine" Rows="3"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-12 text-align-center" style="padding-top: 10px;">
                        <asp:Button ID="Btn_ApproveMember" runat="server" Text="Submit" CssClass="btn btn-primary btn-sm"  OnClick="Btn_ApproveMember_Click" />
                        <%--<asp:Button ID="Btn_RejectMember" runat="server" Text="Reject" CssClass="btn btn-primary btn-sm" OnClientClick="return MamberPopUp_Validation();" OnClick="Btn_RejectMember_Click" />--%>
                        <asp:Button ID="Btn_CloseMember" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="Btn_CloseMember_Click" />

                    </div>
                </div>
            </asp:Panel>




            <!-- Modal -->

        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="Btn_ApproveMember" />
            <%--<asp:AsyncPostBackTrigger ControlID="Btn_RejectMember" />--%>
            <asp:AsyncPostBackTrigger ControlID="Btn_CloseMember" />
        </Triggers>
    </asp:UpdatePanel>
       <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="Upl_MemberModel">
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
    <asp:UpdatePanel ID="Upl_MemberDetails" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div id="Div_MemberInfo" runat="server" class="container-fluid card" style="padding-top: 60px !important;">
                <div class="card-header"><a>Member Search</a></div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="Ddl_VCategory" class="form-label small"><b>Search By</b></label>
                            <asp:DropDownList ID="Ddl_VCategory" runat="server" CssClass="form-select small"></asp:DropDownList>
                        </div>
                        <div class="col-sm-3">
                            <label for="Txt_VRefID" class="form-label small">&nbsp;</label>
                            <div class="d-flex">
                                <asp:TextBox ID="Txt_VRefID" runat="server" MaxLength="12" CssClass="form-control small"></asp:TextBox>
                                <asp:ImageButton ID="Btn_VSearch" runat="server" Style="border-start-end-radius: 5px; border-end-end-radius: 5px;" ImageUrl="~/images/ICONS/Icon_Search.png" BackColor="#e8e8e8" ToolTip="Click to search details" OnClick="Btn_VSearch_Click" />
                            </div>
                        </div>
                    </div>
                    <%-- <div class="row" style="display: none;">
                            <div class="col-sm-3">
                                <label for="txtEnrollment_ID" class="form-label small">Enrollment ID</label>
                                <asp:TextBox ID="txtEnrollment_ID" runat="server" MaxLength="12" CssClass="form-control medium"></asp:TextBox>
                            </div>
                            <div class="col-sm-3 ">
                                <label for="txtURN" class="form-label small">Member ID</label>
                                <asp:TextBox ID="txtURN" runat="server" MaxLength="15" CssClass="form-control medium"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="lblrationcard" class="form-label small">Ration Card No.</label>
                                <asp:TextBox ID="txtRationCard" runat="server" MaxLength="12" CssClass="form-control medium"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="lblBeneficiaryName" class="form-label small">Beneficiary name</label>
                                <asp:TextBox ID="txtName" runat="server" MaxLength="50" CssClass="form-control medium"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row" style="display: none;">
                            <div class="col-sm-3 ">
                                <label for="lbldistrict" class="form-label small">District</label>
                                <asp:DropDownList ID="ddlDistrict" runat="server" Width="98%" CssClass="form-select small" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="lbltaluk" class="form-label small">Taluk</label>
                                <asp:UpdatePanel ID="UpdatePanelprovider" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlTaluk" runat="server" Width="98%" CssClass="form-select small" OnSelectedIndexChanged="ddlTaluk_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="UpdatePanelprovider">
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
                            <div class="col-sm-3">
                                <label for="lblVillage" class="form-label small">Village</label>

                                <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlVillage" runat="server" Width="98%" CssClass="form-select small"></asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlTaluk" />
                                        <asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel1">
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
                            <div class="col-sm-3">
                                <label for="lblPincode" class="form-label small ">Pincode</label>
                                <asp:TextBox ID="txtPincode" runat="server" MaxLength="6" CssClass="form-control medium"></asp:TextBox>
                            </div>

                        </div>
                        <div class="row" style="display: none;">
                            <div class="col-sm-3">
                                <label for="lblgender" class="form-label small">Gender</label>
                                <asp:DropDownList ID="ddlGender" runat="server" Width="98%" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="lblmobile" class="form-label small">Mobile No.</label>
                                <asp:TextBox ID="txtMobile" runat="server" MaxLength="10" CssClass="form-control medium" autocomplete="off" onfocus="this.removeAttribute('readonly');" ReadOnly="true"></asp:TextBox>
                            </div>
                            <div class="col-sm-3 text-center mt-auto">
                                <asp:Button ID="Btnsearch" runat="server" OnClientClick="return validateAdvSeachControl();" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="Btnsearch_Click" />&nbsp;
                                <asp:Button ID="BtnNewMember" runat="server" Text="Add New Beneficiaries" CssClass="btn btn-primary btn-sm" Visible="false" />&nbsp;
                                <asp:Button ID="btnDataCollection" runat="server" OnClientClick="return validateAdvSeachControl();" Text="Download" CssClass="btn btn-primary btn-sm" OnClick="btnDataCollection_Click" Visible="false" />
                            </div>
                        </div>--%>
                </div>

                <%--  <div id="Div_MemberDetails" runat="server"  class="container-fluid">
                       

                     
  
                        </div>--%>

                <div class="d-flex justify-content-between align-items-center" id="Div_MemberDetails" runat="server">
                    <ul id="inboxtabs" runat="server" clientidmode="Static" class="nav nav-tabs small">


                        <li runat="server" id="li_searchtab4">
                            <a id="a_searchtab4" runat="server" clientidmode="Static" class="nav-link bg-prim" data-bs-toggle="tab" href="#searchtab4">
                                <div id="btnsearchtab4Count" runat="server" class="unselectedCount">
                                    <span id="span_searchtab4_count" runat="server" class="numfont textWhite">0</span>
                                </div>
                                <div id="div_searchtab3" runat="server" class="unselectedText">
                                    <span id="span_searchtab4" runat="server">Pending ISA Verification</span>
                                </div>

                            </a>
                        </li>
                        <li runat="server" id="li_searchtab1"><%--onserverclick="btnClick(2);"--%>
                            <a id="a_searchtab1" runat="server" clientidmode="Static" class="nav-link active bg-green_Comp" data-bs-toggle="tab" href="#searchtab1">
                                <div id="divpending" runat="server" class="unselectedCount">
                                    <span id="span_searchtab1_count" runat="server" class="numfont textWhite">0</span>
                                </div>
                                <div id="btnsearchtab1" runat="server" class="unselectedText">
                                    <span id="span_searchtab1" runat="server">Pending for Approval</span>

                                </div>

                            </a>
                        </li>
                        <li runat="server" id="li_searchtab2"><%--onserverclick="btnClick(2);"--%>
                            <a id="a_searchtab2" runat="server" clientidmode="Static" class="nav-link bg-green" data-bs-toggle="tab" href="#searchtab2">
                                <div id="div1" runat="server" class="unselectedCount">
                                    <span id="span_searchtab2_count" runat="server" class="numfont textWhite">0</span>
                                </div>
                                <div id="Div2" runat="server" class="unselectedText">
                                    <span id="span_searchtab2" runat="server">Verified</span>
                                </div>

                            </a>
                        </li>
                        <li runat="server" id="li_searchtab3"><%--onserverclick="btnClick(2);"--%>
                            <a id="a_searchtab3" runat="server" clientidmode="Static" class="nav-link bg-Rej" data-bs-toggle="tab" href="#searchtab3">
                                <div id="div3" runat="server" class="unselectedCount">
                                    <span id="span_searchtab3_count" runat="server" class="numfont textWhite">0</span>
                                </div>
                                <div id="Div4" runat="server" class="unselectedText">
                                    <span id="span_searchtab3" runat="server">Rejected</span>
                                </div>

                            </a>
                        </li>
                    </ul>
                    <div id="Div_GetCase" runat="server" class="card-header_Count w-50 d-flex">
                        <div class="w-25 text-left mt-auto">
                            <asp:Button ID="btngetCase" runat="server" Text="Get Case" CssClass="btn btn-primary btn-sm" Style="background-color: #008080;" OnClick="btngetCase_Click" />
                        </div>
                        <div class="w-75 text-right">
                            <asp:Label ID="lblVerficationcount" runat="server" Text="Pending for verification :" Style="padding-right: 7px !important;"></asp:Label>
                            <span id="pendingCountLabel" style="padding-right: 15px !important;"><%: lblPendingCount.Text %></span>
                        </div>
                    </div>
                </div>

                <div class="tab-content">
                    <div id="searchtab1" class="container-fluid tab-pane active">
                        <div id="accordion1">
                            <div class="card">

                                <asp:Label ID="lblPendingCount" runat="server" Visible="false" />
                                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                                    <div class="card-body" style="overflow-y: auto;">
                                        <asp:ObjectDataSource ID="ObjectDataSource3" runat="server" />
                                        <asp:UpdatePanel ID="Upl_PendingEnrollment" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Label ID="Label2" runat="server" CssClass="bluecontentbold"></asp:Label>
                                                <asp:GridView CssClass="custom-grid display" ID="Grd_PendingEnrollment" runat="server" Width="100%" OnRowDataBound="GridMember_RowDataBound"
                                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" AllowPaging="true" PageSize="7"
                                                    DataKeyNames="MEMBER_ID,WEIGHTAGE,APPROVER_COMMENTS" ShowHeaderWhenEmpty="false" EmptyDataText="No Records Found."
                                                    OnPageIndexChanging="GridView_PageIndexChanging" OnRowCommand="GridView_RowCommand" OnDataBound="GridMember_DataBound"
                                                    AlternatingRowStyle-BackColor="GhostWhite">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                Sr No
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <%--<asp:BoundField DataField="ENROLLMENT_ID" HeaderText="Enrollment ID"></asp:BoundField>--%>
                                                        <%--<asp:TemplateField HeaderText="Member ID">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="Lnk_EnrollmentID" runat="server" Text='<%# Eval("MEMBER_ID") %>'
                                                                    CommandName="Click" CommandArgument='<%# Container.DataItemIndex %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                                        <%--<asp:BoundField DataField="MEMBER_ID" HeaderText="Member ID"></asp:BoundField>--%>
                                                        <asp:BoundField DataField="FAMILY_ID" HeaderText="Family ID"></asp:BoundField>
                                                        <%--<asp:BoundField DataField="AADHAAR_NO" HeaderText="Aadhaar Number"></asp:BoundField>--%>
                                                        <asp:ButtonField CommandName="View" DataTextField="MEMBER_NAME" HeaderText="Name" ButtonType="Link" ControlStyle-Font-Underline="true" />
                                                        <%--<asp:BoundField DataField="MEMBER_NAME" HeaderText="Name"></asp:BoundField>--%>
                                                        <asp:BoundField DataField="FATHER_NAME" HeaderText="Father Name" Visible="false"></asp:BoundField>
                                                        <asp:BoundField DataField="RELATION" HeaderText="Relation" Visible="false"></asp:BoundField>
                                                        <asp:BoundField DataField="GENDER" HeaderText="Gender" Visible="false"></asp:BoundField>
                                                        <asp:BoundField DataField="DOB" HeaderText="DOB"></asp:BoundField>
                                                        <asp:BoundField DataField="CREATED_DATE" HeaderText="Enrolment Date" ItemStyle-CssClass="text-nowrap dynamic-width" />
                                                        <asp:BoundField DataField="SUBMITTED_BY" HeaderText="Submitted by"></asp:BoundField>
                                                        <asp:BoundField DataField="SUBMITTED_DATE" HeaderText="Submitted Time" />
                                                        <asp:BoundField DataField="ADDRESS" HeaderText="Address" Visible="false"></asp:BoundField>
                                                        <%--<asp:BoundField DataField="PINCODE" HeaderText="Pin Code"></asp:BoundField>--%>
                                                        <%--<asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile Number"></asp:BoundField>--%>
                                                        <asp:BoundField DataField="WEIGHTAGE" HeaderText="Match Score %"></asp:BoundField>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:Button ID="btnAction" runat="server" Text="&#10004; Verify" CommandName="Click"
                                                                    CommandArgument='<%# Container.DataItemIndex %>'
                                                                    CssClass="btn btn-primary" Style="color: yellow !important;" />

                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <HeaderStyle CssClass="form-label small" />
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
                                                <ajaxToolkit:ModalPopupExtender ID="MPE_EnrollmentDtls" runat="server"
                                                    BackgroundCssClass="modalBackground" RepositionMode="None" TargetControlID="Lbl_MPE_Dummy"
                                                    PopupControlID="Pnl_EnrollmentDtls" BehaviorID="Btn_AddMemberPopup" PopupDragHandleControlID="Btn_AddMemberPopup" />
                                                <asp:Label ID="Lbl_MPE_Dummy" runat="server"></asp:Label>
                                            </ContentTemplate>
                                            <Triggers>
                                                <%--<asp:AsyncPostBackTrigger ControlID="Btnsearch" />--%>
                                                <asp:AsyncPostBackTrigger ControlID="Grd_PendingEnrollment" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                           <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender6" runat="server" TargetControlID="Upl_PendingEnrollment">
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
                    <div id="searchtab2" class="container-fluid tab-pane fade">
                        <div id="accordion2">
                            <div class="card">
                                <div class="card-header" style="display: none;">
                                    <a data-bs-toggle="collapse" href="#collapse2">Approved Enrollment Details</a>
                                </div>
                                <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                                    <div class="card-body">
                                        <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" />
                                        <asp:UpdatePanel ID="Upl_ApprovedEnrollment" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="custom-grid display" ID="Grd_ApprovedEnrollment" runat="server" Width="100%" OnRowDataBound="GridMember_RowDataBound"
                                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" AllowPaging="true" PageSize="7" DataKeyNames="MEMBER_ID,APPROVER_COMMENTS" ShowHeaderWhenEmpty="false" EmptyDataText="No Records Found."
                                                    OnPageIndexChanging="GridView_PageIndexChanging" OnRowCommand="GridView_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                Sr No
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <%--<asp:BoundField DataField="ENROLLMENT_ID" HeaderText="Enrollment ID"></asp:BoundField>--%>
                                                        <%--<asp:BoundField DataField="MEMBER_ID" HeaderText="Member ID"></asp:BoundField>--%>
                                                        <asp:BoundField DataField="FAMILY_ID" HeaderText="Family ID"></asp:BoundField>
                                                        <%--<asp:BoundField DataField="AADHAAR_NO" HeaderText="Aadhaar Number"></asp:BoundField>--%>
                                                        <asp:ButtonField CommandName="View" DataTextField="MEMBER_NAME" HeaderText="Name" ButtonType="Link" ControlStyle-Font-Underline="true" />
                                                        <%--<asp:BoundField DataField="MEMBER_NAME" HeaderText="Name"></asp:BoundField>--%>
                                                        <asp:BoundField DataField="FATHER_NAME" HeaderText="Father Name" Visible="false"></asp:BoundField>
                                                        <asp:BoundField DataField="RELATION" HeaderText="Relation" Visible="false"></asp:BoundField>
                                                        <asp:BoundField DataField="GENDER" HeaderText="Gender" Visible="false"></asp:BoundField>
                                                        <asp:BoundField DataField="DOB" HeaderText="DOB"></asp:BoundField>
                                                        <asp:BoundField DataField="Created_Date" HeaderText="Enrolment Date" ItemStyle-CssClass="text-nowrap dynamic-width" />
                                                        <asp:BoundField DataField="SUBMITTED_BY" HeaderText="Submitted by"></asp:BoundField>
                                                        <asp:BoundField DataField="CREATED_BY_ISA" HeaderText="ISA User"></asp:BoundField>
                                                        <asp:BoundField DataField="CREATED_DATE_ISA" HeaderText="ISA Time" ItemStyle-CssClass="text-nowrap dynamic-width" />
                                                        <asp:BoundField DataField="CREATED_BY_SHA" HeaderText="SHA User"></asp:BoundField>
                                                        <asp:BoundField DataField="CREATED_DATE_SHA" HeaderText="SHA Time" />
                                                        <asp:BoundField DataField="ADDRESS" HeaderText="Address" Visible="false"></asp:BoundField>
                                                        <%--<asp:BoundField DataField="PINCODE" HeaderText="Pin Code"></asp:BoundField>--%>
                                                        <%--<asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile Number"></asp:BoundField>--%>
                                                        <%--<asp:BoundField DataField="WEIGHTAGE" HeaderText="Match Score %"></asp:BoundField>--%>
                                                    </Columns>
                                                    <%-- <HeaderStyle CssClass="form-label small" />
                                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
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
                                            </ContentTemplate>
                                            <Triggers>
                                                <%--<asp:AsyncPostBackTrigger ControlID="Btnsearch" />--%>
                                                <asp:AsyncPostBackTrigger ControlID="Grd_ApprovedEnrollment" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                                                                   <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender7" runat="server" TargetControlID="Upl_ApprovedEnrollment">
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
                    <div id="searchtab3" class="container-fluid tab-pane fade">
                        <div id="accordion3">
                            <div class="card">
                                <div class="card-header" style="display: none;">
                                    <a data-bs-toggle="collapse" href="#collapse3">Rejected Enrollment Details</a>
                                </div>
                                <div id="collapse3" class="collapse show" data-bs-parent="#accordion3">
                                    <div class="card-body">
                                        <asp:ObjectDataSource ID="ObjectDataSource4" runat="server" />
                                        <asp:UpdatePanel ID="Upl_RejectedEnrollment" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="custom-grid display" ID="Grd_RejectedEnrollment" runat="server" Width="100%" OnRowDataBound="GridMember_RowDataBound"
                                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" AllowPaging="true" PageSize="7"
                                                    DataKeyNames="MEMBER_ID,Family_ID,APPROVER_COMMENTS" ShowHeaderWhenEmpty="false" EmptyDataText="No Records Found."
                                                    OnPageIndexChanging="GridView_PageIndexChanging" OnRowCommand="GridView_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                Sr No
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <%--<asp:BoundField DataField="ENROLLMENT_ID" HeaderText="Enrollment ID"></asp:BoundField>--%>
                                                        <%--<asp:BoundField DataField="MEMBER_ID" HeaderText="Member ID"></asp:BoundField>--%>
                                                        <asp:BoundField DataField="FAMILY_ID" HeaderText="Family ID"></asp:BoundField>
                                                        <%--<asp:BoundField DataField="AADHAAR_NO" HeaderText="Aadhaar Number"></asp:BoundField>--%>
                                                        <asp:ButtonField CommandName="View" DataTextField="MEMBER_NAME" HeaderText="Name" ButtonType="Link" ControlStyle-Font-Underline="true" />
                                                        <%--<asp:BoundField DataField="MEMBER_NAME" HeaderText="Name"></asp:BoundField>--%>
                                                        <asp:BoundField DataField="FATHER_NAME" HeaderText="Father Name" Visible="false"></asp:BoundField>
                                                        <asp:BoundField DataField="RELATION" HeaderText="Relation" Visible="false"></asp:BoundField>
                                                        <asp:BoundField DataField="GENDER" HeaderText="Gender" Visible="false"></asp:BoundField>
                                                        <asp:BoundField DataField="DOB" HeaderText="DOB"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Enrolment Date" DataField="Created_Date" ItemStyle-CssClass="text-nowrap dynamic-width" />
                                                        <asp:BoundField DataField="SUBMITTED_BY" HeaderText="Submitted by"></asp:BoundField>
                                                        <asp:BoundField DataField="CREATED_BY_ISA" HeaderText="ISA User"></asp:BoundField>
                                                        <asp:BoundField DataField="CREATED_DATE_ISA" HeaderText="ISA Time" ItemStyle-CssClass="text-nowrap dynamic-width" />
                                                        <asp:BoundField DataField="CREATED_BY_SHA" HeaderText="SHA User"></asp:BoundField>
                                                        <asp:BoundField DataField="CREATED_DATE_SHA" HeaderText="SHA Time" />


                                                        <asp:BoundField DataField="ADDRESS" HeaderText="Address" Visible="false"></asp:BoundField>
                                                        <%--<asp:BoundField DataField="PINCODE" HeaderText="Pin Code"></asp:BoundField>--%>
                                                        <%--<asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile Number"></asp:BoundField>--%>
                                                        <%--<asp:BoundField DataField="WEIGHTAGE" HeaderText="Match Score %"></asp:BoundField>--%>
                                                    </Columns>
                                                    <%--<HeaderStyle CssClass="form-label small" />
                                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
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
                                            </ContentTemplate>
                                            <Triggers>
                                                <%--<asp:AsyncPostBackTrigger ControlID="Btnsearch" />--%>
                                                <asp:AsyncPostBackTrigger ControlID="Grd_RejectedEnrollment" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                                                                                                           <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender8" runat="server" TargetControlID="Upl_RejectedEnrollment">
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
                    <div id="searchtab4" class="container-fluid tab-pane fade">
                        <div id="accordion4">
                            <div class="card">
                                <div class="card-header">
                                    <a data-bs-toggle="collapse" href="#collapse4">Pending ISA Verification</a>
                                </div>
                                <div id="collapse4" class="collapse show" data-bs-parent="#accordion4">
                                    <div class="card-body">
                                        <asp:ObjectDataSource ID="ObjectDataSource5" runat="server" />
                                        <asp:UpdatePanel ID="Upl_ISAEnrollment" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="custom-grid display" ID="Grd_ISAPendingEnrollment" runat="server" Width="100%" OnRowDataBound="GridMember_RowDataBound"
                                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" AllowPaging="true" PageSize="7" DataKeyNames="MEMBER_ID,APPROVER_COMMENTS" ShowHeaderWhenEmpty="false" EmptyDataText="No Records Found."
                                                    OnPageIndexChanging="GridView_PageIndexChanging" OnRowCommand="GridView_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                Sr No
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <%--<asp:BoundField DataField="ENROLLMENT_ID" HeaderText="Enrollment ID"></asp:BoundField>--%>
                                                        <%--<asp:BoundField DataField="MEMBER_ID" HeaderText="Member ID"></asp:BoundField>--%>
                                                        <asp:BoundField DataField="FAMILY_ID" HeaderText="Family ID"></asp:BoundField>
                                                        <%--<asp:BoundField DataField="AADHAAR_NO" HeaderText="Aadhaar Number"></asp:BoundField>--%>
                                                        <asp:BoundField DataField="MEMBER_NAME" HeaderText="Name"></asp:BoundField>
                                                        <asp:BoundField DataField="FATHER_NAME" HeaderText="Father Name"></asp:BoundField>
                                                        <asp:BoundField DataField="RELATION" HeaderText="Relation"></asp:BoundField>
                                                        <asp:BoundField DataField="GENDER" HeaderText="Gender"></asp:BoundField>
                                                        <asp:BoundField DataField="DOB" HeaderText="DOB"></asp:BoundField>
                                                        <asp:BoundField DataField="ADDRESS" HeaderText="Address"></asp:BoundField>
                                                        <%--<asp:BoundField DataField="PINCODE" HeaderText="Pin Code"></asp:BoundField>--%>
                                                        <%--<asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile Number"></asp:BoundField>--%>
                                                        <%--<asp:BoundField DataField="WEIGHTAGE" HeaderText="Match Score %"></asp:BoundField>--%>
                                                    </Columns>
                                                    <%-- <HeaderStyle CssClass="form-label small" />
                                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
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
                                            </ContentTemplate>
                                            <Triggers>
                                                <%--<asp:AsyncPostBackTrigger ControlID="Btnsearch" />--%>
                                                <asp:AsyncPostBackTrigger ControlID="Grd_ISAPendingEnrollment" />
                                                <asp:AsyncPostBackTrigger ControlID="Grd_RejectedEnrollment" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                                                                                                                                                   <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender9" runat="server" TargetControlID="Upl_ISAEnrollment">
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

            </div>


        </ContentTemplate>
        <Triggers>
            <%--<asp:AsyncPostBackTrigger ControlID="Btnsearch" />--%>
            <asp:AsyncPostBackTrigger ControlID="Btn_ApproveMember" />
            <asp:AsyncPostBackTrigger ControlID="Btn_CloseMember" />
        </Triggers>
    </asp:UpdatePanel>

           <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender5" runat="server" TargetControlID="Upl_MemberDetails">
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
    <div class="col-sm-6 text-align-right">

        <%--<asp:Button ID="Btn_AddMemberPopup1" runat="server" Text="Add Member"  CssClass="btn btn-primary btn-sm" style="display:none"/>--%>
        <asp:Label ID="Lbl_AddMemberPopup" runat="server" />
        <asp:Button ID="Btn_AddMemberPopup" runat="server" Text="Add Member" CssClass="btn btn-primary btn-sm" Visible="false" />
    </div>

    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel ID="pnlMemberPopup" runat="server" CssClass="modelpopup w40p" HorizontalAlign="Left" Style="display: none; text-align: left; height: auto; width: 80%; position: absolute; top: 10%; left: 50%; transform: translate(0%, -10%); z-index: 100001; border: none;">
                <div id="Div_MemberDtls_PopUp" runat="server" visible="true" class="container-fluid">
                    <div class="card-header" style="text-align: center;">
                        <a>Basic Details</a>
                    </div>
                    <div class="card-body">
                        <asp:HiddenField ID="Hdn_Member_Seq_ID" runat="server" />
                        <asp:HiddenField ID="Hdn_Member_Reg_No" runat="server" />
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="Txt_FamilyID" class="form-label small">Enrollment Id</label>
                                <asp:TextBox ID="Txt_EnrollmentID" runat="server" CssClass="form-control small" onkeypress="return NumValidate(event);" onkeyup="showMe(this,event)" MaxLength="30"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_MemberID" class="form-label small">Member Ref ID</label>
                                <asp:TextBox ID="Txt_MemberID" runat="server" CssClass="form-control small" MaxLength="15"></asp:TextBox>
                            </div>
                            <%--<div class="col-sm-3">
                                <label for="Txt_FamilyID" class="form-label small">Family ID</label>
                                <asp:TextBox ID="Txt_FamilyID" runat="server" CssClass="form-control small" onkeypress="return NumValidate(event);" onkeyup="showMe(this,event)" MaxLength="30"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_MemberID" class="form-label small">Reference ID</label>
                                <asp:TextBox ID="Txt_MemberID" runat="server" CssClass="form-control small" MaxLength="15"></asp:TextBox>
                            </div>--%>
                            <div class="col-sm-3">
                                <label for="Txt_MemberName_Add" class="form-label small">Name</label>
                                <asp:TextBox ID="Txt_MemberName_Add" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Ddl_Gender" class="form-label small">Gender</label>
                                <asp:DropDownList ID="Ddl_Gender" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="Txt_FatherSpouse" class="form-label small">Father/Spouse Name</label>
                                <asp:TextBox ID="Txt_FatherSpouse" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_MotherName" class="form-label small">Mother Name</label>
                                <asp:TextBox ID="Txt_MotherName" runat="server" MaxLength="50" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Ddl_Relation" class="form-label small">Relation</label>
                                <asp:DropDownList ID="Ddl_Relation" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_DOB" class="form-label small">DOB</label>
                                <div class="input-group-row">
                                    <asp:TextBox ID="Txt_DOB" runat="server" MaxLength="15" Width="98%" CssClass="form-control small" onpaste="JavaScript:return false;"></asp:TextBox>
                                    <a id="anchor3x" onclick="cal1x.select(document.getElementById('<%=Txt_DOB.ClientID%>'),'anchor3x','dd/MM/yyyy');positionTestDiv(); return false;">
                                        <img alt="" src="../images/calendar.jpg" /></a>
                                </div>
                                <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; z-index: 9999;" ondeactivate='date1()'></div>
                            </div>
                        </div>
                        <div class="row">

                            <div class="col-sm-3">
                                <label for="Ddl_RationCardType" class="form-label small">Ration Card Type</label>
                                <asp:DropDownList ID="Ddl_RationCardType" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_RationCardNumber" class="form-label small">Ration Card Number</label>
                                <asp:TextBox ID="Txt_RationCardNumber" runat="server" MaxLength="15" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_AadhaarNumber_Add" class="form-label small">Aadhaar Number</label>
                                <asp:TextBox ID="Txt_AadhaarNumber_Add" runat="server" onkeypress="return NumValidate(event);" MaxLength="12" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_MobileNumber" class="form-label small">Mobile Number</label>
                                <asp:TextBox ID="Txt_MobileNumber" runat="server" onkeypress="return NumValidate(event);" MaxLength="10" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3" style="display: none;">
                                <%--<label for="Ddl_SourceType" class="form-label small">Source Type</label>
                                            <asp:DropDownList ID="Ddl_SourceType" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>--%>
                            </div>
                            <div class="col-sm-3" style="display: none;">
                                <label for="lblRelationwithPolicy" class="form-label small">Age</label>
                                <asp:TextBox ID="Txt_Age" runat="server" MaxLength="3" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-sm-3" id="TR_DistVillage" runat="server">
                                <label for="DdlDistrict" id="LblDistrict" runat="server" class="form-label small">District</label>
                                <asp:DropDownList ID="DdlDistrict" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                                <asp:Label ID="LblDistrict_V" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3" id="Div5" runat="server">
                                <label for="DdlSubDistrict" id="Label1" runat="server" class="form-label small">Sub District</label>
                                <asp:DropDownList ID="DdlSubDistrict" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                                <asp:Label ID="Label3" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3" runat="server" id="Div_Block">
                                <label for="lblAddressTamil" class="form-label small">Block</label>
                                <asp:UpdatePanel ID="Upl_Block" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="DdlBlock" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel6">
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
                            <div class="col-sm-3" runat="server" id="lblVillage">
                                <label for="lblAddressTamil" class="form-label small">Village</label>
                                <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlVillage" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel6">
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
                        <div class="row">
                            <div class="col-sm-9">
                                <label for="TxtAddress" class="form-label small">Address</label>
                                <asp:TextBox ID="TxtAddress" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_PINCode" class="form-label small">PIN Code</label>
                                <asp:TextBox ID="Txt_PINCode" runat="server" onkeypress="return NumValidate(event);" MaxLength="6" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                        </div>
                        <%--<div class="row">
                            
                            <div class="col-sm-3">
                                <label for="Txt_MemberName_Add" class="form-label small">Name<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="Txt_MemberName_Add" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_FatherSpouse" class="form-label small">Father/Spouse<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="Txt_FatherSpouse" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="Ddl_Gender" class="form-label small">Gender<sup style="color: red;">*</sup></label>
                                <asp:DropDownList ID="Ddl_Gender" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="Ddl_Relation" class="form-label small">Relation<sup style="color: red;">*</sup></label>
                                <asp:DropDownList ID="Ddl_Relation" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_MobileNumber" class="form-label small">Mobile Number<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="Txt_MobileNumber" runat="server" onkeypress="return NumValidate(event);" MaxLength="10" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_AadhaarNumber_Add" class="form-label small">Aadhaar Number</label>
                                <asp:TextBox ID="Txt_AadhaarNumber_Add" runat="server" onkeypress="return NumValidate(event);" MaxLength="12" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3" style="visibility: hidden;">
                                <label for="Ddl_SourceType" class="form-label small">Source Type<sup style="color: red;">*</sup></label>
                                <asp:DropDownList ID="Ddl_SourceType" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="Ddl_RationCardType" class="form-label small">Ration Card Type<sup style="color: red;">*</sup></label>
                                <asp:DropDownList ID="ddl_vRationCardType" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_RationCardNumber" class="form-label small">Ration Card Number<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="Txt_RationCardNumber" runat="server" MaxLength="15" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_MotherName" class="form-label small">Mother Name</label>
                                <asp:TextBox ID="Txt_MotherName" runat="server" MaxLength="50" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="lblMaritalStatus" class="form-label small">DOB<sup style="color: red;">*</sup></label>
                                <div class="input-group-row">
                                    <asp:TextBox ID="Txt_DOB" runat="server" MaxLength="15" Width="98%" CssClass="date_format form-control small" onpaste="JavaScript:return false;"></asp:TextBox>
                                    <a id="anchor3x" onclick="cal1x.select(document.getElementById('<%=Txt_DOB.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;">
                                        <img alt="" src="../images/calendar.jpg" /></a>
                                </div>
                                <div id="testdiv1" style="visibility: hidden; position: initial; background-color: #f8f8ff;" ondeactivate='date1()'></div>
                            </div>
                            <div class="col-sm-9">
                                <label for="TxtAddress" class="form-label small">Address<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="TxtAddress" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3" style="display: none;">
                                <label for="lblRelationwithPolicy" class="form-label small">Age<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="Txt_Age" runat="server" MaxLength="3" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>

                        </div>
                        <div class="row" style="display: none;">
                            <div class="col-sm-6">
                                <label for="TxtAddress_1" class="form-label small">Address 2</label>
                                <asp:TextBox ID="TxtAddress_1" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-6">
                                <label for="TxtAddress_2" class="form-label small">Address 3</label>
                                <asp:TextBox ID="TxtAddress_2" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3" id="TR_DistVillage" runat="server">
                                <label for="LblDistrict" id="LblDistrict" runat="server" class="form-label small">District<sup style="color: red;">*</sup></label>
                                <asp:DropDownList ID="ddl_vdistrict" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                                <asp:Label ID="LblDistrict_V" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3" runat="server" id="Div_Block">
                                <label for="lblAddressTamil" class="form-label small">Block<sup style="color: red;">*</sup></label>
                                <asp:UpdatePanel ID="Upl_Block" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddl_vBlock" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddl_vdistrict" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel6">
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
                            <div class="col-sm-3" runat="server" id="lblVillage">
                                <label for="lblAddressTamil" class="form-label small">LGD Village<sup style="color: red;">*</sup></label>
                                <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddl_vvillage" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>                                        
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender4" runat="server" TargetControlID="UpdatePanel6">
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
                    <div class="col-sm-3">
                        <label for="Txt_PINCode1" class="form-label small">PIN Code<sup style="color: red;">*</sup></label>
                        <asp:TextBox ID="Txt_PINCode1" runat="server" onkeypress="return NumValidate(event);" MaxLength="6" Width="98%" CssClass="form-control small"></asp:TextBox>
                    </div>
                </div>
                        --%>

                        <div id="Div_Attachment_PopUp" runat="server" visible="false" class="container-fluid p5px">
                            <div class="card-header">
                                <a>Attachment Detail</a>
                            </div>
                            <div class="card-body">
                                <div class="row" style="overflow-x: auto !important;">
                                    <div class="col-sm-12">
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:UpdatePanel ID="Upl_MemberAttachment" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="custom-grid display" ID="Grd_MemberAttachment" runat="server" Width="100%"
                                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left"
                                                    DataKeyNames="FileName,Filepath" ShowHeader="true" OnRowCommand="GridView_RowCommand"
                                                    Visible="false">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                No
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="CategoryType" HeaderText="Document Type"></asp:BoundField>
                                                        <asp:BoundField DataField="FileName" HeaderText="Document Name"></asp:BoundField>
                                                        <asp:BoundField DataField="FileType" HeaderText="File Type"></asp:BoundField>
                                                        <asp:BoundField DataField="Filepath" HeaderText="FilePath" Visible="false"></asp:BoundField>
                                                        <asp:TemplateField HeaderText="View">
                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="btnView" runat="server" CommandName="Download"
                                                                    ImageUrl="~/images/ICONS/download_009.png"
                                                                    Width="30px" Height="30px"
                                                                    CommandArgument='<%# Container.DataItemIndex %>' ToolTip="Download Attachment" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%--                                                <asp:ButtonField CommandName="Delete" Text="Delete" HeaderText="Delete" ButtonType="Image" ImageUrl="~/images/ICONS/Icon_Delete.png" />--%>
                                                    </Columns>
                                                    <%--<HeaderStyle CssClass="form-label small" />
                                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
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
                                            </ContentTemplate>
                                            <%--<Triggers>
                                                                    <asp:AsyncPostBackTrigger ControlID="Btn_AddMember" />
                                                                    <asp:AsyncPostBackTrigger ControlID="Btn_UpdateMember" />
                                                                    <asp:AsyncPostBackTrigger ControlID="Btn_CloseMemberPopup" />
                                                                </Triggers>--%>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="Div_ApprovalStatus" runat="server" class="row" visible="false">
                            <div class="col-sm-6">
                                <label for="Lbl_ApproverRemarks" class="form-label small">Remarks</label>
                                <asp:Label ID="Lbl_ApproverRemarks" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <%--<div class="col-sm-6" visible="false">
                                <label for="Lbl_ApprovalStatus" class="form-label small">Status</label>
                                <asp:Label ID="Lbl_ApprovalStatus" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>--%>
                        </div>
                        <div class="row">
                            <div class="col-sm-12 text-align-center">
                                <asp:Label ID="Lbl_AddMemberPopup1" runat="server" />
                                <asp:Button ID="Btn_CloseMemberPopup" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" />
                            </div>
                        </div>
                    </div>
                </div>
                <ajaxToolkit:ModalPopupExtender ID="MemberBasicDetailsPopExtender"
                    runat="server"
                    TargetControlID="Lbl_AddMemberPopup1"
                    PopupControlID="pnlMemberPopup"
                    BackgroundCssClass="modalBackground" CancelControlID="Btn_CloseMemberPopup" RepositionMode="None" Y="100" />



            </asp:Panel>
        </ContentTemplate>
              
        <Triggers>

            <%--    <asp:AsyncPostBackTrigger ControlID="Btn_CloseMemberPopup" />--%>
            <asp:AsyncPostBackTrigger ControlID="Grd_MemberAttachment" />



        </Triggers>
    </asp:UpdatePanel>
                   <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender4" runat="server" TargetControlID="UpdatePanel2">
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
              <asp:Panel ID="pnlPopup" runat="server" CssClass="custom-loader" Style="display: none;">
    <div class="modal-fullscreen">
        <div class="d-flex justify-content-center align-items-center vh-100">
            <div class="container-wrapper">
                <div class="body text-center">
                    <span style="color: white;">Loading...</span>
                    <br />
                    <img src="../imagesNew/ajax2.gif" height="25" width="25" alt="Loading" />
                </div>
            </div>
        </div>
    </div>
</asp:Panel>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <%-- <br />
    <br />
    <br />
    <br />--%>
</asp:Content>
