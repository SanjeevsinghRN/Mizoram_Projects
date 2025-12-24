<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ComplaintTraking.aspx.cs" Inherits="CallCenter_ComplaintTraking" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.css" />
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.min-custom.css" />
    <link type="text/css" rel="stylesheet" href="../Content/Custom.css" />
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>


    <style>
        .powered-by {
            position: fixed;
            bottom: 0;
            width: 100%;
            background-color: #ffffff;
        }

        .contentNews {
            width: 100%;
            height: 10%;
        }

        td {
            padding: 0px;
        }

        .notif-container {
            background-color: rgba(204, 204, 204,0.6);
            /* box-shadow: 0px 0px 5px 2px grey; */
            width: 350px;
            border: 1px solid green;
            background-color: white;
            z-index: 10000;
            padding: 5px;
            border-radius: 12px;
            margin-bottom: 5px;
        }

        .notification-wrapper {
            overflow: auto;
            bottom: 10px;
            right: 10px;
            max-height: 200px;
            width: 100%;
            padding: 5px;
            background-color: #eceff1;
        }

        .close {
            cursor: pointer;
            color: white;
            font-size: 15px;
            /* background-color: #ED1C24; */
            height: 21px;
            padding-right: 5px;
            font-weight: bold;
            font-family: fantasy;
            font-size: 13px;
            text-align: center;
            display: block;
        }

        .FT14 {
            font-size: 14px;
        }

        /* .header {
            float: left;
            text-indent: 10px;
            line-height: 21px;
            height: 28px;
            background-color: #404040;
            color: white;
            width: 99%;
            border-radius: 5px 5px 0 0;
            padding: 5px 0;
            border-bottom: 1px solid #339d1a;
        }*/


        .header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 0px;
            width: 100%;
            background-color: #1b6599 !important;
            position: fixed;
            top: 0;
            left: 0;
            z-index: 10000;
        }

            .header .entity-name {
                text-align: left;
                flex: 1;
            }

            .header .logo-container {
                flex: 1;
                text-align: center;
            }

            .header .user-details {
                text-align: right;
                flex: 1;
            }

        #userdetails {
            width: 100%;
            text-align: right;
        }

        .img-fluid {
            max-width: 100%;
            height: auto;
        }

        .modal-fullscreen {
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            background-color: rgba(0, 0, 0, 0.5); /* Semi-transparent background */
            padding: 20px;
            border-radius: 10px;
            z-index: 1000; /* Ensure it stays on top */
        }

            .modal-fullscreen .header {
                font-size: 18px;
                color: white;
                margin-bottom: 10px;
                text-align: center;
            }

            .modal-fullscreen .body {
                text-align: center;
            }

        .modal-fullscreen-notransform {
            position: fixed;
            top: 50%;
            left: 50%;
            /*transform: translate(-50%, -50%);*/
            /*background-color: rgba(0, 0, 0, 0.5);*/ /* Semi-transparent background */
            padding: 20px;
            border-radius: 10px;
            z-index: 1000; /* Ensure it stays on top */
        }

            .modal-fullscreen-notransform .header {
                font-size: 18px;
                color: white;
                margin-bottom: 10px;
                text-align: center;
            }

            .modal-fullscreen-notransform .body {
                text-align: center;
            }

        .modal-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.5); /* Dark semi-transparent overlay */
            z-index: 999; /* Below the modal */
            display: none; /* Initially hidden */
        }

        .header {
            display: flex;
            align-items: center;
            background-color: #1b6599;
            /* padding: 10px; */ /* Increased padding for better spacing */
            color: white;
            flex-wrap: wrap;
            position: fixed; /* Make header fixed */
            top: 0; /* Align to the top of the viewport */
            left: 0; /* Align to the left edge */
            width: 100%; /* Full width */
            z-index: 1000; /* Ensure it stays on top of other content */
            box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1); /* Optional: add shadow for separation */
            height: 80px !important;
        }

            .header .logo {
                flex: 1;
                vertical-align: top;
                transition: transform 0.3s ease-in-out;
            }

                .header .logo img {
                    max-width: 100px;
                    background-color: rgba(255, 255, 255, 0.3);
                    padding: 1px;
                    border-radius: 5px;
                }

                .header .logo:hover {
                    transform: scale(0.9) translateX(10px);
                }

        .header-text {
            flex: 2;
            text-align: center;
            font-size: 1.2em;
            font-weight: bold;
            margin: 0;
            line-height: 1.2;
            padding: 0 10px;
        }
    </style>
</head>
<body>

    <div class="header">
        <div class="container-fluid">
            <div class="row text-align-center" style="height: 50px;">
                <div class="col-2 align-content-center">
                    <div class="logo" style="height: 100%; text-align: center;">
                        <img src="../NewUI_V4/img/Logo.png" id="hconlogo" class="rounded-circle" style="height: 50px; width: 50px;" alt="Mizoram Logo">
                    </div>
                </div>
                <div class="col-8">
                    <div class="header-text align-content-center" style="height: 100%;">MUHCS</div>
                </div>
                <div class="col-2 align-content-center">
                    <div class="logo" style="height: 100%; text-align: center;">
                        <img src="../NewUI_V4/img/MHSSP.png" id="Img1" class="rounded-circle" style="height: 50px; width: 50px;" alt="Mizoram Logo">
                    </div>
                </div>
            </div>

            <form id="form1" runat="server" style="overflow-y: auto; height: 80vh; margin-top: 30px">
                <asp:ScriptManager ID="ScriptManager2" runat="server" />
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">

                    <div class="container-fluid card">
                        <div class="card-header" id="Track">
                            <a>Track Grivance</a>
                        </div>
                    </div>
                    <div class="card-body">
                        <div id="divUser" class="row" runat="server" style="display: block;">
                            <div class="row" runat="server" id="divHistory" visible="false">
                                <div class="col-sm-2">
                                </div>
                                <div class="col-sm-8">
                                    <asp:GridView ID="dgrdsearch" runat="server" Width="100%" RowStyle-HorizontalAlign="Center"
                                        AutoGenerateColumns="False" PageSize="10"
                                        DataKeyNames="COMPLAINT_DATE,COMPLAIN_STATUS,Refno,HISTORYID" GridLines="Horizontal" CssClass="gridView">
                                        <Columns>

                                            <asp:TemplateField HeaderText="UGN">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRefno" runat="server" Text='<%# Eval("Refno") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="HISTORYID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblhid" runat="server" Text='<%# Eval("HISTORYID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Registration of Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCOMPLAINT_DATE" runat="server" Text='<%# Eval("COMPLAINT_DATE") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Grievance Status">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCOMPLAIN_STATUS" runat="server" Text='<%# Eval("COMPLAIN_STATUS") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>

                                        <HeaderStyle CssClass="" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>

                                </div>
                                <div class="col-sm-2">
                                </div>
                            </div>
                            <div class="row" runat="server" id="divTraking">
                                <div class="col-sm-3">
                                    <label for="txtUGN" class="form-label small">UGN</label>
                                    <div class="d-flex ">
                                        <asp:TextBox ID="txtUGN" runat="server" CssClass="form-control small"></asp:TextBox>
                                        <asp:Button runat="server" Text="Search" CssClass="btn btn-primary btn-sm" ID="btnUnprocessed" OnClick="btnUnprocessed_Click" />
                                    </div>
                                </div>
                                <div class="col-sm-3" runat="server" id="divRegistration">
                                    <label for="txtRegistration" class="form-label small">Registration Of Date</label>
                                    <asp:TextBox ID="txtRegistration" Enabled="false" runat="server" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3" runat="server" id="divStatus">
                                    <label for="txtStatus" class="form-label small">Status</label>
                                    <asp:TextBox ID="txtStatus" Enabled="false" runat="server" CssClass="form-control small" ReadOnly="true"></asp:TextBox>
                                </div>

                                <div class="col-sm-3" runat="server" id="divmob" visible="false">
                                    <label for="txtMob" class="form-label small">Mobile</label>
                                    <div class="d-flex align-items-center justify-content-center">
                                        <asp:TextBox ID="txtMob" runat="server" MaxLength="10" CssClass="form-control small" onkeypress="return validateMobile(event);"></asp:TextBox>
                                        <asp:ImageButton ID="btn_Generate" runat="server" ImageUrl="../NewUI_V4/img/OTP.png" Width="30px" Height="30px" CssClass="refresh-button" ToolTip="OTP Validation" OnClick="btn_Generate_Click" OnClientClick="return validateMobile(null, true);" />

                                        <asp:HiddenField ID="Hdn_OTP" runat="server" Value="Send OTP" />
                                    </div>
                                    <div class="timer" id="Div_OTP_Timer" runat="server" style="color: #0a66c2; font-family: Verdana; font-size: 14px;"></div>
                                </div>
                                <div class="col-sm-3" runat="server" id="divotp" visible="false">
                                    <label runat="server" for="txtotp" class="form-label small">OTP</label>
                                    <div class="d-flex ">
                                        <asp:TextBox ID="txtotp" Enabled="false" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                                        <asp:Button ID="btnotpVerify" runat="server" Text="Verify" CssClass="btn_Grievance btn-primary btn-sm" OnClick="btnotpVerify_Click" />
                                    </div>
                                </div>
                                <asp:HiddenField runat="server" ID="hidmsg"></asp:HiddenField>


                            </div>
                            <div class="row" runat="server" id="divDetailHeader">
                                <div class="card-header" id="divUserDetails">
                                    <a>Details</a>
                                </div>
                            </div>
                            <div class="row" runat="server" id="divDetails">
                                <div class="col-sm-3">
                                    <label for="txtComplainant" class="form-label small">Complainant Name</label>
                                    <asp:TextBox ID="txtComplainant" Enabled="false" runat="server" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="txtBeneficiary" class="form-label small">Beneficiary Name</label>
                                    <asp:TextBox ID="txtBeneficiary" Enabled="false" runat="server" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="txtState" class="form-label small">State</label>
                                    <asp:TextBox ID="txtState" Enabled="false" runat="server" CssClass="form-control small" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="txtDistrict" class="form-label small">District</label>
                                    <asp:TextBox ID="txtDistrict" Enabled="false" runat="server" CssClass="form-control small" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>

                        </div>
                    </div>



                    <div id="divEnquiry" class="card-body" runat="server" style="display: block;">
                        <div class="card-header" id="divHeader" style="margin-top: 10px;">
                            <a>Grievance Against Detail</a>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="txtGrievanceAgainst" class="form-label small">Grievance Against</label>
                                <asp:TextBox ID="txtGrievanceAgainst" Enabled="false" runat="server" CssClass="form-control small"></asp:TextBox>

                            </div>
                            <div class="col-sm-3">
                                <label for="txtNatur" class="form-label small">Natur Of Grievance</label>
                                <asp:TextBox ID="txtNatur" Enabled="false" runat="server" CssClass="form-control small"></asp:TextBox>

                            </div>
                            <div class="col-sm-3">
                                <label for="txtState1" class="form-label small">State</label>
                                <asp:TextBox ID="txtState1" Enabled="false" runat="server" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="txtDistrict1" class="form-label small">District</label>
                                <asp:TextBox ID="txtDistrict1" Enabled="false" runat="server" CssClass="form-control small"></asp:TextBox>
                            </div>

                        </div>

                        <div class="row">
                            <div class="col-sm-4">
                                <label for="lblfile" class="form-label small">Attachment Details</label>
                                <label id="lblfile" runat="server" class="form-control small"></label>
                            </div>
                            <div class="col-sm-4">
                                <label for="lblfile2" class="form-label small">Attachment Details2</label>
                                <label id="lblfile2" runat="server" class="form-control small"></label>
                            </div>
                            <div class="col-sm-4">
                                <label for="lblfile3" class="form-label small">Attachment Details3</label>
                                <label id="lblfile3" runat="server" class="form-control small"></label>
                            </div>
                        </div>

                    </div>
                    <div id="divDetails2" class="card-body" runat="server" style="display: block;">
                        <div class="card-header">
                            <div class="col-sm-12"><a>Action Taken</a></div>
                        </div>
                        <div class="row">
                            <div class="col-sm-4" runat="server" id="divsgnotaken">
                                <label for="txtsgnoaction" class="form-label small">SGNO Remark</label>
                                <asp:TextBox ID="txtsgnoaction" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control small" MaxLength="2000"></asp:TextBox>
                            </div>
                            <div class="col-sm-4" runat="server" id="divdgnotaken">
                                <label for="txtdgnoaction" class="form-label small">DGNO Remark</label>
                                <asp:TextBox ID="txtdgnoaction" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control small" MaxLength="2000"></asp:TextBox>
                            </div>
                            <div class="col-sm-4" runat="server" id="divsaataken">
                                <label for="txtsaaaction" class="form-label small">SAA Remark</label>
                                <asp:TextBox ID="txtsaaaction" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control small" MaxLength="2000"></asp:TextBox>
                            </div>

                        </div>
                    </div>

                    <div class="row">
                        <div class="col-sm-12">
                            <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ForeColor="Red" Visible="false"></asp:Label>
                        </div>
                    </div>
                </div>


            </form>
            <footer>
                <div>
                    <script type="text/javascript">
                        $(document).ready(function () {
                            //alert("rrt");
                            getOpenCaseCount();
                            setInterval(getOpenCaseCount, 60000);
                        });

                        window.history.forward();
                        $(document).ready(function () {

                            $("a").each(function () {
                                if (typeof ($(this).attr("href")) != "undefined" && $(this).attr("href").indexOf("javascript:") >= 0) {
                                    $(this).attr("onclick", $(this).attr("href"));
                                    $(this).attr("href", "#");
                                }
                            });

                            //getOpenCaseCount();
                            //setInterval(getOpenCaseCount, 60000);
                        });
                        Sys.Application.add_load(function () {
                            $("#divprogress").css("height", $(window).height());
                            $("#divprg_img").css("height", $(window).height());
                        });
                        function OpenUrl(url, displayName, menu_id) {
                            document.getElementById('btnRedirectPage').click();
                            //if (document.getElementById('ctl00_hdnRedirectUrl') != null) {
                            //    document.getElementById('ctl00_hdnRedirectUrl').value = url;
                            //}
                            //else if (document.getElementById('hdnRedirectUrl') != null) {
                            //    document.getElementById('hdnRedirectUrl').value = url;
                            //}
                            //if (document.getElementById('ctl00_hdnActiveMenunid') != null) {
                            //    document.getElementById('ctl00_hdnActiveMenunid').value = menu_id;
                            //}
                            //else if (document.getElementById('hdnActiveMenunid') != null) {
                            //    document.getElementById('hdnActiveMenunid').value = menu_id;
                            //}
                            //if (document.getElementById('ctl00_hdnMenuDisplayName') != null) {
                            //    document.getElementById('ctl00_hdnMenuDisplayName').value = displayName;
                            //}
                            //else if (document.getElementById('hdnMenuDisplayName') != null) {
                            //    document.getElementById('hdnMenuDisplayName').value = displayName;
                            //}
                            //if (document.getElementById('ctl00_btnRedirectPage') != null) {
                            //    document.getElementById('ctl00_btnRedirectPage').click();
                            //}
                            //else if (document.getElementById('btnRedirectPage') != null) {
                            //    document.getElementById('btnRedirectPage').click();
                            //}
                        }
                        function f(url) {
                            window.open(url, '_blank');
                        }

                        function openValidation() {
                            try {
                                $('#IF_validationMsg').attr("src", "../Common/ValidationMessages.aspx");
                                $(".middleLayer").toggle();
                                $(".PopUpSample").toggle();
                                $("#poperror").show();
                            }
                            catch (err) {
                                alert("Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n" + "Error Stack:\n" + err.stack);
                            }
                        }
                        function OpenGrid() {
                            $('#iValidateGrid').attr("src", "../Common/UploadValidation.aspx");
                            $(".middleLayer").toggle();
                            $(".PopUp_Validation").toggle();
                        }
                    </script>

                </div>

            </footer>
        </div>
    </div>
</body>
</html>
