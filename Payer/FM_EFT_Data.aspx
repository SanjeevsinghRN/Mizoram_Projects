<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_EFT_Data.aspx.cs" Inherits="Payer_FM_EFT_Data" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>EFT File Data </title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script language="javascript" type="text/javascript">
</script>
</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server" autocomplete="off">
        <div class="form-header" id="myHeader">
            <h6>EFT File</h6>
        </div>
        <div style="width: 100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1">e-Payment Data for EFT File ID:
            <asp:Label ID="Lblmsg" runat="server"></asp:Label></a>
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Label ID="LblEFTID_ProcessInfo" runat="server" CssClass="form-label-small"></asp:Label>
                                        <br />
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:GridView CssClass="gridview" ID="GridEftData" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" AllowPaging="false" PageSize="25">
                                            <Columns>
                                                <asp:BoundField DataField="refno" HeaderText="Claim Ref Id" SortExpression="refno" />
                                                <asp:BoundField DataField="pr_name" HeaderText="Patient" SortExpression="pr_name" />
                                                <asp:BoundField DataField="hospname" HeaderText="Hospital" SortExpression="hospname" />
                                                <asp:BoundField DataField="tpazone" HeaderText="Zone" SortExpression="tpazone" />
                                                <asp:BoundField DataField="pr_tpaid" HeaderText="Patient Payer Id" SortExpression="pr_tpaid" />
                                                <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Claim Staus" />
                                                <asp:BoundField DataField="BILLAMT" HeaderText="Bill Amt." SortExpression="BILLAMT" />
                                                <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="App Amt." SortExpression="CLAIMAPPAMOUNT" />
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
