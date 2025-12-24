<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login_New.aspx.cs" Inherits="hConnect_Login_New" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - hConnect</title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <!-- External CSS -->
    <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.3.1/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Open+Sans:wght@400;600&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css"/>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />



    <style>
    .otp-input {
        width: 48px;
        height: 48px;
        margin: 0 4px;
        text-align: center;
        font-size: 20px;
        border: 1px solid #ccc;
        border-radius: 8px;
        transition: border-color 0.2s;
    }

    .otp-input:focus {
        border-color: #007bff;
        box-shadow: 0 0 5px rgba(0,123,255,0.5);
        outline: none;
    }

    .otp-container {
        display: flex;
        justify-content: center;
        gap: 6px;
    }
</style>

 <style>
    #imgCaptcha {
        max-height: 50px;
    }

    #btnRefreshCaptcha i {
        font-size: 1.3rem;
    }

    @media (max-width: 768px) {
        #btnRefreshCaptcha {
            margin-top: 10px;
        }
    }
</style>



    <style type="text/css">

    .toggle-radio input[type="radio"] {
        display: none;
    }

    .toggle-radio label {
      /*  margin: 0 5px;*/
        padding: 10px 20px;
       /* border: 1px solid #007bff;*/
        border-radius: 15px;
        background-color: #fff;
        color: #007bff;
        font-weight: 500;
        cursor: pointer;
        transition: 0.3s;
    }

    .toggle-radio input[type="radio"]:checked + label {
        background-color: #007bff;
        color: white;
    }
</style>


    <style type="text/css">
  

        html, body {
            height: 100%;
            margin: 0;
            padding: 0;
            overflow-x: hidden;
            overflow-y: hidden; /* FIX: Prevent vertical scroll */
            background-color: #B0BEC5;
        }

        .card0 {
            box-shadow: 0px 4px 8px 0px #757575;
            border-radius: 0;
        }

        .logo {
            max-width: 180px;
            height: auto;
            margin-top: 20px;
        }

        .image {
            max-width: 100%;
            height: auto;
        }

        .facebook, .twitter, .linkedin {
            color: #fff;
            font-size: 18px;
            padding-top: 5px;
            border-radius: 50%;
            width: 35px;
            height: 35px;
            cursor: pointer;
        }

        .facebook { background-color: #3b5998; }
        .twitter { background-color: #1DA1F2; }
        .linkedin { background-color: #2867B2; }

        .line {
            height: 1px;
            width: 45%;
            background-color: #E0E0E0;
        }

        .or {
            width: 10%;
            font-weight: bold;
        }

        input {
            padding: 10px 12px;
            border: 1px solid lightgrey;
            border-radius: 2px;
            width: 100%;
            box-sizing: border-box;
            color: #2C3E50;
            font-size: 14px;
        }

        input:focus {
            border: 1px solid #304FFE;
            outline: none;
        }

        .btn-blue {
            background-color: #1A237E;
            color: #fff;
            border-radius: 2px;
        }

        .btn-blue:hover {
            background-color: #000;
        }

        .bg-blue {
            background-color: #1A237E;
            color: white;
        }

        .footer {
            font-size: 13px;
        }

        @media (max-width: 991px) {
            .logo {
                margin-left: auto;
                margin-right: auto;
                display: block;
            }
        }

    </style>
</head>
<body style="margin:0; padding:0; height:100vh; display:flex; flex-direction:column; background-color:white;">
    <form id="form1" runat="server" style="flex:1; display:flex; flex-direction:column;">
        
        <!-- HEADER -->
        <header class="header py-2" style="background-color: #1A237E; color: white; z-index: 999;">
            <div class="container-fluid">
                <div class="row align-items-center">
                    <!-- Logo Section -->
                    <div class="col-6 col-md-3 d-flex align-items-center">
                        <img src="../NewUI_V4/img/Logo.png" alt="Mizoram Logo" id="hconlogo" runat="server" class="img-fluid" style="max-height: 45px;" />
                        <img src="../NewUI_V4/img/MHSSP.png" alt="MHSSP Logo" id="pmjay_logo" class="img-fluid ml-3" style="max-height: 45px;" />
                    </div>
                    
                    <!-- Center Text Section -->
                    <div class="col-md-6 d-none d-md-block text-center">
                        <div class="h6 mb-0 font-weight-bold">Mizoram Universal Healthcare Scheme (MUHCS)</div>
                    </div>

                    <!-- Optional Right Section -->
                    <div class="col-md-3 d-none d-md-block text-right"></div>
                </div>
            </div>
        </header>

        <!-- MAIN LOGIN SECTION -->
        <div class="card0 flex-grow-1 d-flex flex-column justify-content-between" >

            <!-- Content Row -->
            <div class="row no-gutters flex-grow-1">
             <!-- Left Company Info Block -->
<div class="col-md-6 d-flex flex-column justify-content-center p-5" " <%--style="background: linear-gradient(to bottom right, #e3f2fd, #90caf9);"--%>>
    <div class="text-center">
        <h2 class="font-weight-bold mb-4" style="font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; color: #1A237E;">
            Welcome to MUHCS
        </h2>
        <p style="font-size: 1.1rem; line-height: 1.8; font-family: 'Open Sans', sans-serif; color: #333;">
            The <strong>Mizoram Universal Healthcare Scheme</strong> (MUHCS) aims to provide accessible and affordable healthcare to every citizen of Mizoram. 
            <br /><br />
            We are committed to bringing quality medical services at your fingertips, ensuring a healthier tomorrow through innovation, inclusion, and integrity.
        </p>
        <div class="mt-4">
            <span class="badge badge-primary px-3 py-2">Health for All</span>
            <span class="badge badge-info px-3 py-2 ml-2">Digital First</span>
            <span class="badge badge-success px-3 py-2 ml-2">Trusted by Mizoram</span>
        </div>
                            <div class="mb-3 d-flex align-items-center">
                            <a href="https://nha.gov.in/" target="_blank">
        <img src="login_assets/nationalHealth.2a98a8f0.png" alt="" style="max-width: 200px;" /></a>
    <a href="https://pmjay.gov.in/" target="_blank">
        <img src="data:image/png;base64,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" alt="" style="max-width: 200px;" /></a>
    <a href="https://digitalindia.gov.in/" target="_blank">
        <img src="data:image/png;base64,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" alt="" style="max-width: 200px;" /></a>
    <a href="https://www.mygov.in/" target="_blank">
        <img src="data:image/png;base64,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" alt="" style="max-width: 200px;" /></a>
</div>
    </div>
</div>


                <!-- Right Login Form -->
                <div class="col-md-6 p-4 d-flex flex-column justify-content-center">
                  <%--  <div class="mb-3 d-flex align-items-center">
                            <a href="https://nha.gov.in/" target="_blank">
        <img src="login_assets/nationalHealth.2a98a8f0.png" alt="" style="max-width: 200px;" /></a>
    <a href="https://pmjay.gov.in/" target="_blank">
        <img src="data:image/png;base64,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" alt="" style="max-width: 200px;" /></a>
    <a href="https://digitalindia.gov.in/" target="_blank">
        <img src="data:image/png;base64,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" alt="" style="max-width: 200px;" /></a>
    <a href="https://www.mygov.in/" target="_blank">
        <img src="data:image/png;base64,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" alt="" style="max-width: 200px;" /></a>
</div>--%>

                    <div class="header__content text-center" style="padding: 2px 0px 2px 0px; background:  #1A237E; border-start-start-radius: 30px;">
     <img src="../images/ICONS/Icon_User.png" class="img-fluid" style="max-height: 20px;" alt="" />
     <h6 class="text-center" style="color: white;"><b>Sign in</b></h6>
     
 </div>
               <!-- Login As Radio Toggle -->
<div class="form-group text-center mb-1">
    <label class="form-label d-block mb-1">Login as <span class="text-danger">*</span></label>
    <asp:RadioButtonList ID="Rbl_LoginAs" runat="server" RepeatDirection="Horizontal" AutoPostBack="true"
        OnSelectedIndexChanged="Rbl_LoginAs_SelectedIndexChanged" CssClass="btn-group toggle-radio"
        RepeatLayout="Flow">
        <asp:ListItem Text="Beneficiary" Value="B" Selected="True" />
        <asp:ListItem Text="Operator" Value="O" />
    </asp:RadioButtonList>
</div>






                <div class="row mb-3 align-items-end">
    <!-- Mobile Number -->
    <div class="col-md-6">
        <label for="txtMobile">Mobile Number<span class="text-danger">*</span></label>
        <div class="input-group">
            <span class="input-group-text">
                <i class="bi bi-phone-fill"></i>
            </span>
            <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" MaxLength="10" placeholder="Enter mobile number" />
        </div>
    </div>

    <!-- Auth Mode -->
    <div class="col-md-3">
        <label for="Ddl_AuthMode">Auth Mode<span class="text-danger">*</span></label>
        <asp:DropDownList ID="Ddl_AuthMode" runat="server" CssClass="form-control form-select"
            Style="border: 1px solid #DCF0FA; width: 100% !important;"
            OnSelectedIndexChanged="Ddl_AuthMode_SelectedIndexChanged" AutoPostBack="true">
            <asp:ListItem Value="M" Text="Mobile OTP" Selected="True"></asp:ListItem>
        </asp:DropDownList>
    </div>

    <!-- Send OTP Button -->
    <div class="col-md-3 d-flex justify-content-end">
        <div class="text-end">
            <label class="invisible">Send OTP</label> <!-- Just for alignment -->
            <asp:LinkButton ID="btnSendOTP" runat="server" CssClass="btn btn-primary px-3 py-2" Style="white-space: nowrap;">
              <i class="bi bi-send"></i>  Send OTP
            </asp:LinkButton>
        </div>
    </div>
</div>


<!-- OTP Input (6-digit) -->
<div class="form-group text-center">
    <label for="otp-input-1" class="form-label">Enter OTP <span class="text-danger">*</span></label>
    <div class="otp-container">
        <input type="text" maxlength="1" class="otp-input" id="otp-input-1" oninput="moveToNext(this, 'otp-input-2')" />
        <input type="text" maxlength="1" class="otp-input" id="otp-input-2" oninput="moveToNext(this, 'otp-input-3')" />
        <input type="text" maxlength="1" class="otp-input" id="otp-input-3" oninput="moveToNext(this, 'otp-input-4')" />
        <input type="text" maxlength="1" class="otp-input" id="otp-input-4" oninput="moveToNext(this, 'otp-input-5')" />
        <input type="text" maxlength="1" class="otp-input" id="otp-input-5" oninput="moveToNext(this, 'otp-input-6')" />
        <input type="text" maxlength="1" class="otp-input" id="otp-input-6" />
    </div>
</div>


                  <div class="form-group mt-3">
  <!-- Label -->
  <label for="txtCaptcha" class="form-label d-block mb-2">
    Enter CAPTCHA <span class="text-danger">*</span>
  </label>

  <div class="row align-items-center">
    <!-- CAPTCHA Textbox -->
    <div class="col-md-3 col-sm-6 mb-2 mb-md-0">
  <asp:TextBox 
    ID="txtCaptcha" 
    runat="server" 
    CssClass="form-control text-center fw-bold border border-primary rounded-3 shadow-sm" 
    placeholder="Enter 4-digit code" 
    MaxLength="4" 
    style="width: 140px; font-size: 1.2rem;" 
  />
</div>


    <!-- CAPTCHA Image -->
    <div class="col-md-4 col-sm-6 text-center mb-2 mb-md-0">
      <asp:Image 
        ID="imgCaptcha" 
        runat="server" 
        ImageUrl="~/CaptchaImage.aspx" 
        AlternateText="CAPTCHA" 
        CssClass="img-fluid rounded border shadow-sm" 
      />
    </div>

    <!-- Refresh Button -->
    <div class="col-md-3 col-sm-6 text-center">
      <asp:LinkButton 
        ID="btnRefreshCaptcha" 
        runat="server" 
        CssClass="btn btn-outline-secondary px-3 py-2" 
        OnClick="btnRefreshCaptcha_Click" 
        ToolTip="Refresh CAPTCHA"
      >
        <i class="bi bi-arrow-clockwise"></i>
      </asp:LinkButton>
    </div>
  </div>
</div>






                   

                    <div class="form-group text-center">
                        <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-blue px-5" Text="Login" />
                    </div>

                   
                </div>
            </div>

            <!-- Footer -->
            <div class="bg-blue py-2">
                <div class="d-flex justify-content-between align-items-center px-3 footer">
                    <small>&copy; 2025 All rights reserved.</small>
                    <div>
                        <i class="fa fa-facebook mr-3"></i>
                        <i class="fa fa-google-plus mr-3"></i>
                        <i class="fa fa-linkedin mr-3"></i>
                        <i class="fa fa-twitter"></i>
                    </div>
                </div>
            </div>

        </div>
    </form>
</body>
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const inputs = document.querySelectorAll(".otp-input");

            inputs.forEach((input, index) => {
                input.addEventListener("input", function () {
                    this.value = this.value.replace(/[^0-9]/g, ""); // Allow only digits
                    if (this.value.length === 1 && index < inputs.length - 1) {
                        inputs[index + 1].focus();
                    }
                });

                input.addEventListener("keydown", function (e) {
                    if (e.key === "Backspace") {
                        if (this.value === "" && index > 0) {
                            inputs[index - 1].focus();
                        }
                    }
                });

                input.addEventListener("paste", function (e) {
                    e.preventDefault();
                    const data = e.clipboardData.getData("text").replace(/\D/g, "").substring(0, inputs.length);
                    data.split("").forEach((char, i) => {
                        inputs[i].value = char;
                    });
                    if (data.length === inputs.length) {
                        inputs[inputs.length - 1].focus();
                    } else {
                        inputs[data.length].focus();
                    }
                });
            });
        });
    </script>

</html>
