<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProfilehCon.aspx.cs" Inherits="hConnect_ProfilehCon" ValidateRequest="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="ProfilehCon.aspx.cs" Inherits="hConnect_ProfilehCon" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>hConnect: My Profile </title>
    <%--    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link rel="stylesheet" type="text/css" href="ajaxtabs/tabcontent.css" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="ajaxtabs/tabcontent.js"></script>
    <script language="javascript" type="text/javascript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script language="javascript" type="text/javascript">
        document.write(getCalendarStyles());
    </script>

    <script language="javascript" type="text/javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.showNavigationDropdowns();
        //Added by Vigneshvel On 30-08-2024 {Hide calendar controls, if date not selected}
        document.addEventListener('click', function (event) {
            var clickedElement = event.target;
            var id = clickedElement.id;
            if (!id) {
                var parentWithId = clickedElement.closest('[id]');
                if (parentWithId) {
                    id = parentWithId.id;
                }
            }
            if (id == 'testdiv1' || id == 'anchor1x' || id == 'IMG1')
                document.getElementById('testdiv1').style.display = 'block';
            else
                document.getElementById('testdiv1').style.display = 'none';
        });
    </script>
    <script language="javascript" type="text/javascript">

        function ValidateFileExt() {

            var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
            var control = new Array("<%=FileUpload1.ClientID%>");
            var flag = true;
            // added by karthi 28/04/2014
            var upload_size = '<%=ViewState["upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);

            for (i = 0; i < 1; i++) {
                if (document.getElementById(control[i])) {
                    if (document.getElementById(control[i]).value.length > 3) {
                        if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                            flag = false;
                            break;
                        }
                        // added by karthi 28/04/2014 
                        if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                            //alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed ... ');
                            alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                            return false;
                        }
                        var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                        if (parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                            alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload');
                            return false;
                        }
                    }
                }
            }
            if (!flag) {
                alert("Only PDF,JPEG and JPG File Format is Allowed");
                return false;
            }
        }



        function ValidtionPersonal() {
            var IsValid = true;
            if (document.getElementById('<%=TextFirstname.ClientID%>').value.length < 3) {
                alert("Please Enter First Name");
                document.getElementById('<%=TextFirstname.ClientID%>').focus();
                IsValid = false;
            }

            var dt = document.getElementById('<%=txtFromDate.ClientID%>').value;
            if (dt.length < 3) {
                alert("Please Select Your Date of Birth");
                document.getElementById('<%=txtFromDate.ClientID%>').focus();
                IsValid = false;
            }

            if (dt.length > 0) {
                if (isDate1(dt) == false) {
                    document.getElementById('<%=txtFromDate.ClientID%>').focus();
                    IsValid = false;
                }
            }

            if (IsValid && document.getElementById('<%=TextFirstname.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextFirstname.ClientID%>").value, "First Name");
            }
            if (IsValid && document.getElementById('<%=TextSecondName.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextSecondName.ClientID%>").value, "Second Name");
            }
            if (IsValid && document.getElementById('<%=TextAddress.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextAddress.ClientID%>").value, "Address");
            }
            if (IsValid && document.getElementById('<%=TextCity.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextCity.ClientID%>").value, "City");
            }
            if (IsValid && document.getElementById('<%=TextState.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextState.ClientID%>").value, "State");
            }
            if (document.getElementById('<%=TextPincode.ClientID %>').value.length > 0 && document.getElementById('<%=TextPincode.ClientID %>').value.length != 6) {
                alert("Please Enter Postal Code(6 digit)");
                document.getElementById('<%=TextPincode.ClientID %>').focus();
                IsValid = false;
            }
            if (document.getElementById('<%=TextPincode.ClientID %>').value.length == 6 && isNaN(parseInt(document.getElementById('<%=TextPincode.ClientID%>').value))) {
                alert("Please Enter Postal Code in Numbers");
                document.getElementById("<%=TextPincode.ClientID%>").focus();
                IsValid = false;
            }
            if (document.getElementById('<%=TextEmail.ClientID%>').value.length < 5) {
                alert("Please Enter a Valid Email !! ");
                document.getElementById("<%=TextEmail.ClientID%>").focus();
                return false;
            }
            IsValid = echeck(document.getElementById('<%=TextEmail.ClientID%>').value);


            if (document.getElementById('<%=TextMobile.ClientID %>').value.length > 0 && document.getElementById('<%=TextMobile.ClientID %>').value.length != 10) {
                alert("Please Enter Mobile No (10 digit)");
                document.getElementById('<%=TextMobile.ClientID %>').focus();
                IsValid = false;
            }
            if (document.getElementById('<%=TextMobile.ClientID %>').value.length == 10 && isNaN(parseInt(document.getElementById('<%=TextMobile.ClientID%>').value))) {
                alert("Please Enter Mobile No in Numbers");
                document.getElementById("<%=TextMobile.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TextEduCollege.ClientID%>').value.length > 0) {
                if (document.getElementById('<%=DDLEducation.ClientID %>').value == "0") {
                    alert("Please Select the Education");
                    document.getElementById('<%=DDLEducation.ClientID %>').focus();
                    return false;
                }
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextEduCollege.ClientID%>").value, "Education College");
            }
            if (IsValid && document.getElementById('<%=TextEduCollege.ClientID%>').value.length > 0) {
                if (document.getElementById('<%=DDLEducation.ClientID %>').value == "0") {
                    alert("Please Select the Education");
                    document.getElementById('<%=DDLEducation.ClientID %>').focus();
                    return false;
                }
            }

            if (IsValid && document.getElementById('<%=TextHEduCollege.ClientID%>').value.length > 0) {
                if (document.getElementById('<%=DDLHigherEducation.ClientID %>').value == "Select") {
                    alert("Please Select the Higher Education");
                    document.getElementById('<%=DDLHigherEducation.ClientID %>').focus();
                    return false;
                }
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextHEduCollege.ClientID%>").value, "Higher Education College");
            }
            if (IsValid && document.getElementById('<%=TextHEduCollege.ClientID%>').value.length > 0) {
                if (document.getElementById('<%=DDLHigherEducation.ClientID %>').value == "Select") {
                    alert("Please Select the Higher Education");
                    document.getElementById('<%=DDLHigherEducation.ClientID %>').focus();
                    return false;
                }
            }

            return IsValid;

        }


        function ValidtionHealth() {
            var IsValid = true;
            if (IsValid && document.getElementById('<%=TextMedicalHistory.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextMedicalHistory.ClientID%>").value, "Personal Medical History");
            }
            if (IsValid && document.getElementById('<%=TextFamilyMedical.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextFamilyMedical.ClientID%>").value, "Family Medical History");
            }
            if (IsValid && document.getElementById('<%=TextHypertension.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextHypertension.ClientID%>").value, "Hypertension");
            }
            if (IsValid && document.getElementById('<%=TextDiabetic.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextDiabetic.ClientID%>").value, "Diabetic");
            }
            if (IsValid && document.getElementById('<%=TextAsthama.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextAsthama.ClientID%>").value, "Asthama");
            }
            if (IsValid && document.getElementById('<%=TextCardiac.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextCardiac.ClientID%>").value, "Cardiac");
            }
            if (IsValid && document.getElementById('<%=TextAlergies_med.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextAlergies_med.ClientID%>").value, "Allergies (Medication)");
            }
            if (IsValid && document.getElementById('<%=TextAlergies_env.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextAlergies_env.ClientID%>").value, "Allergies (Environment)");
            }
            if (IsValid && document.getElementById('<%=TextAlergies_food.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextAlergies_food.ClientID%>").value, "Allergies (Food)");
            }

            if (IsValid && document.getElementById('<%=Textmed_conditions.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Textmed_conditions.ClientID%>").value, "Medical Conditions");
            }
            if (IsValid && document.getElementById('<%=Textdosage.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Textdosage.ClientID%>").value, "Medication/Dosage");
            }

            return IsValid;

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
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="container-fluid">
            <ul id="searchtab" class="nav nav-tabs small" role="tablist">
                <li class="nav-item"><a class="nav-link small active" data-bs-toggle="tab" href="#searchtab1">Personal</a></li>
                <li class="nav-item"><a class="nav-link small" data-bs-toggle="tab" href="#searchtab2">Health Profile</a></li>
                <li class="nav-item"><a class="nav-link small" data-bs-toggle="tab" href="#searchtab3">Password Settings </a></li>
                <li class="nav-item"><a class="nav-link small" data-bs-toggle="tab" href="#searchtab4">Public Profile </a></li>
            </ul>
            <div class="tab-content">
                <div id="searchtab1" class="container-fluid tab-pane active">
                    <div id="accordion1">
                        <div class="card">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse1">Personal Profile</a>
                            </div>
                            <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TextFirstname" class="form-label small">First Name<sup>*</sup></label>
                                            <asp:TextBox ID="TextFirstname" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TextSecondName" class="form-label small">Second Name</label>
                                            <asp:TextBox ID="TextSecondName" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="userimage" class="form-label small">My Photo</label>
                                            <img alt="" src="" id="userimage" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control small" onchange="return ValidateFileExt();" />
                                            <asp:Button ID="BtnUpload" runat="server" Text="Upload" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFileExt();" OnClick="BtnUpload_Click" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <label for="TextAddress" class="form-label small">Address</label>
                                            <asp:TextBox ID="TextAddress" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TextCity" class="form-label small">City</label>
                                            <asp:TextBox ID="TextCity" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-3">
                                            <label for="" class="form-label small">PinCode</label>
                                            <asp:TextBox ID="TextPincode" runat="server" MaxLength="6" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TextState" class="form-label small">State</label>
                                            <asp:TextBox ID="TextState" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="DDLCountry" class="form-label small">Country</label>
                                            <asp:DropDownList ID="DDLCountry" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="txtFromDate" class="form-label small">Date of Birth<sup>*</sup></label>
                                            <div class="input-group">
                                                <input id="txtFromDate" runat="server" readonly="readonly" enableviewstate="true" maxlength="10" class="form-control small" type="text" />
                                                <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                                    <img src="../images/calendar.jpg" id="IMG1" alt="" /></a>
                                            </div>
                                            <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-top:-90px;"></div>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TextEmail" class="form-label small">Email Id<sup>*</sup></label>
                                            <asp:TextBox ID="TextEmail" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TextPhone" class="form-label small">Land Line Phone No.</label>
                                            <asp:TextBox ID="TextPhone" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TextMobile" class="form-label small">Mobile No.</label>
                                            <asp:TextBox ID="TextMobile" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="DDLEducation" class="form-label small">Education</label>
                                            <asp:DropDownList ID="DDLEducation" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TextEduCollege" class="form-label small">College</label>
                                            <asp:TextBox ID="TextEduCollege" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="DDLHigherEducation" class="form-label small">Higher Education</label>
                                            <asp:DropDownList ID="DDLHigherEducation" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TextHEduCollege" class="form-label small">College</label>
                                            <asp:TextBox ID="TextHEduCollege" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="DDLProfession" class="form-label small">Profession</label>
                                            <asp:DropDownList ID="DDLProfession" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="DDLIndustry" class="form-label small">Industry</label>
                                            <asp:DropDownList ID="DDLIndustry" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="col-sm-12 text-center">
                                            <asp:Button ID="BtnUpdatePersonal" runat="server" Text="Update" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidtionPersonal();" OnClick="BtnUpdatePersonal_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="searchtab2" class="container-fluid tab-pane fade">
                    <div id="accordion2">
                        <div class="card">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse2">Personal Health Profile</a>
                            </div>
                            <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <label for="TextMedicalHistory" class="form-label small">Personal Medical History</label>
                                            <asp:TextBox ID="TextMedicalHistory" runat="server" CssClass="form-control small" Rows="2" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-6">
                                            <label for="TextFamilyMedical" class="form-label small">Family Medical History (Father/Mother/Spouse)</label>
                                            <asp:TextBox ID="TextFamilyMedical" runat="server" CssClass="form-control small" Rows="2" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <label for="TextHypertension" class="form-label small">Hypertension</label>
                                            <asp:TextBox ID="TextHypertension" runat="server" CssClass="form-control small" MaxLength="1000"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-6">
                                            <label for="TextDiabetic" class="form-label small">Diabetic</label>
                                            <asp:TextBox ID="TextDiabetic" runat="server" CssClass="form-control small" MaxLength="1000"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <label for="TextAsthama" class="form-label small">Asthama</label>
                                            <asp:TextBox ID="TextAsthama" runat="server" CssClass="form-control small" MaxLength="1000"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-6">
                                            <label for="TextCardiac" class="form-label small">Cardiac</label>
                                            <asp:TextBox ID="TextCardiac" runat="server" CssClass="form-control small" MaxLength="1000"></asp:TextBox>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <label for="TextAlergies_med" class="form-label small">Allergies (Medication)</label>
                                            <asp:TextBox ID="TextAlergies_med" runat="server" CssClass="form-control small" Rows="2" MaxLength="1000" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-6">
                                            <label for="TextAlergies_env" class="form-label small">Allergies (Environment)</label>
                                            <asp:TextBox ID="TextAlergies_env" runat="server" CssClass="form-control small" MaxLength="1000" Rows="2" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <label for="TextAlergies_food" class="form-label small">Allergies (Food)</label>
                                            <asp:TextBox ID="TextAlergies_food" runat="server" CssClass="form-control small" MaxLength="1000" Rows="2" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-6">
                                            <label for="Textmed_conditions" class="form-label small">Medical Conditions</label>
                                            <asp:TextBox ID="Textmed_conditions" runat="server" CssClass="form-control small" Rows="2" MaxLength="1000" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <label for="Textdosage" class="form-label small">Medication/Dosage</label>
                                            <asp:TextBox ID="Textdosage" runat="server" CssClass="form-control small" Rows="2" MaxLength="1000" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="DDLBloodGroup" class="form-label small">Blood Group</label>
                                            <asp:DropDownList ID="DDLBloodGroup" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3"></div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="col-sm-12 text-center">
                                            <asp:Button ID="BtnUpdateHealth" runat="server" Text="Update" CssClass="btn btn-primary btn-sm" OnClientClick="return  ValidtionHealth();" OnClick="BtnUpdateHealth_Click" />
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="searchtab3" class="container-fluid tab-pane fade">
                    <div class="row">
                        <div class="col-sm-12">
                            <iframe src="ChangePassword.aspx?reqtype=SGABrnScD74wpJsvkGjiUg%3d%3d" width="100%" height="350px"></iframe>
                        </div>
                    </div>


                    <%--<tr style="background-color:#f4f4ff">
<td class="contentbold" style="width:25%">
 User Id</div>
<td style="width:75%">
 <asp:Label ID="LblUserId" runat="server" ></asp:Label></div>

</div>
<div class="row">
<div class="col-sm-3">
 Old Password <sup>*</sup></div>
<td >
     
 <asp:TextBox ID="TxtOldPassword" runat="server" TextMode="Password"   MaxLength="20" autocomplete="off"  readonly onfocus="this.removeAttribute('readonly');" EnableViewState="true"  ></asp:TextBox>
 </div>

</div>
 <tr style="background-color:#f4f4ff">
 <div class="col-sm-3">
 New Password<sup>*</sup></div>
 <div class="col-sm-3">
 <asp:TextBox ID="TxtPassword" runat="server" TextMode="Password" autocomplete="off" MaxLength="20"></asp:TextBox></div>
 
 </div>
 <div class="row">
 <div class="col-sm-3">
 Confirm New Password<sup>*</sup></div>
 <div class="col-sm-3">
 <asp:TextBox ID="TxtRePassword" runat="server" TextMode="Password" autocomplete="off" MaxLength="20"></asp:TextBox>
 </div>
 
 </div>
 <tr style="background-color:#f4f4ff">
 <div class="col-sm-3">
 Security Question<sup>*</sup></div>
 <div class="col-sm-3">
 <asp:DropDownList ID="DDLSecQuestion" runat="server" Width="400px" CssClass="content">
 </asp:DropDownList></div>
 
 </div>
 <div class="row">
 <div class="col-sm-3">
 Security Answer<sup>*</sup></div>
 <div class="col-sm-3">
 <asp:TextBox ID="TxtSecAnswer" runat="server" Width="400px" MaxLength="60"></asp:TextBox>
 </div>
 
 </div>
<tr style="background-color:#f4f4ff" >
<div class="col-sm-12" align="center"> <asp:Button ID="BtnUpdateAccount" runat="server" Text="Update" CssClass="formbuttonb" Width="15%" OnClick="BtnUpdateAccount_Click" OnClientClick="return CheckPassword();" /></div>
</div>--%>
                </div>
                <div id="searchtab4" class="container-fluid tab-pane fade">
                    <div id="accordion4">
                        <div class="card">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse4">Public Profile</a>
                            </div>
                            <div id="collapse4" class="collapse show" data-bs-parent="#accordion4">
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">First Name</label>
                                            <asp:Label ID="LBLFirstname" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Second Name</label>
                                            <asp:Label ID="LBLSecondname" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">User Id</label>
                                            <asp:Label ID="LBLHsid" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Email Id</label>
                                            <asp:Label ID="LBLEmailid" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Education</label>
                                            <asp:Label ID="LBLEducation" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">College</label>
                                            <asp:Label ID="LBLEducollege" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Higher Education</label>
                                            <asp:Label ID="LBLHigherEducation" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">College</label>
                                            <asp:Label ID="LBLHEducollege" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Profession</label>
                                            <asp:Label ID="LBLProfession" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Industry</label>
                                            <asp:Label ID="LBLIndustry" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Label ID="LBLMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="BtnUpdatePersonal" />
                        <asp:AsyncPostBackTrigger ControlID="BtnUpdateHealth" />
                        <%--<asp:AsyncPostBackTrigger ControlID="BtnUpdateAccount" /> --%>
                    </Triggers>
                </asp:UpdatePanel>
                <br />
            </div>
        </div>
        <script type="text/javascript">
            var myprofile = new ddtabcontent("searchtab")
            myprofile.setpersist(true)
            myprofile.setselectedClassTarget("link") //"link" or "linkparent"
            myprofile.init()
        </script>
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
