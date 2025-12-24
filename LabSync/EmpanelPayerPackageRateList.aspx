<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="EmpanelPayerPackageRateList.aspx.cs" Inherits="LabSync_EmpanelPayerPackageRateList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Package Rate List Master</title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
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
            if (id == 'testdiv1' || id == 'anchor1x' || id == 'a1')
                document.getElementById('testdiv1').style.display = 'block';
            else
                document.getElementById('testdiv1').style.display = 'none';
        });
    </script>
    <script language="javascript" type="text/javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
        function onLoading() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlLoad.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onLoaded() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
        function ValidateDate() {
            var dt = document.getElementById('<%=txtFromDate.ClientID %>');
            var dt1 = document.getElementById('<%=txtToDate.ClientID %>');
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
                    if (!maxdate(181)) {
                        return false;
                    }
                    //else
                    //{
                    //return true;
                    //}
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

        function FinalValidation() {

            var regexpr = /(.XLSX|.XLS|.PDF|.DOC|.DOCX|.xlsx|.xls|.pdf|.doc|.docx)$/;
            var control = new Array("<%=FilePackageRate.ClientID%>");
            var flag = true;
            for (i = 0; i < 3; i++) {
//alert(document.getElementById("<%=FilePackageRate.ClientID%>").value.length);
                if (document.getElementById("<%=FilePackageRate.ClientID%>").value.length > 3 || document.getElementById("<%=lbl_FilePackageRate.ClientID%>").value.length > 3) {

                    if (document.getElementById("<%=FilePackageRate.ClientID%>").value.search(regexpr) == -1) {
                        flag = false;
                        break;
                    }
                }
                else {
                    alert("Select PDF,DOC or XLSX File Format !!");
                    return false;
                }
            }
            if (!flag) {
                alert("Only PDF,DOC and XLSX File Format is Allowed !!");
                document.getElementById("<%=FilePackageRate.ClientID%>").focus();
                return false;
            }
            if (document.getElementById("<%=txtFromDate.ClientID%>").value.length < 10) {
                alert("Select VAlid From Date !!");
                document.getElementById("<%=txtFromDate.ClientID%>").focus();
                return false;
            }
            else if (document.getElementById("<%=txtToDate.ClientID%>").value.length < 10) {
                alert("Select Valid To Date !!");
                document.getElementById("<%=txtToDate.ClientID%>").focus();
                return false;
            }
            else {
                ValidateDate();
            }
            document.getElementById('<%=BtnUpdateDate.ClientID%>').style.display = 'none';
            setTimeout("document.getElementById('<%=BtnUpdateDate.ClientID%>').style.display=''", 10000);
            return true;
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
                            <span style="color: white;">Loading...</span>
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
                    <asp:Label ID="lblMsg" runat="server" CssClass="form-label small"></asp:Label>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="GV_HospEmapnelPackageRate" />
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
        <div class="form-header" id="myHeader">
            <h6>Package Rate List</h6>
        </div>
        <div class="container-fluid">
            <div id="accordion1">
                <div id="Div_SpecialityDetails" class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Package Rate List Files for<asp:Label ID="lblPayerName" runat="server"></asp:Label></a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body" id="Tab_PackageFileUpload" runat="server" visible="false">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="DDLGrade" class="form-label small">Provider Grade</label>
                                    <asp:DropDownList ID="DDLGrade" runat="server" CssClass="form-select small">
                                        <asp:ListItem>A</asp:ListItem>
                                        <asp:ListItem>B</asp:ListItem>
                                        <asp:ListItem>C</asp:ListItem>
                                        <asp:ListItem>D</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="Label1" runat="server" CssClass="form-label small" Text="Upload Package Rate File"></asp:Label><sup style="color:red;">*</sup>
                                    <asp:FileUpload ID="FilePackageRate" runat="server" class="form-control small" />
                                    <asp:Label ID="lbl_FilePackageRate" runat="server" CssClass="form-label small"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="txtFromDate" class="form-label small">Valid From<sup style="color:red;">*</sup></label>
                                    <div class="input-group">
                                        <input class="form-control small" id="txtFromDate" type="text" maxlength="10" runat="server" enableviewstate="true" />
                                        <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                    <div style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -110px;" id="testdiv1" ondeactivate="date1()"></div>
                                </div>
                                <div class="col-sm-3">
                                    <label for="txtToDate" class="form-label small">Valid To<sup style="color:red;">*</sup></label>
                                    <div class="input-group">
                                        <input class="form-control small" id="txtToDate" type="text" maxlength="10" runat="server" enableviewstate="true" />
                                        <a id="a1" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'a1','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                    <%--<div style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -60px;" id="Div1" ondeactivate="date1()"></div>--%>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="BtnUpdateDate" runat="server" Text="Save" CssClass="btn btn-primary btn-sm" OnClientClick="return FinalValidation();" OnClick="BtnUpdateDate_Click" />
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_HospEmapnelPackageRate" runat="server" AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" AllowPaging="false" OnRowCommand="GV_HospEmapnelPackageRate_RowCommand" DataKeyNames="PACKAGE_RATE_LIST_ID" OnSelectedIndexChanged="GV_HospEmapnelPackageRate_SelectedIndexChanged">
                                        <Columns>
                                            <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PROVIDER_GRADE" HeaderText="Provide Grade" />
                                            <asp:TemplateField HeaderText="Package Rate File">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkPackageRate" runat="server" CssClass="btn-link small" Text='<%# Eval("PACKAGE_RATELIST_FILE") %>' CommandName="Download" CommandArgument='<%# Eval("PACKAGE_RATELIST_FILE")%>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField ControlStyle-CssClass="form-label small" DataField="VALID_FROM" HeaderText="Valid From" />
                                            <asp:BoundField ControlStyle-CssClass="form-label small" DataField="VALID_TO" HeaderText="Valid To" />
                                            <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CREATED_BY" HeaderText="Created By" />
                                            <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CREATED_ON" HeaderText="Created On" />
                                            <asp:CommandField ShowSelectButton="True" SelectText="Update" ControlStyle-CssClass="btn btn-primary btn-sm" Visible="false" />
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                    <input type="hidden" id="hid_PakageId" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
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
