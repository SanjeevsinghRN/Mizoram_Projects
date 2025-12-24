<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrevVsCurrent.aspx.cs" Inherits="Dashboard_PrevVsCurrent" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PrevVsCurrent</title>
    <style>
        .custom-grid {
    border-collapse: collapse;
    width: 100%;
    font-family: Arial, sans-serif;
    font-size: 12px;
    text-align: center;
}

.custom-header {
    background-color: deepskyblue;
    color: white;
    border: 1px solid #ccc;
    padding: 5px;
    font-weight: bold;
    white-space: normal;
}

.custom-grid td {
    border: 1px solid #ccc;
    padding: 4px;
}

.custom-grid td.numeric {
    text-align: right;
}
.my-button {
    background: linear-gradient(135deg, #4CAF50, #45a049);
    color: white;
    border: none;
    padding: 10px 20px;
    font-size: 15px;
    border-radius: 6px;
    cursor: pointer;
    transition: all 0.3s ease;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.my-button:hover {
    background: linear-gradient(135deg, #45a049, #3e8e41);
    box-shadow: 0 6px 8px rgba(0, 0, 0, 0.15);
    transform: translateY(-2px);
}

.my-button:active {
    transform: translateY(0);
    box-shadow: 0 3px 5px rgba(0, 0, 0, 0.2);
}

.my-button:disabled {
    background: #cccccc;
    cursor: not-allowed;
    transform: none;
    box-shadow: none;
}

.styledDDL {
    width: 250px;          /* Custom width */
    padding: 6px;          /* Space inside */
    border: 2px solid #4CAF50;
    border-radius: 6px;    /* Rounded corners */
    font-size: 14px;
    background-color: #f8f8f8;
    color: #333;
    transition: 0.3s ease;
}

.styledDDL:hover {
    border-color: #2E8B57;
    background-color: #fff;
}

.styledDDL:focus {
    outline: none;
    border-color: #1E90FF;
    background-color: #f0f8ff;
}
.headingLabel {
    display: block;
    text-align: center;
    font-size: 22px;
    font-weight: bold;
    margin: 10px 0;
}

.styledDDL, 
#txtDate {
    padding: 6px 10px;
    border: 1px solid #ccc;
    border-radius: 6px;
    font-size: 14px;
    background-color: #fff;
    min-width: 150px;
    box-shadow: 0 2px 4px rgba(0,0,0,0.05);
    transition: border-color 0.3s, box-shadow 0.3s;
}

.styledDDL:focus, 
#txtDate:focus {
    border-color: #0078d7;
    box-shadow: 0 0 5px rgba(0,120,215,0.4);
    outline: none;
}

div[style*="float:left"] {
    display: flex;
    align-items: center;
    gap: 10px;
}

/* Loading Spinner Styles */
.loader-overlay {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background-color: rgba(255, 255, 255, 0.9);
    display: none;
    justify-content: center;
    align-items: center;
    z-index: 9999;
    flex-direction: column;
}

.loader {
    width: 50px;
    height: 50px;
    border: 5px solid #f3f3f3;
    border-top: 5px solid #4CAF50;
    border-radius: 50%;
    animation: spin 1s linear infinite;
}

.loader-text {
    margin-top: 20px;
    font-size: 16px;
    color: #333;
    font-weight: bold;
}

@keyframes spin {
    0% { transform: rotate(0deg); }
    100% { transform: rotate(360deg); }
}

/* Alternative pulse loader */
.loader-pulse {
    width: 40px;
    height: 40px;
    background-color: #4CAF50;
    border-radius: 50%;
    animation: pulse 1.5s ease-in-out infinite;
}

@keyframes pulse {
    0% {
        transform: scale(0);
        opacity: 1;
    }
    100% {
        transform: scale(1);
        opacity: 0;
    }
}

/* Dots loader */
.loader-dots {
    display: inline-block;
    position: relative;
    width: 80px;
    height: 80px;
}

.loader-dots div {
    position: absolute;
    top: 33px;
    width: 13px;
    height: 13px;
    border-radius: 50%;
    background: #4CAF50;
    animation-timing-function: cubic-bezier(0, 1, 1, 0);
}

.loader-dots div:nth-child(1) {
    left: 8px;
    animation: loader-dots1 0.6s infinite;
}

.loader-dots div:nth-child(2) {
    left: 8px;
    animation: loader-dots2 0.6s infinite;
}

.loader-dots div:nth-child(3) {
    left: 32px;
    animation: loader-dots2 0.6s infinite;
}

.loader-dots div:nth-child(4) {
    left: 56px;
    animation: loader-dots3 0.6s infinite;
}

@keyframes loader-dots1 {
    0% {
        transform: scale(0);
    }
    100% {
        transform: scale(1);
    }
}

@keyframes loader-dots3 {
    0% {
        transform: scale(1);
    }
    100% {
        transform: scale(0);
    }
}

@keyframes loader-dots2 {
    0% {
        transform: translate(0, 0);
    }
    100% {
        transform: translate(24px, 0);
    }
}

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Loading Overlay -->
        <div id="loadingOverlay" class="loader-overlay">
            <div class="loader-dots">
                <div></div>
                <div></div>
                <div></div>
                <div></div>
            </div>
            <div class="loader-text">Loading...</div>
        </div>

        <h2 style="text-align:center;">Chief Minister's Comprehensive Health Insurance Scheme -Previous Vs Current Year</h2>
      <%--  <h3 style="text-align:center;">Over All Claims/Preauth </h3>--%>
        <asp:Label ID="lblHeading" runat="server"  CssClass="headingLabel"></asp:Label>
        <div style="float:left">
            <asp:DropDownList ID="ddlreports" CssClass="styledDDL" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlreports_SelectedIndexChanged">
            <asp:ListItem Text="Preauth" Value="P"></asp:ListItem>
            <asp:ListItem Text="Claims" Value="C"></asp:ListItem>   
             </asp:DropDownList> &nbsp; 
           

            <asp:Label ID="ldlreport" runat="server" Text=""></asp:Label>

             <asp:DropDownList ID="ddl_zone" CssClass="styledDDL" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddl_zone_SelectedIndexChanged">
            </asp:DropDownList> &nbsp; 

             <asp:TextBox ID="txtDate" runat="server" TextMode="Date" CssClass="styledDDL"></asp:TextBox>

            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="my-button" OnClick="btnSearch_Click"  /> <%--OnClientClick="showLoader();"--%>
            
        </div>
        <div style="float:right;"><asp:Button ID="btnexport" CssClass="my-button" OnClick="btnexport_Click" runat="server" Text="Export Excel" OnClientClick="showLoader();" /></div>

        <div runat="server" id="divpreauth"  style="display:none">
            <asp:GridView ID="gvPreauth" runat="server" AutoGenerateColumns="False" 
    CssClass="custom-grid"  ShowHeader="false"
    OnRowCreated="gvPreauth_RowCreated"  GridLines="Both">
    <Columns>
        <asp:BoundField DataField="Payerzone" HeaderText="Payer Zone" />

        
        <asp:BoundField DataField="TOTAL_PREAUTH_SUBMITTED_PREV_YR" HeaderText="Nos" />        
        <asp:BoundField DataField="APP_PREAUTH_COUNT_PREV_YR" HeaderText="Nos" />
        <asp:BoundField DataField="APP_PREAUTH_AMT_PREV_YR" HeaderText="Amount" />
        <asp:BoundField DataField="DENIED_PREAUTH_COUNT_PREV_YR" HeaderText="Nos" />
        <asp:BoundField DataField="DENIED_PREAUTH_AMT_PREV_YR" HeaderText="Amount" />

        
        <asp:BoundField DataField="TOTAL_PREAUTH_SUBMITTED_CURR_YR" HeaderText="Nos" />
        <asp:BoundField DataField="APP_PREAUTH_COUNT_CURR_YR" HeaderText="Nos" />
        <asp:BoundField DataField="APP_PREAUTH_AMT_CURR_YR" HeaderText="Amount" />
        <asp:BoundField DataField="DENIED_PREAUTH_COUNT_CURR_YR" HeaderText="Nos" />
        <asp:BoundField DataField="DENIED_PREAUTH_AMT_CURR_YR" HeaderText="Amount" />

       
        <asp:BoundField DataField="PERCENTAGE_INCR_DECR_TOTAL_COUNT" HeaderText="Nos" />
        <asp:BoundField DataField="PERCENTAGE_INCR_DECR_APP_COUNT" HeaderText="Nos" />
        <asp:BoundField DataField="PERCENTAGE_INCR_DECR_APP_AMT" HeaderText="Amount" />
        <asp:BoundField DataField="PERCENTAGE_INCR_DECR_DENIED_COUNT" HeaderText="Nos" />
        <asp:BoundField DataField="PERCENTAGE_INCR_DECR_DENIED_AMT" HeaderText="Amount" />
    </Columns>
</asp:GridView>
        </div>
         <div runat="server" id="Divclaim"  style="display:none">
            <asp:GridView ID="grdclaim" runat="server" AutoGenerateColumns="False" 
    CssClass="custom-grid"  ShowHeader="false"
    OnRowCreated="grdclaim_RowCreated"  GridLines="Both">
    <Columns>
        <asp:BoundField DataField="payerzone" HeaderText="Payer Zone"  />

        
        <asp:BoundField DataField="TOTAL_CLAIM_SUBMITTED_PREV_YR" HeaderText="Nos" />        
        <asp:BoundField DataField="APP_CLAIM_COUNT_PREV_YR" HeaderText="Nos" />
        <asp:BoundField DataField="APP_CLAIM_AMT_PREV_YR" HeaderText="Amount" />
        <asp:BoundField DataField="DENIED_CLAIM_COUNT_PREV_YR" HeaderText="Nos" />
        <asp:BoundField DataField="DENIED_CLAIM_AMT_PREV_YR" HeaderText="Amount" />

        <asp:BoundField DataField="SETTLEMENT_RATION_PREV_YR" HeaderText="settlementratio" />

        <asp:BoundField DataField="TOTAL_CLAIM_SUBMITTED_CURR_YR" HeaderText="Nos" />
        <asp:BoundField DataField="APP_CLAIM_COUNT_CURR_YR" HeaderText="Nos" />
        <asp:BoundField DataField="APP_CLAIM_AMT_CURR_YR" HeaderText="Amount" />
        <asp:BoundField DataField="DENIED_CLAIM_COUNT_CURR_YR" HeaderText="Nos" />
        <asp:BoundField DataField="DENIED_CLAIM_AMT_CURR_YR" HeaderText="Amount" />

         <asp:BoundField DataField="SETTLEMENT_RATION_CURRE_YR" HeaderText="settlementratio" />

        <asp:BoundField DataField="PERCENTAGE_INCR_DECR_TOTAL_COUNT" HeaderText="Nos" />
        <asp:BoundField DataField="PERCENTAGE_INCR_DECR_APP_COUNT" HeaderText="Nos" />
        <asp:BoundField DataField="PERCENTAGE_INCR_DECR_APP_AMT" HeaderText="Amount" />
        <asp:BoundField DataField="PERCENTAGE_INCR_DECR_DENIED_COUNT" HeaderText="Nos" />
        <asp:BoundField DataField="PERCENTAGE_INCR_DECR_DENIED_AMT" HeaderText="Amount" />
    </Columns>
</asp:GridView>
        </div>
    </form>

    <script type="text/javascript">
        // Show loader on page load
        window.addEventListener('load', function() {
            hideLoader();
        });

        // Show loader on initial page load
        window.addEventListener('beforeunload', function() {
            showLoader();
        });

        // Show loader function
        function showLoader() {
            document.getElementById('loadingOverlay').style.display = 'flex';
            // Disable form elements to prevent multiple submissions
            var buttons = document.querySelectorAll('.my-button');
            buttons.forEach(function(btn) {
                btn.disabled = true;
            });
            return true; // Allow postback to continue
        }

        // Hide loader function
        function hideLoader() {
            document.getElementById('loadingOverlay').style.display = 'none';
            // Re-enable form elements
            var buttons = document.querySelectorAll('.my-button');
            buttons.forEach(function(btn) {
                btn.disabled = false;
            });
        }

        // Show loader for dropdown postbacks
        function showLoaderForDropdown() {
            showLoader();
            setTimeout(function() {
                hideLoader();
            }, 2000); // Hide after 2 seconds for dropdown changes
        }

        // Add event listeners for dropdown changes
        document.addEventListener('DOMContentLoaded', function() {
            // Show initial loader
            showLoader();
            
            // Add event listeners to dropdowns
            var ddlreports = document.getElementById('<%= ddlreports.ClientID %>');
            var ddl_zone = document.getElementById('<%= ddl_zone.ClientID %>');
            
            if (ddlreports) {
                ddlreports.addEventListener('change', showLoaderForDropdown);
            }
            
            if (ddl_zone) {
                ddl_zone.addEventListener('change', showLoaderForDropdown);
            }
        });

        // Handle form submission for Export button
        function showExportLoader() {
            document.getElementById('loadingOverlay').querySelector('.loader-text').textContent = 'Exporting...';
            showLoader();
            return true;
        }

        // Update Export button to use different text
        document.addEventListener('DOMContentLoaded', function() {
            var exportBtn = document.getElementById('<%= btnexport.ClientID %>');
            if (exportBtn) {
                exportBtn.setAttribute('onclick', 'showExportLoader();');
            }
        });
    </script>
</body>
</html>