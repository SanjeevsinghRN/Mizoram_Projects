<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PatientVisit.aspx.cs" Inherits="CGHS_PatientVisit" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Patient Visit</title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" src="https://maps.googleapis.com/maps/api/js?key=AIzaSyBsKuSYjQfnMCEWdVrv409chWrq7q8YWL4"></script>
<script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.7.2/jquery.min.js"></script>
<script src="https://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.9/jquery-ui.js" type="text/javascript"></script>
<link href="https://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.9/themes/blitzer/jquery-ui.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");

        function ValidateDate() {
            var dt = document.getElementById('<%=txtSubmittedDate_From.ClientID%>');
            var dt1 = document.getElementById('<%=txtSubmittedDate_To.ClientID%>');

            var dt_v = document.getElementById('<%=txtVisitDate_From.ClientID%>');
            var dt1_v = document.getElementById('<%=txtVisitDate_To.ClientID%>');
            
            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }
                if (isDate1(dt1.value) == false) {
                    dt1.focus();
                    return false;
                }
                if (!date1()) {
                    return false;
                }
                else {
                    return true;
                }
            }

            if (dt_v.value.length > 0) {
                if (isDate1(dt_v.value) == false) {
                    dt.focus();
                    return false;
                }
                if (isDate1(dt1_v.value) == false) {
                    dt1_v.focus();
                    return false;
                }
                if (!date1()) {
                    return false;
                }
                else {
                    return true;
                }
            }

            return true;
        }

        function date1() {
            if (document.getElementById('<%=txtSubmittedDate_To.ClientID%>').value) {
                var date1 = document.getElementById('<%=txtSubmittedDate_From.ClientID%>').value;
                var date2 = document.getElementById('<%=txtSubmittedDate_To.ClientID%>').value;
                if (compareDate(date1, date2) == false) {
                    document.getElementById('<%=txtSubmittedDate_To.ClientID%>').value = "";
                    return false;
                }
                else {
                    if (!maxdate(93)) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
            }

            if (document.getElementById('<%=txtVisitDate_To.ClientID%>').value) {
                var date1 = document.getElementById('<%=txtVisitDate_From.ClientID%>').value;
                var date2 = document.getElementById('<%=txtVisitDate_To.ClientID%>').value;
                if (compareDate(date1, date2) == false) {
                    document.getElementById('<%=txtVisitDate_To.ClientID%>').value = "";
                    return false;
                }
                else {
                    if (!maxdate(93)) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
            }
        }
</script>
        
<script type="text/javascript">
    function openPopup(lat, lng) {
        $(function () {
            $("#dialog").dialog({
                modal: true,
                title: "Google Map",
                width: 600,
                hright: 450,
                open: function () {
                    var mapOptions = {
                        center: new google.maps.LatLng(lat, lng),
                        zoom: 18,
                        mapTypeId: google.maps.MapTypeId.ROADMAP
                    }
                    var map = new google.maps.Map($("#dvMap")[0], mapOptions);
                    
                     var latlng = new google.maps.LatLng(lat, lng);
                
                // placement of marker
                var marker = new google.maps.Marker({
                    position: latlng,
                    label: "",
                    labelContent: "labelcontent",
                    map: map,
                    title: 'title'
                });
                
                ////create your map info
                //var iw1 = new google.maps.InfoWindow({
                //    content: "content"
                //});
                //// create your click handler for clicking point on you google map to show your marker content
                //    google.maps.event.addListener(marker, "click", function (e) { iw1.open(map, this); });

                google.maps.event.addListener(marker, "click", function (e) {
                    var latlng = new google.maps.LatLng(e.latLng.lat(), e.latLng.lng());
                    var geocoder = geocoder = new google.maps.Geocoder();
                    geocoder.geocode({ 'latLng': latlng }, function (results, status) {
                        if (status == google.maps.GeocoderStatus.OK) {
                            if (results[1]) {
                                alert("Location: " + results[1].formatted_address + "\r\nLatitude: " + e.latLng.lat() + "\r\nLongitude: " + e.latLng.lng());
                            }
                        }
                    });
                });
                
                }
            });
        });
    }
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">
    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
    <div style="width:100%; text-align:center;"  onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
    <div id="dialog" style="display: none">
<div id="dvMap" style="height: 380px; width: 580px;"></div>

    </div>
 <table style="width:100%;text-align:left" class="content">
     <tr><td colspan="4" class="gridheader">Patient Visit Management</td></tr>

          <tr>
              <td style="width:25%" class="contentbold">Visit ID</td>
              <td style="width:25%"><input id="txtVisitId" type="text" runat="server" style="width:98%" maxlength="100" /></td>
              <td style="width:25%" class="contentbold">CMCHIS Ref ID</td>
              <td style="width:25%"><input id="txtCmchisRefId" type="text" runat="server" style="width:98%" maxlength="100" /></td>
          </tr>
         <tr>
              <td style="width:25%" class="contentbold">Patient Name</td>
              <td style="width:25%"><input id="txtPatientName" type="text" runat="server" style="width:98%" maxlength="100" /></td>
              <td style="width:25%" class="contentbold">Submitted by</td>
              <td style="width:25%"><input id="txtSubmittedBy" type="text" runat="server" style="width:98%" maxlength="100" /></td>
          </tr>

          <tr>
              <td style="width:25%" class="contentbold">Payer Zone</td>
              <td style="width:25%"><asp:DropDownList ID="DDLtpaZone" runat="server" Width="100%" CssClass="content" ></asp:DropDownList></td>
              <td style="width:25%" class="contentbold">Hospital Name</td>
              <td style="width:25%"><asp:DropDownList ID="ddlHospital" runat="server" Width="100%" CssClass="content" ></asp:DropDownList></td>
          </tr>
          <tr>
              <td style="width:25%" class="contentbold">Status</td>
              <td style="width:25%"><asp:DropDownList ID="ddlStatus" runat="server" Width="100%" CssClass="content" >
                        <asp:ListItem Text="All" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Submitted" Value="Submitted"></asp:ListItem>
                        <asp:ListItem Text="Approved" Value="Approved"></asp:ListItem>
                        <asp:ListItem Text="No Discrepancy" Value="No Discrepancy"></asp:ListItem>
                        <asp:ListItem Text="Money Collection" Value="Money Collection"></asp:ListItem>
                        <asp:ListItem Text="Dissatisfied Treatment " Value="Dissatisfied Treatment"></asp:ListItem>
                         </asp:DropDownList></td>
              <td style="width:25%" class="contentbold"></td>
              <td style="width:25%" class="contentbold"></td>
          </tr>
          <tr>
              <td style="width:25%" class="contentbold">Date of Visit : From</td>
              <td style="width:25%"><input id="txtVisitDate_From" runat="server" style="width: 100px" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                    <a id="anchor2S" onclick="cal1x.select(document.getElementById('<%=txtVisitDate_From.ClientID%>'),'anchor2S','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
                                    <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'>
              </td>
              <td style="width:25%" class="contentbold">Date of Visit : To</td>
              <td style="width:25%"><input id="txtVisitDate_To" runat="server" style="width: 100px" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                    <a id="a3" onclick="cal1x.select(document.getElementById('<%=txtVisitDate_To.ClientID%>'),'a3','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a></td>

          </tr>
          <tr>
              <td style="width:25%" class="contentbold">Submitted Date : From</td>
              <td style="width:25%"><input id="txtSubmittedDate_From" runat="server" style="width: 100px" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                        <a id="a1" onclick="cal1x.select(document.getElementById('<%=txtSubmittedDate_From.ClientID%>'),'a1','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a></td>
               <td style="width:25%" class="contentbold">Submitted Date : To</td>
              <td style="width:25%"><input id="txtSubmittedDate_To" runat="server" style="width: 100px" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                        <a id="a2" onclick="cal1x.select(document.getElementById('<%=txtSubmittedDate_To.ClientID%>'),'a2','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a></td>

          </tr>
     <tr>
        <td  colspan="4" align="right"> 
               <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="formbutton" Width="105px" OnClick="btnSearch_Click"  OnClientClick="return ValidateDate()"/>&nbsp;
        </td>
     </tr>
  <tr>
  <td  colspan="4" > 
   <asp:Button ID="BtnUnProcessed" runat="server" Text="UnProcessed" CssClass="formbutton" Width="105px" OnClick="BtnUnProcessed_Click" />&nbsp;
   <asp:Button ID="BtnProcessed" runat="server" Text="Processed" CssClass="formbutton" Width="105px" OnClick="BtnProcessed_Click" />&nbsp; 
   <br /><br />
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
    
    <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 
  <asp:GridView CssClass="content" ID="GridPatientVisit" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" DataKeyNames="REFNO" DataSourceID = "ObjectDataSource1" OnPageIndexChanging="GridPatientVisit_PageIndexChanging" OnRowDataBound="GridPatientVisit_RowDataBound">
 <Columns>
    <asp:HyperLinkField DataTextField="VisitID" HeaderText="Ref ID" DataNavigateUrlFields="VisitID" DataNavigateUrlFormatString="PatientVisitResponse.aspx?HospVisitId={0}"  SortExpression="VisitID" />
    <asp:BoundField DataField="REFNO" HeaderText="CMCHIS Ref ID" SortExpression="refno" />
    <asp:BoundField DataField="PR_NAME" HeaderText="Patient Name" SortExpression="PR_NAME" />
    <asp:BoundField DataField="DateofVisit" HeaderText="Date of Visit" SortExpression="DateofVisit" />
    <asp:BoundField DataField="DISTRICT" HeaderText="District" SortExpression="DISTRICT" />
    <asp:BoundField DataField="PR_POLNO" HeaderText="Smart Card No" SortExpression="PR_POLNO" />
    <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital Name" SortExpression="HOSPNAME" />
    <asp:BoundField DataField="PACKAGE_PRO" HeaderText="Treatment Plan" SortExpression="PACKAGE_PRO" />
    <asp:BoundField DataField="PO_STATUS" HeaderText="Status" SortExpression="PO_STATUS" />
	<asp:BoundField DataField="VigilanceofficerName" HeaderText="Submitted by" SortExpression="VigilanceofficerName" />
    <asp:BoundField DataField="modiffied_date" HeaderText="Submitted Date" SortExpression="modiffied_date" />
        <asp:TemplateField Visible="true">
    <ItemTemplate>
    <asp:ImageButton ID="ImageLocation" runat="server" ImageUrl="~/images/imageLocation.jpg" Width="15px" Height="15px"/>
    </ItemTemplate>
    </asp:TemplateField>
    </Columns>
    <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
    </asp:GridView>
 </contenttemplate>
 <Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnProcessed" />
<asp:AsyncPostBackTrigger ControlID="BtnUnProcessed" />
 </Triggers>
 </asp:UpdatePanel>  
  
  
   <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
 <Animations>
 <OnUpdating>
 <Parallel duration="0">
 
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
 </Animations>
 </ajaxToolkit:UpdatePanelAnimationExtender> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Searching...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
  </td>
  </tr>
  </table>
    </div>
    </form>
</body>
</html>
