<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TestFormVicky.aspx.cs" Inherits="TestFormVicky" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" />
    <style>
        html, body {
            height: 100%;
            margin: 0;
            overflow: hidden; /* Disable body scrolling */
        }
        header {
            background-color: #f8f9fa; /* Bootstrap's light background */
            padding: 10px;
            text-align: center;
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            z-index: 1000; /* Ensure it stays above content */
        }
        .content {
            height: calc(100vh - 120px); /* Adjust for header and footer height */
            overflow-y: auto; /* Enable scrolling in the content area */
            padding: 70px 15px 50px; /* Adjust padding to account for header and footer height */
        }
        footer {
            background-color: #f8f9fa; /* Bootstrap's light background */
            padding: 10px;
            text-align: center;
            position: fixed;
            bottom: 0;
            left: 0;
            right: 0;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <header>
            <h1>Header Content</h1>
        </header>
        <div class="content" style="overflow-x:auto;">
            <h2>Scrollable Content</h2>
            <p style="height:2000px;">
                <!-- Add enough content to enable scrolling -->
                Lorem ipsum dolor sit amet, consectetur adipiscing elit. Proin lacinia nisl at turpis consequat, non volutpat lorem aliquet.
                <!-- Repeat or add more content -->
                Lorem ipsum dolor sit amet, consectetur adipiscing elit. Proin lacinia nisl at turpis consequat, non volutpat lorem aliquet.
                Lorem ipsum dolor sit amet, consectetur adipiscing elit. Proin lacinia nisl at turpis consequat, non volutpat lorem aliquet.
                Lorem ipsum dolor sit amet, consectetur adipiscing elit. Proin lacinia nisl at turpis consequat, non volutpat lorem aliquet.
                Lorem ipsum dolor sit amet, consectetur adipiscing elit. Proin lacinia nisl at turpis consequat, non volutpat lorem aliquet.
                Lorem ipsum dolor sit amet, consectetur adipiscing elit. Proin lacinia nisl at turpis consequat, non volutpat lorem aliquet.
                Lorem ipsum dolor sit amet, consectetur adipiscing elit. Proin lacinia nisl at turpis consequat, non volutpat lorem aliquet.
            </p>
        </div>
        <footer>
            <h5>Footer Content</h5>
        </footer>
    </form>
</body>

</html>
