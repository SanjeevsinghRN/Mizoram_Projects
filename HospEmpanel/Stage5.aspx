<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Stage5.aspx.cs"
    Inherits="HospEmpanel_Stage5" MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Entity Empanellment Management </title>
    <%--    <link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
    <link type="text/css" href="../jquery-ui-1.8.16.custom.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
    <script src="../jquery-1.6.2.min.js" type="text/javascript"></script>
    <script src="../jquery-ui-1.8.16.custom.min.js" type="text/javascript"></script>
    <style type="text/css">
        .form-label,
        .gridView tr td,
        .form-control,
        .form-select,
        .btn,
        .headerContent2 {
            font-size: 0.9rem !important;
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

        .custom-collapse-link {
            color: #8b58c1 !important;
            font-size: 0.9rem !important;
            font-weight: bold !important;
            display: flex !important;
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
                <%--<div id="Div_SpecialityDetails" class="card">--%>
                <div class="card-header">
                    <a data-bs-toggle="collapse" class="custom-collapse-link" href="#collapse1">Medical Infrastructure</a>
                </div>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-12">
                                <a href="Check list for Eligibility and Common Criterion.pdf" target="_blank" class="btn-link small">Please read the Check list before updating the below details</a>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GVAccess" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Access" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" onchange="validateFileUpload(this);" Style="width: 30%;" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" Style="width: 30%;" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EAS" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--<HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GVRamp" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Ramp" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" onchange="validateFileUpload(this);" Style="width: 30%;" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" CssClass="btn-link" Style="width: 30%;" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_ERP" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--                                    <HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GVLift" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Lift" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="justify-content-center">
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" onchange="validateFileUpload(this);" Style="width: 30%;" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" CssClass="btn-link" Style="width: 30%;" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_ELT" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--<HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_Maintanance" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Maintanance" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="justify-content-center">
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" Style="width: 30%;" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EMN" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%-- <HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_FireSafety" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Fire Safety" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="justify-content-center">
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EFS" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--<HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_IMS" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="IMS" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="justify-content-center">
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" Style="width: 30%;" MaxLength="100" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" Style="width: 30%;" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EIM" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <HeaderStyle CssClass="form-label small" />
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_BMW" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="BMW" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="justify-content-center">
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" Style="width: 30%;" MaxLength="100" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EBM" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--                                    <HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_Laboratory" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Laboratory" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="justify-content-center">
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" Style="width: 30%;" MaxLength="100" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_ELA" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--<HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_Imaging" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Imaging" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" Style="width: 30%;" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EIG" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--<HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_Pharmacy" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Pharmacy" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" Style="width: 30%;" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EPH" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%-- <HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_Ambulance" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Ambulance" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" Style="width: 30%;" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EAM" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--<HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_MRD" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="MRD" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_MRD" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--<HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_HIC" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="HIC" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" Style="width: 30%;" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_HIC" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--<HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_Operating_Theatre" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Operating Theatre" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EOT" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%-- <HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_Ward" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Ward" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" Style="width: 30%;" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EWD" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--<HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_BloodBank" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Blood Bank" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" Style="width: 30%;" MaxLength="100" onchange="validateFileUpload(this);" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" Style="width: 30%;" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EBB" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--                                    <HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_Certificates" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Certificates" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EAC" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <%--<HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_Toilet" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Barrier free access toilet" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" Style="width: 30%;" CssClass="form-control" MaxLength="100" onchange="validateFileUpload(this);" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Style="width: 30%;" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_ETI" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%-- <HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView CssClass="custom-grid display" ID="GV_Water" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                    AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Drinking Water" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                        <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                    CssClass="form-control" MaxLength="100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Document">
                                            <ItemTemplate>
                                                <div class="input-group">
                                                    <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                    <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_EWA" CssClass="btn btn-primary btn-sm-gridview" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <%--<HeaderStyle CssClass="form-label small" />--%>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
                <%--</div>--%>
            </div>
            <br />

            <div id="accordion2">
                <div id="tr_Criteria_Speciality" runat="server" visible="false">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" class="custom-collapse-link" href="#collapse2">Common Criteria for all Specialities</a>
                    </div>
                    <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="custom-grid display" ID="GV_HR" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                        CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                        AlternatingRowStyle-BackColor="GhostWhite">
                                        <Columns>
                                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="HR" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                            <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                        CssClass="form-control" MaxLength="100" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Document">
                                                <ItemTemplate>
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" Style="width: 30%;" CssClass="form-control" MaxLength="100" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Style="width: 30%;" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_CHR" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <%--<HeaderStyle CssClass="form-label small" />--%>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="custom-grid display" ID="GV_NursingStaff" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                        CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                        AlternatingRowStyle-BackColor="GhostWhite">
                                        <Columns>
                                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Nursing Staff" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                            <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                        CssClass="form-control" MaxLength="100" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Document">
                                                <ItemTemplate>
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" Style="width: 30%;" CssClass="form-control" MaxLength="100" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Style="width: 30%;" Text='<%# Eval("DOCUMENT1") %>' MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_CNS" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <%--<HeaderStyle CssClass="form-label small" />--%>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="custom-grid display" ID="GV_LaboratoryC" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                        CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                        AlternatingRowStyle-BackColor="GhostWhite">
                                        <Columns>
                                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Laboratory & Imaging" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                            <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                        CssClass="form-control" MaxLength="100" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Document">
                                                <ItemTemplate>
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" Style="width: 30%;" MaxLength="100" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_CLA" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <%--<HeaderStyle CssClass="form-label small" />--%>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="custom-grid display" ID="GV_MaintananceC" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                        CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                        AlternatingRowStyle-BackColor="GhostWhite">
                                        <Columns>
                                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Maintanance" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                            <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                        CssClass="form-control" MaxLength="100" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Document">
                                                <ItemTemplate>
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" Style="width: 30%;" MaxLength="100" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_CMA" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <%--<HeaderStyle CssClass="form-label small" />--%>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="custom-grid display" ID="GV_Radiology" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                        CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                        AlternatingRowStyle-BackColor="GhostWhite">
                                        <Columns>
                                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Radiology" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                            <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                        CssClass="form-control" MaxLength="100" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Document">
                                                <ItemTemplate>
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_CRA" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <%-- <HeaderStyle CssClass="form-label small" />--%>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="custom-grid display" ID="GV_ICU" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                        CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                        AlternatingRowStyle-BackColor="GhostWhite">
                                        <Columns>
                                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="ICU" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                            <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                        CssClass="form-control" MaxLength="100" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Document">
                                                <ItemTemplate>
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_CIC" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <%--<HeaderStyle CssClass="form-label small" />--%>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="custom-grid display" ID="GV_Accident" runat="server" Width="100%" OnRowCommand="GV_Upload_RowCommand"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                        CaptionAlign="Left" AllowPaging="false" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound"
                                        AlternatingRowStyle-BackColor="GhostWhite">
                                        <Columns>
                                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Accident and Emergency Care" ItemStyle-Width="25%" HeaderStyle-Width="25%"></asp:BoundField>

                                            <asp:TemplateField HeaderText="Yes / No" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%" HeaderStyle-Width="15%">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>'
                                                        CssClass="form-control" MaxLength="100" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Document">
                                                <ItemTemplate>
                                                    <div class="input-group">
                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control" MaxLength="100" Style="width: 30%;" onchange="validateFileUpload(this);" />
                                                        <asp:LinkButton ID="lblDocument1" runat="server" Text='<%# Eval("DOCUMENT1") %>' Style="width: 30%;" MaxLength="100" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CommandName="Upload_CAC" CssClass="btn btn-primary btn-sm-gridview" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <%--<HeaderStyle CssClass="form-label small" />--%>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>



            </div>
            <div class="row">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-primary btn-sm" OnClick="btnBack_Click" OnClientClick="onUpdating()" />
                    <asp:Button ID="BtnInfraFacilities" runat="server" Text="Save & Next" CssClass="btn btn-primary btn-sm" OnClick="BtnInfraFacilities_Click" OnClientClick="onUpdating()" />
                </div>
            </div>
        </div>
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
        <div>
            <br />
            <br />
        </div>
    </form>
</body>
</html>
