<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="HospitalEmpanelmentMIS.aspx.cs" Inherits="LabSync_HospitalEmpanelmentMIS" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Entity Empanellment Management </title>
    <%--<link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.showNavigationDropdowns();
        //Added by Vigneshvel On 30-08-2024 {Hide calendar controls, if date not selected}
        document.addEventListener('click', function (event) {
            var clickedElement = event.target;
            var id = clickedElement.id;
            if (!id) {
                var parentWithId = clickedElement.closest('[id]');
                if (parentWithId) {
                    id = parentWithId.id;
                }
            }
            if (id == 'testdiv1' || id == 'anchor1x' || id == 'anchor2x')
                document.getElementById('testdiv1').style.display = 'block';
            else
                document.getElementById('testdiv1').style.display = 'none';
        });
    </script>

    <script language="javascript" type="text/javascript">
        function ValidateDate() {
            var dt = document.getElementById('<%=txtFromDate.ClientID%>');
            var dt1 = document.getElementById('<%=txtToDate.ClientID%>');
            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }
                if (isDate1(dt1.value) == false) {
                    dt1.focus();
                    return false;
                }
                if (!date1()) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else {
                return true;
            }
        }

        function date1() {
            if (document.getElementById('<%=txtToDate.ClientID%>').value) {
                var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
                if (compareDate(date1, date2) == false) {
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    return false;
                }
                else {
                    if (!maxdate(93)) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
            }
        }
        function maxdate(maxval) {
            if (document.getElementById('<%=txtToDate.ClientID%>').value) {
                var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
                var array1 = date1.split("/");
                var array2 = date2.split("/");
                var month1 = array1[1];
                var day1 = array1[0];
                var year1 = array1[2];
                var month2 = array2[1];
                var day2 = array2[0];
                var year2 = array2[2];
                var from = new Date(parseInt(year1, 10), parseInt(month1, 10), parseInt(day1, 10));
                var to = new Date(parseInt(year2, 10), parseInt(month2, 10), parseInt(day2, 10));
                var difference = to.getTime() - from.getTime();
                var daysDifference = Math.floor(difference / 1000 / 60 / 60 / 24);
                difference -= daysDifference * 1000 * 60 * 60 * 24;
                if (daysDifference >= parseInt(maxval, 10)) {
                    alert("Difference between From Date and To Date should be less than " + maxval + " Days ");
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    return false;
                }
                else {
                    return true;
                }
            }
        }

        function onUpdating() {
            var pnlPopup = $get('<%=this.pnlPopup.ClientID%>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body>
        <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
            <div class="modal-fullscreen">
                <div class="d-flex justify-content-center align-items-center vh-100">
                    <div class="container-wrapper ">
                        <div class="body">
                            <span class="form-label small" style="color: white;">Searching...</span>
                            <br />
                            <img src="../imagesNew/ajax2.gif" height="25" width="25" alt="" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <div id="modalOverlay" class="modal-overlay"></div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
            <ContentTemplate>
                <div id="divmessage" runat="server" style="width: 100%">
                    <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                    <asp:Label ID="Lblmsg" runat="server" CssClass="form-label small"></asp:Label>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="BtnGenerateMis" />
                <asp:AsyncPostBackTrigger ControlID="GridEntity" />
            </Triggers>
        </asp:UpdatePanel>
        <div class="form-header" id="myHeader">
            <h6>Provider Empanelment Management MIS</h6>
        </div>
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="container-fluid">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1"></a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="txtRefNo" class="form-label small">Ref No</label>
                                    <asp:TextBox ID="txtRefNo" runat="server" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="txtHospName" class="form-label small">Hospital/Provider Entity Name</label>
                                    <asp:TextBox ID="txtHospName" runat="server" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="DdlHospitaltype" class="form-label small">Hospital/Diagnostic Center/Autism Treating Center</label>
                                    <asp:DropDownList ID="DdlHospitaltype" runat="server" CssClass="form-select small" OnSelectedIndexChanged="DdlHospitaltype_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Value="SELECT" Selected="True">SELECT</asp:ListItem>
                                        <asp:ListItem Value="H">HOSPITAL</asp:ListItem>
                                        <asp:ListItem Value="D">DIAGNOSTIC CENTER</asp:ListItem>
                                        <asp:ListItem Value="A">AUTISM TREATING CENTER</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="DdlProvOwnership" class="form-label small">Hospital/Provider Ownership</label>
                                    <asp:DropDownList ID="DdlProvOwnership" runat="server" CssClass="form-select small">
                                        <asp:ListItem Value="SELECT" Selected="True">SELECT</asp:ListItem>
                                        <asp:ListItem Value="00">Corporate</asp:ListItem>
                                        <asp:ListItem Value="01">Government</asp:ListItem>
                                        <asp:ListItem Value="02">Semi-Government</asp:ListItem>
                                        <asp:ListItem Value="03">Trust</asp:ListItem>
                                        <asp:ListItem Value="04">Proprietary</asp:ListItem>
                                        <asp:ListItem Value="05">Charitable Trust</asp:ListItem>
                                        <asp:ListItem Value="06">Private Limited</asp:ListItem>
                                        <asp:ListItem Value="07">Public Limited</asp:ListItem>
                                        <asp:ListItem Value="08">Leased</asp:ListItem>
                                        <asp:ListItem Value="09">Partnership</asp:ListItem>
                                        <asp:ListItem Value="11">Private Public Partnership</asp:ListItem>
                                        <asp:ListItem Value="10">Others</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="ddlHospSubType" class="form-label small">Hospital Type</label>
                                    <asp:DropDownList ID="ddlHospSubType" runat="server" CssClass="form-select small">
                                        <asp:ListItem Value="SELECT">SELECT</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="DdlHospitalSpeciality" class="form-label small">Hospital Speciality</label>
                                    <asp:DropDownList ID="DdlHospitalSpeciality" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="ddlState" class="form-label small">State</label>
                                    <asp:DropDownList ID="ddlState" runat="server" CssClass="form-select small" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="ddlDistrict" class="form-label small">District</label>
                                    <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="TxtCity" class="form-label small">City/Location</label>
                                    <asp:TextBox ID="TxtCity" runat="server" MaxLength="50" CssClass="form-control small" onkeyup="SetMasterContextKey();"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="txtPincode" class="form-label small">Pincode</label>
                                    <asp:TextBox ID="txtPincode" runat="server" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="txtMD_Mobile" class="form-label small">MD/CEO Mobile</label>
                                    <asp:TextBox ID="txtMD_Mobile" runat="server" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="txtMD_Email" class="form-label small">MD/CEO Email</label>
                                    <asp:TextBox ID="txtMD_Email" runat="server" CssClass="form-control small"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 flex-lg-column">
                                    <label for="ddlDate" class="form-label small">Duration: From</label>
                                    <div class="input-group">
                                        <asp:DropDownList ID="ddlDate" runat="server" CssClass="form-select small flex-fill">
                                            <asp:ListItem Text="Submitted Date" Value="Submitted Date" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Created Date" Value="Created Date"></asp:ListItem>
                                            <asp:ListItem Text="Last Modified Date" Value="Last Modified Date"></asp:ListItem>
                                        </asp:DropDownList>
                                        <input id="txtFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" />
                                        <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                    <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-top:-110px;" ondeactivate='date1()'></div>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="txtToDate" class="form-label small">Duration: To</label>
                                    <div class="input-group">
                                        <input id="txtToDate" runat="server" class="form-control small row-cols-sm-2" enableviewstate="true" maxlength="10" />
                                        <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="BtnGenerateMis" runat="server" Text="Generate MIS" CssClass="btn btn-primary btn-sm" OnClick="BtnGenerateMis_Click" OnClientClick="return ValidateDate()" />&nbsp;&nbsp;
                                    <asp:Button ID="BtnDownload" runat="server" Text="Download MIS" CssClass="btn btn-primary btn-sm" OnClick="BtnDownload_Click" />
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
                                    <ContentTemplate>
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:GridView CssClass="gridView-small" ID="GridEntity" runat="server" DataSourceID="ObjectDataSource1"
                                            AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                            CaptionAlign="Left" AllowPaging="true" PageSize="10" RowStyle-HorizontalAlign="Left"
                                            OnPageIndexChanging="GridEntity_PageIndexChanging" DataKeyNames="refno,PROVIDER_STATUS,HID" Width="100%">
                                            <Columns>
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="refno" HeaderText="Ref No" SortExpression="refno" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PROVIDER_ENTITY_NAME" HeaderText="Entity Name" SortExpression="PROVIDER_ENTITY_NAME" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PAYER_CODE" HeaderText="Entity Code" SortExpression="PAYER_CODE" Visible="false" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PROVIDER_TYPE" HeaderText="Entity Type" SortExpression="PROVIDER_TYPE" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PROVIDER_OWNERSHIP" HeaderText="Provider Type" SortExpression="PROVIDER_OWNERSHIP" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="Location/City" DataField="CITY" SortExpression="CITY" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="District" DataField="District" SortExpression="District" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="Applicant" DataField="APPLICANT_NAME" SortExpression="APPLICANT_NAME" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="Applicant Mobile" DataField="APPLICANT_MOBILE_NO" SortExpression="APPLICANT_MOBILE_NO" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="Applicant Email" DataField="APPLICANT_EMAIL_ID" SortExpression="APPLICANT_EMAIL_ID" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="CEO/MD Name" DataField="MD_NAME" SortExpression="MD_NAME" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="CEO/MD Mobile" DataField="MD_MOBILE" SortExpression="MD_MOBILE" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="Validation Status" DataField="VALIDATOR_STATUS" SortExpression="VALIDATOR_STATUS" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="Authorization Status" DataField="APPROVE_STATUS" SortExpression="APPROVE_STATUS" />
                                                <asp:BoundField ControlStyle-CssClass="form-label small" HeaderText="Current Status" DataField="CURRENT_STATUS" SortExpression="CURRENT_STATUS" />
                                                <asp:ButtonField CommandName="CreateEntity" Text="Create" HeaderText="Create Entity" ButtonType="Link" Visible="false" />
                                                <asp:ButtonField CommandName="AffiliationEntity" Text="Affiliate" HeaderText="Entity Affiliation" ButtonType="Link" Visible="false" />
                                                <asp:BoundField HeaderText="Submit Date" DataField="PROVIDER_SUBMIT_TIME1" SortExpression="PROVIDER_SUBMIT_TIME" />
                                                <asp:BoundField HeaderText="Last Modified Date" DataField="LASTMODIFIEDDATE1" SortExpression="LASTMODIFIEDDATE" />
                                                <asp:TemplateField Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblentity" runat="server" Text='<%# Eval("PROVIDER_TYPE") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label-smallgrid small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="BtnGenerateMis" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <table onmouseover="if(top.location!=document.location){parent.resizeCaller();}" style="width: 100%">
            <tr>
                <td style="vertical-align: top; text-align: center">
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
                </td>
            </tr>
        </table>
    </body>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
