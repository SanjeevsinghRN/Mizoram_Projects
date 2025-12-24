<%@ Page Title="" Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="PayerMember.aspx.cs" Inherits="Payer_PayerMember" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <style>
        /*          .gridView{
    font-size:12px;
}*/
        .row {
            margin-left: 10px;
            margin-right: 10px;
        }

        .medium {
            padding-left: 20px;
        }
    </style>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>

    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';

            var x = 400;
            var y = 150;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }

        function onUpdated() {

            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');

            pnlPopup.style.display = 'none';
        }
    </script>
    <script language="javascript" type="text/javascript">

        function validate_checkbox(rdo) {
            all = document.getElementsByTagName("input");
            count = 0;

            for (i = 0; i < all.length; i++) {
                if (all[i].type == "checkbox") {

                    if (all[i].checked == true) {
                        count++;
                    }
                }
            }

            if (count > 1) {
                for (i = 0; i < all.length; i++) {
                    if (all[i].type == "checkbox") {
                        all[i].checked = false;
                    }
                }
            }
            if (count != 0) {
                rdo.checked = true;
            }

        }
        var rowindex = 0;

        function Confirmation(btn_name) {
            if (AppmtSelectedOrNot()) {
                var gridViewId = '<%=GridMember.ClientID%>';
                var gridViewCtl = document.getElementById(gridViewId);
                var cus_name = gridViewCtl.rows[rowindex].cells[2].innerHTML;
                var sched_status;
                var iscancel = false;

                sched_status = gridViewCtl.rows[rowindex].cells[12].innerHTML;
                iscancel = true;

                if (sched_status == "Inactive") {
                    alert("This Membership is Already Canceled");
                    return false;
                }

                message = "Are You Sure to Cancel " + cus_name + "'s Claim";
                if (btn_name == "cancel") {
                    document.getElementById("<%=TxtCancelremarks.ClientID%>").value = "";
                    document.getElementById("<%=LblCusName.ClientID%>").innerHTML = cus_name;

                    $find('MPE2').show();
                    return false;
                }
                else {
                    if (confirm(message)) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
            }
            else {
                return false;
            }

        }

        function AppmtSelectedOrNot() {
            all = document.getElementsByTagName("input");
            flag = false;
            count = 0;
            for (i = 0; i < all.length; i++) {
                if (all[i].type == "checkbox") {
                    count++;
                    if (all[i].checked == true) {
                        flag = true;
                        break;
                    }
                }
            }
            if (flag) {
                rowindex = count;
                return true;
            }
            else {
                alert("Please Select a Member");
                return false;
            }
        }

        function Validatesearch() {
            return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
        }


        function SetMasterContextKey() {

            if ($find('ACBVillage')) {

                var Payer = document.getElementById('hidPayer').value;

                $find('ACBVillage').set_contextKey(Payer);
            }
        }

        function validateAdvSeachControl() {
            var IsValid = false;
            if (document.getElementById('<%=txtURN.ClientID%>').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('<%=txtRationCard.ClientID%>').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('<%=txtName.ClientID%>').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('<%=ddlGender.ClientID%>').value != '0') {
                IsValid = true;
            }


            if (document.getElementById('<%=txtMobile.ClientID%>').value.length == 10) {
                IsValid = true;
            }

            if (document.getElementById('<%=ddlDistrict.ClientID%>').value != '0') {
                IsValid = true;
            }

            if (document.getElementById('<%=ddlVillage.ClientID%>').value != '0') {
                IsValid = true;
            }

            if (document.getElementById('<%=ddlTaluk.ClientID%>').value != '0') {
                IsValid = true;
            }
            if (document.getElementById('<%=txtPincode.ClientID%>').value.length == 6) {
                IsValid = true;
            }
            if (!IsValid) {
                alert("Please Enter correct value for search");
            }

            if (IsValid && document.getElementById('<%=txtURN.ClientID %>').value.length > 0 && document.getElementById('<%=txtURN.ClientID %>').value.length != 22) {
                alert("Please Enter Enrollment ID (12 digit)");
                IsValid = false;
            }

            if (IsValid && document.getElementById('<%=txtURN.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtURN.ClientID%>").value, "URN");
            }
            if (IsValid && document.getElementById('<%=txtRationCard.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRationCard.ClientID%>").value, "RationCard");
            }
            if (IsValid && document.getElementById('<%=txtName.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtName.ClientID%>").value, "Name");
            }

            return IsValid;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <div class="form-header">Member Management </div>
    <%--<div style="height:25px"></div>--%>
    <asp:DropDownList ID="DDLtpaZone" runat="server" Width="20%" CssClass="content" Visible="false">
    </asp:DropDownList>
    <asp:TextBox ID="Textsearch" runat="server" Width="30%" MaxLength="100" Visible="false"></asp:TextBox>
    <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" Visible="false" />
    <%--<div style="height:25px"></div>--%>
    <div class="container-fluid">
        <div class="card-body">
            <div class="row">
                <div class="col-sm-3 ">
                    <label for="lblurn" class="form-label small">Enrollment ID</label>
                    <asp:TextBox ID="txtURN" runat="server" MaxLength="12" CssClass="form-control medium"></asp:TextBox>
                </div>
                <div class="col-sm-3">
                    <label for="lblrationcard" class="form-label small">Ration Card No.</label>
                    <asp:TextBox ID="txtRationCard" runat="server" MaxLength="22" CssClass="form-control medium"></asp:TextBox>
                </div>
                <div class="col-sm-3">
                    <label for="lblBeneficiaryName" class="form-label small">Beneficiary name</label>
                    <asp:TextBox ID="txtName" runat="server" MaxLength="22" CssClass="form-control medium"></asp:TextBox>
                </div>
                <div class="col-sm-3">
                    <label for="lblgender" class="form-label small">Gender</label>
                    <asp:DropDownList ID="ddlGender" runat="server" Width="98%" CssClass="form-select medium">
                    </asp:DropDownList>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-3">
                    <label for="lblmobile" class="form-label small">Mobile No.</label>
                    <asp:TextBox ID="txtMobile" runat="server" MaxLength="22" CssClass="form-control medium"></asp:TextBox>
                </div>
                <div class="col-sm-3 ">
                    <label for="lbldistrict" class="form-label small">District</label>
                    <asp:DropDownList ID="ddlDistrict" runat="server" Width="98%" CssClass="form-select medium" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged" AutoPostBack="true">
                    </asp:DropDownList>
                </div>
                <div class="col-sm-3">
                    <label for="lbltaluk" class="form-label small">Taluk</label>
                    <asp:UpdatePanel ID="UpdatePanelprovider" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlTaluk" runat="server" Width="98%" CssClass="form-select medium" OnSelectedIndexChanged="ddlTaluk_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="UpdatePanelprovider">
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
                <div class="col-sm-3">
                    <label for="lblVillage" class="form-label small">Village</label>

                    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlVillage" runat="server" Width="98%" CssClass="form-select medium"></asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlTaluk" />
                            <asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel1">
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



                <div class="col-sm-3">
                    <label for="lblPincode" class="form-label small ">Pincode</label>
                    <asp:TextBox ID="txtPincode" runat="server" MaxLength="22" CssClass="form-control medium"></asp:TextBox>
                </div>
                <%--                <div class="row">
                    <div class="col-sm-12 text-center">
                        <br />
                    </div>
                </div>--%>
                <div class="row">
                    <div class="col-sm-12 text-center">
                        <asp:Button ID="btnAdvSearch" runat="server" OnClientClick="return validateAdvSeachControl();" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="btnAdvSearch_Click" />
                        <asp:Button ID="BtnNewMember" runat="server" Text="Add New Beneficiaries" CssClass="btn btn-primary btn-sm" OnClick="BtnNewMember_Click" Visible="false" />
                        <asp:Button ID="btnDataCollection" runat="server" OnClientClick="return validateAdvSeachControl();" Text="Download" CssClass="btn btn-primary btn-sm" OnClick="btnDataCollection_Click" Visible="false" />
                    </div>
                </div>
                <ul id="ulMembers" runat="server" class="nav nav-tabs small" role="tablist">
                    <li id="liUnVerified" runat="server" class="nav-item">
                        <a id="aUnVerified" runat="server" class="nav-link" data-bs-toggle="tab" href="#Div_UnVerified">Un Verified</a>
                    </li>
                    <li id="liVerified" runat="server" class="nav-item">
                        <a id="aVerified" runat="server" class="nav-link" data-bs-toggle="tab" href="#Div_Verified">Verified</a>
                    </li>
                </ul>
                <!-- Tab panes -->
                <div id="TR_Tabs" class="tab-content">
                    <div id="Div_UnVerified" class="container-fluid tab-pane active" runat="server">
                        <asp:ObjectDataSource ID="ObjectDataSource3" runat="server" />
                        <asp:UpdatePanel ID="Upl_UnVerifiedMembers" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Label ID="Label2" runat="server" CssClass="bluecontentbold"></asp:Label>
                                <asp:GridView CssClass="gridView" ID="GV_UnVerifiedMembers" runat="server" Width="100%" OnRowDataBound="GridMember_RowDataBound"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" AllowPaging="true" PageSize="10" DataKeyNames="Member_Seq_ID">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Sr.#
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:TemplateField HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                            </HeaderTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:BoundField DataField="Family_ID" HeaderText="Family ID"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Seq_ID" HeaderText="Member ID"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Name" HeaderText="Name"></asp:BoundField>
                                        <asp:BoundField DataField="FatherSpouse_Name" HeaderText="Father Name"></asp:BoundField>
                                        <asp:BoundField DataField="Beneficiary_Type" HeaderText="Source Type"></asp:BoundField>
                                        <asp:BoundField DataField="Ration_Card_Type" HeaderText="RationCard Type"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Registration_no" HeaderText="RationCard Number"></asp:BoundField>
                                        <%--<asp:BoundField DataField="MotherName" HeaderText="Mother Name"></asp:BoundField>--%>
                                        <%--<asp:BoundField DataField="DateOfBirth" HeaderText="DOB"></asp:BoundField>--%>
                                        <%--<asp:BoundField DataField="Age" HeaderText="Age"></asp:BoundField>--%>
                                        <asp:BoundField DataField="District_ID" HeaderText="District"></asp:BoundField>
                                        <asp:BoundField DataField="Village_ID" HeaderText="Village"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Address" HeaderText="Address"></asp:BoundField>
                                        <%--<asp:BoundField DataField="DocumentType" HeaderText="Document Type"></asp:BoundField>--%>
                                        <%--<asp:BoundField DataField="Document" HeaderText="Document"></asp:BoundField>--%>
                                        <asp:BoundField DataField="Gender" HeaderText="Gender"></asp:BoundField>
                                        <asp:BoundField DataField="Relation" HeaderText="Relation"></asp:BoundField>
                                        <asp:BoundField DataField="Mobile_no" HeaderText="Mobile Number"></asp:BoundField>
                                        <asp:BoundField DataField="Aadhar_no" HeaderText="Aadhaar Number"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Address1" HeaderText="Address 1"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Address2" HeaderText="Address 2"></asp:BoundField>
                                        <asp:BoundField DataField="Block_ID" HeaderText="Block"></asp:BoundField>
                                        <asp:BoundField DataField="PinCode" HeaderText="Pin Code"></asp:BoundField>
                                    </Columns>
                                    <HeaderStyle CssClass="form-label small" />
                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                                <asp:AsyncPostBackTrigger ControlID="BtnCancelYes" />
                                <asp:AsyncPostBackTrigger ControlID="BtnActive" />
                                <asp:AsyncPostBackTrigger ControlID="BtnInActive" />
                                <asp:AsyncPostBackTrigger ControlID="BtnRetail" />
                                <asp:AsyncPostBackTrigger ControlID="BtnCorporate" />
                                <asp:AsyncPostBackTrigger ControlID="BtnGov" />
                                <asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
                                <asp:AsyncPostBackTrigger ControlID="BtnSMS" />
                                <asp:AsyncPostBackTrigger ControlID="BtnPrmdue" />
                                <asp:AsyncPostBackTrigger ControlID="btnAdvSearch" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                    <div id="Div_Verified" class="container-fluid tab-pane fade" runat="server">
                        <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" />
                        <asp:UpdatePanel ID="Upl_VerifiedMembers" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:GridView CssClass="gridView" ID="GV_VerifiedMembers" runat="server" Width="100%" OnRowDataBound="GridMember_RowDataBound"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" AllowPaging="true" PageSize="10" DataKeyNames="Member_Seq_ID">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Sr.#
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:TemplateField HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                            </HeaderTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:BoundField DataField="Family_ID" HeaderText="Family ID"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Seq_ID" HeaderText="Member ID"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Name" HeaderText="Name"></asp:BoundField>
                                        <asp:BoundField DataField="FatherSpouse_Name" HeaderText="Father Name"></asp:BoundField>
                                        <asp:BoundField DataField="Beneficiary_Type" HeaderText="Source Type"></asp:BoundField>
                                        <asp:BoundField DataField="Ration_Card_Type" HeaderText="RationCard Type"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Registration_no" HeaderText="RationCard Number"></asp:BoundField>
                                        <%--<asp:BoundField DataField="MotherName" HeaderText="Mother Name"></asp:BoundField>--%>
                                        <%--<asp:BoundField DataField="DateOfBirth" HeaderText="DOB"></asp:BoundField>--%>
                                        <%--<asp:BoundField DataField="Age" HeaderText="Age"></asp:BoundField>--%>
                                        <asp:BoundField DataField="District_ID" HeaderText="District"></asp:BoundField>
                                        <asp:BoundField DataField="Village_ID" HeaderText="Village"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Address" HeaderText="Address"></asp:BoundField>
                                        <%--<asp:BoundField DataField="DocumentType" HeaderText="Document Type"></asp:BoundField>--%>
                                        <%--<asp:BoundField DataField="Document" HeaderText="Document"></asp:BoundField>--%>
                                        <asp:BoundField DataField="Gender" HeaderText="Gender"></asp:BoundField>
                                        <asp:BoundField DataField="Relation" HeaderText="Relation"></asp:BoundField>
                                        <asp:BoundField DataField="Mobile_no" HeaderText="Mobile Number"></asp:BoundField>
                                        <asp:BoundField DataField="Aadhar_no" HeaderText="Aadhaar Number"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Address1" HeaderText="Address 1"></asp:BoundField>
                                        <asp:BoundField DataField="Member_Address2" HeaderText="Address 2"></asp:BoundField>
                                        <asp:BoundField DataField="Block_ID" HeaderText="Block"></asp:BoundField>
                                        <asp:BoundField DataField="PinCode" HeaderText="Pin Code"></asp:BoundField>
                                    </Columns>
                                    <HeaderStyle CssClass="form-label small" />
                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                                <asp:AsyncPostBackTrigger ControlID="BtnCancelYes" />
                                <asp:AsyncPostBackTrigger ControlID="BtnActive" />
                                <asp:AsyncPostBackTrigger ControlID="BtnInActive" />
                                <asp:AsyncPostBackTrigger ControlID="BtnRetail" />
                                <asp:AsyncPostBackTrigger ControlID="BtnCorporate" />
                                <asp:AsyncPostBackTrigger ControlID="BtnGov" />
                                <asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
                                <asp:AsyncPostBackTrigger ControlID="BtnSMS" />
                                <asp:AsyncPostBackTrigger ControlID="BtnPrmdue" />
                                <asp:AsyncPostBackTrigger ControlID="btnAdvSearch" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </div>



                <div class="row">
                    <div class="col-sm-12">
                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                                <asp:GridView CssClass="gridView" ID="GridMember" runat="server" Width="100%" OnRowDataBound="GridMember_RowDataBound"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" AllowPaging="true" PageSize="10" DataKeyNames="MEMBERID" OnSelectedIndexChanged="GridMember_SelectedIndexChanged">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                            </HeaderTemplate>
                                        </asp:TemplateField>
                                        <asp:HyperLinkField DataTextField="MEMBERID" HeaderText="Member Id" DataNavigateUrlFields="MEMBERID" DataNavigateUrlFormatString="PayerNewMember.aspx?memberid={0}" SortExpression="MEMBERID" Target="_blank" />
                                        <asp:BoundField DataField="MEMBERNAME" HeaderText="Member" SortExpression="MEMBERNAME" />
                                        <asp:BoundField DataField="APPLICANTNAME_V" HeaderText="Member Name(Hindi)" ItemStyle-Font-Names="LT-ET-Ramya" ItemStyle-Font-Size="x-Small"></asp:BoundField>
                                        <asp:BoundField DataField="MEMBTYPE" HeaderText="Member Type" SortExpression="MEMBTYPE" Visible="false" />
                                        <asp:BoundField DataField="MEMB_MOB" HeaderText="Mobile" SortExpression="MEMB_MOB" />
                                        <asp:BoundField DataField="TPANAME" HeaderText="TPA" SortExpression="TPANAME" />
                                        <asp:BoundField DataField="INSCOMPname" HeaderText="Insurance" SortExpression="INSCOMPname" Visible="false" />
                                        <asp:BoundField DataField="BRANCHZONE" HeaderText="Zone" SortExpression="BRANCHZONE" Visible="false" />
                                        <asp:BoundField DataField="BRANCHNAME" HeaderText="Payer Branch" SortExpression="BRANCHNAME" Visible="false" />
                                        <asp:BoundField DataField="AGENTNAME" HeaderText="Agent" SortExpression="AGENTNAME" Visible="false" />
                                        <%--<asp:HyperLinkField DataTextField="POLICYNO" HeaderText="Policy No." DataNavigateUrlFields="POLICYNO" DataNavigateUrlFormatString="PayerPolicyInfo.aspx?POLICYNO={0}" SortExpression="POLICYNO" /> --%>
                                        <asp:BoundField DataField="POLICYNO" HeaderText="Policy No." SortExpression="POLICYNO" />
                                        <asp:BoundField DataField="POLICYTYPE" HeaderText="Policy Type" SortExpression="POLICYTYPE" Visible="false" />
                                        <asp:BoundField DataField="POLICYPREMIUM" HeaderText="Premium Amt." SortExpression="POLICYPREMIUM" Visible="false" />
                                        <asp:BoundField DataField="CLAIMAMT" HeaderText="Claimed Amt." SortExpression="CLAIMAMT" Visible="false" />
                                        <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS">
                                            <ItemStyle ForeColor="RoyalBlue" />
                                        </asp:BoundField>
                                        <%--<asp:BoundField DataField="POLICY_SDATE" HeaderText="Policy Issue Date" SortExpression="POLICY_SDATE1"  Visible="false" />
                                     <asp:BoundField DataField="PREMPAIDDATE" HeaderText="Premium Paid Date" SortExpression="PREMPAIDDATE1" Visible="false" />
                                     <asp:BoundField DataField="NEXTPREMDATE" HeaderText="Next Premium Date" SortExpression="NEXTPREMDATE1" Visible="false"/>
                                        --%>
                                    </Columns>
                                    <HeaderStyle CssClass="form-label small" />
                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                                <asp:AsyncPostBackTrigger ControlID="BtnCancelYes" />
                                <asp:AsyncPostBackTrigger ControlID="BtnActive" />
                                <asp:AsyncPostBackTrigger ControlID="BtnInActive" />
                                <asp:AsyncPostBackTrigger ControlID="BtnRetail" />
                                <asp:AsyncPostBackTrigger ControlID="BtnCorporate" />
                                <asp:AsyncPostBackTrigger ControlID="BtnGov" />
                                <asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
                                <asp:AsyncPostBackTrigger ControlID="BtnSMS" />
                                <asp:AsyncPostBackTrigger ControlID="BtnPrmdue" />
                                <asp:AsyncPostBackTrigger ControlID="btnAdvSearch" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:Button ID="BtnReNewMember" runat="server" Text="Renew Member" CssClass="btn btn-primary btn-sm" Width="115px" OnClientClick="return AppmtSelectedOrNot();" OnClick="BtnReNewMember_Click" Visible="false" />
    &nbsp;
 <asp:Button ID="BtnUpdateMember" runat="server" Text="Update Member" CssClass="btn btn-primary btn-sm" Width="120px" OnClientClick="return AppmtSelectedOrNot();" OnClick="BtnUpdateMember_Click" Visible="false" />
    <asp:Button ID="BtnCancel" runat="server" Text="Cancel Member" CssClass="btn btn-primary btn-sm" Width="120px" OnClientClick="return Confirmation('cancel');" Visible="false" OnClick="BtnCancel_Click" />
    &nbsp; 
 <asp:Button ID="BtnPrmdue" runat="server" Text="Premium Due" CssClass="btn btn-primary btn-sm" Width="120px" OnClick="BtnPrmdue_Click" Visible="false" />
    <asp:Button ID="BtnBulkUpload" runat="server" Text="Bulk Upload" CssClass="btn btn-primary btn-sm" Width="115px" OnClick="BtnBulkUpload_Click" Visible="false" />

    <div id="DivActiveButton" runat="server" visible="false">
        <asp:Button ID="BtnActive" runat="server" Text="Active Member" CssClass="btn btn-primary btn-sm" Width="115px" OnClick="BtnActive_Click" />
        &nbsp;
 <asp:Button ID="BtnInActive" runat="server" Text="InActive Member" CssClass="btn btn-primary btn-sm" Width="115px" OnClick="BtnInActive_Click" />
        &nbsp; 
 <asp:Button ID="BtnRetail" runat="server" Text="Retail Member" CssClass="btn btn-primary btn-sm" Width="115px" OnClick="BtnRetail_Click" />
        &nbsp; 
 <asp:Button ID="BtnCorporate" runat="server" Text="Corporate Member" CssClass="btn btn-primary btn-sm" Width="120px" OnClick="BtnCorporate_Click" />
        &nbsp; 
 <asp:Button ID="BtnGov" runat="server" Text="Government Member" CssClass="btn btn-primary btn-sm" Width="130px" OnClick="BtnGov_Click" />
        &nbsp;
 <asp:Button ID="BtnSMS" runat="server" Text="Reminder SMS" CssClass="btn btn-primary btn-sm" Width="115px" OnClick="BtnSMS_Click" Visible="false" />
    </div>
    <br />


    <asp:Panel ID="PanelCancel" runat="server" Style="display: none" CssClass="modalPopup">
        <div class="contents">
            <asp:Panel ID="Panel4" runat="server" CssClass="headerContent">
                Are You Sure to Cancel
                <label id="LblCusName" runat="server"></label>
                's Membership? 
            </asp:Panel>
            Please Enter Cancellation Remarks:
            <br />
            <asp:TextBox ID="TxtCancelremarks" runat="server" Width="90%" MaxLength="500"></asp:TextBox>
        </div>
        <br />
        <div style="text-align: center;">
            <asp:Button ID="BtnCancelYes" runat="server" Text="OK" Width="80" CssClass="formbutton" OnClick="BtnCancelYes_Click" />
            &nbsp;&nbsp;
 <asp:Button ID="BtnCancelNo" runat="server" Width="80" Text="Cancel" CssClass="formbutton" />
            <input type="hidden" id="HidTarget" runat="server" />
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="HidTarget" BehaviorID="MPE2"
        PopupControlID="PanelCancel" X="300" Y="200" CancelControlID="BtnCancelNo" PopupDragHandleControlID="Panel4" />


    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
        <div class="container">
            <div class="header">Searching...</div>
            <div class="body">
                <img src="../imagesNew/activity.gif" alt="" />
            </div>
        </div>
    </asp:Panel>
    <input type="hidden" id="hidPayer" runat="server" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <br />
    <br />
    <br />
    <br />
</asp:Content>
