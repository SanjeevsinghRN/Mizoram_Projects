<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dashboard_Govt_Pvt_rpt.aspx.cs" Inherits="Dashboard_Dashboard_Govt_Pvt_rpt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="DashboardJs/dashboard.css" rel="stylesheet" />
     <link href="/bootstrap.min.css" rel="stylesheet" />
  <script src="jquery.min.js"></script>
  <script src="bootstrap-datepicker.min.js"></script>
 <link href="bootstrap.min.css" rel="stylesheet" />
 <script src="bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript">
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
        window.addEventListener('load', function () {
            var yes = new Date(new Date());
            yes.setDate(yes.getDate() - 1);
            yes.toISOString().slice(0, 10);
            var prevDate = yes.toISOString().slice(0, 10).split('-').reverse().join('-').toString();

            var prevDateCol = document.querySelectorAll('.prevDate');
            for (var i = 0, len = prevDateCol.length; i < len; i++) {
                prevDateCol[i].innerHTML = prevDate;
            }

            var amountCol = document.querySelectorAll('.amount');
            for (var i = 0, len = amountCol.length; i < len; i++) {
                var amount = amountCol[i].innerHTML;
                amountCol[i].innerHTML = amount;
            }
        })
    </script>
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
                     today.setHours(0, 0, 0, 0); // reset time for comparison

                     if (date > today) {
                         return {
                             enabled: false,     // make unselectable
                             classes: 'future-date',
                             tooltip: 'Future dates not allowed'
                         };
                     }
                     return true; // past & today enabled
                 }
             });
         });
     </script>

<style>
    /* Style future disabled dates */
    .datepicker table tr td.future-date {
        background-color: #f8d7da !important; /* light red background */
        color: #999 !important;              /* grey text */
        cursor: not-allowed !important;      /* 🚫 cursor */
    }
</style>


    <style>
    /* Show pointer cursor when hovering over date input */
    .datepicker {
        cursor: pointer !important;
        background-color: #fff; /* ensure it's visible */
    }
</style>
<style>
    table, th, td {
        border: 1px solid #0ead69;
        border-collapse: collapse;
    }

    /* Container styling */
    .filter-section {
        padding: 15px;
        background: #f9f9f9;
    }

    .filter-grid {
        display: grid;
        grid-template-columns: repeat(5, 1fr); /* 5 equal columns */
        gap: 15px 25px; /* row-gap col-gap */
        align-items: end;
        width: 100%;
    }

    .filter-item {
        display: flex;
        flex-direction: column;
        width: 100%;
    }

    .filter-item label {
        font-weight: 600;
        font-size: 13px;
        margin-bottom: 6px;
        display: block;
        color: #333;
    }

    .filter-item .form-select,
    .filter-item .form-control {
        width: 100% !important;
        max-width: 100% !important;
        padding: 6px 10px;
        font-size: 14px;
        border-radius: 6px;
        border: 1px solid #ccc;
        box-sizing: border-box;
    }

    /* Button wrapper */
    .filter-item.btn-wrapper {
        display: flex;
        justify-content: center;   /* Center horizontally */
        align-items: center;       /* Center vertically */
        height: 100%;
    }

    .filter-item.btn-wrapper .btn {
        background-color: #009688; /* Teal color */
        color: white;              /* White text */
        font-weight: bold;
        border: none;
        width: 150px;
        padding: 8px 16px;
        border-radius: 8px;
        box-shadow: 0px 3px 6px rgba(0,0,0,0.2);
        transition: all 0.3s ease;
        cursor: pointer;
    }

    .filter-item.btn-wrapper .btn:hover {
        background-color: #00796B; /* Darker teal on hover */
        transform: scale(1.05);    /* Slight zoom effect */
    }

    .filter-row {
    display: flex;
    align-items: flex-end;   /* Align all inputs and buttons at the bottom */
    gap: 15px;               /* Space between items */
    flex-wrap: nowrap;       /* Keep all items in a single row */
}

.filter-item {
    display: flex;
    flex-direction: column;
    min-width: 150px;       /* Adjust as needed */
}

.filter-item label {
    margin-bottom: 4px;
    font-size: 13px;
    font-weight: 500;
}

.filter-item .form-control,
.filter-item .form-select {
    width: 100%;
    box-sizing: border-box;
}

.filter-item.btn-wrapper {
    display: flex;
    justify-content: center;
    align-items: center;
}

</style>

</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">
       <%-- <br />
        <br />
        <br />--%>

        <table style="width: 100%; text-align: left" class="contents" cellpadding="0" cellspacing="0">

            <tr>
                <td style="width: 20%" class="headerContent2">
                    <img alt="" src="../images_hcon/tamilnadu5.gif" id="hconlogo1" />
                </td>
                <td class="headerContent2 headertext" style="width: 100%; text-align: center">Chief Minister's Comprehensive Health Insurance Scheme
                </td>
            </tr>

            <tr>
                <td colspan="2">
                    <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                </td>
            </tr>

                           <tr style="background-color: #f2f2f2; font-weight: bold; font-size: 16px;">
    <td colspan="9" style="text-align: center; vertical-align: middle;">
        Preauth Govt Vs Pvt. Share
    </td>
</tr>
                <tr style="background-color:#fafafa;">
    <td colspan="9" class="filter-section">
        <div class="filter-row">
            <!-- Ref No -->
            <div class="filter-item">
                <label for="ddlRefNoPrefix">Ref No</label>
                <asp:DropDownList ID="ddlRefNoPrefix" runat="server" CssClass="form-select w-100"></asp:DropDownList>
            </div>

            <!-- Payer -->
            <div class="filter-item">
                <label for="ddlPayer">TPA</label>
                <asp:DropDownList ID="ddlPayer" runat="server" CssClass="form-select w-100"></asp:DropDownList>
            </div>

            <!-- From Date -->
            <div class="filter-item">
                <label for="txtFromDate">From Date</label>
                <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control form-control-sm datepicker" placeholder="dd-mm-yyyy"></asp:TextBox>
            </div>

            <!-- To Date -->
            <div class="filter-item">
                <label for="txtToDate">To Date</label>
                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control form-control-sm datepicker" placeholder="dd-mm-yyyy"></asp:TextBox>
            </div>

            <!-- Search -->
            <div class="filter-item btn-wrapper">
                <label style="visibility:hidden;">Search</label>
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            </div>

            <!-- Export -->
            <div class="filter-item btn-wrapper">
                <input type="submit" id="btnExportExcel" runat="server"
                       onserverclick="btnExportExcel_Click"
                       title="Export to Excel"
                       value="Export"
                       class="btn btn-primary"
                       style="cursor: pointer; color: green; font-size: 16px; background: none; border: none; font-family: FontAwesome, Arial;" />
            </div>
        </div>
    </td>
</tr>

           
            <table id="tbldata" runat="server" border="1" cellspacing="0" cellpadding="5" style="border-collapse: collapse; width: 100%; text-align: center; border-color: #00a08a;">
                <!-- Title Row -->
               
                <!-- Header Row 1 -->
                <tr style="background-color: #009688; color: white; font-weight: bold;">
                    <td rowspan="2">TPA</td>
                    <td colspan="3">Govt.</td>
                    <td colspan="3">Pvt.</td>
                    <td colspan="2">Total</td>
                </tr>

                <!-- Header Row 2 -->
                <tr style="background-color: #009688; color: white; font-weight: bold;">
                    <td>Nos</td>
                    <td>App Amount</td>
                    <td>%</td>
                    <td>Nos</td>
                    <td>App Amount</td>
                    <td>%</td>
                    <td>Nos</td>
                    <td>App Amount</td>
                </tr>

                <!-- MDI -->
              <tr id="trMDI" runat="server">
                    <td><asp:Label ID="lblTPA1" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMDI_Govt_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMDI_Govt_Amt" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMDI_Govt_Percent" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMDI_Pvt_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMDI_Pvt_Amt" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMDI_Pvt_Percent" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMDI_Total_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMDI_Total_Amt" runat="server" /></td>
                </tr>

                <!-- MEDI -->
               <tr id="trMEDI" runat="server">
                    <td><asp:Label ID="lblTPA2" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMEDI_Govt_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMEDI_Govt_Amt" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMEDI_Govt_Percent" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMEDI_Pvt_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMEDI_Pvt_Amt" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMEDI_Pvt_Percent" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMEDI_Total_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblMEDI_Total_Amt" runat="server" /></td>
                </tr>

                <!-- VIDAL -->
                <tr id="trVIDAL" runat="server">
                  <td><asp:Label ID="lblTpa3" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblVIDAL_Govt_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblVIDAL_Govt_Amt" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblVIDAL_Govt_Percent" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblVIDAL_Pvt_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblVIDAL_Pvt_Amt" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblVIDAL_Pvt_Percent" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblVIDAL_Total_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblVIDAL_Total_Amt" runat="server" /></td>
                </tr>

                <!-- Grand Total -->
                <tr id="trTotal" runat="server" style="font-weight: bold;">
                   <td><asp:Label ID="lbltpa4" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblTotal_Govt_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblTotal_Govt_Amt" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblTotal_Govt_Percent" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblTotal_Pvt_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblTotal_Pvt_Amt" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblTotal_Pvt_Percent" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblTotal_Total_Nos" runat="server" /></td>
                    <td>
                        <asp:Label ID="lblTotal_Total_Amt" runat="server" /></td>
                </tr>
            </table>
           
        </table>




        <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
            <div class="container">
                <div class="header">Loading...</div>
                <div class="body">
                    <img src="../imagesNew/activity.gif" alt="" />
                </div>
            </div>
        </asp:Panel>
        </form>
</body>
</html>
