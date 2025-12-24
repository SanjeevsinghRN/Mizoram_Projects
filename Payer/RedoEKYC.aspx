<%@ Page Language="C#"  MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="RedoEKYC.aspx.cs" Inherits="Payer_RedoEKYC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/bootstrap.min.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <%--<link href="../Content/bootstrap_3.4.1.min.css" rel="stylesheet" />--%>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" rel="stylesheet">
    <style>
        .fw-small {
            width: 75px;
        }

        .datepicker {
            border-radius: 15px;
            padding-left: 8px;
            font-size: 0.9rem;
            padding: 0;
            width: 300px;
            border: 1px solid lightgrey;
        }

        body {
            overflow: scroll !important;
            padding-right: 10px !important;
        }

        #godown {
            height: 60px;
        }
    </style>
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.2.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
    <%--<script type="text/javascript" src="https://www.google.com/jsapi"></script>--%>
    <script type="text/javascript" src="../js/google_jsapi.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>

    <script src="../jquery-1.8.2.js"></script>
    <script src="../mfs100.js"></script>
   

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
     <script type="text/javascript" language="javascript">
         function onUpdating() {
             var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
              var gridView = $get('<%= this.GV_MemberDetails.ClientID %>');
            pnlPopup.style.display = '';
            var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
            var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);
            var x = gridViewBounds.x;
            var y = gridViewBounds.y + 70;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);

        }

        function onUpdated() {
             var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
             pnlPopup.style.display = 'none';
         }
         function Decrement() {
             CounterStart--;
             if (CounterStart <= 0) { onUpdated(); }
             else { setTimeout('Decrement()', 100); }
         }
         function openInNewTab(url) {
             window.open(url, '_blank');
         }
         function openPopup(url) {
             window.open(url, 'popupWindow', 'height=600,width=800,left=200,top=100,resizable=yes,scrollbars=yes,toolbar=no,menubar=no,location=no,directories=no,status=yes');
         }
     </script>
    <%--Page Client Events--%>
    <script type="text/javascript">
        function PlanChanged() {
            //var selectedValue = radioButtonListvalue;
            alert("You selected: ");
            //document.getElementById("Div_PaymentMode").style.display = "block";
            //document.getElementById("Div_PayPremium").style.display = "block";

            //switch (selectedValue) {
            //    case 'G':
            //        //console.log("General Plan selected.");
            //        break;
            //    case 'S':
            //        //console.log("Standard Plan selected.");
            //        break;
            //    case 'P':
            //        //console.log("Private Plan selected.");
            //        break;
            //    default:
            //        //console.log("No plan selected.");
            //        break;
            //}
        }
        function ShowHide_eKycPopup(type) {
            if (type == "S") {
                $('#Model_eKyc').modal("show");
            }
            else if (type == "H") {
                $('#Model_eKyc').modal("hide");
                $('.modal-backdrop').remove();
            }
            onUpdated();
            //document.getElementById("Model_AddMember").modal("show");
        }
        function showMessage(message) {
            // Set the message in the label inside the div
            document.getElementById('<%= Lblmsg.ClientID %>').innerText = message;
            //alert(message);
            // Show the modal
            $('.modal-backdrop').remove();
            $('#alertModal').modal('show');
            onUpdated();
            return false;
        }
        function HideMessage() {
            $('#alertModal').modal('hide');
        }
        function HideModel_eKyc() {
            $('#Model_eKyc').modal('hide');
        }
      
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <header class="navbar navbar-default navbar-fixed-top" style="margin-top: 90px; padding-bottom: 0px !important;">
        <div class="container-fluid" style="background: #fff; border-bottom: 3px solid #0098c2;">
            <div class="formheader-mizoram">Redo Ekyc</div>
        </div>
        <div class="container-fluid" style="background: #fff;">
            <nav class="navbar navbar-inverse" style="display: none;">

                <%--    <div class="navbar-header">
        <button type="button" class="navbar-toggle" data-toggle="collapse" data-target="#myNavbar">
          <span class="icon-bar"></span>
          <span class="icon-bar"></span>
          <span class="icon-bar"></span>                        
      </button>
      <a class="navbar-brand" href="#">WebSiteName</a>
    </div>--%>
                <div class="collapse navbar-collapse" id="myNavbar" style="padding: 0px !important;">
                    <ul class="nav navbar-nav" style="padding: 0px !important;">
                        <li style="padding: 0px !important;"><a href="#section1" style="padding: 0px !important;">Section 1</a></li>
                        <li style="padding: 0px !important;"><a href="#section2" style="padding: 0px !important;">Section 2</a></li>
                        <li style="padding: 0px !important;"><a href="#section3" style="padding: 0px !important;">Section 3</a></li>
                        <%--<li class="dropdown"><a class="dropdown-toggle" data-toggle="dropdown" href="#">Section 4 <span class="caret"></span></a>
                            <ul class="dropdown-menu">
                                <li><a href="#section41">Section 4-1</a></li>
                                <li><a href="#section42">Section 4-2</a></li>
                            </ul>
                        </li>--%>
                    </ul>
                </div>

            </nav>
        </div>


    </header>
    <!-- Your page content goes here -->
    <div class="bodydiv" data-spy="scroll" data-target=".navbar" data-offset="100">
        <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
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

        
       <%-- <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_EnrollResponse" runat="server" TargetControlID="Upl_EnrollResponse">
            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
        <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>--%>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_Member" runat="server" TargetControlID="Upl_Member">
            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
                    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>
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
          
        </asp:UpdatePanel>

       
        
        <asp:UpdatePanel ID="Upl_Member" runat="server" UpdateMode="Conditional">
            <ContentTemplate>         
                <div id="section2" data-target=".navbar" data-offset="0">
                    <%--<div class="formheader-mizoram" >Section 2</div>--%>       
                    <div id="Div_MemberVerify" runat="server" class="container-fluid card" visible="true">
                        <div class="card-header">
                            <a>Enrollment Search</a>
                        </div>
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
                                    <asp:ImageButton ID="Btn_VSearch" runat="server" Style="border-start-end-radius: 5px; border-end-end-radius: 5px;" ImageUrl="~/images/ICONS/Icon_Search.png" BackColor="#e8e8e8" ToolTip="Click to search details" OnClick="btnAdvSearch_Click" />
                                </div>
                            </div>
                            </div>
                            <%--<div class="row">                       
                                <div class="col-sm-3">
                                    <label for="lblmobile" class="form-label small">Mobile Number</label>
                                    <asp:TextBox ID="txtMobile" runat="server" MaxLength="22" CssClass="form-control medium"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 mt-auto">
                                    <asp:Button ID="btnAdvSearch" runat="server" OnClientClick="return validateAdvSeachControl();" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="btnAdvSearch_Click" />&nbsp;&nbsp;&nbsp;
                                 
                                </div>
                            </div>       --%>                 
                        </div>
                    </div>
                </div>
                <div id="section3">
                                  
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
                                <asp:GridView ID="GV_MemberDetails" runat="server" Width="100%" CssClass="gridView" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" OnRowCommand="GV_MemberDetails_RowCommand" OnRowDataBound="GV_MemberDetails_RowDataBound"
                                    DataKeyNames="ENROLLMENT_ID,OFF_ENROLLMENT_ID,MEMBER_ID,MEMBER_NAME,FATHER_NAME,GENDER_CODE,GENDER
                                        ,RELATION_CODE,RELATION,MOTHER_NAME,DOB,MOBILE_NO,AADHAAR_NO,FAMILY_ID,SOURCE_TYPE,SOURCE_ID,STATE_CODE,DISTRICT_CODE
                                        ,SUBDISTRICT_CODE,BLOCK_CODE,VILLAGE_CODE,ADDRESS,PINCODE,EKYC_STATUS,MUCHS_ID,PMJAY_ID,ABHA_ID,ENROLLMENT_STATUS,ENROLLMENT_BLOCKED">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                SN
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="ENROLLMENT_ID" HeaderText="Enrollment ID"></asp:BoundField>
                                        <%--<asp:BoundField DataField="MEMBER_ID" HeaderText="Member ID"></asp:BoundField>--%>
                                         <%--<asp:ButtonField CommandName="View" DataTextField="MEMBER_ID" HeaderText="Member ID" />--%>
                                        <asp:BoundField DataField="MEMBER_ID" HeaderText="Member ID" ></asp:BoundField>
                                        <asp:BoundField DataField="MEMBER_NAME" HeaderText="Name"></asp:BoundField>
                                        <asp:BoundField DataField="FATHER_NAME" HeaderText="Father/Spouse Name"></asp:BoundField>
                                        <asp:BoundField DataField="RELATION" HeaderText="Relation"></asp:BoundField>
                                        <asp:BoundField DataField="DOB" HeaderText="DOB (dd/mm/yyyy)"></asp:BoundField>
                                        <asp:BoundField DataField="GENDER" HeaderText="Gender"></asp:BoundField>
                                        <asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile Number"></asp:BoundField>
                                        <asp:BoundField DataField="EKYC_STATUS" HeaderText="eKyc Status"></asp:BoundField>
                                        <asp:BoundField DataField="MUCHS_ID" HeaderText="MUHCS ID"></asp:BoundField>                                             
                                        <asp:ButtonField CommandName="RedoKyc" Text="RedoKyc" HeaderText="RedoeKyc" ButtonType="Image"  ItemStyle-HorizontalAlign="Center" ImageUrl="~/images/ICONS/ekyc_unverified.png" ControlStyle-Height="25"  />                                 
                                        <asp:ButtonField CommandName="Refresh" Text="Refresh" HeaderText="Refresh" ButtonType="Button" Visible="false" />
                                    </Columns>
                                    <HeaderStyle CssClass="form-label small" />
                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                </asp:GridView>
                                <%--</ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="Btn_AddMemberPopup" />
                                    <asp:PostBackTrigger ControlID="Btn_AddMember" />
                                    <asp:PostBackTrigger ControlID="Btn_UpdateMember" />
                                    <asp:AsyncPostBackTrigger ControlID="GV_MemberDetails" />
                                </Triggers>
                            </asp:UpdatePanel>--%>
                            </div>
                        </div>
                    </div>
                </div>

               
            </ContentTemplate>
  
        </asp:UpdatePanel>

        <%-- Modal pop up Extender --%>
                  <asp:UpdatePanel ID="Upl_MemberModel" runat="server" UpdateMode="Conditional">
                      <ContentTemplate>
         <asp:Panel ID="pnlMemberPopup" runat="server" CssClass="modelpopup w40p" HorizontalAlign="Left" Style="display: none; text-align: left; height: auto; width: 80%; position: absolute; top: 10%; left: 50%; transform: translate(0%, -10%); z-index: 100001; border: none;">                          
                          <!-- Modal -->                          
                            <div id="Div_MemberDtls_PopUp" runat="server" visible="true" class="container-fluid">
                                <div class="card-header">
                                    <a>Basic Details</a>
                                </div>
                                <div class="card-body">
                                    <asp:HiddenField ID="Hdn_Member_Seq_ID" runat="server" />
                                    <asp:HiddenField ID="Hdn_Member_Reg_No" runat="server" />
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="Txt_EnrollmentId" class="form-label small">Enrollment Id<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_EnrollmentId" runat="server" CssClass="form-control small" onkeypress="return NumValidate(event);" onkeyup="showMe(this,event)" MaxLength="30"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_MemberID" class="form-label small">Member Ref ID<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_MemberID" runat="server" CssClass="form-control small" MaxLength="15"></asp:TextBox>
                                        </div>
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
                                          <div class="col-sm-3">
                                            <label for="Txt_MotherName" class="form-label small">Mother Name</label>
                                            <asp:TextBox ID="Txt_MotherName" runat="server" MaxLength="50" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="lblMaritalStatus" class="form-label small">DOB<sup style="color: red;">*</sup></label>
                                            <div class="input-group-row">
                                                <asp:TextBox ID="Txt_DOB" runat="server" MaxLength="15" Width="98%" CssClass="date_format form-control small" onpaste="JavaScript:return false;"></asp:TextBox>                                          
                                            </div>
                                            <div id="testdiv1" style="visibility: hidden; position: initial; background-color: #f8f8ff;" ondeactivate='date1()'></div>
                                        </div>                                    
                                        <div class="col-sm-3" style="display: none;">
                                            <label for="lblRelationwithPolicy" class="form-label small">Age<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_Age" runat="server" MaxLength="3" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_PINCode" class="form-label small">PIN Code<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_PINCode" runat="server" onkeypress="return NumValidate(event);" MaxLength="6" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <asp:Label ID="Lbl_AddMemberPopup" runat="server" />
                                    </div>                                                              
                                    <div class="row">
                                        <div class="col-sm-12 text-align-center">
                                           <asp:Button ID="Button1" runat="server" Text="Cancel" CssClass="btn btn-primary btn-sm" OnClick="btnCancel_click"  />
                                        </div>
                                    </div>
                                </div>
                            </div>
                    
                            <%--</div>--%>
                            <%--<div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                </div>--%>
                            <%--</div>
                        </div>
                    </div>--%>
                     
                        <%--<Triggers>
                            <asp:PostBackTrigger ControlID="Btn_UploadMember" />
                            <asp:PostBackTrigger ControlID="Btn_AddMember" />
                            <asp:PostBackTrigger ControlID="Btn_UpdateMember" />
                            <asp:PostBackTrigger ControlID="Btn_CloseMemberPopup" />--%>
                            <%--<asp:AsyncPostBackTrigger ControlID="GV_MemberDetails" />--%>
                            <%--                    
                    
                    <asp:AsyncPostBackTrigger ControlID="Btn_CloseMemberPopup" />
                    
                            --%>
                      <%--  </Triggers>--%>
              <ajaxToolkit:ModalPopupExtender ID="RedoEkycModalPopUpExtender" 
                                               runat="server" 
                                               TargetControlID="Lbl_AddMemberPopup" 
                                               PopupControlID="pnlMemberPopup" 
                                               BackgroundCssClass="modalBackground" />
                
                </asp:Panel>
                             </ContentTemplate>
                          </asp:UpdatePanel>
            <%-- Ahar EKYC  --%>

        <asp:UpdatePanel ID="Upl_eKyc" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <!-- Modal -->
                <div class="modal modal-xl fade" id="Model_eKyc" role="dialog">
                    <div class="modal-dialog">
                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header">
                                <div class="formheader-mizoram" class="modal-title label_head textAlignCenter fontWeightBold" style="float: left; color: #BA4A00">Online e-KYC Verification</div>
                                <button type="button" class="align-content-end" data-dismiss="modal" onclick="HideModel_eKyc();" style="background: none; border: none; font-weight: bold; color: red; float: right;">❌</button>
                            </div>
                            <div class="modal-body">
                                <%--                            <div class="card-header">
                                <a>New Member Detail</a>
                            </div>--%>
                                <div class="card-body">
                                    <div class="row">
                                        <p>
                                            I hereby declare that I am voluntarily sharing my identity information / Aadhaar Number / Virtual ID issued by UIDAI with National Health Authority (NHA) for the purpose of creating and linking my PM-JAY ID with ABHA number. I understand that upon successfully creation and linking both cards, I stand to avail benefits under Ayushman Bharat Pradhan Mantri Jan Aarogya Yojana (AB PM-JAY) and related benefits under Ayushman Bharat Digital Mission. I also authorize NHA to use my Aadhaar number / Virtual ID for performing Aadhaar based authentication with UIDAI and store my e-KYC information as per the provisions of Aadhaar Act, 2016 read with Regulations and Amendments as may be updated from time to time only for the above purpose. I understand that UIDAI will share my e-KYC (Name, Address, Age, DoB, Gender and Photograph) details with NHA on successful authentication. I also understand that my e-KYC information excluding Aadhaar number / Virtual ID / UID Token will be made available to empanelled hospitals, insurers, insurance agencies (ISAs), State Health Agencies (SHA) and entities (such as Healthcare Information Providers (HIPs), Healthcare Information Users (HIUs), Consent Managers, Healthcare Repository Providers (HRPs), and Health Lockers as specified under National Digital Health Ecosystem (NDHE)), post my consent and authentication. Further, I give my consent to use my e-KYC details for following: • Enrollment into the AB PM-JAY Scheme, ABHA, Golden record generation. • Availing benefits under AB PM-JAY and ABDM scheme at any of the empanelled hospital. • The purpose of Data Analytics by NHA. • Enabling the healthcare services across NDHE • Verifying eligibility under other schemes of Government of India. I have been duly informed about the option of creation of AB PM-JAY ID and ABHA No. without using my Aadhaar details. However, I have consciously taken the decision to use Aadhaar number (UID) / Virtual ID (VID) for the purpose of availing benefits under AB PM-JAY and ABDM. I also understand that my Aadhaar number may be used to verify my information available with SECC, RSBY and other databases as required by the scheme. I reserve the right to revoke the given consent at any point of time from National Health Authority.
                                    <p>पीएम-जय आईडी को हेल्थ आईडी से जोड़ने के लिए आधार सहमति टेक्स्ट मैं एतदद्वारा घोषणा करता हूं कि मैं अपनी पीएम-जेएवाई आईडी को हेल्थ आईडी के साथ बनाने और लिंक करने के उद्देश्य से राष्ट्रीय स्वास्थ्य प्राधिकरण (एनएचए) के साथ यूआईडीएआई द्वारा जारी अपनी पहचान की जानकारी/आधार संख्या/वर्चुअल आईडी स्वेच्छा से साझा कर रहा हूं। मैं समझता हूं कि दोनों कार्डों को सफलतापूर्वक बनाने और लिंक करने पर, मैं आयुष्मान भारत प्रधानमंत्री जन आरोग्य योजना (एबी-पीएमजेएवाई) और आयुष्मान भारत डिजिटल मिशन के तहत संबंधित लाभों का लाभ उठाने के लिए खड़ा हूं। मैं एनएचए को यूआईडीएआई के साथ आधार आधारित प्रमाणीकरण करने के लिए मेरे आधार नंबर/वर्चुअल आईडी का उपयोग करने के लिए भी अधिकृत करता हूं और आधार अधिनियम, 2016 के प्रावधानों के अनुसार मेरी ई-केवाईसी जानकारी को समय-समय पर अद्यतन किए जा सकने वाले विनियमों और संशोधनों के साथ पढ़ता हूं। उपरोक्त उद्देश्य। मैं समझता हूं कि सफल प्रमाणीकरण पर यूआईडीएआई एनएचए के साथ मेरा ई-केवाईसी (नाम, पता, आयु, जन्मतिथि, लिंग और फोटोग्राफ) विवरण साझा करेगा। मैं यह भी समझता हूं कि आधार संख्या/वर्चुअल आईडी/यूआईडी टोकन को छोड़कर मेरी ई-केवाईसी जानकारी सूचीबद्ध अस्पतालों, बीमाकर्ताओं, बीमा एजेंसियों (आईएसए), राज्य स्वास्थ्य एजेंसियों (एसएचए) और संस्थाओं (जैसे स्वास्थ्य सेवा सूचना प्रदाता (एचआईपी)) को उपलब्ध कराई जाएगी। ), हेल्थकेयर सूचना उपयोगकर्ता (एचआईयू), सहमति प्रबंधक, हेल्थकेयर रिपॉजिटरी प्रोवाइडर (एचआरपी), और नेशनल डिजिटल हेल्थ इकोसिस्टम (एनडीएचई) के तहत निर्दिष्ट स्वास्थ्य लॉकर्स, मेरी सहमति और प्रमाणीकरण के बाद। इसके अलावा, मैं निम्नलिखित के लिए अपने ई-केवाईसी विवरण का उपयोग करने के लिए अपनी सहमति देता हूं: • AB PM-JAY योजना में नामांकन (ABHA/गोल्डन रिकॉर्ड जनरेशन)। • किसी भी सूचीबद्ध अस्पताल में AB PM-JAY और ABDM योजना के तहत लाभ प्राप्त करना। • एनएचए द्वारा डेटा एनालिटिक्स का उद्देश्य। • एनडीएचई में स्वास्थ्य सेवाओं को सक्षम बनाना • भारत सरकार की अन्य योजनाओं के तहत पात्रता का सत्यापन। मुझे मेरे आधार विवरण का उपयोग किए बिना एबी-पीएमजेएवाई आईडी और आभा संख्या के निर्माण के विकल्प के बारे में विधिवत सूचित किया गया है। हालांकि, मैंने एबी-पीएमजेएवाई और एबीडीएम के तहत लाभ प्राप्त करने के उद्देश्य से आधार संख्या (यूआईडी)/वर्चुअल आईडी (वीआईडी) का उपयोग करने का निर्णय जानबूझकर लिया है। मैं यह भी समझता हूं कि मेरी आधार संख्या का उपयोग SECC, RSBY और योजना द्वारा आवश्यक अन्य डेटाबेस के साथ उपलब्ध मेरी जानकारी को सत्यापित करने के लिए किया जा सकता है। मैं किसी भी समय राष्ट्रीय स्वास्थ्य प्राधिकरण से दी गई सहमति को रद्द करने का अधिकार सुरक्षित रखता हूं।</p>
                                        </p>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12 text-align-center">
                                            <asp:Button ID="Btn_eKycSubmit" runat="server" Text="Proceed" CssClass="btn btn-primary btn-sm" OnClick="Btn_eKycSubmit_Click" />
                                            <asp:Button ID="Btn_eKycSuccess" runat="server" Text="Approve Manually (For Testing Purpose Only)" CssClass="btn btn-primary btn-sm" OnClick="Btn_eKycSuccess_Click" />
                                            <asp:Button ID="Btn_eKycFailed" runat="server" Text="eKyc Failed" CssClass="btn btn-primary btn-sm" OnClick="Btn_eKycFailed_Click" Visible="false" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%--<div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                </div>--%>
                        </div>

                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <%--<asp:PostBackTrigger ControlID="Btn_CloseMemberPopup" />--%>
                <asp:AsyncPostBackTrigger ControlID="Btn_eKycSubmit" />
                <asp:AsyncPostBackTrigger ControlID="Btn_eKycSuccess" />
                <asp:AsyncPostBackTrigger ControlID="Btn_eKycFailed" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
