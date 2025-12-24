<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DownloadPdf.aspx.cs" Inherits="DownLoad_DownloadPdf" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <style>
    .card {
        margin-bottom: 20px;
    }
    .pdf-page {
        padding: 20px;
    }
    </style>
    <title>Generated PDF Preview</title>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/html2pdf.js/0.10.1/html2pdf.bundle.min.js"></script>
    <script type="text/javascript">
        function downloadPDF() {
            var element = document.getElementById('renderedHtml');
            var opt = {
                margin: 0,
                filename: 'MemberIDCard.pdf',
                image: { type: 'jpeg', quality: 0.98 },
                html2canvas: { scale: 2 },
                jsPDF: { unit: 'in', format: 'letter', orientation: 'portrait' }
            };
            html2pdf().set(opt).from(element).save();
        }
        window.onload = downloadPDF; // Automatically trigger download
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div id="renderedHtml" runat="server">
            <!-- Injected HTML here -->
        </div>
    </form>
</body>
</html>