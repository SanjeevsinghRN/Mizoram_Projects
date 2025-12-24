<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerMemberSearch.aspx.cs" Inherits="Payer_PayerMemberSearch" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Payer Claims  Management Platform </title>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
    <script type="text/javascript" language="javascript" src="../CalendarPopup.js"></script>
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

        function VillageAutoSelected(source, eventArgs) {
            var txtid = source.get_element().id;
            var villagename = eventArgs.get_text();
            var villageCode = eventArgs.get_value();

            if (villagename.length > 3) {
                document.getElementById(txtid).value = villagename;
                document.getElementById('TxtVillageCode').value = villageCode;
            }
            else {
                document.getElementById(txtid).value = villagename;
                document.getElementById('TxtVillageCode').value = villageCode;
            }
        }

        function SetMasterContextKey() {

            if ($find('ACBVillage')) {

                var Payer = document.getElementById('hidPayer').value;

                $find('ACBVillage').set_contextKey(Payer);
            }
        }

        function validateAdvSeachControl() {
            var IsValid = false;
            if (document.getElementById('txtURN').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('txtRationCard').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('txtName').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('ddlGender').value != '0') {
                IsValid = true;
            }

            if (document.getElementById('txtMobile').value.length == 10) {
                IsValid = true;
            }

            if (document.getElementById('ddlDistrict').value != '0') {
                IsValid = true;
            }

            //if(document.getElementById('txtVillage').value!= 'Enter Village Name' && document.getElementById('txtVillage').value.length >0)
            //{
            //IsValid=true;
            //}

            if (document.getElementById('ddlTaluk').value != '0') {
                IsValid = true;
            }
            if (document.getElementById('txtPincode').value.length == 6) {
                IsValid = true;
            }
            if (!IsValid) {
                alert("Please Enter correct value for search");
            }


            if (IsValid && document.getElementById('<%=txtURN.ClientID %>').value.length > 0 && document.getElementById('<%=txtURN.ClientID %>').value.length != 22) {
                alert("Please Enter URN (22 digit)");
                IsValid = false;
            }

            if (IsValid && document.getElementById('txtURN').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtURN.ClientID%>").value, "URN");
            }

            if (IsValid && document.getElementById('<%=txtRationCard.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRationCard.ClientID%>").value, "Member Photo ID Card");
            }

            if (IsValid && document.getElementById('txtRationCard').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRationCard.ClientID%>").value, "RationCard");
            }

            if (IsValid && document.getElementById('txtName').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtName.ClientID%>").value, "Name");
            }


            if (IsValid && document.getElementById('<%=txtMobile.ClientID %>').value.length > 0 && document.getElementById('<%=txtMobile.ClientID %>').value.length != 10) {
                alert("Please Enter Mobile (10 digit)");
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtMobile.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtMobile.ClientID%>").value, "Mobile No");
            }


            if (IsValid && document.getElementById('<%=txtPincode.ClientID %>').value.length > 0 && document.getElementById('<%=txtPincode.ClientID %>').value.length != 6) {
                alert("Please Enter Pincode (6 digit)");
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtPincode.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtPincode.ClientID%>").value, "Pincode");
            }

            return IsValid;
        }
    </script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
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
        <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
            <div class="modal-fullscreen">
                <div class="d-flex justify-content-center align-items-center vh-100">
                    <div class="container-wrapper ">
                        <div class="body">
                            <span style="color: white;">Searching...</span>
                            <br />
                            <img src="../imagesNew/ajax2.gif" height="25" width="25" alt="" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <div id="modalOverlay" class="modal-overlay"></div>
                             <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Label ID="Lblmsg" runat="server" CssClass="form-label small"></asp:Label>
                                    </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnAdvSearch" />
                                </Triggers>
                            </asp:UpdatePanel>
        <%--<div class="header">
                    <div class="entity-name">
                        <div style="text-align:center;width:250px;">
                         <asp:Image ID="imghosplogo"  ImageUrl="../../../NewUI_V4/img/TamilNadu_Logo.svg" Height="48px" Width="70px"  runat="server" /><br />
                        <asp:Label ID="lblEntityName" Text="ABC Test Entity Name" runat="server" Visible="false"></asp:Label>
                        </div>
                    </div>
                    <div class="logo-container">
                        <asp:Image ID="imgCompLogo" CssClass="img-fluid" ImageUrl="../../../NewUI_V4/img/logo.jpg" Height="60px" runat="server" />
                        
                    </div>
          </div>--%>
        <br />
        <div class="form-header">
            <h6>Beneficiary Search</h6>
        </div>
        <div class="container-fluid">

            <div class="card">
                <div class="card-body">
                    <div class="row">

                        <div class="col-sm-3 ">
                            <label for="lblUrnNo" class="form-label small">URN No. </label>
                            <input type="hidden" id="hidPayer" runat="server" />
                            <asp:TextBox ID="txtURN" runat="server" MaxLength="100" CssClass="form-control small" onkeyup="showMe(this,event)"></asp:TextBox>
                        </div>

                        <div class="col-sm-3">
                            <label for="lblrationcard" class="form-label small">Ration Card</label>
                            <asp:TextBox ID="txtRationCard" runat="server" MaxLength="20" CssClass="form-control small"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="lblbeneficiary" class="form-label small">Beneficiary name</label>
                            <asp:TextBox ID="txtName" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="lblMobile" class="form-label small">Mobile No.</label>
                            <asp:TextBox ID="txtMobile" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="lblgender" class="form-label small">Gender</label>
                            <asp:DropDownList ID="ddlGender" runat="server" Width="100%" CssClass="form-select small">
                                <asp:ListItem Text="Select Gender" Selected="True" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Male" Value="M"></asp:ListItem>
                                <asp:ListItem Text="Female" Value="F"></asp:ListItem>
                                <asp:ListItem Text="Transgender" Value="T"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-3 ">
                            <label for="lblDistrict" class="form-label small">District</label>
                            <asp:DropDownList ID="ddlDistrict" runat="server" Width="100%" CssClass="form-select small" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-3">
                            <label for="lblTaluk" class="form-label small">Taluk</label>

                            <asp:UpdatePanel ID="UpdatePanelprovider" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlTaluk" runat="server" Width="100%" CssClass="form-select small" OnSelectedIndexChanged="ddlTaluk_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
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
                                    <asp:DropDownList ID="ddlVillage" runat="server" Width="100%" CssClass="form-select small"></asp:DropDownList>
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
                            <label for="lblPincode" class="form-label small">Pincode</label>
                            <asp:TextBox ID="txtPincode" runat="server" CssClass="form-control small">
                            </asp:TextBox>
                        </div>

                        <div class="col-sm-12 text-center">
                            <asp:Button ID="btnAdvSearch" runat="server" OnClientClick="return validateAdvSeachControl();" Text="Search" CssClass="btn btn-primary" ImageUrl="../NewUI_V4/img/search.jpeg" OnClick="btnAdvSearch_Click" />

                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-12">
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:GridView CssClass="gridView" ID="GVPolicyMember" runat="server" AutoGenerateColumns="False" AllowSorting="True"
                                        OnRowDataBound="GVPolicyMember_RowDataBound"
                                        HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" PageSize="10" DataKeyNames="MEMBERID">
                                        <Columns>
                                            <asp:HyperLinkField DataTextField="POLICYNO" HeaderText="Policy No" DataNavigateUrlFields="POLICYNO,CARD_NO,ENTITYCODE" DataNavigateUrlFormatString="PayerMemberPolicyInfoDetails.aspx?POLICYNO={0}&CARD_NO={1}&payerCode={2}" SortExpression="POLICYNO" Target="_blank" />
                                            <asp:HyperLinkField DataTextField="CARD_NO" HeaderText="Ration Card No" DataNavigateUrlFields="POLICYNO,CARD_NO,ENTITYCODE" DataNavigateUrlFormatString="PayerMemberPolicyInfoDetails.aspx?POLICYNO={0}&CARD_NO={1}&payerCode={2}" SortExpression="CARD_NO" Target="_blank" />
                                            <asp:BoundField DataField="MEMBERNAME" HeaderText="Member Name in English" SortExpression="MEMBERNAME" />
                                            <asp:BoundField DataField="APPLICANTNAME_V" HeaderText="Member Name in Hindi" SortExpression="APPLICANTNAME_V" />
                                            <asp:BoundField DataField="AGE" HeaderText="Age" SortExpression="Age" />
                                            <asp:BoundField DataField="GENDER" HeaderText="Gender" SortExpression="GENDER" />
                                            <asp:BoundField DataField="MEMB_DISTRICT" HeaderText="District" SortExpression="MEMB_DISTRICT" />
                                            <asp:BoundField DataField="PMJAYFLAG" HeaderText="PMJAY Beneficiary" SortExpression="PMJAYFLAG" />
                                            <asp:BoundField DataField="ENTROLDATE" HeaderText="Enrolled Date" SortExpression="ENTROLDATE" />
                                        </Columns>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:GridView>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnAdvSearch" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="container-fluid">
            <table width="90%" border="0" class="tblmsearch">

                <tr>
                    <td colspan="2">
                        <table width="100%">

                            <tr>
                                <td colspan="8" style="text-align: center">

                                    <br />
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="8">
                                    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
