<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HighEndPerformance.aspx.cs" Inherits="Dashboard_HighEndPerformance" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>High-End Performance (Package Wise)</title>
    <%-- <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.9.0/css/bootstrap-datepicker.min.css" /> <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.6.0/jquery.min.js"></script> <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.9.0/js/bootstrap-datepicker.min.js"></script>--%>
    <%--<link href="/bootstrap.min.css" rel="stylesheet" />--%>
   <%-- <script src="jquery.min.js"></script>
    <script src="bootstrap-datepicker.min.js"></script>
    <link href="~/Content/bootstrap.min.css" rel="stylesheet" />


    <link href="~/Content/bootstrap-datepicker.min.css" rel="stylesheet" />


    <script src="~/Scripts/jquery.min.js"></script>


    <script src="~/Scripts/bootstrap.bundle.min.js"></script>


    <script src="~/Scripts/bootstrap-datepicker.min.js"></script>--%>
   <%-- <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
<link href="https://unpkg.com/gijgo@1.9.14/css/gijgo.min.css" rel="stylesheet" type="text/css" />

<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
<script src="https://unpkg.com/gijgo@1.9.14/js/gijgo.min.js" type="text/javascript"></script>--%>
    
    <link href="Css-js/bootstrap.min.css" rel="stylesheet" />
    <link href="Css-js/gijgo.min.css" rel="stylesheet" />
    <link href="Css-js/css/all.min.css" rel="stylesheet" />
    <%--<link href="../NewUI_V4/Dasboard/css/all.min.css" rel="stylesheet" />--%>
    <script src="Css-js/jquery-3.6.0.min.js"></script>
    <script src="Css-js/bootstrap.bundle.min.js"></script>
    <script src="Css-js/gijgo.min.js" type="text/javascript"></script>

<%-- <script type="text/javascript">
     function initDatePickers() {
         var fromId = '<%= txtFromDate.ClientID %>';
        var toId = '<%= txtToDate.ClientID %>';

         // Destroy existing gijgo datepickers (if any)
         if ($('#' + fromId).data('datepicker')) {
             $('#' + fromId).datepicker('destroy', true);
         }
         if ($('#' + toId).data('datepicker')) {
             $('#' + toId).datepicker('destroy', true);
         }

         // Re-init gijgo
         $('#' + fromId).datepicker({
             uiLibrary: 'bootstrap5',
             format: 'dd-mm-yyyy',
             maxDate: new Date(),
             iconsLibrary: 'fontawesome'
         });

         $('#' + toId).datepicker({
             uiLibrary: 'bootstrap5',
             format: 'dd-mm-yyyy',
             maxDate: new Date(),
             iconsLibrary: 'fontawesome'
         });
     }

     // First load
     $(document).ready(function () {
         initDatePickers();
     });

     // After UpdatePanel partial postback
     Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
         initDatePickers();
     });
 </script>--%>




<%--
    <script>
        $(document).ready(function () {
            $('.datepicker').datepicker({
                format: "dd-mm-yyyy",
                autoclose: true,
                todayHighlight: true,
                orientation: "bottom auto",
                endDate: new Date(), // disable future dates
                beforeShowDay: function (date) {
                    var today = new Date();
                    today.setHours(0, 0, 0, 0);<script src="Css-js/gijgo.min.js"></script>
                    if (date > today) {
                        return { enabled: false, classes: 'future-date', tooltip: 'Future dates not allowed' };
                    }
                    return true;
                }
            });
        });
    </script>--%>

    <style>
        /* Style future disabled dates */ .datepicker table tr td.future-date {
            background-color: #f8d7da !important; /* light red background */
            color: #999 !important; /* grey text */
            cursor: not-allowed !important; /* 🚫 cursor */
        }
    </style>
    <style>
        /* Show pointer cursor when hovering over date input */ .datepicker {
            cursor: pointer !important;
            background-color: #fff; /* ensure it's visible */
        }
    </style>
    <style>
        /* Loader overlay */ #loader {
            position: fixed;
            width: 100%;
            height: 100%;
            top: 0;
            left: 0;
            background: rgba(255,255,255,0.8) url('loader_tn.gif') center center no-repeat;
            background-size: 80px 80px;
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
            color: #009688;
            margin: 0;
           /* padding: 12px 0;*/
            background-color: #fff;
             border: 1px solid #0ead69;  
            position: sticky;
            top: 0;
            z-index: 1000;
        }

        /*.sticky-filters {
            position: sticky;
            top: 90px;*/ /* header height */
            /*z-index: 999;
            background: #fff;
            padding: 8px 12px;
            border-bottom: 1px solid #0ead69;
            box-shadow: 0 2px 4px rgba(0,0,0,0.08);
        }*/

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
            padding: 0 10px 10px 10px; /* top=0, right=10px, bottom=10px, left=10px */
        }

        .repeater-table {
            width: 100%;
            table-layout: fixed;
            border-collapse: collapse;
            font-size: 12px;
        }

            .repeater-table th, .repeater-table td {
                padding: 4px 6px;
                text-align: center;
                overflow: hidden;
                white-space: nowrap;
                text-overflow: ellipsis;
                vertical-align: middle;
                border: 1px solid #0ead69; 
                 border-right: 1px solid #0ead69;
            }

                .repeater-table td.num {
                    text-align: right;
                    font-size: 11px;
                }

            .repeater-table thead th {
                position: sticky;
                top: 0;
                z-index: 5;
                background-color: #009688;
                color: #fff;
            }
            /* Two-row headers */

            .repeater-table thead tr:first-child th {
                position: sticky;
                top: 0;
                z-index: 6;
                background-color: #009688;
                text-align:center !important
            }
            /* Second row of thead */

            .repeater-table thead tr:nth-child(2) th {
                position: sticky;
                top: calc(0px + 1.60rem); /* 1.5rem = height of first row approx */
                z-index: 5;
                background-color: #009688;
                border:1px solid #0ead69;
                text-align:right;
            }

            .repeater-table tr:nth-child(even) {
                background-color: #f2f2f2;
            }

            .repeater-table tr:hover {
                background-color: #009688;
                color: #fff;
            }

        td[title] {
            cursor: pointer;
        }

        .controls-container {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
        }

        .form-label {
            font-size: 0.9rem;
            font-weight: 600;
        }

        .form-control, .form-select {
            font-size: 0.8rem;
            border: 1px solid #009688;
            border-radius: 8px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.15);
            background-color: #fff;
            padding: 8px;
        }

        .tooltip-label {
            cursor: pointer;
        }

        .positive {
            color: green;
            font-weight: 600;
        }

        .negative {
            color: red;
            font-weight: 600;
        }

        @media (max-width: 768px) {
            .repeater-table th, .repeater-table td {
                font-size: 11px;
                padding: 3px 4px;
            }

            .controls-container {
                flex-direction: column;
                align-items: flex-start;
            }
        }
        /* Make second column wider */ /*.repeater-table th:nth-child(2), .repeater-table td:nth-child(2) { width: 300px;*/ /* adjust width as needed */ /*max-width: 300px;*/ /* ensure it doesn’t shrink */ /*text-align: left;*/ /* optional: left align text */ /*white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }*/ /* Make first column (S.No.) narrower */

        .repeater-table th:first-child, .repeater-table td:first-child {
            width: 20px; /* adjust as needed */
            max-width: 20px;
            text-align: left;
        }
        /* Other columns auto width */

        .repeater-table th:nth-child(n+3), .repeater-table td:nth-child(n+3) {
            width: auto;
        }
        /* First column (S.No.) narrower */

       
        /* Second column (Name) wider */

        .repeater-table th:nth-child(2), .repeater-table td:nth-child(2) {
            width: 250px; /* increase width */
            max-width: 250px;
            text-align: left;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
        }
        /* No's. and Amount columns narrower */

        .repeater-table th:nth-child(n+3), .repeater-table td:nth-child(n+3) {
            width: 90px; /* reduce width */
            max-width: 90px;
            text-align: center;
        }
        /* Adjust percent change columns (last two) */

        .repeater-table th:nth-child(8), .repeater-table td:nth-child(8), .repeater-table th:nth-child(7), .repeater-table td:nth-child(7) {
            width: 90px;
            max-width: 90px;
            text-align: center;
        }
     .repeater-table th:last-child,
.repeater-table td:last-child {
    border-right: 1px solid #0ead69; /* ensure right-most border visible */
}

/* Optional: horizontal divider */
.repeater-table tr {
    border-bottom: 1px solid #0ead69;
}
/* Right-align all numeric/amount columns */
.repeater-table td.num,
.repeater-table th.num,
.repeater-table td:nth-child(n+3),
.repeater-table th:nth-child(n+3) {
    text-align: right !important;
}
.headertext {
    color: rgb(119, 17, 34);
    font-size: 20px;
    font-weight: bold;
}
/* Already fixed header */
.page-header {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    z-index: 1100;
}

/* Fixed filter bar below header */
.sticky-filters {
    position: fixed;
    top: 80px; /* height of header */
    left: 0;
    width: 100%;
    z-index: 1000;
    background: #fff;
    padding: 8px 12px;
    /*border-bottom: 1px solid #ddd;*/
    box-shadow: 0 2px 4px rgba(0,0,0,0.08);
}

/* Main content (Repeater/Grid) */
.page-content {
    margin-top: 250px; /* header (60px) + filters (~80px) */
}

    </style>

</head>

<body>
    <form id="form1" runat="server">
        <div id="loader"></div>


       

        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="table-container">
            <asp:UpdatePanel ID="updMain" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                   <!-- Unified Header -->
<div class="page-header d-flex align-items-center justify-content-between">
    <!-- Left Logo -->
    <div class="headerContent2" width="20px;">
        <img alt="Logo" src="../images_hcon/tamilnadu5.gif" id="hconlogo1"  />
    </div>

    <!-- Center Title -->
    <div class="flex-grow-1 text-center headertext">
        Chief Minister's Comprehensive Health Insurance Scheme
    </div>

    <!-- Right Empty (for spacing / future buttons if needed) -->
    <div style="width:60px;"></div>
</div>

<!-- Your Dynamic H2 Header -->


                    <!-- Filters -->
                    <div class="container-fluid sticky-filters">
                        <div class="row g-3 align-items-center small">
                            <div class="col-md-3">
                                <label for="ddlreports" class="form-label">Report Type</label>
                                <asp:DropDownList ID="ddlreports" CssClass="form-select form-select-sm mb-3" AutoPostBack="true"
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
                                <label for="ddlRefNoPrefix" class="form-label">Policy Year</label>
                                <asp:DropDownList ID="ddlRefNoPrefix" CssClass="form-select form-select-sm mb-3" runat="server" >
                                </asp:DropDownList>
                            </div>

                            <div id="divHospital" class="col-md-3 filter-hospital" runat="server" style="display: none;">
                                <label for="ddlHospital" class="form-label">Hospital Wise</label>
                                <asp:DropDownList ID="ddlHospital" CssClass="form-select form-select-sm mb-3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlHospital_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div id="divSpeciality" class="col-md-3 filter-speciality" runat="server" style="display: none;">
                                <label for="ddlspeciality" class="form-label">Specialty Wise</label>
                                <asp:DropDownList ID="ddlspeciality" CssClass="form-select form-select-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlspeciality_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                         <div class="col-md-3" runat="server" id="divFromDate" style="display:none;">
        <asp:Label ID="lblFrom" runat="server" CssClass="form-label" AssociatedControlID="txtFromDate" Text="From Date"></asp:Label>
        <asp:TextBox ID="txtFromDate" CssClass="form-control form-control-sm" runat="server" placeholder="dd-mm-yyyy" ClientIDMode="Static"></asp:TextBox>
    </div>

    <div class="col-md-3" runat="server" id="divToDate" style="display:none;">
        <asp:Label ID="lblTo" runat="server" CssClass="form-label" AssociatedControlID="txtToDate" Text="To Date"></asp:Label>
        <asp:TextBox ID="txtToDate" CssClass="form-control form-control-sm" runat="server" placeholder="dd-mm-yyyy"></asp:TextBox>
    </div>




                        </div>

                        <div class="row mt-1">
                            <div class="col-12 d-flex justify-content-center gap-2">
                                <asp:Button ID="btnSearch"
                                    CssClass="btn btn-primary btn-sm btn-search-export"
                                    runat="server" Text="Search" OnClick="btnSearch_Click" />

                                <asp:Button ID="btnexport"
                                    CssClass="btn btn-success btn-sm btn-search-export"
                                    OnClick="btnexport_Click" runat="server" Text="Export Excel" />

                                <asp:Button ID="btnexportAll"
                                    CssClass="btn btn-warning btn-sm btn-search-export"
                                    OnClick="btnExportAll_Click" runat="server" Text="Export All Excel Report" />
                            </div>
                        </div>
                        <h6 id="h2Header" runat="server" class="text-center mt-2" style="border-top: 1px solid #0ead69;font-weight: bold;
    font-size: 16px;">
    High-End Performance (Package Wise)
</h6>
                    </div><iframe id="iframeDownload" style="display:none;"></iframe>

                    <!-- Tables -->
                    <div class="page-content">
                        <div id="repter1" runat="server" style="display: none">
                            <table class="repeater-table repeater-table table table-bordered table-striped" style="cursor: pointer;">
                                <thead>
                                    <tr>
                                        <th rowspan="2">Sl.#</th>
                                        <th rowspan="2">Package Wise</th>
                                        <th colspan="2">Previous Year 
                                            <br>
                                            <br>
                                            <br></br>
                                            (<asp:Label ID="lblPrevYear" runat="server" />
                                            )
                                            <br></br>
                                            </br>
                                            </br>
                                        </th>
                                        <th colspan="2">Current Year 
                                            <br>
                                            <br>
                                            <br></br>
                                            (<asp:Label ID="lblCurrYear" runat="server" />
                                            )<br></br>
                                            </br>
                                            </br></th>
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
                                         <th colspan="2">Previous Year
                                             <br>
                                             <br>
                                             <br></br>
                                             (<asp:Label ID="lblPrevYearh" runat="server" />
                                             )
                                             <br></br>
                                             </br>
                                             </br>
 </th>
 <th colspan="2">Current Year 
     <br>
     <br>
     <br></br>
     (<asp:Label ID="lblCurrYearh" runat="server" />
     )<br></br>
     </br>
     </br></th>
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
                                        <th colspan="2">Previous Year 
                                            <br>
                                            <br>
                                            <br></br>
                                            (<asp:Label ID="lblPrevYears" runat="server" />
                                            )
                                            <br></br>
                                            </br>
                                            </br> 
 </th>
 <th colspan="2">Current Year 
     <br>
     <br>
     <br></br>
     (<asp:Label ID="lblCurrYears" runat="server" />
     )<br></br>
     </br>
     </br></th>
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
                   <div id="divAlert" runat="server" class="alert alert-danger" 
     style="display:none; position: fixed; top: 50%; left: 50%; transform: translate(-50%, -50%);
            z-index: 1050; min-width: 300px; max-width: 90%; text-align: center; box-shadow: 0 0 10px rgba(0,0,0,0.5);" 
     role="alert">
    <span id="lblAlertMessage" runat="server"></span>
    <br /><br />
    <button type="button" class="btn btn-primary" 
        onclick="document.getElementById('<%=divAlert.ClientID%>').style.display='none';
                 document.getElementById('<%=divOverlay.ClientID%>').style.display='none';">OK</button>

</div>

<!-- Optional semi-transparent overlay -->
<div id="divOverlay" runat="server" style="display:none; position: fixed; top:0; left:0; width:100%; height:100%; 
     background-color: rgba(0,0,0,0.5); z-index: 1040;"></div>


                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="ddlreports" EventName="SelectedIndexChanged" />
                    <asp:AsyncPostBackTrigger ControlID="ddlHospital" EventName="SelectedIndexChanged" />
                    <asp:AsyncPostBackTrigger ControlID="ddlspeciality" EventName="SelectedIndexChanged" />
                    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                    <asp:PostBackTrigger ControlID="btnexport" />
                    <asp:PostBackTrigger ControlID="btnexportAll" />
                </Triggers>
            </asp:UpdatePanel>
        </div>

      <script type="text/javascript">
          $(document).ready(function () {
              // Hide loader after DOM is ready (page load complete)
              $("#loader").hide();
          });

          // Handle UpdatePanel async requests
          var prm = Sys.WebForms.PageRequestManager.getInstance();
          prm.add_beginRequest(function () {
              $("#loader").show();
          });
          prm.add_endRequest(function () {
              $("#loader").hide();
          });

          // Handle full postbacks (Excel export buttons)
          $(document).on("click", "#<%= btnexport.ClientID %>, #<%= btnexportAll.ClientID %>", function () {
              $("#loader").show();
          });
      </script>

        <script type="text/javascript">
            function initDatePickers() {
                var fromId = '<%= txtFromDate.ClientID %>';
        var toId = '<%= txtToDate.ClientID %>';

                // Destroy old instances if they exist
                if ($('#' + fromId).data('datepicker')) {
                    $('#' + fromId).datepicker('destroy');
                }
                if ($('#' + toId).data('datepicker')) {
                    $('#' + toId).datepicker('destroy');
                }

                // Init From Date
                var fromDate = $('#' + fromId).datepicker({
                    uiLibrary: 'bootstrap5',
                    format: 'dd-mm-yyyy',
                    maxDate: new Date(),
                    iconsLibrary: 'fontawesome'
                });

                // Init To Date
                var toDate = $('#' + toId).datepicker({
                    uiLibrary: 'bootstrap5',
                    format: 'dd-mm-yyyy',
                    maxDate: new Date(),
                    iconsLibrary: 'fontawesome'
                });

                // Restrict To Date >= From Date
                fromDate.change(function () {
                    var selected = fromDate.value();
                    toDate.minDate(selected);
                });

                // Restrict From Date <= To Date
                toDate.change(function () {
                    var selected = toDate.value();
                    fromDate.maxDate(selected);
                });
            }

            // On first load
            $(document).ready(function () {
                initDatePickers();
            });

            // After UpdatePanel partial postback
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                initDatePickers();
            });
        </script>

    </form>
</body>
</html>
