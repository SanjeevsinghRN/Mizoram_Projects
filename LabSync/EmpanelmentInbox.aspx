<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmpanelmentInbox.aspx.cs" Inherits="LabSync_EmpanelmentInbox" EnableSessionState="ReadOnly" EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">


    <script type="text/javascript">

        var iframeids = ["_ddajaxtabsiframe-countrydivcontainer"]

        var iframehide = "no"

        function resizeCaller() {
            var dyniframe = new Array()
            for (i = 0; i < iframeids.length; i++) {
                if (document.getElementById)
                    resizeIframe(iframeids[i])
                //reveal iframe for lower end browsers? (see var above):
                if ((document.all || document.getElementById) && iframehide == "no") {
                    var tempobj = document.all ? document.all[iframeids[i]] : document.getElementById(iframeids[i])
                    tempobj.style.display = "block"
                }
            }
        }

        function resizeIframe(frameid) {
            var formElement = document.getElementById('FM');
            var formHeight = formElement.offsetHeight;
            var currentfr = document.getElementById(frameid)
            var FFextraHeight = "1";
            if (currentfr && !window.opera) {
                currentfr.style.display = "block"

                if (currentfr.contentDocument && currentfr.contentDocument.body.offsetHeight) //ns6 syntax
                {
                    currentfr.height = currentfr.contentDocument.body.offsetHeight + FFextraHeight;
                }
                else if (currentfr.Document && currentfr.Document.body.scrollHeight) {
                    currentfr.height = currentfr.Document.body.scrollHeight;
                }
                document.getElementById("countrydivcontainer").style.height = currentfr.height;
            }
            else {
                var ffheight = document.getElementsByTagName("iframe").item(0).contentDocument.body.offsetHeight;
                var fdheight = ffheight + 100;
                ffheight = ffheight + 'px';
                fdheight = fdheight + 'px';
                document.getElementsByTagName("iframe").item(0).style.height = ffheight;
                document.getElementById("countrydivcontainer").style.height = fdheight;
            }
            document.getElementsByTagName("iframe").item(0).style.removeProperty("min-height");
        }

        function readjustIframe(loadevt) {
            var crossevt = (window.event) ? event : loadevt
            var iframeroot = (crossevt.currentTarget) ? crossevt.currentTarget : crossevt.srcElement
            if (iframeroot)
                resizeIframe(iframeroot.id);
        }

        function loadintoIframe(iframeid, url) {
            if (document.getElementById)
                document.getElementById(iframeid).src = url

        }

        if (window.addEventListener) {
            window.addEventListener("load", resizeCaller, false)
        }
        else if (window.attachEvent) {
            window.attachEvent("onload", resizeCaller)

        }
        else {
            window.onload = resizeCaller
        }
    </script>


    <title>MSHCS</title>
    <%--<link rel="stylesheet" id="Link_css" runat="server" />--%>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/MaterialDesign-Webfont/5.8.55/css/materialdesignicons.min.css" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <link type="text/css" rel="stylesheet" href="../NewUI_V4/css/sidebar.css" />
    <link type="text/css" rel="stylesheet" href="../NewUI_V4/css/quick.css" />
    <%--<link rel="icon" href="../NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />--%>
    <%--<link rel="shortcut icon" href="../NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />--%>
    <%--<link rel="apple-touch-icon" href="../NewUI_V4/img/favicon_io/apple-touch-icon.png" sizes="180x180" />--%>
    <%--<link rel="icon" href="../NewUI_V4/img/favicon_io/favicon-32x32.png" sizes="32x32" type="image/png" />--%>
    <%--<link rel="icon" href="../NewUI_V4/img/favicon_io/favicon-16x16.png" sizes="16x16" type="image/png" />--%>
    <%--    <link rel="stylesheet" href="" type="text/css" runat="server" id="hConStyle" />--%>

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../hConnect/ajaxtabs/ajaxtabs.js"></script>
    <script type="text/javascript" src="../NewUI_V4/js/jquery-3.5.1.slim.min.js"></script>
    <script type="text/javascript" src="../NewUI_V4/js/popper.min.js"></script>
    <script type="text/javascript" src="../NewUI_V4/js/sidebar.js"></script>


    <style type="text/css">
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
    </style>
    <style type="text/stylesheet">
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
    </style>
    <style>
        body, html {
            margin: 0;
            padding: 0;
            height: 100%;
            overflow-x: hidden;
        }

        .header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 0px;
            width: 100%;
            background-color: #FFF;
            position: fixed;
            top: 0;
            left: 0;
            z-index: 10000;
        }

            .header .entity-name {
                text-align: left;
                padding-top: 5px;
                padding-left: 5px;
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
            padding-top: 2px;
            padding-right: 12px;
            height: 9px;
        }

        .img-fluid {
            max-width: 100%;
            height: auto;
        }
    </style>
    <script type="text/javascript">
        function f(v) {
            $("[id$='hdnRUrl'").val(v);
            $("[id$='btnredirect'").click();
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



        function getOpenCaseCount() {
            //alert('dd');//E:\RN_12C_APP\HealthSprint_V4.5\PPN\TPA\UI\pdv_validator_inboxV3.aspx
            var pathname = window.location.pathname;

            //alert(pathname);
            var myString = pathname;
            var mySplitResult;
            var bindurl = "";
            var result = 0;
            if (pathname.includes("pdv_validator_inboxV3") || pathname.includes("OfflineClaimsV3") || pathname.includes("OfflinePPNDataMISV3")) {
                mySplitResult = myString.split("/");
                for (i = 0; i < mySplitResult.length; i++) {
                    //document.write("<br /> Element " + i + " of the array is: " +  | mySplitResult[i]);
                    result = result + 1;
                    //alert(mySplitResult[i]);
                }
                //alert(result);
                if (result > 3) {
                    result = result - 3;
                    for (i = 0; i < result; i++) {
                        bindurl = bindurl + "../";
                        //alert(bindurl);
                    }
                }
                bindurl = bindurl + "PPN/TPA/UI/pdv_validator_inboxV3.aspx/GetOpenCaseCount"
                //alert(bindurl);
                $.ajax({
                    type: "POST",
                    url: bindurl,
                    data: '{}',
                    contentType: "application/json",
                    dataType: "json",
                    success: function (result) {
                        if (result.d.length > 0) {
                            $("#ctl00_spnOpenCaseCount").text(result.d);
                            //alert(result.d);
                        }
                        else {
                            //$("#ctl00_spnOpenCaseCount").text("0");
                        }
                    },
                });
            }
        }

        window.onload = function () {
            document.onclick = function () {
                //document.getElementById('user').style.display = 'none';
                $("#user").css('display', 'none');
            }
            initbot();

            var hospcode = document.getElementById('chatbothospcode').value
            sessionStorage.setItem("chatbothospcode", hospcode);
        };


    </script>

    <script type="text/javascript">
        function SessionTimeout() {
            var res = window.location.href.split("/");
            window.location.pathname = "/" + res[3] + "/hconnect/logout.aspx";
        }
    </script>
</head>
<body>
    <form id="FM" runat="server" class="h-100">
        <div id="divBrokerStyle" runat="server" visible="false">
            <style>
                body {
                    background-color: #fbfbf1;
                }
            </style>
        </div>
        <asp:HiddenField ID="hdnNotifiUrl" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="chatbothospcode" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hdnRUrl" runat="server" />
        <asp:Button ID="btnredirect" runat="server" Style="display: none;" />
        <ajaxToolkit:ToolkitScriptManager ID="ATKSM" runat="server" ScriptMode="release" EnablePageMethods="true" CombineScripts="true">
            <CompositeScript>
                <Scripts>
                    <asp:ScriptReference Path="~/js files/jquery-2.1.1.min.js" />
                    <asp:ScriptReference Path="~/js files/NewUI/jquery-migrate-1.0.0.js" />
                    <asp:ScriptReference Path="~/js files/jquery.numeric.js" />
                    <asp:ScriptReference Path="~/js files/jquery.timeentry.min.js" />
                    <asp:ScriptReference Path="~/js files/NewUI/main.js" />
                    <asp:ScriptReference Path="~/js files/Common.js" />
                    <asp:ScriptReference Path="~/js files/claimsv3.js" />
                </Scripts>
            </CompositeScript>
        </ajaxToolkit:ToolkitScriptManager>
        <asp:UpdatePanel ID="up_divprogress" runat="server">
            <ContentTemplate>

                <div id="divprogress" class="fl w100p bc_gray" style="position: absolute; z-index: 2; opacity: 0.4; filter: alpha(opacity=60); width: 100%; display: none;" runat="server">
                    <div id="divprg_img" style="z-index: 100002; height: 100%; display: table;" class="fl w100p">
                        <div style="display: table-cell; text-align: center; vertical-align: middle;">
                            <img src="../Images_V2/NewUI/ajax-loader.gif" style="background-color: black;" alt="loading..." />
                            <div>
                                <p style="color: red; font-size: 15px; font-weight: bold;">Loading...</p>
                            </div>



                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <header>
            <div class="header">
                <div class="entity-name">
                    <div style="text-align: center; width: 250px;">
                        <asp:Image ID="imghosplogo" ImageUrl="../NewUI_V4/img/TamilNadu_Logo.svg" Height="48px" Width="70px" runat="server" /><br />
                        <asp:Label ID="lblEntityName" Text="ABC Test Entity Name" runat="server" Visible="false"></asp:Label>
                    </div>
                </div>
                <div class="logo-container">
                    <asp:Image ID="imgCompLogo" CssClass="img-fluid" ImageUrl="../NewUI_V4/img/logo.jpg" Height="60px" runat="server" />
                </div>
                <div class="user-details" id="userdetails" clientidmode="Static" runat="server">
                    <div>
                        <img id="userdetails1" src="../NewUI_V4/img/user.png" height="25" style="padding-right: 30px; margin-top: -20px;" />
                        <div>
                            <asp:Label ID="LblUserName" runat="server" CssClass="form-label" ForeColor="#1b6599"></asp:Label>
                        </div>
                    </div>
                    <ul id="user" style="width: 140px; list-style: none; padding: 0px; margin-top: -20px; background-color: rgb(27, 101, 153); display: block;text-align:center;">
                        <li style="color: white"><b style="color: gray">
                            <asp:Literal ID="ltrUName" runat="server"></asp:Literal>
                        </b></li>
                        <li>
                            <asp:LinkButton ID="lnkSwitchUI" runat="server" Text="New UI" OnClick="lnkSwitchUI_Click" class="singout" Style="color: white" CssClass="form-label"></asp:LinkButton>
                        </li>
                       <%-- <li id="liMode" style="color: white"><span class="form-label">Mode</span></li>--%>
                        <li style="color: white"><a href="#" style="text-decoration: none;">
                            <span runat="server" id="btnChngPwd" style="background-color: #1b6599; color: white;" value="Change Password" onclick="ShowChangePassword();" class="form-label">Change Password</span>                                </a></li>
                        <li style="color: red; font-weight: bold;">
                            <asp:LinkButton ID="lnkLogout" Style="color: red; font-weight: bold;" runat="server" Text="Sign Out" OnClick="lnkLogout_Click"></asp:LinkButton>
                        </li>
                    </ul>
                </div>
                <div>
                    <asp:ImageButton ID="ButtonHome" runat="server" Visible="true" Style="height: 45px; border-width: 0px; padding-bottom: 15px; margin-right: 20px;" ImageUrl="../NewUI_V4/img/building.png" OnClick="ButtonHome_Click" ToolTip="Redirect To Dashboard Page" />
                </div>
            </div>
        </header>
        <article>
            <div class="clearfix"></div>
            <div style="margin: 60px 0 0 0px;">
                <div style="display: none;">
                    <asp:HiddenField ID="hdnRedirectUrl" runat="server" />
                    <asp:HiddenField ID="hdnActiveMenunid" runat="server" />
                    <asp:HiddenField ID="hdnMenuDisplayName" runat="server" />
                    <asp:Button ID="btnRedirectPage" runat="server" OnClick="btnRedirectPage_Click" Style="display: none;" />
                    <asp:HiddenField ID="hdnPollingDuration" ClientIDMode="Static" runat="server" />
                    <asp:HiddenField ID="userID" runat="server" />
                </div>
                <asp:Label ID="lblDashboard" runat="server" Style="display: none" />
                <div id="sidebar" style="position: fixed; top: 0; left: 0; z-index: 10001;" runat="server">
                    <nav class="sidebar hidden" style="width: 0;">
                        <div class="sidebarInnerDiv">
                            <div class="sidebar-header">
                                <a href="#" class="ml-4">
                                    <asp:Image ID="imgSideBarLogo" ImageUrl="../NewUI_V4/img/TamilNadu_Logo.svg" Height="48px" Width="70px" runat="server" />
                                </a>
                                <i class="btn-sidebar-close mdi mdi-close mdi-24px"></i>
                            </div>
                            <div class="sidebar-content">
                                <ul id="ddtabs2">
                                    <li><a class="nav-link" href="HospitalEmpanelmentInbox.aspx" runat="server" rel="#iframe" id="a_prov_emp"><span>Provider Empanelment</span></a></li>
                                    <li><a class="nav-link" href="HospitalEmpanelmentMIS.aspx" runat="server" rel="#iframe" id="a_empanel_mis"><span>Provider Empanelment MIS</span></a></li>
                                    <li><a class="nav-link" href="EmpanelmentAuthType.aspx?MasterType=AT" runat="server" rel="#iframe" id="a_emp_authtype"><span>Authorization Type</span></a></li>
                                    <li><a class="nav-link" href="EmpanelmentAuthType.aspx?MasterType=VT" runat="server" rel="#iframe" id="a_val_type"><span>Validation Type</span></a></li>
                                    <li><a class="nav-link" href="EmpanelmentAuthType.aspx?MasterType=FT" runat="server" rel="#iframe" id="a_func_type"><span>Functionary Type</span></a></li>
                                    <li><a class="nav-link" href="EmpanelmentAuthType.aspx?MasterType=CF" runat="server" rel="#iframe" id="a_critical"><span>Critical Facility Master</span></a></li>
                                    <li><a class="nav-link" href="EmpanelmentAuthType.aspx?MasterType=FC" runat="server" rel="#iframe" id="a_facility_cat"><span>Facility Category</span></a></li>
                                    <li><a class="nav-link" href="EmpanelmentAuthType.aspx?MasterType=AC" runat="server" rel="#iframe" id="a_accreditation"><span>Accreditation Master</span></a></li>
                                    <li><a class="nav-link" href="EmpanelmentAuthType.aspx?MasterType=EQ" runat="server" rel="#iframe" id="a_equipment"><span>Equipment Master</span></a></li>
                                    <li><a class="nav-link" href="EmpanelPayerPackageRateList.aspx?EntityType=T" runat="server" rel="#iframe" id="a_PackageRate"><span>Package Rate List Master</span></a></li>
                                    <li><a class="nav-link" href="EmpanelAffiliationControl.aspx" runat="server" rel="#iframe" id="a_AutoEntity"><span>Affiliation Control</span></a></li>
                                    <li><a class="nav-link" href="../hConnect/ProfilehCon.aspx" rel="#iframe"><span>Profile</span></a></li>
                                </ul>
                            </div>
                        </div>
                    </nav>
                    <a class="btn-sidebar-show btn btn-sm  btn-light-blur" href="#">
                        <i class="mdi mdi-menu"></i>
                    </a>
                </div>
                <div id="overlayBody" style="display: none;"></div>
            </div>
            <div class="clearfix"></div>
            <div id="countrydivcontainer" style="width: 100%;">
            </div>
            <script type="text/javascript">
                var countries = new ddajaxtabs("ddtabs2", "countrydivcontainer")
                countries.setpersist(false)
                countries.setselectedClassTarget("link")
                countries.init()

            </script>
        </article>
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
        <%--<asp:Button ID="btnclearsession" runat="server" ClientIDMode="Static" Style="display:none;" Text="Ok" OnClick="btnclearsession_Click"/>--%>

        <ajaxToolkit:ModalPopupExtender ID="MPOPTreatProc1" runat="server" BehaviorID="MPE20"
            BackgroundCssClass="modalBackground" RepositionMode="None" TargetControlID="btnChngPwd"
            PopupControlID="Panel_Message20" CancelControlID="btnTreatPCancel1" X="480" Y="250" />
        <asp:Panel ID="Panel_Message20" runat="server" Style="display: none; background-color: White; border-color: Black; width: 500px;"
            HorizontalAlign="center">
            <table width="100%">
                <tr>
                    <td align="center" style="padding-left: 40px">
                        <asp:Label ID="lbltitle" Text="Change Password" runat="server" CssClass="Popup_Heading" />
                    </td>
                    <td align="right">
                        <asp:ImageButton ID="btnTreatPCancel1" ImageUrl="~/Images_V2/HSTPAResp/CloseIcon.jpg"
                            Width="20" Height="20" runat="server" OnClientClick="return clearfields();" />
                    </td>
                </tr>
                <tr>
                    <td class="content" align="center" colspan="2">
                        <table class="tbl-chngPwd-content">
                            <tr>
                                <td class="Contentstyle_withColor" style="width: 35%">User Id</td>
                                <td style="width: 75%">
                                    <asp:Label ID="Lbluseridhosp" runat="server" Font-Size="12px" ForeColor="Black" Style="font-family: Arial, Helvetica, sans-serif;"
                                        CssClass="content"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="Contentstyle_withColor">Old Password <sup>*</sup></td>
                                <td align="left">
                                    <asp:TextBox ID="TxtOldPassword" runat="server" TextMode="Password" MaxLength="20"
                                        Width="90%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="Contentstyle_withColor">New Password<sup>*</sup></td>
                                <td align="left">
                                    <asp:TextBox ID="TxtPassword" runat="server" TextMode="Password" MaxLength="20" Width="90%"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td class="Contentstyle_withColor">Confirm New Password<sup>*</sup></td>
                                <td align="left">
                                    <asp:TextBox ID="TxtRePassword" runat="server" TextMode="Password" MaxLength="20"
                                        Width="90%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="Contentstyle_withColor">Security Question<sup>*</sup></td>
                                <td align="left">
                                    <asp:DropDownList ID="DDLSecQuestion" runat="server" Width="90%" CssClass="content"
                                        AutoPostBack="false">
                                    </asp:DropDownList></td>
                            </tr>
                            <tr>
                                <td class="Contentstyle_withColor">Security Answer<sup>*</sup></td>
                                <td align="left">
                                    <asp:TextBox ID="TxtSecAnswer" runat="server" Width="90%" MaxLength="60"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" align="center">
                                    <asp:Button ID="BtnUpdateAccount" runat="server" Style="background-image: url('../Images_V2/save_changes.jpg')"
                                        Width="149px" Height="29px" ToolTip="Click to Save" OnClick="BtnUpdateAccount_Click"
                                        OnClientClick="return ValidateOtherReport();" /></td>
                            </tr>
                        </table>
                        <asp:Label ID="LBLMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                    </td>
                </tr>
            </table>
        </asp:Panel>


        <div class="powered-by">
            <table id="tblScrolling" cellspacing="1" class="contentNews" cellpadding="0" border="0" runat="server">
                <tr id="Tr_ImpNews" runat="server" style="height: 20%">
                    <td style="width: 6%;" rowspan="3" id="td1" runat="server" align="left">
                        <img src="../NewUI_V4/img/News.png" style="border: 0; height: 50px; width: 50px" />
                    </td>
                    <td style="width: 8.5%; height: 2%; color: #1b6599 !important;" rowspan="3" id="td_News" runat="server" align="right"></td>
                    <td id="cellScrollImp" runat="server" style="width: 75.5%"></td>
                    <td style="width: 10%; color: #1b6599; text-align: center;" rowspan="3" id="td_NewsPneding" runat="server"></td>
                </tr>
                <tr id="Tr_RegNews" runat="server" style="background-color: #1b6599 !important; height: 30%;">
                    <td id="cellScrollReg" runat="server" style="width: 70%"></td>
                </tr>
                <tr id="rowScrolling" style="background-color: #1b6599 !important; height: 30%;" runat="server">
                    <td id="cellScrolling" runat="server" style="width: 70%;"></td>
                </tr>
            </table>
        </div>
    </form>

    <script type="text/javascript">
        function ValidateOtherReport() {

            if (document.getElementById('<%=TxtOldPassword.ClientID%>').value.length < 3) {
                alert("Please enter old password.");
                document.getElementById('<%=TxtOldPassword.ClientID%>').focus();
                return false;
            }
            else {
                var Ifscode = document.getElementById('<%=TxtOldPassword.ClientID %>').value;
                var str = "<";
                var str1 = "/>";
                var str2 = "--";
                var str3 = ";";
                if ((Ifscode.indexOf(str) >= 0) || (Ifscode.indexOf(str1) >= 0) || (Ifscode.indexOf(str2) >= 0) || (Ifscode.indexOf(str3) >= 0)) {
                    alert("old password Contains Invalid Character  !!");
                    document.getElementById("<%=TxtOldPassword.ClientID%>").value = "";
                    document.getElementById("<%=TxtOldPassword.ClientID%>").focus();

                    return false;
                }

            }

            if (document.getElementById('<%=TxtPassword.ClientID%>').value.length < 5) {
                alert("Please enter new password.");
                document.getElementById('<%=TxtPassword.ClientID%>').focus();
                return false;
            }
            else {
                var Ifscode = document.getElementById('<%=TxtPassword.ClientID %>').value;
                var str = "<";
                var str1 = "/>";
                var str2 = "--";
                var str3 = ";";
                if ((Ifscode.indexOf(str) >= 0) || (Ifscode.indexOf(str1) >= 0) || (Ifscode.indexOf(str2) >= 0) || (Ifscode.indexOf(str3) >= 0)) {
                    alert("New password Contains Invalid Character  !!");
                    document.getElementById("<%=TxtPassword.ClientID%>").value = "";
                    document.getElementById("<%=TxtPassword.ClientID%>").focus();
                    return false;
                }

            }

            if (document.getElementById('<%=TxtRePassword.ClientID%>').value.length < 5) {
                alert("Please enter confirm password.");
                document.getElementById('<%=TxtRePassword.ClientID%>').focus();
                return false;
            }
            else {
                var Ifscode = document.getElementById('<%=TxtRePassword.ClientID %>').value;
                var str = "<";
                var str1 = "/>";
                var str2 = "--";
                var str3 = ";";
                if ((Ifscode.indexOf(str) >= 0) || (Ifscode.indexOf(str1) >= 0) || (Ifscode.indexOf(str2) >= 0) || (Ifscode.indexOf(str3) >= 0)) {
                    alert("Confirm password Contains Invalid Character  !!");
                    document.getElementById("<%=TxtRePassword.ClientID%>").value = "";
                    document.getElementById("<%=TxtRePassword.ClientID%>").focus();
                    return false;
                }

            }

            if (document.getElementById('<%=TxtSecAnswer.ClientID%>').value.trim().length == 0) {
                alert("Please Enter valid Security Answer !!");
                document.getElementById('<%=TxtSecAnswer.ClientID%>').value = '';
                document.getElementById('<%=TxtSecAnswer.ClientID%>').focus();
                return false;
            }
            else {
                var Ifscode = document.getElementById('<%=TxtSecAnswer.ClientID %>').value;
                var str = "<";
                var str1 = "/>";
                var str2 = "--";
                var str3 = ";";
                if ((Ifscode.indexOf(str) >= 0) || (Ifscode.indexOf(str1) >= 0) || (Ifscode.indexOf(str2) >= 0) || (Ifscode.indexOf(str3) >= 0)) {
                    alert("Security Answer Contains Invalid Character  !!");
                    document.getElementById("<%=TxtSecAnswer.ClientID%>").value = "";
                    document.getElementById("<%=TxtSecAnswer.ClientID%>").focus();
                    return false;
                }

            }

            return true;
        }





        function clearfields() {
            document.getElementById("<%=TxtOldPassword.ClientID%>").value = "";
            document.getElementById("<%=TxtPassword.ClientID%>").value = "";
            document.getElementById("<%=TxtRePassword.ClientID%>").value = "";
            document.getElementById("<%=TxtSecAnswer.ClientID%>").value = "";
            document.getElementById("<%=LBLMessage.ClientID%>").innerHTML = "";

        }
        function ShowChangePassword() {
            $find('MPE20').show();
            var pnlPopup = $get('<%= this.Panel_Message20.ClientID %>');
            var x = 200;
            var y = document.body.scrollHeight;
            Sys.UI.DomElement.setLocation(pnlPopup, x, 500);
            return false;
        }


    </script>
    <script src="../NewUI_V4/js/DesktopNotification.js?1.1.4"></script>

    <script type="text/javascript">


        function CharValidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            var returnValue = false;

            // Allow alphabetic characters (65-90 for uppercase, 97-122 for lowercase) and Backspace (8)
            if ((keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) || (keyCode == 8))
                returnValue = true;

            // For Internet Explorer
            if (navigator.appName.indexOf('Microsoft') != -1)
                window.event.returnValue = returnValue;

            return returnValue;
        }

        function NumValidate_Mob(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
                returnValue = true;
            if (navigator.appName.indexOf('Microsoft') != -1)
                window.event.returnValue = returnValue;
            return returnValue;
        }
        function toggleSidebar() {
            // var sidebar = document.getElementById("sidebar");

            // Toggle visibility by setting width to 0 or the initial width
            var icon = document.getElementById("ctl00_CloseSidebar");
            if (icon) {
                icon.click();
            }
        }

    </script>
</body>









</html>
