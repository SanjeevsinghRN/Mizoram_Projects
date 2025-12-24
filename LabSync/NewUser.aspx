<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HighEndPerformance.aspx.cs" Inherits="Dashboard_HighEndPerformance" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>High-End Performance (Package Wise)</title>

    <link href="/bootstrap.min.css" rel="stylesheet" />
    <script src="jquery.min.js"></script>
    <script src="bootstrap-datepicker.min.js"></script>
    <link href="bootstrap.min.css" rel="stylesheet" />
    <script src="bootstrap.bundle.min.js"></script>

    <script>
        $(document).ready(function () {
            $('.datepicker').datepicker({
                format: "dd-mm-yyyy",
                autoclose: true,
                todayHighlight: true,
                orientation: "bottom auto",
                endDate: new Date(),       // 🚫 disable all future dates
                beforeShowDay: function (date) {
                    var today = new Date();
                    today.setHours(0, 0, 0, 0);

                    if (date > today) {
                        return {
                            enabled: false,
                            classes: 'future-date',
                            tooltip: 'Future dates not allowed'
                        };
                    }
                    return true;
                }
            });
        });
    </script>

    <style>
        /* Loader overlay */
        #loader {
            position: fixed;
            width: 100%;
            height: 100%;
            top: 0;
            left: 0;
            background: rgba(255,255,255,0.8) url('https://i.gifer.com/YCZH.gif') center center no-repeat;
            z-index: 2000;
            display: none;
        }

        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f9f9f9;
            font-size: 12px;
            max-height: 90vh;
        }

        .page-header {
            text-align: center;
            font-size: 18px;
            font-weight: 600;
            color: #0d6efd;
            margin: 0;
            padding: 12px 0;
            background-color: #fff;
            border-bottom: 1px solid #ddd;
            position: sticky;
            top: 0;
            z-index: 1000;
        }

        .sticky-filters {
            position: sticky;
            top: 60px;
            z-index: 999;
            background: #fff;
            padding: 8px 12px;
            border-bottom: 1px solid #ddd;
            box-shadow: 0 2px 4px rgba(0,0,0,0.08);
        }

        .table-container {
            width: 100%;
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0 4px 8px rgba(0,0,0,0.1);
            margin-top: 10px;
        }

        .table-scroll {
            max-height: 70vh;
            overflow-y: auto;
            padding: 0 10px 10px 10px;
        }

        .repeater-table {
            width: 100%;
            table-layout: fixed;
            border-collapse: collapse;
            font-size: 12px;
        }

        .repeater-table th,
        .repeater-table td {
            padding: 4px 6px;
            text-align: center;
            overflow: hidden;
            white-space: nowrap;
            text-overflow: ellipsis;
            vertical-align: middle;
        }

        .repeater-table thead th {
            position: sticky;
            top: 0;
            z-index: 5;
            background-color: #0d6efd;
            color: #fff;
        }

        .repeater-table tr:nth-child(even) {
            background-color: #f2f2f2;
        }

        .repeater-table tr:hover {
            background-color: #0d6efd;
            color: #fff;
        }

        td[title] { cursor: pointer; }

        .form-label { font-size: 0.9rem; font-weight: 600; }

        .form-control, .form-select {
            font-size: 0.8rem;
            border: 1px solid #0d6efd;
            border-radius: 8px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.15);
            background-color: #fff;
            padding: 8px;
        }

        .positive { color: green; font-weight: 600; }
        .negative { color: red; font-weight: 600; }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div id="loader"></div>

        <h2 id="h2Header" runat="server" class="page-header">High-End Performance (Package Wise)</h2>

        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="table-container">
            <asp:UpdatePanel ID="updMain" runat="server" UpdateMode="Conditional">
                <ContentTemplate>

                    <!-- Filters -->
                    <div class="container-fluid sticky-filters">
     <div class="row g-3 align-items-center small">
         <div class="col-md-3">
             <label for="ddlreports" class="form-label">Report Type</label>
             <asp:DropDownList ID="ddlreports" CssClass="form-select form-select-sm" AutoPostBack="true"
                 runat="server" OnSelectedIndexChanged="ddlreports_SelectedIndexChanged">
                 <asp:ListItem Text="-- Select Report --" Value=""></asp:ListItem>
                 <asp:ListItem Text="High-End Performance (Package Wise)" Value="HEPP" Selected="True"></asp:ListItem>
                 <asp:ListItem Text="High end performance (Hospital wise)" Value="HEPH"></asp:ListItem>
                 <asp:ListItem Text="Specialty wise performance" Value="SPP"></asp:ListItem>
                 <asp:ListItem Text="Complete list of CMCHIS packages" Value="CMCHISP"></asp:ListItem>
                 <asp:ListItem Text="Complete list of PMJAY packages" Value="PMJAYP"></asp:ListItem>
             </asp:DropDownList>
         </div>
         <div id="divRefNo" class="col-md-3 filter-refno" runat="server" style="display: none;">
             <label for="ddlRefNoPrefix" class="form-label">Ref No</label>
             <asp:DropDownList ID="ddlRefNoPrefix" CssClass="form-select form-select-sm" runat="server">
                 
             </asp:DropDownList>
         </div>

         <div id="divHospital" class="col-md-3 filter-hospital" runat="server" style="display: none;">
             <label for="ddlHospital" class="form-label">Hospital Wise</label>
             <asp:DropDownList ID="ddlHospital" CssClass="form-select form-select-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlHospital_SelectedIndexChanged">
             </asp:DropDownList>
         </div>

         <div id="divSpeciality" class="col-md-3 filter-speciality" runat="server" style="display: none;">
             <label for="ddlspeciality" class="form-label">Specialty Wise</label>
             <asp:DropDownList ID="ddlspeciality" CssClass="form-select form-select-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlspeciality_SelectedIndexChanged">
             </asp:DropDownList>
         </div>

         <div id="divFromDate" class="col-md-3" runat="server" style="display: none;">
             <label for="txtFromDate" class="form-label">From Date</label>
             <asp:TextBox ID="txtFromDate" CssClass="form-control form-control-sm datepicker" runat="server" placeholder="dd-mm-yyyy"></asp:TextBox>
         </div>

         <div id="divToDate" class="col-md-3" runat="server" style="display: none;">
             <label for="txtToDate" class="form-label">To Date</label>
             <asp:TextBox ID="txtToDate" CssClass="form-control form-control-sm datepicker" runat="server" placeholder="dd-mm-yyyy"></asp:TextBox>
         </div>


     </div>

     <div class="row mt-3">
         <div class="col-12 d-flex justify-content-center gap-2">
             <asp:Button ID="btnSearch"
                 CssClass="btn btn-primary btn-sm btn-search-export"
                 runat="server" Text="Search" OnClick="btnSearch_Click"/>

             <asp:Button ID="btnexport"
                 CssClass="btn btn-success btn-sm btn-search-export"
                 OnClick="btnexport_Click" runat="server" Text="Export Excel" />

             <asp:Button ID="btnexportAll"
                 CssClass="btn btn-warning btn-sm btn-search-export"
                 OnClick="btnExportAll_Click" runat="server" Text="Export All Excel Report" />
         </div>
     </div>

 </div>

                    <!-- Tables -->
                    <div class="table-scroll">
                            <div id="repter1" runat="server" style="display: none">
        <table class="table table-striped table-hover repeater-table" style="cursor: pointer;">
            <thead>
                <tr>
                    <th rowspan="2">Sl.#</th>
                    <th rowspan="2">Package Wise</th>
                    <th colspan="2">Previous Year</th>
                    <th colspan="2">Current Year</th>
                    <th colspan="2">% Change</th>
                </tr>
                <tr>
                    <th>No's.</th>
                    <th>Amount</th>
                    <th>No's.</th>
                    <th>Amount</th>
                    <th>No's.</th>
                    <th>Amount</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptHighEnd" runat="server" OnItemDataBound="rptHighEnd_ItemDataBound">
                    <ItemTemplate>
                        <tr id="trRow" runat="server">
                            <td title='<%# Container.ItemIndex + 1 %>'>
                                <%# Container.ItemIndex + 1 %>
                            </td>

                            <td>
                                <asp:Label ID="lblPackageName" runat="server"
                                    Text='<%# Eval("PackageName") %>'
                                    ToolTip='<%# Eval("PackageName") %>'
                                    CssClass="tooltip-label"></asp:Label>
                            </td>

                            <td class="num" title='<%# Eval("Count_LastYear") %>'>
                                <%# Eval("Count_LastYear") %>
                            </td>

                            <td class="num"
                                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_LastYear")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_LastYear")) %>
                            </td>

                            <td class="num" title='<%# Eval("Count_CurrentYear") %>'>
                                <%# Eval("Count_CurrentYear") %>
                            </td>

                            <td class="num"
                                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_CurrentYear")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_CurrentYear")) %>
                            </td>

                            <td class="num" title='<%# Eval("Count_PercentChange") %>'>
                                <%# Eval("Count_PercentChange") %>
                            </td>

                            <td class="num"
                                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("Amount_PercentChange")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("Amount_PercentChange")) %>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>

            </tbody>
        </table>
    </div>

    <div id="repter2" runat="server" style="display: none">
        <table class="table table-striped table-hover repeater-table" style="cursor: pointer;">
            <thead>
                <tr>
                    <th rowspan="2">Sl.#</th>
                    <th rowspan="2">Hospital Name</th>
                    <th colspan="2">Previous Year</th>
                    <th colspan="2">Current Year</th>
                    <th colspan="2">% Change</th>
                </tr>
                <tr>
                    <th>No's.</th>
                    <th>Amount</th>
                    <th>No's.</th>
                    <th>Amount</th>
                    <th>No's.</th>
                    <th>Amount</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptHighEndHospital" runat="server" OnItemDataBound="rptHighEndHospital_ItemDataBound">
                    <ItemTemplate>
                        <tr id="trRow" runat="server" style="cursor: pointer;" title='<%# Eval("HospitalName") %>'>
                            <td><%# Container.ItemIndex + 1 %></td>

                            <td>
                                <asp:Label ID="lblPackageName" runat="server"
                                    Text='<%# Eval("HospitalName") %>'
                                    ToolTip='<%# Eval("HospitalName") %>'
                                    CssClass="tooltip-label">
                                </asp:Label>
                            </td>

                            <td class="num" title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("Count_LastYear")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("Count_LastYear")) %>
                            </td>

                            <td class="num" title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_LastYear")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_LastYear")) %>
                            </td>

                            <td class="num" title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("Count_CurrentYear")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("Count_CurrentYear")) %>
                            </td>

                            <td class="num" title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_CurrentYear")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_CurrentYear")) %>
                            </td>

                            <td class="num" title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("Count_PercentChange")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("Count_PercentChange")) %>
                            </td>

                            <td class="num" title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("Amount_PercentChange")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("Amount_PercentChange")) %>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>

            </tbody>
        </table>
    </div>

    <div id="repter3" runat="server" style="display: none">
        <table class="table table-striped table-hover repeater-table" style="cursor: pointer;">
            <thead>
                <tr>
                    <th rowspan="2">Sl.#</th>
                    <th rowspan="2">Speciality</th>
                    <th colspan="2">Previous Year</th>
                    <th colspan="2">Current Year</th>
                    <th colspan="2">% Change</th>
                </tr>
                <tr>
                    <th>No</th>
                    <th>Amount</th>
                    <th>No</th>
                    <th>Amount</th>
                    <th>No</th>
                    <th>Amount</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptSpecialtyPerformance" runat="server" OnItemDataBound="rptSpecialtyPerformance_ItemDataBound">
                    <ItemTemplate>
                        <tr id="trRow" runat="server">
                            <td title='<%# Container.ItemIndex + 1 %>'>
                                <%# Container.ItemIndex + 1 %>
                            </td>

                            <td>
                                <asp:Label ID="lblPackageName" runat="server"
                                    Text='<%# Eval("PackageCategory") %>'
                                    ToolTip='<%# Eval("PackageCategory") %>'
                                    CssClass="tooltip-label"></asp:Label>
                            </td>

                            <td class="num" title='<%# Eval("Count_LastYear") %>'>
                                <%# Eval("Count_LastYear") %>
                            </td>

                            <td class="num"
                                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_LastYear")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_LastYear")) %>
                            </td>

                            <td class="num" title='<%# Eval("Count_CurrentYear") %>'>
                                <%# Eval("Count_CurrentYear") %>
                            </td>

                            <td class="num"
                                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_CurrentYear")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("TotalAmt_CurrentYear")) %>
                            </td>

                            <td class="num" title='<%# Eval("Count_PercentChange") %>'>
                                <%# Eval("Count_PercentChange") %>
                            </td>

                            <td class="num"
                                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("Amount_PercentChange")) %>'>
                                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("Amount_PercentChange")) %>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>


    <div id="repter4" runat="server" style="display: none">

        <table class="table table-striped table-hover repeater-table" style="cursor: pointer;">
            <thead>
                <tr>
                    <th rowspan="2">S.No.</th>
                    <th rowspan="2">Package Name</th>
                    <th rowspan="2">Package Code</th>
                    <th colspan="2">Preauth Approved</th>
                    <th colspan="2">Claims Paid (ACH)</th>
                </tr>
                <tr>
                    <th>No's.</th>
                    <th>Amount</th>
                    <th>No's.</th>
                    <th>Amount</th>
                </tr>
            </thead>
            <tbody>
                  <asp:Repeater ID="rptcmchispkg" runat="server" OnItemDataBound="rptcmchispkg_ItemDataBound">
    <ItemTemplate>
        <tr id="trRow" runat="server">
            <td><%# Container.ItemIndex + 1 %></td>
            <td>
                <asp:Label ID="lblPackageName" runat="server" 
                    Text='<%# Eval("PackageName") %>' 
                    ToolTip='<%# Eval("PackageName") %>'></asp:Label>
            </td>
            <td title='<%# Eval("PackageCode") %>'><%# Eval("PackageCode") %></td>

            <td class="num" 
                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("PreauthNo")) %>'>
                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("PreauthNo")) %>
            </td>

            <td class="num" 
                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("PreauthAmnt")) %>'>
                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("PreauthAmnt")) %>
            </td>

            <td class="num" 
                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("ClaimNo")) %>'>
                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("ClaimNo")) %>
            </td>

            <td class="num" 
                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("ClaimPaidAmnt")) %>'>
                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("ClaimPaidAmnt")) %>
            </td>
        </tr>
    </ItemTemplate>
</asp:Repeater>
            </tbody>
        </table>
    </div>


    <div id="repter5" runat="server" style="display: none">
        <table class="table table-striped table-hover repeater-table" style="cursor: pointer;">
            <thead>
                <tr>
                    <th rowspan="2">S.No.</th>
                    <th rowspan="2">Package Name</th>
                    <th rowspan="2">Package Code</th>
                    <th colspan="2">Preauth Approved</th>
                    <th colspan="2">Claims Paid (ACH)</th>
                </tr>
                <tr>
                    <th>No's.</th>
                    <th>Amount</th>
                    <th>No's.</th>
                    <th>Amount</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptPMJAYPackages" runat="server" OnItemDataBound="rptcmchispkg_ItemDataBound">
    <ItemTemplate>
        <tr id="trRow" runat="server">
            <td><%# Container.ItemIndex + 1 %></td>
            <td>
                <asp:Label ID="lblPackageName" runat="server" 
                    Text='<%# Eval("PackageName") %>' 
                    ToolTip='<%# Eval("PackageName") %>'></asp:Label>
            </td>
            <td title='<%# Eval("PackageCode") %>'><%# Eval("PackageCode") %></td>

            <td class="num" 
                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("PreauthNo")) %>'>
                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("PreauthNo")) %>
            </td>

            <td class="num" 
                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("PreauthAmnt")) %>'>
                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("PreauthAmnt")) %>
            </td>

            <td class="num" 
                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("ClaimNo")) %>'>
                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N0}", Eval("ClaimNo")) %>
            </td>

            <td class="num" 
                title='<%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("ClaimPaidAmnt")) %>'>
                <%# string.Format(new System.Globalization.CultureInfo("en-IN"), "{0:N2}", Eval("ClaimPaidAmnt")) %>
            </td>
        </tr>
    </ItemTemplate>
</asp:Repeater>
            </tbody>
        </table>
    </div>
                    </div>

                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="ddlreports" EventName="SelectedIndexChanged" />
                    <asp:AsyncPostBackTrigger ControlID="ddlHospital" EventName="SelectedIndexChanged" />
                    <asp:AsyncPostBackTrigger ControlID="ddlspeciality" EventName="SelectedIndexChanged" />
                    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnexport" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnexportAll" EventName="Click" />
                </Triggers>
            </asp:UpdatePanel>
        </div>

        <script type="text/javascript">
            // Handle loader for UpdatePanel async requests
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_beginRequest(function () { $("#loader").show(); });
            prm.add_endRequest(function () { $("#loader").hide(); });

            // Handle loader for full postbacks
            $(document).on("submit", "form", function () {
                $("#loader").show();
            });
        </script>
    </form>
</body>
</html>
