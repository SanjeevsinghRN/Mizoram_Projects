<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MUHCSCard.aspx.cs" Inherits="Payer_MUHCSCard" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>MUHCS Card</title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/bootstrap.min.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        .banner-top {
            position: absolute;
            top: 0;
            left: 5%;
            right: 5%;
            width: 90%;
            background-color: #ffeb3b;
            font-size: 16px;
            font-weight: 600;
            padding: 0.1rem 0.5rem;
            border-radius: 0 0 0.5rem 0.5rem; 
            z-index: 10;
            text-align: center;
            color: rgb(55, 155, 150);
        }

        .footer-left {
            background: #2A7B9B;
            background: linear-gradient(90deg,rgba(42, 123, 155, 1) 1%, rgba(237, 221, 83, 1) 93%);
        }

        small-text {
            font-size: 32.000000px;
        }

        .info-row {
            display: flex;
            flex-wrap: wrap;
            margin-bottom: 0.1rem;
        }

        .info-label {
            font-weight: 600;
            color: #198754;
            margin-right: 0.25rem;
        }

        .FontChange {
            font-family: Candara;
        }

        .FontColour {
            color: rgb(55, 155, 150);
            font-weight: bold;
        }

        .p {
            font-weight: 100;
        }
    </style>
</head>
<body class="bg-white p-2">
    <form id="form1" runat="server">
        <main class="container d-flex flex-wrap gap-2 justify-content-center">

            <section class="border border-secondary rounded p-2 pb-5 position-relative d-flex flex-column"
                style="width: 362px; min-height: 240px;">


                <div class="d-flex mb-1 gap-2">
                    <img runat="server" class="rounded-circle" alt="" src="../NewUI_V4/img/Logo.png" id="imgLogo" style="height: 50px; width: 50px;" />
                    <div class="flex-grow-1 FontChange">
                        <div class="border-bottom border-success pb-1">
                            <div class="d-flex justify-content-between align-items-center">
                                <h5 class="FontColour bold-text">Mizoram Universal<br />
                                    HealthCare Scheme (MUHCS)</h5>
                                <div class="position-absolute top-0 end-0  text-dark px-1 py-0 rounded-end rounded-bottom fw-semibold small-text" style="background-color: #ffeb3b;">MUHCS Card</div>
                            </div>

                        </div>

                    </div>
                </div>


                <div class="d-flex gap-2">

                    <div>
                        <img src="" runat="server" id="img1" class="rounded border" style="width: 60px; height: 60px;" alt="User" />
                    </div>
                    <div class="flex-grow-1 small-text pe-2 ">
                        <div class="info-row">
                            <div class="text-primary me-2 FontChange" style="font-size: 12px;">Hming/Name:</div>
                            <div style="color: #6c757d; font-size: 12px;">
                                <asp:Label ID="lblName" runat="server" />
                            </div>
                        </div>
                        <div class="info-row">
                            <div class="text-primary me-2 FontChange" style="font-size: 12px;">Pian Kum/YOB:</div>
                            <div class="info-value me-2" style="font-size: 12px;">
                                <asp:Label ID="lblYOB" runat="server" />
                            </div>
                            <div class="text-primary me-2 FontChange" style="font-size: 12px;">Gender:</div>
                            <div style="color: #6c757d;font-size: 12px;" class="me-2">
                                <asp:Label ID="lblGender" runat="server" />
                            </div>
                        </div>
                        <div class="info-row">
                            <div class="text-primary me-2 FontChange" style="font-size: 12px;">Beneficiary Type:</div>
                            <div style="color: #6c757d; font-size: 12px;">
                                <asp:Label ID="lblType" runat="server" />
                            </div>
                        </div>


                        <div class="d-flex justify-content-between  ">
                            <div class="flex-grow-1 ">
                                <div class="info-row">
                                    <div class="text-primary me-2 FontChange" style="font-size: 12px;">Category:</div>
                                    <div style="color: #6c757d; font-size: 12px;" >
                                        <asp:Label ID="lblCategory" runat="server" />
                                    </div>
                                </div>
                                <div class="info-row">
                                    <div class="text-primary me-2 FontChange" style="font-size: 12px;">MUHCS ID:</div>
                                    <div style="color: #6c757d; font-size: 12px;">
                                        <asp:Label ID="lblMUHCSID" runat="server" />
                                    </div>
                                </div>
                                <div class="info-row">
                                    <div class="text-primary me-2 FontChange" style="font-size: 12px;">ABHA No :</div>
                                    <div style="color: #6c757d; font-size: 12px;">
                                        <asp:Label ID="lblABHANumber" runat="server" />
                                    </div>
                                </div>
                            </div>
                            <div class="d-flex flex-column align-items-center ps-2">
                                <img src="../NewUI_V4/img/qrcode_muhcs_uat.png" style="height: 55px; width: 55px;" alt="QR" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Footer -->
                <div class="position-absolute bottom-0 start-0 end-0 footer-left px-2 py-1 d-flex justify-content-between align-items-center rounded-bottom FontChange">
                    <img runat="server" class="LogoCSS img-fluid" alt="" src="../NewUI_V4/img/Card_pmjay_logo1.png"  id="imgGovLogoLeft" style="width: 50px; height: 50px; border-radius: 50%;" />
                    <div class="d-flex align-items-center gap-1">
                       
                        <div class="text-white text-end fw-semibold lh-sm small-text" style="font-size: 11px;">
                            Mizoram State<br />
                            Health Care Society<br />
                            Government of Mizoram
                        </div>
                        <img runat="server" class="LogoCSS img-fluid" alt="" src="../NewUI_V4/img/Card_pmjy_logo.png"  id="imgGovLogo" style="width: 50px; height: 50px;border-radius: 50%;"/>
                    </div>
                </div>
            </section>

            <!-- Right Card -->
            <section class="border border-secondary rounded p-2 pb-3 position-relative d-flex flex-column small-text"
                style="width: 362px; min-height: 200px;">
                <div class="banner-top ">Mizoram khua leh tui zawng zawng tan</div>

                <ol class="pt-4 ps-3 text-secondary flex-grow-1  mb-3">
                    <li class="mb-1 small-text" style="font-size: 11px;">Damdawiin luh ni atanga chhuah ni thleng Policy huam chhinah manh sum seng lovin empanelled damdawiin-ah enkawlna a dawn theih.</li>
                    <li class="mb-1 small-text" style="font-size: 11px;">MUHCS hi cashless scheme anih angin Policy in a huam chin chu damdawiin luh ni leh chhuah ni inkarah damloin a thlawntin enkawlna a dawng tur a ni a, i pawisa i chawi a nih chuan 76288-3989 ah i call vat dawn nia.</li>
                    <li class="mb-1 small-text" style="font-size: 11px;">Damdawiin i luh dawnin MUHCS card kengin damdawiin thawktute hnenah i report hmasa ngei ang che.</li>
                </ol>

                <div class="position-absolute bottom-0 start-0 end-0 footer-left px-2 py-1 d-flex justify-content-center align-items-center rounded-bottom">
                    <div>
                        <p class="P text-white text-center fw-semibold" style="font-size: 11px;">
                            Hriatchian duh i nelh chuan a hnuala number ah hian i call dawn nia<br />
                             <span class="text-center" style="font-size: 14px;" >0389-2328223</span>
                        </p>                       
                    </div>
                </div>
            </section>
        </main>
    </form>
</body>
</html>
