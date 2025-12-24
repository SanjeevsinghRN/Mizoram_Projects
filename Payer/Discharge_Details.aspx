<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Discharge_Details.aspx.cs" Inherits="Discharge_Details" validateRequest=false %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Electronic Health Records</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>

<style>
.tblmsearch{
    margin:0 auto;
    border: 1px solid #D2D2D2;
}

.tblmsearch .header{
    background-color: #3D9DCD;
    color: #FFFFFF;
    font-family: verdana;
    font-size: 15px;
    font-weight: bold;
    line-height: 40px;
}

.tblmsearch .contentField, .tblmsearch .content{
line-height:25px;
}

.tblmsearch ul{
    background-color: #3D9DCD;
    padding: 2px;
 }
.tblmsearch .shadetabs li {
  line-height:30px;
}
.tblmsearch .shadetabs li a {
  padding:11px 7px;
}

    .auto-style5 {
        width: 100%;
    }
    .auto-style14 {
    }
    .auto-style15 {
        width: 519px;
    }

    .auto-style16 {
        height: 34px;
    }
    .auto-style17 {
        height: 35px;
    }
    .auto-style18 {
        height: 28px;
    }

    .auto-style19 {
        width: 519px;
        height: 35px;
    }

    .auto-style20 {
        width: 252px;
    }

</style>
    <script language="javascript" type="text/javascript">
        function allownumbers(e) {
            var a = e.charCode;
            //if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }

        function FinalValidation()
        {
            if (document.getElementById('<%=txtSearchURN.ClientID %>').value.length <4) {
                alert("Please Enter Valide URN Number!!");
                document.getElementById('<%=txtSearchURN.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=txtMobileNo.ClientID %>').value.length < 10) {
                alert("Please Enter moblie No(10 digit)!!");
                document.getElementById('<%=txtMobileNo.ClientID %>').focus();
                return false;
            }


            var numbers = /^[0-9]+$/;
            if (document.getElementById('<%=txtMobileNo.ClientID%>').value.match(numbers)) {}
            else {
                alert('Please Enter Mobile No. in Numbers !!');
                document.getElementById('<%=txtMobileNo.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=txtCaptcha.ClientID %>').value.length < 6) {
                alert("Please Enter 6 digit Captcha Value !!");
                document.getElementById('<%=txtCaptcha.ClientID %>').focus();
                return false;
            }

             
        }

         

        function OTPValidation() {
            if (document.getElementById('<%=txtOTP.ClientID %>').value.length < 6) {
                alert("Please Enter OTP No(6 digit)!!");
                document.getElementById('<%=txtOTP.ClientID %>').focus();
                return false;
            }

            var numbers = /^[0-9]+$/;
            if (document.getElementById('<%=txtOTP.ClientID%>').value.match(numbers)) { }
            else {
                alert('Please Enter OTP No in Numbers !!');
                document.getElementById('<%=txtOTP.ClientID %>').focus();
                return false;
            }
        }
        
        </script>
</head>
<body ondragstart="return false" draggable="false" >
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>  
<table width="80%" border="0" class="tblmsearch" >
<tr>
    <td align="center" class="auto-style16"><asp:Label ID="Label3" runat="server" Text="தமிழ்நாடுஅரசு" Font-Size="15px" Font-Bold="True" ForeColor="#003366"></asp:Label></td>
</tr> 
<tr>
    <td align="center"><asp:Label ID="Label4" runat="server" Text="Government of Tamil Nadu" Font-Size="15px" Font-Bold="True" ForeColor="#003366"></asp:Label> </td>
</tr>
<tr>
    <td align="center"><img src="../images/tnLogo.jpg" /></td>
</tr> 
<tr>
    <td align="center" class="auto-style17"><asp:Label ID="Label5" runat="server" Text="முதலமைச்சரின் விரிவான மருத்துவ காப்பீட்டுத்திட்டம்" Font-Size="15px" Font-Bold="True" ForeColor="#003366"></asp:Label></td>
</tr> 
<tr>
    <td align="center" class="auto-style18"><asp:Label ID="Label6" runat="server" Text="Chief Minister’s Comprehensive Health Insurance Scheme"  Font-Size="15px" Font-Bold="True" ForeColor="#003366"></asp:Label></td>
</tr>
 

<tr>
<td>
<table width="100%" id="tblSearchData" style="border:1px solid #eeeeee" runat="server" visible="true">

<tr><td class="header">Chief minister’s comprehensive health insurance scheme Beneficiary - Electronic Health Record / 
    <br />
    பயனாளியின் குறைந்தபட்ச மின்னணு மருத்துவ பதிவேடுகள்</td></tr>

<tr  style="height:30px">
<td valign="top">

    <table cellpadding="0" cellspacing="0" width="100%" border="1px" class="auto-style5">
        <tr> 
            <td class="auto-style15"> 
                <asp:Label ID="Label1" runat="server" Text="Enter your Smart Card URN Number / </br> தயவு செய்து உங்கள் தனிப்பட்ட அடையாள எண்ணை பதிவு செய்யுங்கள் " Font-Size="13px" ForeColor="#003366"></asp:Label>
                
                
            </td>
            <td>
    <asp:TextBox ID="txtSearchURN" runat="server" Width="48%" MaxLength="25" style="margin-left: 0px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style15"><asp:Label ID="Label2" runat="server" Text="Enter your Mobile Number/ </br>தயவு செய்து உங்கள் கைப்பேசி எண்ணை பதிவு செய்யுங்கள்" Font-Size="13px" ForeColor="#003366"></asp:Label> </td>
            <td>
    <asp:TextBox ID="txtMobileNo" runat="server" OnKeyPress="javascript:return allownumbers(event);"  Width="48%" MaxLength="10" style="margin-left: 0px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style19"><asp:Label ID="Label8" runat="server" Text="Enter Captcha Image" Font-Size="13px" ForeColor="#003366"></asp:Label> </td>
            <td class="auto-style17">
                <table cellpadding="0" cellspacing="0" class="auto-style5">
                    <tr>
                        <td class="auto-style20">
    <asp:TextBox ID="txtCaptcha" runat="server"    Width="100%" MaxLength="6" style="margin-left: 0px"></asp:TextBox>
            
           
                        </td>
                        <td><asp:UpdatePanel ID="UP1" runat="server">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td style="width:5px"  >
                                        
                                    </td>
                                    <td style="height: 30px; width:100px;">
                                        <asp:Image ID="imgCaptcha" runat="server" />
                                    </td>
                                    <td valign="middle">
                                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" OnClick="btnRefresh_Click" />
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="auto-style19"><asp:Label ID="Label7" runat="server" Text="Enter your OTP Number" Font-Size="13px" ForeColor="#003366"></asp:Label> &nbsp;&nbsp;</td>
            <td class="auto-style17">
    <asp:TextBox ID="txtOTP" runat="server" OnKeyPress="javascript:return allownumbers(event);"  Width="48%" MaxLength="6" style="margin-left: 0px" Enabled="False"></asp:TextBox>
                <asp:Label ID="lblOTP" runat="server" Font-Size="13px" ForeColor="#003366" Visible="False"></asp:Label>  
    <asp:Button ID="btn_Generate" runat="server" Text="Generate OTP" Height="28px" Font-Bold="True" OnClientClick="return FinalValidation();" OnClick="btn_Generate_Click"  />
                 
            </td>
        </tr>
        <tr runat="server" id ="errorid" visible="false"  >
            <td class="auto-style14"  colspan="2">
    <asp:Label ID="Lblmsg" runat="server" Font-Bold="True" Font-Size="12px" ForeColor="Red" Height="20px"  ></asp:Label></td>
        </tr>
        <tr>
            <td class="auto-style15">&nbsp;</td>
            <td>
    <asp:Button ID="btn_View" runat="server" Text="View / பார்க்க" Font-Bold="True" OnClientClick="return OTPValidation();" OnClick="btn_View_Click" Visible="False" />
                <asp:Button ID="btn_Clear" runat="server" Text="Reset / அழிக்க" Font-Bold="True" OnClick="btn_Clear_Click" />
            </td>
        </tr>
    </table>
    </td>
</tr>

<tr  style="height:30px">
<td valign="top">

<%-- <asp:UpdatePanel ID="UpdatePanelprovider" UpdateMode="Conditional" runat="server">
<ContentTemplate>--%>
    </td>
    <%--</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GridViewShowUploadedFiles" />
</Triggers>
</asp:UpdatePanel>--%>
</tr>

    <tr  style="height:350px">
<td valign="top">
    <asp:UpdatePanel ID="UpdatePanelprovider" UpdateMode="Conditional" runat="server">
<ContentTemplate>
    <asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="content"
Width="100%"  OnRowCreated="GridViewShowUploadedFiles_RowCreated" >
<AlternatingRowStyle BackColor="GhostWhite" /> 
<Columns>
<asp:BoundField DataField="refno" HeaderText="REFNO" >
<HeaderStyle Width="50px" />
</asp:BoundField>
    
    <asp:BoundField DataField="PR_NAME" HeaderText="Patient Name" >
<HeaderStyle Width="250px" />
</asp:BoundField>
    <asp:BoundField DataField="AdmissionDate" HeaderText="Admission Date" >
<HeaderStyle Width="90px" />
</asp:BoundField>
    <asp:BoundField DataField="DischargeDate" HeaderText="Discharge Date" >
<HeaderStyle Width="90px" />
</asp:BoundField>
    <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital Name" >
<HeaderStyle Width="400px" />
</asp:BoundField>
    <asp:BoundField DataField="PACKAGE_PRO" HeaderText="Package Name" >
<HeaderStyle Width="400px" />
</asp:BoundField>
    <asp:BoundField DataField="File1" HeaderText="File1" visible="false">
<HeaderStyle Width="150px" />
</asp:BoundField>
    <asp:BoundField DataField="File2" HeaderText="File2" visible="false">
<HeaderStyle Width="150px" />
</asp:BoundField>
    <asp:BoundField DataField="File3" HeaderText="File3" visible="false">
<HeaderStyle Width="150px" />
</asp:BoundField>
    <asp:BoundField DataField="File4" HeaderText="File4" visible="false">
<HeaderStyle Width="150px" />
</asp:BoundField>
    <asp:BoundField DataField="File5" HeaderText="File5" visible="false">
<HeaderStyle Width="150px" />
</asp:BoundField>
    <asp:BoundField DataField="DISCHARGE_FILE" HeaderText="DISCHARGE_FILE" visible="false">
<HeaderStyle Width="150px" />
</asp:BoundField>
    <asp:TemplateField HeaderText="Document"> 
               <ItemTemplate> 

  <asp:LinkButton ID="lblDocument1" runat="server" Text="Download" Width="98%" MaxLength="100" CssClass="bluecontentbold" OnClick="LbDocumentDownload_Click" /> 
                   </ItemTemplate>
        </asp:TemplateField>
<%--<asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download"/>--%>
</Columns>
<HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
</asp:GridView>
    </ContentTemplate>
    </asp:UpdatePanel>
</td>
</tr>

</table>
</td>
</tr>
</table>

<script type="text/javascript">
var myprofile=new ddtabcontent("searchtab")
myprofile.setpersist(false)
myprofile.setselectedClassTarget("link") //"link" or "linkparent"
myprofile.init()
</script>
</form>
</body>
</html>
