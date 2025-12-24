<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="BIS_Blocklist.aspx.cs" Inherits="Payer_Blocklist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

   <script type="text/javascript">
       function onUpdatingPopup() {
         

           var pnlPopup = document.getElementById('<%= pnlPopup.ClientID %>');
        if (pnlPopup) {
            pnlPopup.style.display = '';

            var gridView = document.getElementById('<%= GV_MemberDetails.ClientID %>'); // replace with correct GridView ID
            if (gridView && Sys && Sys.UI && Sys.UI.DomElement) {
                var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
                var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);

                var x = gridViewBounds.x;
                var y = gridViewBounds.y + 70;

                Sys.UI.DomElement.setLocation(pnlPopup, x, y);
            }
        }
    }

    function onUpdatedPopup() {
        var pnlPopup = document.getElementById('<%= pnlPopup.ClientID %>');
           if (pnlPopup) {
               pnlPopup.style.display = 'none';
           }
       }
   </script>

 


     

    <style>
        .bodydiv {
            position: relative;
        }

        #section1 {
            padding-top: 50px;
        }

        #section2 {
            /*padding-top: 80px;*/
        }

        #section3 {
            /* padding-top: 80px;*/
        }

        #section41 {
            /*padding-top: 80px;*/
        }

        #section42 {
            /* padding-top: 80px;*/
        }

        header {
            padding-top: 70px; /* Adjust this based on the height of your navbar */
        }

        .navbar {
            position: fixed;
            top: 0;
            width: 100%;
            z-index: 9999;
        }

        .container {
            padding-top: 20px;
        }

        .form-check input[type="radio"] {
            margin-right: 5px !important; /* Adjust the space between radio buttons */
        }

        .form-check label {
            padding-right: 10px !important; /* Adjust padding between the items */
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">

    <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px;">
        <div class="container-fluid justify-content-center" style="width: 100%;">
            <div class="formheader-mizoram">
                <h3>Blacklisting/Whitelisting</h3>
            </div>
        </div>
    </header>
    <!-- Your page content goes here -->
    <div class="bodydiv" style="margin-top: 25px;" data-spy="scroll" data-target=".navbar" data-offset="100">

        <%--  <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_MemberModel" runat="server" TargetControlID="Upl_MemberModel">
            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
        <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>--%>
        <%--<ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_PlanPayment" runat="server" TargetControlID="Upl_PlanPayment">
        <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
        <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>--%>

        <asp:UpdatePanel ID="Upl_Message" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="modal fade" id="alertModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
                    <div class="modal-dialog" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <p class="modal-title textAlignCenter" style="float: left; color: #BA4A00">
                                    <b>Notification</b>
                                </p>
                                <button type="button" class="align-content-end" data-dismiss="modal" onclick="HideMessage();" style="background: none; border: none; color: black; float: right;">❌</button>
                            </div>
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
                                <button id="BtnAlert_Close" type="button" class="btn btn-secondary" data-dismiss="alert" aria-label="OK" onclick="HideMessage();">OK</button>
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
                <asp:AsyncPostBackTrigger ControlID="BtnSave" />
            </Triggers>
        </asp:UpdatePanel>


        <asp:UpdatePanel ID="Upl_Member" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div id="section2" data-target=".navbar" data-offset="0">
                    <div id="Div_MemberVerify" runat="server" class="container-fluid card" visible="true">
                        <div class="card-header">
                            <a>Enrollment Search</a>
                        </div>
                        <div class="card-body">
                            <div class="row">

                                <%--<div class="col-sm-3 ">
                                    <label for="txtURN" class="form-label small">Aadhar Number</label>
                                    <asp:TextBox ID="txtURN" runat="server" MaxLength="15" CssClass="form-control medium"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblrationcard" class="form-label small">Family ID</label>
                                    <asp:TextBox ID="txtRationCard" runat="server" MaxLength="22" CssClass="form-control medium"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblBeneficiaryName" class="form-label small">MUHCS ID</label>
                                    <asp:TextBox ID="txtMuhcs" runat="server" MaxLength="22" CssClass="form-control medium"></asp:TextBox>
                                </div>--%>
                                <div class="col-sm-3">
                                    <label for="Ddl_VCategory" class="form-label small"><b>Search By</b></label>
                                    <asp:DropDownList ID="Ddl_VCategory" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="Txt_VRefID" class="form-label small">&nbsp;</label>
                                    <div class="d-flex">
                                        <asp:TextBox ID="Txt_VRefID" runat="server" MaxLength="12" CssClass="form-control small"></asp:TextBox>
                                        <asp:ImageButton ID="Btn_VSearch" runat="server" Style="border-start-end-radius: 5px; border-end-end-radius: 5px;" ImageUrl="~/images/ICONS/Icon_Search.png" BackColor="#e8e8e8" ToolTip="Click to search details" OnClick="btnAdvSearch_Click" />
                                    </div>
                                </div>
                            </div>
                            <%-- <div class="row">                       
                                <div class="col-sm-3 mt-auto">
                                    <asp:Button ID="btnAdvSearch" runat="server" OnClientClick="return validateAdvSeachControl();" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="btnAdvSearch_Click" />&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="BtnReset" runat="server" Text="Reset" CssClass="btn btn-secondary btn-sm" OnClick="BtnReset_Click" />
                                </div>
                            </div>  --%>
                        </div>
                    </div>
                </div>
                <div id="section3">
                    <%--<div class="formheader-mizoram" >Section 3</div>--%>
                    <div id="Div_MemberDetails" runat="server" class="container-fluid card" visible="false">
                        <div class="card-header">
                            <a>Member Details</a>
                            <a id="Div_VEnrollID" runat="server" visible="false">(Enrollment ID :
                                <asp:Label ID="Lbl_VEnrollID" runat="server" MaxLength="50" CssClass="form-label small"></asp:Label>)</a>
                        </div>
                        <div class="card-body">
                            <div class="row" style="overflow-x: auto !important; max-height: 200px; overflow-y: scroll;">
                                <%--                        <div class="col-sm-12">
                            <asp:UpdatePanel ID="Upl_MemberDetails" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>--%>
                                <asp:GridView ID="GV_MemberDetails" runat="server" Width="100%" CssClass="custom-grid display" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" OnRowCommand="GV_MemberDetails_RowCommand" OnRowDataBound="GV_MemberDetails_RowDataBound"
                                    DataKeyNames="ENROLLMENT_ID,OFF_ENROLLMENT_ID,MEMBER_ID,MEMBER_NAME,FATHER_NAME,GENDER_CODE,GENDER
                                        ,RELATION_CODE,RELATION,MOTHER_NAME,DOB,Age,MOBILE_NO,AADHAAR_NO,FAMILY_ID,SOURCE_TYPE,SOURCE_ID,STATE_CODE,DISTRICT_CODE
                                        ,SUBDISTRICT_CODE,BLOCK_CODE,VILLAGE_CODE,ADDRESS,PINCODE,EKYC_STATUS,MUCHS_ID,PMJAY_ID,ABHA_ID,ENROLLMENT_STATUS,ENROLLMENT_BLOCKED"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <%--    <asp:GridView ID="GV_MemberDetails" runat="server" Width="100%" CssClass="custom-grid display" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" OnRowCommand="GV_MemberDetails_RowCommand" OnRowDataBound="GV_MemberDetails_RowDataBound"
                                    DataKeyNames="MEMBER_REGISTRATION_NO,MEMBER_NAME,FATHERSPOUSE_NAME,Age,GENDER,MOBILE_NO,AADHAR_NO">--%>
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                SN
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelect" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--  <asp:BoundField DataField="MEMBER_REGISTRATION_NO" HeaderText="Enrollment ID"></asp:BoundField>--%>
                                        <asp:BoundField DataField="MEMBER_ID" HeaderText="Member ID"></asp:BoundField>
                                        <%--  <asp:BoundField DataField="MEMBER_REGISTRATION_NO" HeaderText="Member ID"></asp:BoundField>--%>
                                        <asp:BoundField DataField="MEMBER_NAME" HeaderText="Name"></asp:BoundField>
                                        <asp:BoundField DataField="FATHER_NAME" HeaderText="Father/Spouse Name"></asp:BoundField>
                                        <asp:BoundField DataField="RELATION" HeaderText="Relation"></asp:BoundField>
                                        <asp:BoundField DataField="Age" HeaderText="Age"></asp:BoundField>
                                        <asp:BoundField DataField="GENDER" HeaderText="Gender"></asp:BoundField>
                                        <asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile Number"></asp:BoundField>
                                        <asp:BoundField DataField="MUCHS_ID" HeaderText="MUHCS ID"></asp:BoundField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("ENROLLMENT_BLOCKED").ToString() == "Y" ? "Blacklisted" : "Whitelisted" %>' ForeColor='<%# Eval("ENROLLMENT_BLOCKED").ToString() == "N" ? System.Drawing.Color.Green : System.Drawing.Color.Red %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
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
                                    <%-- <HeaderStyle CssClass="form-label small" />
                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                </asp:GridView>

                            </div>
                        </div>
                    </div>
                </div>

                <div id="section4">
                    <div id="Div_RemarkDetails" runat="server" class="container-fluid card" visible="false">
                        <div class="card-header">
                            <a>Remark Details</a>
                        </div>
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="lblStatus" class="form-label small">Status<sup style="color: red;">*</sup></label>
                                    <asp:DropDownList ID="ddl_Status" runat="server" Width="98%" CssClass="form-select small" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3" runat="server" id="divReason">
                                    <label for="lblStatus" class="form-label small">Reason<sup style="color: red;">*</sup></label>
                                    <asp:DropDownList ID="ddl_Reason" runat="server" Width="98%" CssClass="form-select small" OnSelectedIndexChanged="ddlReason_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-5">
                                    <label for="TextBox1" class="form-label small">Remarks<sup style="color: red;">*</sup></label>
                                    <asp:TextBox ID="txtReason" runat="server" MaxLength="250" CssClass="form-control custom-textbox" TextMode="MultiLine" Placeholder="Please provide the reason here..." />
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="BtnSave" runat="server" Text="Submit" CssClass="btn btn-primary btn-sm" OnClick="BtnSave_OnClick" Visible="false" />
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
       <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_EnrollResponse" runat="server" TargetControlID="Upl_Member">
    <Animations>
        <OnUpdating>
            <Parallel duration="0">
                <ScriptAction Script="onUpdatingPopup();" />
            </Parallel>
        </OnUpdating>
        <OnUpdated>
            <Parallel duration="0">
                <ScriptAction Script="onUpdatedPopup();" />
            </Parallel>
        </OnUpdated>
    </Animations>
</ajaxToolkit:UpdatePanelAnimationExtender>

    </div>
    <asp:Panel ID="pnlPopup" runat="server" Style="display: none;" ClientIDMode="Static">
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
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <br />

</asp:Content>
