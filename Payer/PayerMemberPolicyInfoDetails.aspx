<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerMemberPolicyInfoDetails.aspx.cs" Inherits="Payer_PayerMemberPolicyInfoDetails" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Member Policy details</title>

    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />--%>
    <%--<link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />--%>
    <script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <style>
        .bg-header {
            background-color: white; /* Light background color */
            padding-left: 10px;
        }

        .form-textbox-label {
            display: inline-block; /* Change to inline-block to auto-expand based on content */
            padding: 0.4rem;
            border: 1px solid #ccc;
            border-radius: 25px; /* Adjust for more or less curvature */
            background-color: white;
            color: #333;
            width: auto; /* Allow width to auto adjust based on content */
            min-width: 95%; /* Ensure it stretches to at least 100% width */
            box-sizing: border-box;
            margin-bottom: 0.2rem;
            min-height: 1.8rem; /* Minimum height */
            line-height: 1.2; /* Adjust line-height to fit content */
            font-weight: 500;
            text-align: left; /* Center text horizontally */
            white-space: normal; /* Allow text to wrap */
            word-wrap: break-word; /* Break long words if necessary */
            font-family: Verdana;
            font-size: 0.75rem;
        }


        .row {
            padding-left: 5px;
        }

        .medium {
            width: 150%;
        }

        #searchtab {
            list-style-type: none; /* Remove default list styling */
            padding: 0;
            margin: 0;
            display: flex; /* Align list items horizontally */
            justify-content: center; /* Center items horizontally */
        }

            #searchtab li {
                margin: 0 10px; /* Space between buttons */
            }

            #searchtab a {
                display: inline-block;
                padding: 4px 15px; /* Size of the button */
                text-decoration: none; /* Remove underline */
                color: black; /* Text color */
                background-color: #6CB4EE;
                border-color: #007bff;
                border-radius: 5px; /* Rounded corners */
                border: 1px solid #007bff; /* Border color */
                font-size: 10px; /* Font size */
                text-align: center; /* Center text */
                transition: background-color 0.3s, border-color 0.3s; /* Smooth transition for hover effects */
                color: white;
            }

                #searchtab a:hover {
                    background-color: #0056b3; /* Darker button color on hover */
                    border-color: #376280; /* Border color on hover */
                }

        .button {
            display: inline-block;
            padding: 5px 10px; /* Reduced padding to decrease height */
            font-size: 14px;
            font-weight: bold;
            color: white;
            background-color: #3b6d9a; /* Blue background */
            text-align: center;
            text-decoration: none; /* Remove underline */
            border-radius: 25px; /* Increased border-radius for more curve */
            border: 1px solid transparent; /* Optional: border for styling */
            transition: background-color 0.3s, transform 0.2s;
        }

        .image-left {
            flex: 0 0 auto; /* Prevent the image from growing or shrinking */
            max-width: 30%; /* Limit the width of the left image */
            margin-right: 20px; /* Spacing between left image and center image */
            /*padding-left:10px;*/
        }

        .image-center {
            display: flex; /* Center image horizontally */
            justify-content: center; /* Center image horizontally */
            align-items: center; /* Center image vertically */
            height: 70%; /* Or set a specific height */
            margin-right: 150px;
            padding-right: 250px;
        }

        .gridView {
            font-size: 12px;
        }

        .imageButton {
            height: 24px;
            width: 23px;
        }

        .search-container {
            position: relative;
            display: inline-block;
            width: 100%; /* Adjust width as needed */
        }

            .search-container .form-control {
                width: 100%; /* Ensure the textbox takes full width of the container */
                padding-right: 40px; /* Provide space for the image */
                box-sizing: border-box; /* Include padding in the element's total width and height */
            }

            .search-container .imageButton {
                position: absolute;
                right: 10px; /* Adjust the spacing from the right edge */
                top: 50%;
                transform: translateY(-50%);
                border: none;
                background: transparent;
                cursor: pointer; /* Change cursor to pointer to indicate it's clickable */
            }

        .container-wrapper {
            padding-left: 0px;
        }

        .form-label {
            font-family: Cambria;
            font-weight: bold;
        }

        .form-textbox-label1 {
            display: inline-block; /* Allows the element to expand based on its content */
            padding: 0.5rem 1rem; /* Adds padding for a more substantial feel */
            border: 1px solid #ccc; /* Light gray border for a subtle, classic look */
            border-radius: 15px; /* Slightly rounded corners for a nostalgic touch */
            background-color: #ffffff; /* A soft, off-white background color */
            color: #333; /* Dark text color for readability */
            width: 98%; /* Width adjusts based on content */
            min-width: 200px; /* Minimum width to ensure it’s large enough */
            box-sizing: border-box; /* Includes padding and border in the element’s total width and height */
            margin-bottom: 0.5rem; /* Space below the element */
            min-height: 2rem; /* Minimum height for better vertical spacing */
            line-height: 1.5; /* Adjust line-height for improved text readability */
            font-weight: 400; /* Normal font weight for a classic appearance */
            text-align: left; /* Center text horizontally */
            white-space: normal; /* Allows text to wrap onto multiple lines */
            word-wrap: break-word; /* Ensures long words break properly */
            font-family: Verdana; /* Uses Cambria or a serif font for a nostalgic feel */
            font-size: 0.85rem; /* Slightly larger font size for readability */
        }
    </style>

    <script>

        function validateAdvSeachControl() {
            var IsValid = false;
            if (document.getElementById('txtSearchURN').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('txtSearchRationCArd').value.length > 0) {
                IsValid = true;
            }

            if (!IsValid) {
                alert("Please Enter correct value for search");
            }

            if (IsValid && document.getElementById('<%=txtSearchURN.ClientID %>').value.length > 0 && document.getElementById('<%=txtSearchURN.ClientID %>').value.length != 22) {
                alert("Please Enter URN (22 digit)");
                IsValid = false;
            }

            if (IsValid && document.getElementById('txtSearchURN').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtSearchURN.ClientID%>").value, "Invalid Input in URN");
            }

            if (IsValid && document.getElementById('txtSearchRationCArd').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtSearchRationCArd.ClientID%>").value, "Invalid Input in RationCard");
            }

            return IsValid;
        }
    </script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.loction!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        <header style="height: 80px;">
            <div class="header">
                <div class="container-fluid">
                    <div class="row text-align-center" style="height: 80px;">
                        <div class="col-1"></div>
                        <div class="col-1 align-content-center">
                            <div class="logo" style="height: 100%;">
                                <img src="../NewUI_V4/img/Logo.png" style="height: 80px; width: 80px;" alt="Mizoram Logo" id="hconlogo" runat="server" />
                            </div>
                        </div>
                        <div class="col-8">
                            <div class="header-text align-content-center" style="height: 100%;">
                                Mizoram State Health Care Society, Government of Mizoram
                            </div>
                        </div>
                        <div class="col-2" style="height: 100%;">
                        </div>
                    </div>
                </div>
            </div>
        </header>
        <br />
        <div class="form-header">
            Beneficiary Search            
        </div>
        <div class="card-body" style="padding-top: 0px; padding-bottom: 0px">
            <div class="row" style="padding-bottom: 10px;">
                <div class="col-sm-3  ">
                    <label for="lblUrnNo" class="form-label">URN No. </label>
                    <div class="search-container">
                        <asp:TextBox ID="txtSearchURN" runat="server" MaxLength="100" CssClass="form-control medium"></asp:TextBox>
                        <asp:ImageButton ID="ImageButton1" runat="server" CssClass="imageButton" ImageUrl="../NewUI_V4/img/search_1.jpg" OnClick="btnSearch_Click" OnClientClick="return validateAdvSeachControl();" />
                    </div>
                </div>
                <div class="col-sm-3 offset-2">
                    <label for="lblRationCard" class="form-label">Ration Card Number </label>
                    <div class="search-container">
                        <asp:TextBox ID="txtSearchRationCArd" runat="server" MaxLength="100" CssClass="form-control medium"></asp:TextBox>
                        <asp:ImageButton ID="ImageButton2" runat="server" CssClass="imageButton" ImageUrl="../NewUI_V4/img/search_1.jpg" OnClick="btnSearch_Click" OnClientClick="return validateAdvSeachControl();" />
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-5">
                    <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-12">
                    <div class="card-header" style="padding-top: 1px !important">
                        <a>Beneficiary Detail</a>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-6 ">
                    <div class="row">
                        <div class="col-sm-6">
                            <label for="lblCardHolderName" class="form-label fw-bold">Card Holder URN Number</label>
                            <asp:Label ID="lblURN" runat="server" class="form-textbox-label"></asp:Label>
                        </div>
                        <div class="col-sm-6">
                            <label for="lblRationCardno" class="form-label">Card Holder Ration Card Number</label>
                            <asp:Label ID="lblRationCard" runat="server" class="form-textbox-label"></asp:Label>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-6">
                            <label for="lblpmjayb" class="form-label">PMJAY Beneficiary</label>
                            <asp:Label ID="lblPMJAY" runat="server" class="form-textbox-label"></asp:Label>
                        </div>
                        <div class="col-sm-6">
                            <label for="lblpmjayb" class="form-label">Card Holder Name</label>
                            <asp:Label ID="lblName" runat="server" class="form-textbox-label"></asp:Label>
                            <asp:Label ID="lblNameTamil" runat="server" Visible="false" class="form-textbox-label"></asp:Label>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-6">
                            <label for="lblGender1" class="form-label">Gender</label>
                            <asp:Label ID="lblGender" runat="server" class="form-textbox-label"></asp:Label>
                        </div>
                        <div class="col-sm-6">
                            <label for="lblentrolldate1" class="form-label">Enrolled Date</label>
                            <asp:Label ID="lblentrolldate" runat="server" class="form-textbox-label"></asp:Label>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-sm-12">
                            <label for="lblAdress1" class="form-label">Address</label>
                            <asp:Label ID="lblAdress" runat="server" class="form-textbox-label1"></asp:Label>
                        </div>

                    </div>


                </div>
                <div class="col-sm-2 offset-3 " style="padding-top: 5px">
                    <iframe src="" id="a_Photo" style="border: 0" height="100%" runat="server" width="225px"></iframe>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-3">
                    <label for="lblPolicySum1" class="form-label">Policy Sum Assured</label>
                    <asp:Label ID="lblPolicyStart" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblPolicyEnd" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblPolicySum" runat="server" class="form-textbox-label"></asp:Label>
                </div>
                <div class="col-sm-3">
                    <label for="lblTotalClaimedAmt1" class="form-label">Total Claims Approved Amount</label>
                    <asp:Label ID="lblTotalClaimedAmt" runat="server" class="form-textbox-label"></asp:Label>
                </div>
                <div class="col-sm-3">
                    <label for="lblTotalPreauthAmt1" class="form-label">Total Preauth Approved Amount</label>
                    <asp:Label ID="lblTotalPreauthAmt" runat="server" class="form-textbox-label"></asp:Label>
                </div>
                <div class="col-sm-3">
                    <label for="lblTotalBalanceAmt1" class="form-label">Remaining Sum Assured</label>
                    <asp:Label ID="lblTotalBalanceAmt" runat="server" class="form-textbox-label"></asp:Label>
                </div>

            </div>
            <div class="row">
                <div class="col-5 offset-5" style="padding-bottom: 5px">
                    <a id="a_card" runat="server" target="_blank" class="btn btn-primary" visible="false">Generate e-card</a>
                </div>
            </div>
            <div class="row">
                <div class="col-5 offset-1">
                    <div class="row bg-dark-alt">
                        <div class="col-sm-6">
                        </div>
                        <div class="col-sm-6">
                        </div>
                    </div>
                </div>

                <div class="col-sm-3 offset-9" style="display: none;">
                    <label for="lblNote" class="form-label">* LT-ET-Ramya font should be installed </label>
                </div>
            </div>
            <div class="row">
                <div class="card-header">
                    <ul id="searchtab" style="text-align: center; font-size: 10px;">
                        <li><a href="#" rel="searchtab1">Member Details</a></li>
                        <li><a href="#" rel="searchtab2">Preauth</a></li>
                        <li><a href="#" rel="searchtab3">Claims</a></li>
                    </ul>
                </div>
            </div>
            <div class="row" id="searchtab1" runat="server" style="padding-top: 5px">
                <div class="col-sm-12">
                    <asp:GridView CssClass="gridView" ID="GVPolicyMember" runat="server" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                        <Columns>
                            <asp:BoundField DataField="MEMBERNAME" HeaderText="Member Name in English" />
                            <asp:BoundField DataField="APPLICANTNAME_V" HeaderText="Member Name in Hindi" />
                            <asp:BoundField DataField="AGE" HeaderText="Age" />
                            <asp:BoundField DataField="GENDER" HeaderText="Gender" />
                            <asp:BoundField DataField="RELATION_EMP" HeaderText="Relation" />
                            <%-- <asp:BoundField DataField="CLAIMAMT" HeaderText="Claimed Amt." />--%>
                        </Columns>
                        <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                    </asp:GridView>
                </div>
            </div>
            <div class="row" id="searchtab2" runat="server" style="padding-top: 10px">
                <div class="col-sm-12 ">
                    <asp:Label ID="Label1" runat="server" CssClass="bluecontentbold"></asp:Label>
                    <asp:GridView CssClass="gridView" ID="GVPreAuth" runat="server" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                        <Columns>
                            <asp:HyperLinkField DataTextField="REFNO" HeaderText="Ref Id" Target="_top" />
                            <asp:BoundField DataField="PR_NAME" HeaderText="Patient" />
                            <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" />
                            <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App. Amt." />
                            <asp:BoundField DataField="PREAUTHSTATUS" HeaderText="Status">
                                <ItemStyle ForeColor="RoyalBlue" />
                            </asp:BoundField>
                            <asp:BoundField DataField="DATETIME" HeaderText="Submit Time" />
                            <asp:BoundField DataField="AUTHORIZEDTIME" HeaderText="Process Time" />
                        </Columns>
                        <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                    </asp:GridView>
                </div>
            </div>
            <div class="row" id="searchtab3" runat="server" style="padding-top: 10px">
                <div class="col-sm-12">
                    <asp:Label ID="Label2" runat="server" CssClass="bluecontentbold"></asp:Label>
                    <asp:GridView CssClass="gridView" ID="GVClaim" runat="server" DataKeyNames="REFNO" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                        <Columns>
                            <asp:HyperLinkField DataTextField="REFNO" HeaderText="Ref ID" Target="_top" />
                            <asp:BoundField DataField="PR_NAME" HeaderText="Patient" />
                            <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" />
                            <asp:BoundField DataField="BILLTOT" HeaderText="Bill Amt." />
                            <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="App. Amt." />
                            <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Status">
                                <ItemStyle ForeColor="RoyalBlue" />
                            </asp:BoundField>
                            <asp:BoundField DataField="CLAIMSUBTIME" HeaderText="Submit Time" />
                            <asp:BoundField DataField="CLAIMPROTIME" HeaderText="Process Time" />
                        </Columns>
                        <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                    </asp:GridView>
                </div>
            </div>
            <div class="row" style="display: NONE">
                <asp:Label ID="lblVillage" runat="server"></asp:Label>
                <asp:Label ID="lblCity" runat="server"></asp:Label>
                <asp:Label ID="lblDistrict" runat="server"></asp:Label>
            </div>
        </div>


        <script type="text/javascript">
            var myprofile = new ddtabcontent("searchtab")
            myprofile.setpersist(false)
            myprofile.setselectedClassTarget("link") //"link" or "linkparent"
            myprofile.init()
        </script>
    </form>
</body>
</html>
