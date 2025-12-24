<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FeedBack.aspx.cs" Inherits="FeedBack" Async="true" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Remedinet : Online Payer-Provider Healthcare Data Exchange Platform</title>


    <link href="Content/Feedback.css" rel="stylesheet" />
    <link rel="icon" href="NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />
    <link rel="shortcut icon" href="NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />
    <link rel="apple-touch-icon" href="NewUI_V4/img/favicon_io/apple-touch-icon.png" sizes="180x180" />
    <link rel="icon" href="NewUI_V4/img/favicon_io/favicon-32x32.png" sizes="32x32" type="image/png" />
    <link rel="icon" href="NewUI_V4/img/favicon_io/favicon-16x16.png" sizes="16x16" type="image/png" />
    <link type="text/css" href="Content/bootstrap.css" rel="stylesheet" />

    <link href="Content/bootstrap.css" rel="stylesheet" />
    <link href="Content/Custom.css" rel="stylesheet" />
     
   

    <script type="text/javascript">
        let lastCheckedRating = null;

        function setRating(radio) {
            if (lastCheckedRating === radio.value) {
                // Deselect the radio button
                radio.checked = false;
                lastCheckedRating = null;
            } else {
                // Store the selected rating
                lastCheckedRating = radio.value;
            }
        }

        function validateHealthcareRating(source, args) {
            const selectedValue = document.querySelector('input[name="healthcareRating"]:checked');
            args.IsValid = selectedValue !== null;
        }
        function formatAadhaar(input) {
            // Remove any non-digit characters
            let value = input.value.replace(/\D/g, '');

            // Format the input value with hyphens
            let formattedValue = '';
            for (let i = 0; i < value.length; i++) {
                if (i > 0 && i % 4 === 0) {
                    formattedValue += '-';
                }
                formattedValue += value[i];
            }

            // Set the formatted value back to the input
            input.value = formattedValue;

            // Optional: Validate the input length for AADHAAR number
            const aadhaarError = document.getElementById('aadhaarError');
            if (value.length !== 12) {
                aadhaarError.textContent = "Please enter a valid 12-digit AADHAAR no.";
                aadhaarError.style.display = "block";
            } else {
                aadhaarError.textContent = "";
                aadhaarError.style.display = "none";
            }
        }

        function NumValidate(event) {
            const keyCode = (event.which) ? event.which : (window.event) ? window.event.keyCode : -1;
            // Allow only digits (0-9) and backspace (keyCode 8)
            return (keyCode >= 48 && keyCode <= 57) || keyCode === 8;
        }

        function validateMobileNumberDigits() {
            const input = document.getElementById('txtMobile');
            const errorLabel = document.getElementById('lblMobileNumberError');

            // Remove any non-digit characters
            input.value = input.value.replace(/\D/g, '');

            // Hide error message if input is valid so far
            errorLabel.style.display = 'none';
        }

        function validateMobileNumber() {
            const input = document.getElementById('txtMobile');
            const errorLabel = document.getElementById('lblMobileNumberError');
            const mobileNumber = input.value;

            // Regular expression to validate Indian mobile number
            const mobileRegex = /^[6-9]\d{9}$/;

            if (!mobileRegex.test(mobileNumber)) {
                errorLabel.textContent = "Please enter a valid 10-digit mobile no";
                errorLabel.style.display = 'block';
            } else {
                errorLabel.textContent = "";
                errorLabel.style.display = 'none';
            }
        }

        function NumValidate_Mob(event) {
            const keyCode = (event.which) ? event.which : (window.event) ? window.event.keyCode : -1;
            // Allow only digits (0-9) and backspace (keyCode 8)
            return (keyCode >= 48 && keyCode <= 57) || keyCode === 8;
        }


    </script>
    <script type="text/javascript">
        function validateHealthcareRating(sender, args) {
            args.IsValid = document.querySelector('input[name="healthcareRating"]:checked') !== null;
        }

        function validateMuchsRating(sender, args) {
            args.IsValid = document.querySelector('input[name="muchsRating"]:checked') !== null;
        }

        function validateForm() {
            // Trigger custom validators manually
            Page_ClientValidate();
            return Page_IsValid; // Prevent submission if not valid
        }
    </script>

  <%--  <script>
        fetch('http://localhost/MizoramProject/hConnect/LoginPPN_uictn.aspx/')
            .then(response => response.text())
            .then(data => {
                document.getElementById('contentDiv').innerHTML = data;
            })
            .catch(error => console.error('Error fetching the URL:', error));
</script>--%>
</head>
<body class="system-fonts" ondragstart="return false" draggable="false">
    
    <form id="form1" runat="server">
       
        <div class="container-fluid">
            <div class="Feedbackheader">
                <div class="logo">
                    <%-- <div id="contentDiv"></div>--%>
                    <img src="NewUI_V4/img/health-care-logo.png" alt="Mizoram Logo" id="hconlogo" runat="server" />
                </div>
                <div class="header-text">
                    Mizoram State Health Care Socity, Government of Mizoram
       
                </div>
                <div class="logo">
                   <%-- <img src="NewUI_V4/img/PMJAY-Preview.png" alt="PMJAY Logo" id="pmjay_logo" />--%>
                </div>
            </div>
        </div>

        <div class="form-header" id="myHeader" style="margin-top: 102px;">
            <h6>Feedback</h6>
        </div>
        <div class="row">
            <div class="col-sm-3">
                <label for="txtURN_Number" class="form-label small">URN Number</label>
                <div class="input-group">
                    <asp:TextBox ID="txtURN_Number" MaxLength="30" runat="server" CssClass="form-control small" placeholder="Enter URN Number"></asp:TextBox>
                    <asp:ImageButton ID="btnSearch" runat="server" ImageUrl="NewUI_V4/img/search_2.png"
                        CssClass="search-btn" OnClick="btnSearch_Click" AlternateText="Search" CausesValidation="false" />
                </div>
            </div>





            <div class="col-sm-3">
                <label for="txtaadhaar" class="form-label small">AADHAAR Number</label>
                <asp:TextBox ID="txtaadhaar" MaxLength="14" runat="server" CssClass="form-control small"
                    Placeholder="Enter 12-digit AADHAAR number"
                    oninput="formatAadhaar(this)" onkeypress="return NumValidate(event);" Enabled="false" />
                <span id="aadhaarError" class="text-danger" style="display: none;"></span>
            </div>


            <div class="col-sm-3">
                <label for="txtMobile" class="form-label small">Mobile No</label>
                <asp:TextBox ID="txtMobile" runat="server" MaxLength="10" CssClass="form-control small"
                    placeholder="9999999999"
                    oninput="validateMobileNumber() "
                    onkeypress="return NumValidate_Mob(event);" Enabled="false" />
                <span id="lblMobileNumberError" class="text-danger" style="display: none;"></span>
            </div>

            <div class="col-sm-3">
                <label for="txtBeneficiary" class="form-label small">Beneficiary Name</label>
                <asp:TextBox ID="Beneficiary" runat="server" MaxLength="10" CssClass="form-control small" Enabled="false"></asp:TextBox>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-3">
                <label for="txtBeneficiaryref" class="form-label small">Beneficiary Ref Number</label>
                <asp:TextBox ID="txtBeneficiaryref" MaxLength="30" runat="server" CssClass="form-control small" Enabled="false"></asp:TextBox>
            </div>
            <div class="col-sm-3">
                <label for="txtRationCard" class="form-label small">Ration Card Number</label>
                <asp:TextBox ID="txtRationCard" MaxLength="150" runat="server" CssClass="form-control small" onkeypress="return NumValidate(event);" Enabled="false"></asp:TextBox>
            </div>
            <div class="col-sm-3">
                <label for="ddlHospname" class="form-label small">Hospital Name</label>
                <asp:DropDownList ID="ddlHospname" runat="server" CssClass="form-select small" Enabled="false">
                </asp:DropDownList>
            </div>
            <div class="col-sm-3">
                <label for="ddlOwnership" class="form-label small">Ownership Type</label>
                <asp:DropDownList ID="ddlOwnership" runat="server" CssClass="form-select small" Enabled="false">
                </asp:DropDownList>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-3">
                <label for="ddlHospDC" class="form-label small">Hospital/DC</label>
                <asp:DropDownList ID="ddlHospDC" runat="server" CssClass="form-select small">
                    <asp:ListItem Value="">Select Hospital / DC</asp:ListItem>
                    <asp:ListItem Value="Private" Selected="True">Hospital</asp:ListItem>
                    <asp:ListItem Value="Government">DC</asp:ListItem>
                </asp:DropDownList>

            </div>
            <div class="col-sm-3">
                <label for="ddlhospDist" class="form-label small">Hospital District</label>
                <asp:DropDownList ID="ddlhospDist" runat="server" CssClass="form-select small" Enabled="false">
                </asp:DropDownList>
            </div>
            <div class="col-sm-3">
                <label for="ddlBenDist" class="form-label small">Beneficiary District</label>
                <span runat="server" id="sp_ddlBenDist" visible="true" style="color: #1b6599;">*</span>
                <asp:DropDownList ID="ddlBenDist" runat="server" CssClass="form-select small" Enabled="false">
                </asp:DropDownList>
            </div>
            <div class="col-sm-3">
                <label for="txtEmail" class="form-label small">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" MaxLength="30" CssClass="form-control small" placeholder="Enter your email" Enabled="false"></asp:TextBox>

                <%--  <asp:RegularExpressionValidator
                    ID="revEmail"
                    runat="server"
                    ControlToValidate="txtEmail"
                    ErrorMessage="Invalid email format."
                    CssClass="text-danger small"
                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    Display="Dynamic"
                    ForeColor="Red">
                </asp:RegularExpressionValidator>

                <asp:RequiredFieldValidator
                    ID="rfvEmail"
                    runat="server"
                    ControlToValidate="txtEmail"
                    ErrorMessage="Email is required."
                    CssClass="text-danger small"
                    Display="Dynamic"
                    ForeColor="Red">
                </asp:RequiredFieldValidator>--%>
            </div>

        </div>

        <div class="row">
            <div class="col-sm-3">
                <label for="ddltreQuality" class="form-label small">Treatment Quality</label>
                <asp:DropDownList ID="ddltreQuality" runat="server" CssClass="form-select small">
                    <asp:ListItem Value="0">Select</asp:ListItem>
                    <asp:ListItem Value="1">Excellent</asp:ListItem>
                    <asp:ListItem Value="2">Good</asp:ListItem>
                    <asp:ListItem Value="3">Average</asp:ListItem>
                    <asp:ListItem Value="4">Not Good</asp:ListItem>
                    <asp:ListItem Value="5">Poor</asp:ListItem>
                </asp:DropDownList>

                <asp:RequiredFieldValidator
                    ID="rfvTreatmentQuality"
                    runat="server"
                    ControlToValidate="ddltreQuality"
                    InitialValue="0"
                    ErrorMessage="Please select a treatment quality."
                    CssClass="text-danger small"
                    Display="Dynamic"
                    ForeColor="Red" />
            </div>


        </div>

        <div class="row">
            <div class="col-sm-6">
                <label for="lblstarService" class="form-label small">How would you rate the quality of the healthcare services you received?</label>
                <div class="star-rating">
                    <input type="radio" id="star5" name="healthcareRating" value="5" onclick="setRating(this, 'healthcare')" />
                    <label for="star5" title="5 stars">&#9733;</label>
                    <input type="radio" id="star4" name="healthcareRating" value="4" onclick="setRating(this, 'healthcare')" />
                    <label for="star4" title="4 stars">&#9733;</label>
                    <input type="radio" id="star3" name="healthcareRating" value="3" onclick="setRating(this, 'healthcare')" />
                    <label for="star3" title="3 stars">&#9733;</label>
                    <input type="radio" id="star2" name="healthcareRating" value="2" onclick="setRating(this, 'healthcare')" />
                    <label for="star2" title="2 stars">&#9733;</label>
                    <input type="radio" id="star1" name="healthcareRating" value="1" onclick="setRating(this, 'healthcare')" />
                    <label for="star1" title="1 star">&#9733;</label>
                </div>
                <asp:CustomValidator
                    ID="cvHealthcareRating"
                    runat="server"
                    ClientValidationFunction="validateHealthcareRating"
                    ErrorMessage="Users must select at least one star."
                    CssClass="text-danger small"
                    Display="Dynamic"
                    ForeColor="Red" />
            </div>

            <div class="col-sm-6">
                <label for="lblmucusServices" class="form-label small">How satisfied are you with the process of availing the AB PMJAY services?</label>
                <div class="star-rating">
                    <input type="radio" id="star51" name="muchsRating" value="5" onclick="setRating(this, 'muchs')" />
                    <label for="star51" title="5 stars">&#9733;</label>
                    <input type="radio" id="star41" name="muchsRating" value="4" onclick="setRating(this, 'muchs')" />
                    <label for="star41" title="4 stars">&#9733;</label>
                    <input type="radio" id="star31" name="muchsRating" value="3" onclick="setRating(this, 'muchs')" />
                    <label for="star31" title="3 stars">&#9733;</label>
                    <input type="radio" id="star21" name="muchsRating" value="2" onclick="setRating(this, 'muchs')" />
                    <label for="star21" title="2 stars">&#9733;</label>
                    <input type="radio" id="star11" name="muchsRating" value="1" onclick="setRating(this, 'muchs')" />
                    <label for="star11" title="1 star">&#9733;</label>
                </div>
                <asp:CustomValidator
                    ID="cvMuchsRating"
                    runat="server"
                    ClientValidationFunction="validateMuchsRating"
                    ErrorMessage="Users must select at least one star."
                    CssClass="text-danger small"
                    Display="Dynamic"
                    ForeColor="Red" />
            </div>
        </div>




        <div class="row">
            <div class="col-sm-6">
                <label for="lblstarService" class="form-label small">Were the staff and medical professionals helpful and courteous?</label>
                <asp:RadioButtonList ID="RadEligibility" runat="server" RepeatDirection="Horizontal" CssClass="radio-options">
                    <asp:ListItem Value="Yes" Text="Yes" />
                    <asp:ListItem Value="No" Text="No" />
                    <asp:ListItem Value="SomeWhat" Text="Somewhat" />
                </asp:RadioButtonList>

                <asp:RequiredFieldValidator
                    ID="rfvRadEligibility"
                    runat="server"
                    ControlToValidate="RadEligibility"
                    ErrorMessage="Please select one option."
                    CssClass="text-danger small"
                    Display="Dynamic"
                    ForeColor="Red"
                    InitialValue="" />
                <!-- Set InitialValue to an empty string -->
            </div>


            <div class="col-sm-6">
                <label for="ddlmuchusfac" class="form-label small">How easy was it to acess the MUCHS_PMJAY services at the healthcare facility?</label>
                <div class="col-sm-5">
                    <asp:DropDownList ID="ddlmuchusfac" runat="server" CssClass="form-select small">
                        <asp:ListItem Value="0">Select</asp:ListItem>
                        <asp:ListItem Value="1">Very Easy</asp:ListItem>
                        <asp:ListItem Value="2">Easy</asp:ListItem>
                        <asp:ListItem Value="3">Neutral</asp:ListItem>
                        <asp:ListItem Value="4">Difficult</asp:ListItem>
                        <asp:ListItem Value="5">Very Difficult</asp:ListItem>
                    </asp:DropDownList>

                    <asp:RequiredFieldValidator
                        ID="rfvDdlMuchusfac"
                        runat="server"
                        ControlToValidate="ddlmuchusfac"
                        ErrorMessage="Please select an option."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ForeColor="Red"
                        InitialValue="0" />
                </div>

            </div>

        </div>
        <div class="row">
            <div class="col-sm-6">
                <label for="ddlmuchusfac" class="form-label small">Please provide any additional comments or suggestions for improvements:</label>
                <textarea id="txtWadh" runat="server" style="width: 100%; height: 65px;" class="form-control"> </textarea>
            </div>
        </div>
        <div style="text-align: center; padding-top: 10px;">
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn btn-primary btn-sm" OnClientClick="return validateForm();" />
        </div>

    </form>
</body>
</html>
