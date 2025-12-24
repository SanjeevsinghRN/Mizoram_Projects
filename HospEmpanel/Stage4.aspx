<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Stage4.aspx.cs"
    Inherits="HospEmpanel_Stage4" MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Entity Empanellment Management </title>
    <link type="text/css" rel="stylesheet" href="../NewUI_V4/css/sidebar.css?V1.4" />
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.min.css" />
    <link type="text/css" rel="stylesheet" href="../NewUI_V4/Dasboard/css/all.min.css" />
    <link type="text/css" rel="stylesheet" href="../Content/Custom.css" />
    <script type="text/javascript" src='<%= ResolveUrl("~/NewUI_V4/js/jquery-3.5.1.slim.min.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/NewUI_V4/js/popper.min.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/NewUI_V4/js/sidebar.js") %>'></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/Scripts/bootstrap.bundle.min.js") %> "></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/Scripts/bootstrap.bundle.js") %> "></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/Scripts/bootstrap.min.js") %> "></script>
    <style type="text/css">
        .form-label,
        .gridView tr td,
        .form-control,
        .form-select,
        .btn,
        .headerContent2 {
            font-size: 0.9rem !important;
        }

        body .card .card-header a {
            color: #8b58c1 !important;
            font-size: 0.9rem !important;
            font-weight: bold !important;
            display: flex !important;
        }

        .form-header {
            background: transparent linear-gradient(98deg, #6d4fb3 0%, #165FC7 100%) 0% 0% no-repeat padding-box;
            padding: 15px;
            color: white;
            border-radius: 8px;
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 30px;
        }

            .form-header h6 {
                margin: 0;
                font-weight: 700;
                font-size: 1rem;
            }
    </style>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(datepicker);
            datepicker();
        });
        function datepicker() {
            $("input[type=text][id*=TxtEffectiveDate]").datepicker({ dateFormat: 'dd/mm/yy' });
        }
    </script>

    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>

    <script type="text/javascript" language="javascript" id="Script1">
        var cal1x = new CalendarPopup("testdiv1");
    </script>

    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 450;
            var y = 500;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

        function NumValidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
                returnValue = true;
            if (navigator.appName.indexOf('Microsoft') != -1)
                window.event.returnValue = returnValue;
            return returnValue;
        }

        function validateAlphanumeric(input) {
            const regex = /^[a-zA-Z0-9 ]+$/;
            if (!regex.test(input.value.trim())) {
                alert("Only alphanumeric characters and spaces are allowed.");
                input.value = "";
                input.focus();
            }
        }

        function validateFileUpload(input) {
            var allowedExtensions = /(\.pdf|\.jpg|\.jpeg)$/i;
            if (!allowedExtensions.exec(input.value)) {
                alert('Only PDF, JPG, and JPEG files are allowed.');
                input.value = '';
                return false;
            }
            return true;
        }
    </script>



</head>

<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" onunload="window.history.forward(1);">
    <form id="form1" runat="server" autocomplete="off">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
            <CompositeScript>
                <Scripts>
                    <asp:ScriptReference Path="~/js files/jquery-2.1.1.min.js" />
                    <asp:ScriptReference Path="~/js files/NewUI/jquery-migrate-1.0.0.js" />
                    <asp:ScriptReference Path="~/js files/jquery.numeric.js" />
                    <asp:ScriptReference Path="~/js files/jquery.timeentry.min.js" />
                    <asp:ScriptReference Path="~/js files/NewUI/main.js" />
                    <asp:ScriptReference Path="~/js files/Common.js" />
                    <asp:ScriptReference Path="~/js files/claimsv3.js" />

                    <asp:ScriptReference Path="~/hConnect/ajaxtabs/tabcontent.js" />

                </Scripts>
            </CompositeScript>
        </ajaxToolkit:ToolkitScriptManager>
        <%--<div style="width: 100%; text-align: center;">
            <img alt="" height="50px" src="http://cmchistn.com/img/logo.jpg" id="hconlogo1" />
        </div>--%>
        <%--<a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>--%>
        <asp:HiddenField ID="hidGeneralInfo" runat="server"></asp:HiddenField>
        <%--<div id="divmessage" runat="server" style="width: 100%">           
            <asp:Label ID="LblInfrafacilities" runat="server" CssClass="form-label small"></asp:Label>            
        </div>--%>
        <div class="form-header" id="myHeader">
            <div class="text-start">
                <span id="refno" runat="server" style="font-size: 15px; font-weight: bold;"></span>
            </div>
            <div class="flex-grow-1 text-center">
                <h6 class="mb-0">Health Care Provider Empanelment Request</h6>
            </div>
        </div>
        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>
        <div class="container-fluid">
            <div id="accordion1">
                <div id="Div_SpecialityDetails" class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">General Infrastructure</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GVcategoryDetails" runat="server" Width="100%"
                                AutoGenerateColumns="false" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVcategoryDetails_RowDataBound">
                                <Columns>
                                    <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Category"></asp:BoundField>

                                    <asp:TemplateField HeaderText="Available" Visible="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" Checked="true" EnableViewState="true" ToolTip='<%# Eval("AVAILABLE") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Total Beds">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TxtTotalBeds" runat="server" Text='<%# Eval("TOTAL_BEDS") %>' MaxLength="5" CssClass="form-control" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cost per Bed">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TxtCostPerBed" runat="server" Text='<%# Eval("COST_PER_BED") %>' MaxLength="10" CssClass="form-control" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="#Beds for Female" Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TxtBedsFemale" runat="server" Text='<%# Eval("NO_BEDS_FEMALE") %>'
                                                MaxLength="5" Enabled="false" ondragstart="return false" CssClass="form-control" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="#Beds for Male" Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TxtBedsMale" runat="server" Text='<%# Eval("NO_BEDS_MALE") %>'
                                                MaxLength="5" Enabled="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Equipments" HeaderStyle-Width="35%" Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TxtEquipments" runat="server" Text='<%# Eval("EQUIPMENTS") %>'
                                                MaxLength="2000" Enabled="false" CssClass="form-control" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Equipment Photo File" HeaderStyle-Width="20%" Visible="false">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="File_GVCategory" runat="server" Enabled="false" CssClass="form-control" /><br />
                                            <asp:Label ID="LblGVCategory" runat="server" Text='<%# Eval("EQUPMENT_PHOTO_FILE") %>'
                                                CssClass="btn-link small" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                                <%--<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div id="tr_HospInfraDesignation" class="container-fluid" runat="server" visible="false">
            <div id="accordion2">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse2">Radiologist</a>
                    </div>
                    <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                        <div class="card-body">

                            <asp:GridView CssClass="custom-grid display" ID="GV_Radiologist" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_Radiologist_RowDeleting" OnRowDataBound="GV_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />
                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:UpdatePanel ID="upd_Radiologist" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                                </ContentTemplate>
                                                <Triggers>
                                                </Triggers>
                                            </asp:UpdatePanel>
                                            <asp:LinkButton ID="lblDocument1" runat="server" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="Radiologist" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%-- <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div id="accordion3">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse3">Pathologist</a>
                    </div>
                    <div id="collapse3" class="collapse show" data-bs-parent="#accordion3">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GV_Pathologist" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_Pathologist_RowDeleting" OnRowDataBound="GV_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="Pathologist" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%-- <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div id="accordion4">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse4">Sonologist</a>
                    </div>
                    <div id="collapse4" class="collapse show" data-bs-parent="#accordion4">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GV_Sonologist" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_Sonologist_RowDeleting" OnRowDataBound="GV_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="Sonologist" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%-- <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div id="accordion5">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse5">Duty Medical Officier</a>
                    </div>
                    <div id="collapse5" class="collapse show" data-bs-parent="#accordion5">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GV_DMO" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_DMO_RowDeleting" OnRowDataBound="GV_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="DMO" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%-- <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div id="accordion6">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse6">Nursing Staff</a>
                    </div>
                    <div id="collapse6" class="collapse show" data-bs-parent="#accordion6">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GV_NursingStaff" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_NursingStaff_RowDeleting" OnRowDataBound="GV_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="NursingStaff" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%--  <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div id="accordion7">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse7">Other Technicians (ECHO, USG, X-ray etc,.)</a>
                    </div>
                    <div id="collapse7" class="collapse show" data-bs-parent="#accordion7">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GV_OtherTech" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_OtherTech_RowDeleting" OnRowDataBound="GV_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="OtherTech" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%--<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div id="accordion8">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse8">Ambulance Paramedics</a>
                    </div>
                    <div id="collapse8" class="collapse show" data-bs-parent="#accordion8">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GV_Ambulance" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_Ambulance_RowDeleting" OnRowDataBound="GV_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="Ambulance" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%-- <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="tr_AutismInfraDesignation" runat="server" visible="false">
            <div id="accordion9">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse9">Occupational Therapy</a>
                    </div>
                    <div id="collapse9" class="collapse show" data-bs-parent="#accordion9">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GVA_OccupationalTherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GVA_OccupationalTherapy_RowDeleting" OnRowDataBound="GVA_OccupationalTherapy_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="A_OccupationalTherapy" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%-- <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div id="accordion10">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse10">Speech & Language Therapy</a>
                    </div>
                    <div id="collapse10" class="collapse show" data-bs-parent="#accordion10">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GVA_SpeechLanguageTherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GVA_SpeechLanguageTherapy_RowDeleting"
                                OnRowDataBound="GVA_SpeechLanguageTherapy_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="A_SpeechLanguageTherapy" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%--<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div id="accordion11">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse11">Developmental Therapy</a>
                    </div>
                    <div id="collapse11" class="collapse show" data-bs-parent="#accordion11">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GVA_DevelopmentalTherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GVA_DevelopmentalTherapy_RowDeleting"
                                OnRowDataBound="GVA_DevelopmentalTherapy_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="A_DevelopmentalTherapy" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%--<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div id="accordion12">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse12">Psychological Services</a>
                    </div>
                    <div id="collapse12" class="collapse show" data-bs-parent="#accordion12">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GVA_PsychologicalServices" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GVA_PsychologicalServices_RowDeleting"
                                OnRowDataBound="GVA_PsychologicalServices_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="A_PsychologicalServices" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%-- <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div id="accordion13">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse13">Physiotherapy</a>
                    </div>
                    <div id="collapse13" class="collapse show" data-bs-parent="#accordion13">
                        <div class="card-body">
                            <asp:GridView CssClass="custom-grid display" ID="GVA_Physiotherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GVA_Physiotherapy_RowDeleting"
                                OnRowDataBound="GVA_Physiotherapy_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Registration Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qualification">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Other practicing hospitals">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document">
                                        <ItemTemplate>
                                            <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="A_Physiotherapy" CssClass="btn btn-primary btn-sm-gridview" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                </Columns>
                                <%--<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                <AlternatingRowStyle BackColor="GhostWhite" />--%>
                            </asp:GridView>


                            <table width="100%">
                                <tr>
                                    <td class="headerContent">Other Therapies</td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:GridView CssClass="custom-grid display" ID="GVA_OtherTherapies" runat="server" Width="100%" AutoGenerateColumns="False"
                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GVA_OtherTherapies_RowDeleting"
                                            OnRowDataBound="GVA_OtherTherapies_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                            <Columns>
                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                                <asp:TemplateField HeaderText="Name">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Registration Number">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Qualification">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Other practicing hospitals">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Document">
                                                    <ItemTemplate>
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                    </ItemTemplate>
                                                    <FooterStyle HorizontalAlign="Right" />
                                                    <FooterTemplate>
                                                        <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="A_OtherTherapies" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                            </Columns>
                                            <%-- <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                            <AlternatingRowStyle BackColor="GhostWhite" />--%>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>

                            <table width="100%">
                                <tr>
                                    <td class="headerContent">Other Specialists</td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:GridView CssClass="custom-grid display" ID="GVA_OtherSpecialists" runat="server" Width="100%" AutoGenerateColumns="False"
                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true"
                                            OnRowDeleting="GVA_OtherSpecialists_RowDeleting"
                                            OnRowDataBound="GVA_OtherSpecialists_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                            <Columns>
                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                                <asp:TemplateField HeaderText="Name">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Registration Number">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Qualification">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Other practicing hospitals">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Document">
                                                    <ItemTemplate>
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                    </ItemTemplate>
                                                    <FooterStyle HorizontalAlign="Right" />
                                                    <FooterTemplate>
                                                        <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="A_OtherSpecialists" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                            </Columns>
                                            <%-- <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                            <AlternatingRowStyle BackColor="GhostWhite" />--%>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>

                            <table width="100%">
                                <tr>
                                    <td class="headerContent">Additional Facilities</td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:GridView CssClass="custom-grid display" ID="GVA_AdditionalFacilities" runat="server" Width="100%" AutoGenerateColumns="False"
                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true"
                                            OnRowDeleting="GVA_AdditionalFacilities_RowDeleting"
                                            OnRowDataBound="GVA_AdditionalFacilities_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                            <Columns>
                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                                <asp:TemplateField HeaderText="Name">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Registration Number">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Qualification">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Other practicing hospitals">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Document">
                                                    <ItemTemplate>
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" onchange="validateFileUpload(this)"></asp:FileUpload>
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                    </ItemTemplate>
                                                    <FooterStyle HorizontalAlign="Right" />
                                                    <FooterTemplate>
                                                        <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="A_AdditionalFacilities" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                            </Columns>
                                            <%--<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                            <AlternatingRowStyle BackColor="GhostWhite" />--%>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <br />
        <%-- <div class="row">
            <div class="col-sm-12 text-center">
                <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-primary btn-sm" OnClick="btnBack_Click" />
                <asp:Button ID="BtnInfraFacilities" runat="server" Text="Save & Next" CssClass="btn btn-primary btn-sm" OnClick="BtnInfraFacilities_Click" />
            </div>
        </div>--%>
        <br />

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
        <asp:UpdatePanel ID="Upl_Message" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <!-- Custom Alert Popup (Matches UI image you provided) -->
                <div id="CustomAlert" class="custom-alert-container d-none">
                    <div class="custom-alert-box">
                        <div id="CustomAlertIcon" class="custom-alert-icon success-icon">
                            <i class="fa fa-check-circle"></i>
                        </div>
                        <h4 id="CustomAlertTitle" class="text-success fw-bold"></h4>
                        <p class="custom-alert-message"></p>
                        <p class="custom-alert-subtext"></p>
                        <button type="button" id="CustomAlertBtn" class="btn btn-success rounded-pill px-4">Continue</button>
                    </div>
                </div>

                <!-- Hidden div for any server messages -->
                <div id="div1" runat="server" style="display: none;">
                    <asp:Label ID="Lblmsg" CssClass="form-label small" runat="server"></asp:Label>
                </div>

            </ContentTemplate>
            <Triggers>
                <%-- <asp:AsyncPostBackTrigger ControlID="BtnSave" />--%>
            </Triggers>
        </asp:UpdatePanel>
        <div class="row">
            <div class="col-sm-12 text-center">
                <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-primary btn-sm" OnClick="btnBack_Click" OnClientClick="onUpdating()" />
                <asp:Button ID="BtnInfraFacilities" runat="server" Text="Save & Next" CssClass="btn btn-primary btn-sm" OnClientClick="onUpdating()" OnClick="BtnInfraFacilities_Click" />
            </div>
        </div>
        <div>
            <br />
            <br />
        </div>
    </form>
</body>
</html>
