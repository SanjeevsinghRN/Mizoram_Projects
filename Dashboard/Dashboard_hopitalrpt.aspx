<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dashboard_hopitalrpt.aspx.cs" Inherits="Dashboard_Dashboard_hopitalrpt" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Hospital Wise Report</title>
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
  
    <script src="Css-js/bootstrap.bundle.min.js"></script>
    <script src="Css-js/gijgo.min.js" type="text/javascript"></script>
    <link href="Css-js/select2.min.css" rel="stylesheet" />
  <script src="Css-js/jquery-3.6.0.min.js"></script>
    <script src="Css-js/select2.min.js"></script>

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
    margin-top: 265px; /* header (60px) + filters (~80px) */
}
table {
        border-collapse: collapse; /* Makes borders collapse into single lines */
        width: 100%;
    }

    th, td {
        border: 1px solid #000; /* Black border for all cells */
        padding: 5px;
        text-align: center;
    }

    th {
        background-color: #f2f2f2; /* Optional: gray background for headers */
    }
    </style>
    <style>
    .grid-table {
        border-collapse: collapse;
        width: 100%;
        table-layout: fixed;
        text-align: center;
    }

    /* Common grid table */
.grid-table th, 
.grid-table td {
    border: 1px solid #0ead69;
    padding: 5px;
    font-size: 12px;
    word-wrap: break-word;
}

/* Header style */
.grid-table th {
    background-color: #0ead69; /* green background */
    color: #fff;              /* white text */
    font-weight: bold;
    text-align: center;
}

/* Row style */
.grid-table td {
    color: #000;              /* black text */
    background-color: #fff;   /* white background (optional) */
}


    .grid-table th {
        background-color: #009688;
    }

    
    .grid-table tr:hover td {
    background-color: #f0f0f0; /* light gray on hover */
}

  /* Wrap pager inside an inline-block div and center it */
.gridview-pager {
    text-align: center; /* center the div */
}

.gridview-pager span, /* current page */
.gridview-pager a {   /* other page numbers */
    display: inline-block; /* make them shrink to content */
    margin: 0 5px;
    padding: 5px 10px;
    border: 1px solid #ccc;
    border-radius: 4px;
    text-decoration: none;
    color: #333;
}

.gridview-pager span.current {
    font-weight: bold;
    background-color: #007bff;
    color: white;
    border-color: #007bff;
}


   .pager {
    display: flex;
    justify-content: center; /* centers the pager horizontally */
    align-items: center;     /* vertically aligns items */
    gap: 15px;               /* space between links */
    font-family: Arial, sans-serif;
    margin: 10px 0;          /* optional vertical spacing */
}

.pager-link {
    font-size: 18px;      /* larger font */
    font-weight: bold;     /* bold */
    color: #343a40;        /* dark grey */
    text-decoration: none;
    padding: 5px 10px;     /* extra clickable space */
}

.pager-link:hover {
    color: #0d6efd;        /* hover color */
}

.pager-info {
    font-size: 16px;       /* slightly smaller than links */
    font-weight: bold;
    color: #6c757d;
}
/* Make Select2 mimic Bootstrap form-select-sm */
.select2-container--default .select2-selection--single {
    background-color: #fff !important;
    border: 1px solid #ced4da !important;
    border-radius: .25rem !important;
    height: 31px !important; /* same as form-select-sm */
    font-size: .875rem !important;
    padding: .25rem .5rem !important;
    line-height: 1.5 !important;
}

/* Text inside dropdown */
.select2-container--default .select2-selection--single .select2-selection__rendered {
    color: #212529 !important;
    line-height: 1.5 !important;
    padding-left: 0 !important;
}

/* Arrow icon */
.select2-container--default .select2-selection--single .select2-selection__arrow {
    height: 100% !important;
    right: 6px !important;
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

                              

      

         <div class="container-fluid sticky-filters">
    <div class="row g-3 align-items-center small">

        <!-- Select TPA -->
        <div class="col-md-3">
            <label for="ddlTpa" class="form-label">Select TPA</label>
            <asp:DropDownList ID="ddlTpa" runat="server" CssClass="form-select form-select-sm">
                <asp:ListItem Text="--Select--" Value="1"></asp:ListItem>
                <asp:ListItem Text="MDI" Value="MDI"></asp:ListItem>
                <asp:ListItem Text="MEDIASSIT" Value="MEDIASSIT"></asp:ListItem>
                <asp:ListItem Text="VIDAL" Value="VIDAL"></asp:ListItem>
                <asp:ListItem Text="HITPA" Value="HITPA"></asp:ListItem>
            </asp:DropDownList>
        </div>

        <!-- Select Govt/Pvt -->
        <div class="col-md-3">
            <label for="ddlGovtPvt" class="form-label">Select Govt/Pvt</label>
            <asp:DropDownList ID="ddlGovtPvt" runat="server" CssClass="form-select form-select-sm">
                <asp:ListItem Text="--Select--" Value="1"></asp:ListItem>
                <asp:ListItem Text="Government" Value="Government"></asp:ListItem>
                <asp:ListItem Text="Private Limited" Value="Private Limited"></asp:ListItem>
            </asp:DropDownList>
        </div>

        <!-- Select Payer Zone -->
        <div class="col-md-3">
            <label for="ddlPayerZone" class="form-label">Select Payer Zone</label>
            <asp:DropDownList ID="ddlPayerZone" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
        </div>

        <!-- Select Hospital -->
       <div class="col-md-3">
    <label for="ddlHospital" class="form-label">Select Hospital</label>
    <asp:DropDownList ID="ddlHospital" runat="server" 
        CssClass="form-select form-select-sm select2"></asp:DropDownList>
</div>



        <!-- Policy Year -->
        <div class="col-md-3">
            <label for="ddlpolicy" class="form-label">Select Policy Year</label>
            <asp:DropDownList ID="ddlpolicy" runat="server" CssClass="form-select form-select-sm">
                <asp:ListItem Text="--Select--" Value="1"></asp:ListItem>
                <asp:ListItem Text="KH" Value="KH"></asp:ListItem>
                <asp:ListItem Text="12" Value="12H"></asp:ListItem>
                <asp:ListItem Text="13" Value="13H"></asp:ListItem>
                <asp:ListItem Text="14" Value="14H"></asp:ListItem>
            </asp:DropDownList>
        </div>

        <!-- From Date -->
        <div class="col-md-3">
            <label for="txtFromDate" class="form-label">From Date</label>
            <asp:TextBox ID="txtFromDate" CssClass="form-control" runat="server" 
                         placeholder="dd-mm-yyyy" ></asp:TextBox>
        </div>

        <!-- To Date -->
        <div class="col-md-3">
            <label for="txtToDate" class="form-label">To Date</label>
            <asp:TextBox ID="txtToDate" CssClass="form-control" runat="server" 
                         placeholder="dd-mm-yyyy" ></asp:TextBox>
        </div>

        <!-- Search Button -->
       <div class="col-md-3 d-flex align-items-end gap-2" style="padding-top: 10px;">
    <asp:Button ID="btnSearch" runat="server"
        CssClass="btn btn-primary btn-sm w-100 h-100"
        Text="Search" OnClick="btnSearch_Click" />

    <asp:Button ID="btnexport" runat="server"
        CssClass="btn btn-success btn-sm w-100 h-100"
        Text="Export Excel" OnClick="btnexport_Click"  />
</div>

    </div>
</div>




            <div style="border: none; background: none;">
               
                    <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
               
            </div>

                              

            <div id="tableview" runat="server" visible="false" class="page-content">
                                          <h6 id="h2Header" runat="server" class="text-center mt-2" style="border-top: 1px solid #0ead69;font-weight: bold;
    font-size: 16px;">
    Hospital Wise Report
</h6>
                <!-- Outer table with filters + grid -->
             <%--   <table border="1" cellpadding="5" cellspacing="0"
                    style="border-collapse: collapse; text-align: center; width: 100%; table-layout: fixed;">

                    <!-- FILTER ROW INSIDE TABLE -->


                    <!-- Define column widths for both header & GridView -->
                    <colgroup>
                        <col style="width: 126px;" />
                        <col style="width: 124px;" />
                        <col style="width: 125px;" />
                        <col style="width: 394px;" />
                        <col style="width: 54px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                        <col style="width: 80px;" />
                    </colgroup>



                    <thead>
                        <tr>
                            <th rowspan="3">TPA</th>
                            <th rowspan="3">Govt./Pvt.</th>
                            <th rowspan="3">Payer Zone</th>
                            <th rowspan="3">Hospital Name</th>
                            <th rowspan="3">Preauth Inward</th>
                            <th colspan="6">PreAuth</th>
                            <th rowspan="3">Claims Inward</th>
                            <th colspan="6">Claims</th>
                        </tr>
                        <tr>
                            <th colspan="2">Approved</th>
                            <th rowspan="2">Cancelled Nos</th>
                            <th rowspan="2">Denied Nos</th>
                            <th rowspan="2">NMI Nos</th>
                            <th rowspan="2">Process Nos</th>
                            <th colspan="2">Approved</th>
                            <th rowspan="2">Cancelled Nos</th>
                            <th rowspan="2">Denied Nos</th>
                            <th rowspan="2">NMI Nos</th>
                            <th rowspan="2">Process Nos</th>
                        </tr>
                        <tr>
                            <th>Nos</th>
                            <th>App Amt</th>
                            <th>Nos</th>
                            <th>App Amt (ACH)</th>
                        </tr>
                    </thead>

                    <tbody>--%>
                     <asp:UpdatePanel ID="updSummary" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <asp:GridView ID="gvSummary" runat="server"
            AutoGenerateColumns="False"
            GridLines="Both"
            CssClass="grid-table"
            CellPadding="5"
            CellSpacing="0"
            Font-Size="12px"
            AllowPaging="true"
            PageSize="10"
            OnPageIndexChanging="gvSummary_PageIndexChanging"
            OnRowCreated="gvSummary_RowCreated"
            OnRowDataBound="gvSummary_RowDataBound"
            PagerSettings-Mode="NumericFirstLast">

   

    <Columns>
        <asp:BoundField DataField="TPA_NAME" HeaderText="TPA" />
        <asp:BoundField DataField="GOVT_PVT" HeaderText="Govt./Pvt." />
        <asp:BoundField DataField="PayerZone" HeaderText="Payer Zone" />
        <asp:BoundField DataField="Hospital" HeaderText="Hospital Name" />
        <asp:BoundField DataField="Preauth_Inward" HeaderText="Preauth Inward" />
        <asp:BoundField DataField="Preauth_Approved_Nos" HeaderText="Preauth Approved Nos" />
        <asp:BoundField DataField="Preauth_Approved_Amt" HeaderText="Preauth Approved Amt" DataFormatString="{0:N0}" HtmlEncode="false" />
        <asp:BoundField DataField="Preauth_Cancelled_Nos" HeaderText="Preauth Cancelled" />
        <asp:BoundField DataField="Preauth_Denied_Nos" HeaderText="Preauth Denied" />
        <asp:BoundField DataField="Preauth_NMI_Nos" HeaderText="Preauth NMI" />
        <asp:BoundField DataField="Preauth_Process_Nos" HeaderText="Preauth Process" />
        <asp:BoundField DataField="Claims_Inward" HeaderText="Claims Inward" />
        <asp:BoundField DataField="Claims_Approved_Nos" HeaderText="Claims Approved Nos" />
        <asp:BoundField DataField="Claims_Approved_Amt" HeaderText="Claims Approved Amt" DataFormatString="{0:N0}" HtmlEncode="false" />
        
      
        <asp:BoundField DataField="Claims_Cancelled_Nos" HeaderText="Claims Cancelled" Visible="false" />

        <asp:BoundField DataField="Claims_Denied_Nos" HeaderText="Claims Denied" />
        <asp:BoundField DataField="Claims_NMI_Nos" HeaderText="Claims NMI" />
        <asp:BoundField DataField="Claims_Process_Nos" HeaderText="Claims Process" />
    </Columns>
                          <PagerTemplate>
    <div class="pager">
        <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page" CommandArgument="First" Text="«" CssClass="pager-link" />
        <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page" CommandArgument="Prev" Text="‹" CssClass="pager-link" />
        <asp:Label ID="lblPageInfo" runat="server" CssClass="pager-info"
            Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
        <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page" CommandArgument="Next" Text="›" CssClass="pager-link" />
        <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page" CommandArgument="Last" Text="»" CssClass="pager-link" />
    </div>
</PagerTemplate>

</asp:GridView>

        </ContentTemplate>
    <Triggers>
       
        <asp:AsyncPostBackTrigger ControlID="gvSummary" EventName="PageIndexChanging" />
    </Triggers>
</asp:UpdatePanel>

           
                </div>
           

       



        <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
            <div class="container">
                <div class="header">Loading...</div>
                <div class="body">
                    <img src="../imagesNew/activity.gif" alt="" />
                </div>
            </div>
        </asp:Panel>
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
            <asp:AsyncPostBackTrigger ControlID="ddlTpa" EventName="SelectedIndexChanged" />
<asp:AsyncPostBackTrigger ControlID="ddlpolicy" EventName="SelectedIndexChanged" />
<asp:AsyncPostBackTrigger ControlID="ddlGovtPvt" EventName="SelectedIndexChanged" />
             <asp:PostBackTrigger ControlID="btnSearch" />
           <asp:PostBackTrigger ControlID="btnexport" />
            <asp:AsyncPostBackTrigger ControlID="gvSummary" EventName="PageIndexChanging" />
        </Triggers>
    </asp:UpdatePanel>
</div>
            <script type="text/javascript">
                // Handle loader for UpdatePanel async requests
                var prm = Sys.WebForms.PageRequestManager.getInstance();
                prm.add_beginRequest(function () { $("#loader").show(); });
                prm.add_endRequest(function () { $("#loader").hide(); });

                // Prevent loader for full postbacks (Excel downloads)
                $(document).on("submit", "form", function (e) {
                    var cause = e.originalEvent && e.originalEvent.submitter;
                    if (cause && (cause.id === "<%= btnexport.ClientID %>" )) {
                         // 🚫 Skip loader for export buttons
                         return true;
                     }
                     $("#loader").show();
                 });
            </script>
        <script type="text/javascript">
            function showLoader() {
                $("#loader").show();

                // When postback completes (Excel download starts), hide loader
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                    $("#loader").hide();
                });

                // For full postback (not UpdatePanel), also handle window load
                $(window).on("load", function () {
                    $("#loader").hide();
                });
            }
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
        <script type="text/javascript">
            $(document).ready(function () {
                $(".select2").select2({
                    placeholder: "Select Hospital",
                    allowClear: true,
                    width: "100%"   // fits Bootstrap column
                });
            });
        </script>

    </form>
</body>
</html>
