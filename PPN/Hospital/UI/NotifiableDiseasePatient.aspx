<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NotifiableDiseasePatient.aspx.cs"
    MasterPageFile="~/PPN/MasterPages/TMS/TMS_Master.master" EnableEventValidation="false"
    Inherits="PPN_Hospital_UI_NotifiableDiseasePatient" Title="MSHCS" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="inbox" runat="server">
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <link rel="stylesheet" href="../../../js/jquery-ui.css" />

    <script type="text/javascript" src="../../../jquery-1.2.6.js"></script>
    <script type="text/javascript" language="javascript" src="../../../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
    <script src="../../../js/jquery-1.12.4.js"></script>
    <script src="../../../js/jquery-ui.js"></script>
    <script type="text/javascript" language="javascript">
        $(function () {
            $(".date_format").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                yearRange: "-100:+0"
            }).attr('readonly', 'readonly');
        });
    </script>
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
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = 'none';
        }
        function onLoading() {
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlLoad, x, y);
        }
        function onLoaded() {
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = 'none';
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>
    <script language="javascript" type="text/javascript">
        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }
    </script>
    <script language="javascript" type="text/javascript">

        function SetMasterContextKey() {
            a = document.getElementById('<%=hidTpaCode.ClientID %>').value;
            if ($find('ACBVillage')) {
                $find('ACBVillage').set_contextKey(a);
            }
            if ($find('ACBTaluk')) {
                $find('ACBTaluk').set_contextKey(a);
            }
            if ($find('ACBDistrict')) {
                $find('ACBDistrict').set_contextKey(a);
            }
            if ($find('ACBInsurComp')) {
                $find('ACBInsurComp').set_contextKey('test');
            }
        }
        function VillageAutoSelected(source, eventArgs) {
            var txtid = source.get_element().id;
            var villagename = eventArgs.get_value();
            if (villagename.length > 3) {
                document.getElementById(txtid).value = villagename;
            }
            else {
                document.getElementById(txtid).value = villagename;
            }
        }

        function TalukAutoSelected(source, eventArgs) {
            var txtid = source.get_element().id;
            var talukname = eventArgs.get_value();
            if (talukname.length > 3) {
                document.getElementById(txtid).value = talukname;
            }
            else {
                document.getElementById(txtid).value = talukname;
            }
        }

        function DistrictAutoSelected(source, eventArgs) {
            var txtid = source.get_element().id;
            var districtname = eventArgs.get_value();
            if (districtname.length > 3) {
                document.getElementById(txtid).value = districtname;
            }
            else {
                document.getElementById(txtid).value = districtname;
            }
        }
        function HospcodeSelected(source, eventArgs) {
            var hospcode = eventArgs.get_value();
            if (hospcode.length > 3) {
                document.getElementById("HidHospcode").value = hospcode;
            }
        }

        function ClearHospcode() {
            var a = document.getElementById('<%=hidTpaCode.ClientID %>').value;
            if ($find('ACBHosp')) {
                $find('ACBHosp').set_contextKey(a);
            }
            document.getElementById("HidHospcode").value = "";
        }



        function Getdateofbirth() {
            var age = "";
            var ageIn = "";
            var dt = document.getElementById('<%=txtDateOfBirth.ClientID %>');

            if (dt.value.length > 9 && isDate1(dt.value) == true) {
                var now = new Date();
                now.setDate(now.getDate() + 1);
                var date2 = now.format("dd/MM/yyyy");
                var date1 = document.getElementById('<%=txtDateOfBirth.ClientID%>').value;
                if (compareDate(date1, date2)) {
                    var array1 = date1.split("/");
                    var array2 = date2.split("/");
                    var month1 = array1[1];
                    var day1 = array1[0];
                    var year1 = array1[2];
                    var month2 = array2[1];
                    var day2 = array2[0];
                    var year2 = array2[2];
                    var from = new Date(parseInt(year1, 10), parseInt(month1, 10), parseInt(day1, 10));
                    var to = new Date(parseInt(year2, 10), parseInt(month2, 10), parseInt(day2, 10));
                    var difference = to.getTime() - from.getTime();
                    var daysDifference = Math.floor(difference / 1000 / 60 / 60 / 24);
                    var days = Math.floor(daysDifference / 365.25);
                    if (daysDifference >= 365) {
                        if (daysDifference == 365) {
                            age = 1;
                        }
                        else {
                            age = Math.floor(daysDifference / 365.25);
                        }
                        ageIn = "01";
                    }
                    if (daysDifference < 365 && daysDifference > 90) {
                        age = Math.floor(daysDifference / 30);
                        if (age > 11) {
                            age = 11;
                        }
                        ageIn = "02";
                    }
                    if (daysDifference < 90) {
                        age = daysDifference;
                        ageIn = "03";
                    }
                    document.getElementById('<%=txtage.ClientID%>').value = age;
                    document.getElementById('<%=DDlage.ClientID %>').value = ageIn;
                }
                else {
                    alert("DoB Should Be Less than or equal to To day Date !!");
                    document.getElementById("<%=txtDateOfBirth.ClientID%>").value = "";
                    document.getElementById("<%=txtDateOfBirth.ClientID%>").focus();
                    return false;
                }
            }
            else {
                dt.focus();
                return false;
            }
        }


        function FormFieldValidate() {


            if (document.getElementById('<%=ddlDisease.ClientID%>').value == "0") {
                alert('Please Select Disease !!');
                document.getElementById("<%=ddlDisease.ClientID%>").focus();
                return false;
            }

            if (document.getElementById('<%=txtPatientName.ClientID%>').value.length < 1) {
                alert('Please Enter Patient Name !!');
                document.getElementById("<%=txtPatientName.ClientID%>").focus();
                return false;
            }


            if (document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length < 10 && document.getElementById('<%=txtage.ClientID %>').value.length < 1) {
                alert("Please Enter Date Of Birth(DD/MM/YYYY) Or Age(in number)!!");
                document.getElementById('<%=txtDateOfBirth.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtDateOfBirth.ClientID %>').value) == false) {
                dt.focus();
                return false;
            }
            if (isNaN(parseInt(document.getElementById('<%=txtage.ClientID%>').value)) && document.getElementById('<%=txtage.ClientID %>').value.length > 0) {
                alert("Please Enter Age in Numbers !!");
                document.getElementById("<%=txtage.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=txtage.ClientID %>').value.length > 0) {
                if (document.getElementById('<%=DDlage.ClientID %>').value == "0") {
                    alert("Please Select Age !!");
                    document.getElementById("<%=DDlage.ClientID%>").focus();
                    return false;
                }
            }

            if (document.getElementById('<%=ddlGender.ClientID%>').value == "0") {
                alert('Please Select Gender !!');
                document.getElementById("<%=ddlGender.ClientID%>").focus();
                return false;
            }


            if (document.getElementById('<%=txtMobileNo.ClientID %>').value.length > 0 && document.getElementById('<%=txtMobileNo.ClientID %>').value.length != 10) {
                alert("Please Enter MobileNo (10 digit)");
                document.getElementById("<%=txtMobileNo.ClientID%>").focus();
                IsValid = false;
            }

            if (document.getElementById('<%=txtMobileNo.ClientID %>').value.length > 0 && isNaN(parseInt(document.getElementById('<%=txtMobileNo.ClientID%>').value))) {
                alert("Please Enter MobileNo in Numbers");
                document.getElementById("<%=txtMobileNo.ClientID%>").focus();
                IsValid = false;
            }

            if (document.getElementById('<%=txtAddress.ClientID%>').value.length < 1) {
                alert('Please Enter Address !!');
                document.getElementById("<%=txtAddress.ClientID%>").focus();
                return false;
            }

            if (document.getElementById('<%=ddlDistrict.ClientID%>').value == "0") {
                alert('Please Select District !!');
                document.getElementById("<%=ddlDistrict.ClientID%>").focus();
                return false;
            }

            if (document.getElementById('<%=txtClinicalDiagnosis.ClientID%>').value == "0") {
                alert('Please Enter Clinical Diagnosis !!');
                document.getElementById("<%=txtClinicalDiagnosis.ClientID%>").focus();
                return false;
            }

            if (document.getElementById('<%=txtLabInvestigation.ClientID%>').value == "0") {
                alert('Please Enter Lab Investigation !!');
                document.getElementById("<%=txtLabInvestigation.ClientID%>").focus();
                return false;
            }

            if (document.getElementById('<%=txtFinalDiagnosis.ClientID%>').value == "0") {
                alert('Please Enter Final Diagnosis!!');
                document.getElementById("<%=txtFinalDiagnosis.ClientID%>").focus();
                return false;
            }

            var isValid = true;
            if (isValid && document.getElementById('<%=txtPatientName.ClientID%>').value.length > 0) {
                isValid = chkSpecialCharsByCntrl(document.getElementById('<%=txtPatientName.ClientID%>').value, "Name");
            }

            if (isValid && document.getElementById('<%=txtFatherName.ClientID%>').value.length > 0) {
                isValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFatherName.ClientID%>").value, "Father Name");
            }

            if (isValid && document.getElementById('<%=txtAddress.ClientID%>').value.length > 0) {
                isValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAddress.ClientID%>").value, "Address");
            }

            if (isValid && document.getElementById('<%=txtClinicalDiagnosis.ClientID%>').value.length > 0) {
                isValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtClinicalDiagnosis.ClientID%>").value, "Clinical Diagnosis");
            }

            if (isValid && document.getElementById('<%=txtLabInvestigation.ClientID%>').value.length > 0) {
                isValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtLabInvestigation.ClientID%>").value, "Lab Investigation");
            }

            if (isValid && document.getElementById('<%=txtFinalDiagnosis.ClientID%>').value.length > 0) {
                isValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFinalDiagnosis.ClientID%>").value, "Final Diagnosis");
            }

            if (!isValid)
                return false;

            document.getElementById('<%=btnSubmit.ClientID%>').style.visibility = 'hidden';
            setTimeout("document.getElementById('<%=btnSubmit.ClientID%>').style.visibility='visible';", 20000);

            return true;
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
    <div class="form-header" id="myHeader">
        <h6>Notifiable Disease</h6>
    </div>
    <div class="container-fluid" style="min-height: 400px;">
        <div id="accordion1">
            <div class="card">
                <div class="card-header" id="TR_RefNo" runat="server">
                    <a data-bs-toggle="collapse" href="#collapse1">
                        <asp:HyperLink ID="HyperLinkHOME" runat="server" Width="210px" Text="HOME" NavigateUrl="HospitalPreauthInbox.aspx"></asp:HyperLink>
                        <label for="" class="form-label small">Ref ID:</label>
                        <asp:HyperLink ID="HyperLinkRefNo" runat="server" Width="210px"></asp:HyperLink>
                        <asp:Label ID="LblLockedBy" runat="server" Width="48%" ForeColor="red"></asp:Label>
                    </a>
                    <asp:HyperLink ID="HyperLink1" runat="server" Width="210px" Text="HOME" NavigateUrl="CommitteeMeetingInbox.aspx" Visible="false"></asp:HyperLink>
                </div>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Reporting Date</label>
                                <asp:Label ID="lblReportDate" runat="server" CssClass="form-label-value small" />
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Payer</label>
                                <asp:Label ID="lblProvider" runat="server" CssClass="form-label-value small" /><asp:HiddenField ID="hidTpaCode" runat="server" />
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Notifiable Disease</label>
                                <asp:DropDownList ID="ddlDisease" runat="server" CssClass="form-select small" Width="98%"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Hospital</label>
                                <asp:Label ID="lblHospital" runat="server" CssClass="form-label-value small" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="card-header"><a>Notifiable Disease Patient/Member Information</a></div>
                        </div>
                        <div class="row" style="display: none">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">URN No<sup style="color: Red;">*</sup></label>
                                <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox CssClass="form-control small" ID="TxtTPAID" runat="server" Style="width: 85%;" MaxLength="22" AutoPostBack="true" OnTextChanged="TxtTPAID_TextChanged" />
                                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/clicky-hover.gif" ImageAlign="Bottom" OnClick="btnSrchCardNo_Click" />
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="txtFamilyCardNo" />
                                        <asp:AsyncPostBackTrigger ControlID="btnSrchCardNo" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel6">
                                    <Animations>
        <OnUpdating>
        <Parallel duration="0"> 
        <ScriptAction Script="onLoading();" /> 
        </Parallel>
        </OnUpdating>
        <OnUpdated>
        <Parallel duration="0">
        <ScriptAction Script="onLoaded();" /> 
        </Parallel> 
        </OnUpdated>
                                    </Animations>
                                </ajaxToolkit:UpdatePanelAnimationExtender>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Ration Card No./Family Card No.<sup style="color: Red;">*</sup></label>
                            </div>
                            <div class="col-sm-3">
                                <asp:UpdatePanel ID="UpdatePanel7" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox CssClass="form-control small" ID="txtFamilyCardNo" runat="server" Style="width: 85%;" MaxLength="50" AutoPostBack="true" OnTextChanged="txtFamilyCardNo_TextChanged" />
                                        <asp:ImageButton ID="btnSrchCardNo" runat="server" ImageUrl="~/images/clicky-hover.gif" ImageAlign="Bottom" OnClick="btnSrchCardNo_Click1" />
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="TxtTPAID" />
                                        <asp:AsyncPostBackTrigger ControlID="ImageButton1" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="UpdatePanel7">
                                    <Animations>
        <OnUpdating>
        <Parallel duration="0"> 
        <ScriptAction Script="onLoading();" /> 
        </Parallel>
        </OnUpdating>
        <OnUpdated>
        <Parallel duration="0">
        <ScriptAction Script="onLoaded();" /> 
        </Parallel> 
        </OnUpdated>
                                    </Animations>
                                </ajaxToolkit:UpdatePanelAnimationExtender>
                            </div>
                        </div>
                        <div class="row" style="display: none">
                            <div class="col-sm-3">
                                <asp:Label ID="lblDependents" runat="server" Visible="false">Patient Name<sup style="color:Red;">*</sup></asp:Label>
                                <asp:UpdatePanel ID="UpdatePanel8" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlDependents" Style="width: 95%;" runat="server" Font-Names="LT-ET-Ramya" Font-Size="Large" Visible="false" AutoPostBack="true" OnSelectedIndexChanged="ddlDependents_SelectedIndexChanged"></asp:DropDownList>
                                        <asp:Label ID="lblTamilName" runat="server" Font-Names="LT-ET-Ramya" Font-Size="Large" Visible="false"></asp:Label>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="TxtTPAID" />
                                        <asp:AsyncPostBackTrigger ControlID="ImageButton1" />
                                        <asp:AsyncPostBackTrigger ControlID="txtFamilyCardNo" />
                                        <asp:AsyncPostBackTrigger ControlID="btnSrchCardNo" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Aadhar Card No ( <font color="red">Optional </font>)</label>
                                <asp:TextBox CssClass="form-control small" ID="txtAadharCardNo" runat="server" MaxLength="12" Style="width: 98%;" TextMode="Password" ReadOnly="true" onfocus="this.removeAttribute('readonly');"></asp:TextBox>
                            </div>
                            <div class="col-sm-6"></div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:UpdatePanel ID="UpdatePanel4" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <div class="row" style="display: none">
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Relationship with Family Head</label>
                                                <asp:DropDownList ID="ddlRelationWithHead" runat="server" Width="95%" />
                                            </div>
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Member Caste/Category<sup style="color: Red;">*</sup></label>
                                                <asp:DropDownList ID="ddlmastercast" runat="server"></asp:DropDownList>
                                            </div>
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Marital Status</label>
                                                <asp:DropDownList ID="ddlMaritalStatus" runat="server"></asp:DropDownList>
                                            </div>
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">If Patient Has Child</label>
                                                <asp:DropDownList ID="ddlIsChild" runat="server" Width="59px">
                                                    <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Patient Name<sup style="color: Red;">*</sup></label>
                                                <asp:TextBox CssClass="form-control small" ID="txtPatientName" Style="width: 95%;" runat="server" MaxLength="100" />
                                            </div>
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Patient Father Name</label>
                                                <asp:TextBox CssClass="form-control small" ID="txtFatherName" Style="width: 95%;" runat="server" MaxLength="100" />
                                            </div>
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Date of Birth<sup style="color: Red;">*</sup> or</label>
                                                <asp:TextBox CssClass="date_format form-control small" ID="txtDateOfBirth" runat="server" />
                                            </div>
                                            <div class="col-sm-2">
                                                <label for="" class="form-label small">Age<sup style="color: Red;">*</sup></label>
                                                <div class="input-group-row">
                                                    <input id="txtage" type="text" runat="server" maxlength="2" class="form-control small" />
                                                    <asp:DropDownList ID="DDlage" runat="server" class="form-select small">
                                                        <asp:ListItem Value="0">Select</asp:ListItem>
                                                        <asp:ListItem Value="01">Years</asp:ListItem>
                                                        <asp:ListItem Value="02">Months</asp:ListItem>
                                                        <asp:ListItem Value="03">Days</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-sm-1">
                                                <label for="" class="form-label small">Gender <sup style="color: Red;">*</sup></label>
                                                <asp:DropDownList ID="ddlGender" runat="server" class="form-select small">
                                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                                    <asp:ListItem Value="M">Male</asp:ListItem>
                                                    <asp:ListItem Value="F">Female</asp:ListItem>
                                                    <asp:ListItem Value="T">Transgender</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Mobile No.</label>
                                                <input id="txtMobileNo" type="text" runat="server" class="form-control small" style="width: 98%;" maxlength="10" />
                                            </div>
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">E-Mail</label>
                                                <input id="txtMail" runat="server" type="text" class="form-control small" style="width: 98%;" maxlength="100" />
                                            </div>
                                            <div class="col-sm-6">
                                                <asp:Label ID="lblAddress" runat="server">Address<sup style="color:Red;">*</sup></asp:Label>
                                                <textarea id="txtAddress" runat="server" class="form-control small" rows="2" cols="2"></textarea>
                                            </div>
                                            <div class="col-sm-6">
                                                <asp:Label ID="lblAddressLocal" runat="server" CssClass="contentField" Visible="false">Address(Local)</asp:Label>
                                                <textarea id="txtAddressLocal" runat="server" class="form-control small" rows="2" cols="2" style="width: 98%;" visible="false"></textarea>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlDependents" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender5" runat="server" TargetControlID="UpdatePanel4">
                                    <Animations>
        <OnUpdating>
        <Parallel duration="0"> 
        <ScriptAction Script="onLoading();" /> 
        </Parallel>
        </OnUpdating>
        <OnUpdated>
        <Parallel duration="0">
        <ScriptAction Script="onLoaded();" /> 
        </Parallel> 
        </OnUpdated>
                                    </Animations>
                                </ajaxToolkit:UpdatePanelAnimationExtender>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <div class="row" style="display: none">
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Enrolled Type</label>
                                                <input id="txtEnrolmentTypeDesc" type="text" runat="server" class="form-control small" maxlength="100" readonly="readonly" style="width: 98%" disabled="disabled" />
                                                <input id="hidEnrolmentType" type="hidden" runat="server" value="0" />
                                            </div>
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Family Head Name</label>
                                                <input id="txtFamilyHeadName" class="form-control small" style="width: 98%;" type="text" runat="server" maxlength="100" />
                                            </div>
                                        </div>
                                        <div class="row" id="TR_Village_lable" runat="server" visible="false">
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Patient Village</label>
                                                <asp:TextBox CssClass="form-control small" ID="TxtVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                                                <ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtVillage" OnClientItemSelected="VillageAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server" TargetControlID="TxtVillage" WatermarkText="Enter Village Name" WatermarkCssClass="form-control" />
                                                <asp:Label ID="lblVillageLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                                            </div>
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Patient City/Taluk</label>
                                                <asp:TextBox CssClass="form-control small" ID="TxtCityTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox>
                                                <ajaxToolkit:AutoCompleteExtender ID="ACBTaluk" BehaviorID="ACBTaluk" UseContextKey="true" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="TxtCityTB" OnClientItemSelected="TalukAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="TxtCityTB" WatermarkText="Enter Taluk Name" WatermarkCssClass="form-control" />
                                                <asp:Label ID="lblTalukLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                                            </div>
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Patient District<sup style="color: Red;">*</sup></label>
                                                <%--<asp:TextBox CssClass="form-control small" ID="TxtDistrict" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                <ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server" UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtDistrict" OnClientItemSelected ="DistrictAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server" TargetControlID="TxtDistrict" WatermarkText="Enter Patient District" WatermarkCssClass="watermarked" />--%>
                                                <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select small"></asp:DropDownList>
                                                <asp:Label ID="lblDistrictLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                                            </div>
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Postal Code<sup style="color: Red;">*</sup></label>
                                                <asp:TextBox CssClass="form-control small" ID="TxtPostalCodeTB" runat="server" Width="98%" MaxLength="6"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">State</label>
                                                <asp:TextBox CssClass="form-control small" ID="TxtState" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                                            </div>
                                            <div class="col-sm-3">
                                                <label for="" class="form-label small">Country</label>
                                                <asp:TextBox CssClass="form-control small" ID="TxtCountryTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="TxtTPAID" />
                                        <asp:AsyncPostBackTrigger ControlID="ImageButton1" />
                                        <asp:AsyncPostBackTrigger ControlID="txtFamilyCardNo" />
                                        <asp:AsyncPostBackTrigger ControlID="btnSrchCardNo" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12" id="TR_card" runat="server" colspan="4" style="width: 100%">
                                <div class="row" style="display: none">
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label1" runat="server">Card Type<sup style="color:Red;">*</sup></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="ddlFamilyCardType" runat="server" Width="98%"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3" id="Td1" style="width: 25%" runat="server">
                                        <asp:Label ID="lblFamilyType" runat="server">Family Type</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="ddlFamilyType" runat="server" Width="98%"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="card-header"><a>Provisional diagnosis<sup style="color: Red;">*</sup></a></div>
                        </div>
                        <div class="row">
                            <div class="col-sm-6">
                                <label for="" class="form-label small">Clinical diagnosis<sup style="color: Red;">*</sup></label>
                                <asp:TextBox CssClass="form-control small" ID="txtClinicalDiagnosis" runat="server" Width="98%" MaxLength="500"></asp:TextBox>
                            </div>
                            <div class="col-sm-6">
                                <label for="" class="form-label small">Lab investigations<sup style="color: Red;">*</sup></label>
                                <asp:TextBox CssClass="form-control small" ID="txtLabInvestigation" runat="server" Width="98%" MaxLength="500"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="card-header"><a>Final diagnosis<sup style="color: Red;">*</sup></a></div>
                        </div>
                        <div class="row">
                            <div class="col-sm-6">
                                <label for="" class="form-label small">Final diagnosis<sup style="color: Red;">*</sup></label>
                                <asp:TextBox CssClass="form-control small" ID="txtFinalDiagnosis" runat="server" Width="98%" MaxLength="500"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="card-header"><a>Discharge Information</a></div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">D.O.A</label>
                                <asp:TextBox CssClass="date_format form-control small" ID="txtDOA" runat="server" Width="98%" MaxLength="10"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">D.O.D</label>
                                <asp:TextBox CssClass="date_format form-control small" ID="txtDOD" runat="server" Width="98%" MaxLength="10"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Condition at Discharge</label>
                                <asp:DropDownList ID="ddlConditionAtDischarge" runat="server" CssClass="form-select small" Width="98%"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3"></div>
                        </div>
                        <table class="gridView">
                            <tr style="display: none">
                                <td colspan="2" class="card-hsader"><a>Upload Files/Reports/ID/Scanned details &nbsp;<asp:Label ID="lblupl_1" runat="server"></asp:Label></a></td>
                                <td colspan="2" class="card-hsader"><a>Remarks</a></td>
                            </tr>
                            <tr style="display: none">
                                <td colspan="2">
                                    <asp:FileUpload ID="fupUploadFiles1" runat="server" /><asp:LinkButton ID="LBFile1" runat="server"></asp:LinkButton></td>
                                <td colspan="2">
                                    <asp:TextBox CssClass="form-control small" ID="txtUploadFilesRemarks1" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                            </tr>
                            <tr style="display: none">
                                <td colspan="2">
                                    <asp:FileUpload ID="fupUploadFiles2" runat="server" />
                                    <asp:LinkButton ID="LBFile2" runat="server"></asp:LinkButton></td>
                                <td colspan="2">
                                    <asp:TextBox CssClass="form-control small" ID="txtUploadFilesRemarks2" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                            </tr>
                            <tr style="display: none">
                                <td colspan="2">
                                    <asp:FileUpload ID="fupUploadFiles3" runat="server" />
                                    <asp:LinkButton ID="LBFile3" runat="server"></asp:LinkButton></td>
                                <td colspan="2">
                                    <asp:TextBox CssClass="form-control small" ID="txtUploadFilesRemarks3" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                            </tr>
                            <tr style="display: none">
                                <td colspan="2">
                                    <asp:FileUpload ID="fupUploadFiles4" runat="server" />
                                    <asp:LinkButton ID="LBFile4" runat="server"></asp:LinkButton></td>
                                <td colspan="2">
                                    <asp:TextBox CssClass="form-control small" ID="txtUploadFilesRemarks4" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                            </tr>
                            <tr style="display: none">
                                <td colspan="2">
                                    <asp:FileUpload ID="fupUploadFiles5" runat="server" />
                                    <asp:LinkButton ID="LBFile5" runat="server"></asp:LinkButton></td>
                                <td colspan="2">
                                    <asp:TextBox CssClass="form-control small" ID="txtUploadFilesRemarks5" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                            </tr>

                            <tr style="display: none">
                                <td class="contentbold">Remarks</td>
                                <td colspan="3">
                                    <asp:TextBox CssClass="form-control small" ID="txtRemarks" runat="server" Width="98%" MaxLength="500" TextMode="MultiLine"></asp:TextBox></td>
                            </tr>
                        </table>
                        <div class="row">
                            <div class="col-sm-12 text-align-center">
                                <asp:HiddenField ID="hdnCardNo" runat="server" />
                                <asp:HiddenField ID="HidTpaid" runat="server" />
                                <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary btn-sm" Width="120px" OnClick="BtnSaveYes_Click" />
                                <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-primary btn-sm" Width="120px" OnClick="BtnBack_Click" />
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-sm-12">
                                <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:HiddenField ID="hidRefno" runat="server" />
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnSubmit" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel5">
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
                            <div class="col-sm-12">
                                <asp:GridView CssClass="gridView" ID="GVPatient" runat="server" Width="100%" OnRowDataBound="GVPatient_RowDataBound"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="REFNO">
                                    <Columns>
                                        <asp:HyperLinkField DataTextField="PATIENT_NAME" DataNavigateUrlFields="historyid,refno" HeaderText="Patient Name"
                                            DataNavigateUrlFormatString="NotifiableDiseasePatient.aspx?refno={1}&amp;historyid={0}" />
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Notifiable Disease"></asp:BoundField>
                                        <asp:BoundField DataField="SUBMITTED_BY" HeaderText="Submitted By"></asp:BoundField>
                                        <asp:BoundField DataField="SUBMITTED_DATE1" HeaderText="Submitted Date"></asp:BoundField>
                                        <asp:HyperLinkField Text="Edit" DataNavigateUrlFields="refno" HeaderText="Edit" Visible="false"
                                            DataNavigateUrlFormatString="NotifiableDiseasePatient.aspx?refno={0}" />
                                    </Columns>
                                    <HeaderStyle CssClass="form-label small" />
                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                </asp:GridView>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
        <div class="container">
            <div class="header">Saving...</div>
            <div class="body">
                <img src="../imagesNew/activity.gif" alt="" />
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlLoad" runat="server" CssClass="progress" Style="display: none;">
        <div class="container">
            <div class="header">Loading...</div>
            <div class="body">
                <img src="../imagesNew/activity.gif" alt="" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
