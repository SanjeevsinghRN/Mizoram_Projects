<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AadhaarAuthTesting.aspx.cs"
    MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" EnableEventValidation="false"
    Inherits="CGHS_AadhaarAuthTesting" Title="MSHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>RD Service Client</title>
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
    <link rel="stylesheet" href="../../../Content/Custom.css" type="text/css" />
    <link href="../../../CSS_Class_V2/NewUI/quick.css?v1.0.2" rel="stylesheet" />
    <script src="../js/jquery-1.12.4.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <div class="card">
        <div class="card-body">
            <table style="width: 100%">
                <tr>
                    <td style="width: 98%">
                        <table style="width:100%">
                            <tr>
                                <td class="form-label small">Payer<br />
                                    <asp:DropDownList ID="DdlProvider" runat="server" CssClass="form-select small" Width="98%"></asp:DropDownList></td>
                                <td class="form-label small">&nbsp;<br />
                                    <input class="btn btn-primary btn-sm" onclick="discoverAvdm();" type="button" value="Discover AVDM">
                                </td>
                            </tr>
                            <tr style="display: none">
                                <td class="form-label small">
                                    <input class="btn btn-primary btn-sm" onclick="deviceInfoAvdm();" type="button"
                                        value="Device Info">
                                </td>
                            </tr>
                        </table>
                    </td>
                    </tr>
                <tr>
                    <td style="width: 98%">
                        <table style="width: 100%">
                            <tr style="display: none;">
                                <td style="width:50%;" class="form-label small">Select Option to Capture
                                </td>
                            </tr>
                            <tr>
                                <td style="width:47%;" class="form-label small">AVDM<br />
                                    <select id="ddlAVDM" class="form-select small" style="width: 98%;">
                                        <option></option>
                                    </select>
                                </td>
                                <td></td>
                            </tr>
                            <tr style="display: none;">
                                <td class="form-label small">Timeout<br />
                                    <select id="Timeout" class="form-control">
                                        <option>10000</option>
                                        <option>10000</option>
                                        <option>20000</option>
                                        <option>30000</option>
                                        <option>40000</option>
                                        <option>50000</option>
                                        <option>60000</option>
                                        <option>70000</option>
                                        <option>80000</option>
                                        <option>90000</option>
                                        <option>100000</option>
                                        <option>0</option>
                                    </select>
                                </td>
                                <td class="form-label small">PidVer
                                </td>
                                <td style="width: 60px">
                                    <select id="Pidver" class="form-control">
                                        <option>2.0</option>
                                    </select>
                                </td>
                                <td class="form-label small">Env
                                </td>
                                <td style="width: 60px">
                                    <select id="Env" class="form-control">
                                        <option>S</option>
                                        <option selected="selected">PP</option>
                                        <option>P</option>
                                    </select>
                                </td>
                            </tr>
                            <tr style="display: none;">
                                <td class="form-label small">Wadh
                                </td>
                                <td colspan="4">
                                    <textarea id="txtWadh" style="width: 100%; height: 50px;" class="form-control"> </textarea>
                                </td>
                            </tr>
                            <tr style="display: none;">
                                <td class="form-label small">DataType
                                </td>
                                <td colspan="4">
                                    <select id="Dtype" style="width: 45px;" class="form-control">
                                        <option value="0" selected>X</option>
                                        <option value="1">P</option>
                                    </select>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="width: 40%">
                        <table style="width: 100%; display: none;">
                            <tr>
                                <td class="form-label small"></td>
                            </tr>
                            <tr>
                                <td class="form-label small">Finger Count
                                </td>
                                <td class="form-label small">
                                    <select id="Fcount" class="form-control">
                                        <option>0</option>
                                        <option selected="selected">1</option>
                                        <option>2</option>
                                        <option>3</option>
                                        <option>4</option>
                                        <option>5</option>
                                        <option>6</option>
                                        <option>7</option>
                                        <option>8</option>
                                        <option>9</option>
                                        <option>10</option>
                                    </select>
                                </td>
                                <td class="form-label small">Finger Type
                                </td>
                                <td class="form-label small">
                                    <select id="Ftype" class="form-control">
                                        <option value="0">FMR</option>
                                        <option value="1">FIR</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td class="form-label small">Iris Count
                                </td>
                                <td class="form-label small">
                                    <select id="Icount" class="form-control">
                                        <option>0</option>
                                        <option>1</option>
                                        <option>2</option>
                                    </select>
                                </td>
                                <td class="form-label small">Iris Type
                                </td>
                                <td class="form-label small">
                                    <select id="Itype" class="form-control">
                                        <option>SELECT</option>
                                        <option>ISO</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td class="form-label small">Face Count
                                </td>
                                <td class="form-label small">
                                    <select id="Pcount" class="form-control">
                                        <option>0</option>
                                        <option>1</option>
                                    </select>
                                </td>
                                <td class="form-label small">Face Type
                                </td>
                                <td class="form-label small">
                                    <select id="Ptype" class="form-control">
                                        <option>SELECT</option>
                                    </select>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <table style="display: none;">
                <tbody>
                    <tr>
                        <td class="form-label small">
                            <strong>PERSONAL IDENTITY(PI)</strong><br />
                            <table border="1" style="width: 600px">
                                <tbody>
                                    <tr>
                                        <td style="text-align: right;">Name:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtName" type="text" />
                                        </td>
                                        <td style="text-align: right;">Match Value:
                                        </td>
                                        <td class="form-label small">
                                            <select id="drpMatchValuePI" class="form-control">
                                            </select>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: right;">Match Strategy:
                                        </td>
                                        <td class="form-label small">
                                            <input name="RDPI" id="rdExactPI" checked="checked" type="radio" />Exact
                                        <input name="RDPI" id="rdPartialPI" type="radio" />Partial
                                        <input name="RDPI" id="rdFuzzyPI" type="radio" />Fuzzy
                                        </td>
                                        <td style="text-align: right;">Age:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtAge" type="text" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: right;">Local Name:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtLocalNamePI" type="text" />
                                        </td>
                                        <td style="text-align: right;">LocalMatchValue:
                                        </td>
                                        <td class="form-label small">
                                            <select id="drpLocalMatchValuePI">
                                            </select>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: right;">DOB:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtDOB" type="text" />
                                        </td>
                                        <td style="text-align: right;">Gender:
                                        </td>
                                        <td class="form-label small">
                                            <select id="drpGender" class="form-control">
                                                <option value="0">Select</option>
                                                <option>MALE</option>
                                                <option>FEMALE</option>
                                                <option>TRANSGENDER</option>
                                            </select>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: right;">Phone:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtPhone" type="text" />
                                        </td>
                                        <td style="text-align: right;">Email:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtEmail" type="text" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: right;">DOB Type:
                                        </td>
                                        <td class="form-label small">
                                            <select id="drpDOBType" class="form-control">
                                                <option value="0">select</option>
                                                <option>V</option>
                                                <option>D</option>
                                                <option>A</option>
                                            </select>
                                        </td>
                                        <td style="text-align: right;"></td>
                                        <td class="form-label small"></td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td class="form-label small">
                            <strong>PERSONAL ADDRESS(PA)</strong><br />
                            <table border="1" style="width: 600px">
                                <tbody>
                                    <tr>
                                        <td style="text-align: right;">Care Of:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtCareOf" type="text" />
                                        </td>
                                        <td style="text-align: right;">Building:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtBuilding" type="text" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: right;">Landmark:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtLandMark" type="text" />
                                        </td>
                                        <td style="text-align: right;">Street:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtStreet" type="text" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: right;">Locality:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtLocality" type="text" />
                                        </td>
                                        <td style="text-align: right;">PO Name:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtPOName" type="text" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: right;">City:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtCity" type="text" />
                                        </td>
                                        <td style="text-align: right;">Sub Dist:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtSubDist" type="text" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: right;">District:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtDist" type="text" />
                                        </td>
                                        <td style="text-align: right;">State:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtState" type="text" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align: right;">PinCode:
                                        </td>
                                        <td class="form-label small">
                                            <input id="txtPinCode" type="text" />
                                        </td>
                                        <td style="text-align: right;">Match Strategy:
                                        </td>
                                        <td class="form-label small">
                                            <input id="rdMatchStrategyPA" checked="checked" type="radio" />Exact
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                </tbody>
            </table>
            <table border="1" style="width: 1200px; display: none;">
                <tbody>
                    <tr>
                        <td colspan="6">
                            <strong>PERSONAL FULL ADDRESS(PFA)</strong>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right;">Match Strategy:
                        </td>
                        <td class="form-label small">
                            <input name="RD" id="rdExactPFA" checked="checked" type="radio" />Exact
                        <input name="RD" id="rdPartialPFA" type="radio" />Partial
                        <input name="RD" id="rdFuzzyPFA" type="radio" />Fuzzy
                        </td>
                        <td style="text-align: right;">Match Value:
                        </td>
                        <td class="form-label small">
                            <select id="drpMatchValuePFA">
                            </select>
                        </td>
                        <td style="text-align: right;">Local Match Value:
                        </td>
                        <td class="form-label small">
                            <select id="drpLocalMatchValue">
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right;">Address Value:
                        </td>
                        <td colspan="3">
                            <textarea id="txtAddressValue" style="width: 100%; height: 50px;" class="form-control"></textarea>
                        </td>
                        <td style="text-align: right;">Local Address:
                        </td>
                        <td colspan="3">
                            <textarea id="txtLocalAddress" style="width: 100%; height: 50px;" class="form-control"></textarea>
                        </td>
                    </tr>
                </tbody>
            </table>
            <table style="width: 100%;">
                <tr>
                    <td style="width: 47%;" class="form-label small">Aadhaar ID
                        <input id="txtAadharCardNo" type="text" style="width: 98%" maxlength="12" value="" runat="server" class="form-control small" /></td>
                    <td class="mt-auto">
                        <input type="button" class="btn btn-primary btn-sm" onclick="verify();" value="Verify" runat="server" id="btnAadhaar" onserverclick="BtnAadhaar_ServerClick" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label ID="lblMsg" runat="server"></asp:Label></td>
                </tr>
            </table>
            <br />
            <table style="width: 100%">
                <tr>
                    <td colspan="3" class="text-align-center">
                        <input type="button" class="btn btn-primary btn-sm" onclick="CaptureAvdm();" value="Capture" />
                        <input type="button" class="btn btn-primary btn-sm" onclick="reset();" value="Reset" />
                    </td>
                    <!-- <td class="form-label small"><input type="button" class="btn btn-primary btn-sm" onclick="Demo();" value="Auth"/></td> -->
                </tr>
            </table>

            

            <div style="display: none">
                <label>
                    avdm/device info</label>
                <textarea id="txtDeviceInfo" style="width: 99%; height: 50px;" class="form-control"> </textarea>
                <label>
                    pid options</label>
                <textarea id="txtPidOptions" style="width: 99%; height: 50px;" class="form-control"> </textarea>
                <label>
                    pid data</label>
                <textarea id="txtPidData" style="width: 99%; height: 50px;" class="form-control"> </textarea>
                <label>
                    aadhaar data</label>
                <textarea id="txtAadhaarData" style="width: 99%; height: 50px;" class="form-control" runat="server"></textarea>

                <label>
                    aadhaar response</label>
                <textarea id="txtAadhaarResponse_Xml" style="width: 99%; height: 50px;" class="form-control" runat="server"></textarea>

                <label id="lblstatus">
                </label>
            </div>

            <table style="border: 1px; width: 50%; display: none">
                <tr>
                    <td class="form-label small">Aadhaar<input id="hidAadhaar" type="text" runat="server" /><br />
                        DataType<input id="hidDtype" type="text" runat="server" /><br />
                        PIDdata<input id="hidPIDdata" type="text" runat="server" /><br />
                        SessionKey<input id="hidSessionKey" type="text" runat="server" /><br />
                        HMAC<input id="hidHMAC" type="text" runat="server" /><br />
                        dp<input id="hiddpAVDM" type="text" runat="server" /><br />
                        rdsId<input id="hidrdsIdAVDM" type="text" runat="server" /><br />
                        rdsVer<input id="hidrdsVerAVDM" type="text" runat="server" /><br />
                        dc<input id="hiddcAVDM" type="text" runat="server" /><br />
                        mi<input id="hidmiAVDM" type="text" runat="server" /><br />
                        mc<input id="hidmcAVDM" type="text" runat="server" /><br />
                        SerialNumber<input id="hidSerialNumber" type="text" runat="server" /><br />
                        CI<input id="hidCI" type="text" runat="server" />
                        <br />
                        Flag<input id="hidFlag" type="text" runat="server" /><br />
                        Department<input id="hidDepartment" type="text" runat="server" /><br />
                        Udc<input id="hidUDC" type="text" runat="server" /><br />
                        VendorId<input id="hidVendorID" type="text" runat="server" />
                        AadhaarResponse_ErrorCode
                        <input id="hidAadhaarResponse_ErrorCode" type="text" runat="server" /><br />
                        AadhaarResponse_Status<input id="hidAadhaarResponse_Status" type="text" runat="server" /><br />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <script lang="javascript" type="text/javascript">

<%--		<!-- $(document).ready(function (){ -->
			<!-- alert("D m calling..."); -->
		<!-- }); -->--%>
        var GetPIString = '';
        var GetPAString = '';
        var GetPFAString = '';
        var DemoFinalString = '';
        var select = '';
        select += '<option val=0>Select</option>';
        for (i = 1; i <= 100; i++) {
            select += '<option val=' + i + '>' + i + '</option>';
        }
        $('#drpMatchValuePI').html(select);
        $('#drpMatchValuePFA').html(select);
        $('#drpLocalMatchValue').html(select);
        $('#drpLocalMatchValuePI').html(select);

        var finalUrl = "";
        var MethodInfo = "";
        var MethodCapture = "";
        var OldPort = false;






        function test() {
            alert("I am calling..");
        }

        function reset() {
            $('#txtWadh').val('');
            $('#txtDeviceInfo').val('');
            $('#txtPidOptions').val('');
            $('#txtPidData').val('');
            $("select#ddlAVDM").prop('selectedIndex', 0);
            $("select#Timeout").prop('selectedIndex', 0);
            $("select#Icount").prop('selectedIndex', 0);
            $("select#Fcount").prop('selectedIndex', 0);
            $("select#Icount").prop('selectedIndex', 0);
            $("select#Itype").prop('selectedIndex', 0);
            $("select#Ptype").prop('selectedIndex', 0);
            $("select#Ftype").prop('selectedIndex', 0);
            $("select#Dtype").prop('selectedIndex', 0);

            $('#hidAadhaar').val('');
            $('#hidDtype').val('');
            $('#hidPIDdata').val('');
            $('#hidSessionKey').val('');
            $('#hidHMAC').val('');
            $('#hiddpAVDM').val('');
            $('#hidrdsIdAVDM').val('');
            $('#hidrdsVerAVDM').val('');
            $('#hiddcAVDM').val('');
            $('#hidmiAVDM').val('');
            $('#hidmcAVDM').val('');
            $('#hidSerialNumber').val('');
            $('#hidCI').val('');
            $('#hidFlag').val('');
            $('#hidDepartment').val('');
            $('#hidUDC').val('');
            $('#hidVendorID').val('');
        }
        // All New Function

        function Demo() {

            var GetPIStringstr = '';
            var GetPAStringstr = '';
            var GetPFAStringstr = '';

            if (GetPI() == true) {
                GetPIStringstr = '<Pi ' + GetPIString + ' />';
                //alert(GetPIStringstr);
            }
            else {
                GetPIString = '';
            }

            if (GetPA() == true) {
                GetPAStringstr = '<Pa ' + GetPAString + ' />';
                //alert(GetPAStringstr);
            }
            else {
                GetPAString = '';
            }

            if (GetPFA() == true) {
                GetPFAStringstr = '<Pfa ' + GetPFAString + ' />';
                //alert(GetPFAStringstr);
            }
            else {
                GetPFAString = '';
            }

            if (GetPI() == false && GetPA() == false && GetPFA() == false) {
                //alert("Fill Data!");
                DemoFinalString = '';
            }
            else {
                DemoFinalString = '<Demo>' + GetPIStringstr + ' ' + GetPAStringstr + ' ' + GetPFAStringstr + ' </Demo>';
                //alert(DemoFinalString)
            }
        }

        function GetPI() {
            var Flag = false;
            GetPIString = '';

            if ($("#txtName").val().trim().length > 0) {
                Flag = true;
                GetPIString += "name=" + "\"" + $("#txtName").val().trim() + "\"";
            }

            if ($("#drpMatchValuePI").val() > 0 && Flag) {
                Flag = true;
                GetPIString += " mv=" + "\"" + $("#drpMatchValuePI").val().trim() + "\"";
            }

            if ($('#rdExactPI').is(':checked') && Flag) {
                Flag = true;
                GetPIString += " ms=" + "\"E\"";
            }
            else if ($('#rdPartialPI').is(':checked') && Flag) {
                Flag = true;
                GetPIString += " ms=" + "\"P\"";
            }
            else if ($('#rdFuzzyPI').is(':checked') && Flag) {
                Flag = true;
                GetPIString += " ms=" + "\"F\"";
            }
            if ($("#txtLocalNamePI").val().trim().length > 0) {
                Flag = true;
                GetPIString += " lname=" + "\"" + $("#txtLocalNamePI").val().trim() + "\"";
            }

            if ($("#txtLocalNamePI").val().trim().length > 0 && $("#drpLocalMatchValuePI").val() > 0) {
                Flag = true;
                GetPIString += " lmv=" + "\"" + $("#drpLocalMatchValuePI").val().trim() + "\"";
            }

            //<!-- if ($("#drpGender").val() > 0) -->
            //<!-- { -->

            if ($("#drpGender").val().trim() == "MALE") {
                Flag = true;
                GetPIString += " gender=" + "\"M\"";
            }
            else if ($("#drpGender").val().trim() == "FEMALE") {
                Flag = true;
                GetPIString += " gender=" + "\"F\"";
            }
            else if ($("#drpGender").val().trim() == "TRANSGENDER") {
                Flag = true;
                GetPIString += " gender=" + "\"T\"";
            }
            //}
            if ($("#txtDOB").val().trim().length > 0) {
                Flag = true;
                GetPIString += " dob=" + "\"" + $("#txtDOB").val().trim() + "\"";
            }

            if ($("#drpDOBType").val() != "0") {
                Flag = true;
                GetPIString += " dobt=" + "\"" + $("#drpDOBType").val().trim() + "\"";
            }

            if ($("#txtAge").val().trim().length) {
                Flag = true;
                GetPIString += " age=" + "\"" + $("#txtAge").val().trim() + "\"";
            }

            if ($("#txtPhone").val().trim().length > 0 || $("#txtEmail").val().trim().length > 0) {
                Flag = true;
                GetPIString += " phone=" + "\"" + $("#txtPhone").val().trim() + "\"";
            }
            if ($("#txtEmail").val().trim().length > 0) {
                Flag = true;
                GetPIString += " email=" + "\"" + $("#txtEmail").val().trim() + "\"";
            }

            //alert(GetPIString);
            return Flag;
        }


        function GetPA() {
            var Flag = false;
            GetPAString = '';

            if ($("#txtCareOf").val().trim().length > 0) {
                Flag = true;
                GetPAString += "co=" + "\"" + $("#txtCareOf").val().trim() + "\"";
            }
            if ($("#txtLandMark").val().trim().length > 0) {
                Flag = true;
                GetPAString += " lm=" + "\"" + $("#txtLandMark").val().trim() + "\"";
            }
            if ($("#txtLocality").val().trim().length > 0) {
                Flag = true;
                GetPAString += " loc=" + "\"" + $("#txtLocality").val().trim() + "\"";
            }
            if ($("#txtCity").val().trim().length > 0) {
                Flag = true;
                GetPAString += " vtc=" + "\"" + $("#txtCity").val().trim() + "\"";
            }
            if ($("#txtDist").val().trim().length > 0) {
                Flag = true;
                GetPAString += " dist=" + "\"" + $("#txtDist").val().trim() + "\"";
            }
            if ($("#txtPinCode").val().trim().length > 0) {
                Flag = true;
                GetPAString += " pc=" + "\"" + $("#txtPinCode").val().trim() + "\"";
            }
            if ($("#txtBuilding").val().trim().length > 0) {
                Flag = true;
                GetPAString += " house=" + "\"" + $("#txtBuilding").val().trim() + "\"";
            }
            if ($("#txtStreet").val().trim().length > 0) {
                Flag = true;
                GetPAString += " street=" + "\"" + $("#txtStreet").val().trim() + "\"";
            }
            if ($("#txtPOName").val().trim().length > 0) {
                Flag = true;
                GetPAString += " po=" + "\"" + $("#txtPOName").val().trim() + "\"";
            }
            if ($("#txtSubDist").val().trim().length > 0) {
                Flag = true;
                GetPAString += " subdist=" + "\"" + $("#txtSubDist").val().trim() + "\"";
            }
            if ($("#txtState").val().trim().length > 0) {
                Flag = true;
                GetPAString += " state=" + "\"" + $("#txtState").val().trim() + "\"";
            }
            if ($('#rdMatchStrategyPA').is(':checked') && Flag) {
                Flag = true;
                GetPAString += " ms=" + "\"E\"";
            }
            //alert(GetPIString);
            return Flag;
        }



        function GetPFA() {
            var Flag = false;
            GetPFAString = '';

            if ($("#txtAddressValue").val().trim().length > 0) {
                Flag = true;
                GetPFAString += "av=" + "\"" + $("#txtAddressValue").val().trim() + "\"";
            }

            if ($("#drpMatchValuePFA").val() > 0 && $("#txtAddressValue").val().trim().length > 0) {
                Flag = true;
                GetPFAString += " mv=" + "\"" + $("#drpMatchValuePFA").val().trim() + "\"";
            }

            if ($('#rdExactPFA').is(':checked') && Flag) {
                Flag = true;
                GetPFAString += " ms=" + "\"E\"";
            }
            else if ($('#rdPartialPFA').is(':checked') && Flag) {
                Flag = true;
                GetPFAString += " ms=" + "\"P\"";
            }
            else if ($('#rdFuzzyPFA').is(':checked') && Flag) {
                Flag = true;
                GetPFAString += " ms=" + "\"F\"";
            }

            if ($("#txtLocalAddress").val().trim().length > 0) {
                Flag = true;
                GetPFAString += " lav=" + "\"" + $("#txtLocalAddress").val().trim() + "\"";
            }

            if ($("#drpLocalMatchValue").val() > 0 && $("#txtLocalAddress").val().trim().length > 0) {
                Flag = true;
                GetPFAString += " lmv=" + "\"" + $("#drpLocalMatchValue").val().trim() + "\"";
            }
            //alert(GetPIString);
            return Flag;
        }

        $("#ddlAVDM").change(function () {
            //alert($("#ddlAVDM").val());
            discoverAvdmFirstNode($("#ddlAVDM").val());
        });


        $("#chkHttpsPort").change(function () {
            if ($("#chkHttpsPort").prop('checked') == true) {
                OldPort = true;
            }
            else {
                OldPort = false;
            }

        });

        function discoverAvdmFirstNode(PortNo) {

            $('#txtWadh').val('');
            $('#txtDeviceInfo').val('');
            $('#txtPidOptions').val('');
            $('#txtPidData').val('');

            $('#hidAadhaar').val('');
            $('#hidDtype').val('');
            $('#hidPIDdata').val('');
            $('#hidSessionKey').val('');
            $('#hidHMAC').val('');
            $('#hiddpAVDM').val('');
            $('#hidrdsIdAVDM').val('');
            $('#hidrdsVerAVDM').val('');
            $('#hiddcAVDM').val('');
            $('#hidmiAVDM').val('');
            $('#hidmcAVDM').val('');
            $('#hidSerialNumber').val('');
            $('#hidCI').val('');
            $('#hidFlag').val('');
            $('#hidDepartment').val('');
            $('#hidUDC').val('');
            $('#hidVendorID').val('');

            //alert(PortNo);

            var primaryUrl = "http://127.0.0.1:";
            url = "";
            var verb = "RDSERVICE";
            var err = "";
            var res;
            $.support.cors = true;
            var httpStaus = false;
            var jsonstr = "";
            var data = new Object();
            var obj = new Object();

            $.ajax({
                type: "RDSERVICE",
                async: false,
                crossDomain: true,
                url: primaryUrl + PortNo,
                contentType: "text/xml; charset=utf-8",
                processData: false,
                cache: false,
                async: false,
                crossDomain: true,
                success: function (data) {
                    httpStaus = true;
                    res = { httpStaus: httpStaus, data: data };
                    //alert(data);

                    //debugger;

                    $("#txtDeviceInfo").val(data);

                    var $doc = $.parseXML(data);

                    //alert($($doc).find('Interface').eq(1).attr('path'));


                    if ($($doc).find('Interface').eq(0).attr('path') == "/rd/capture") {
                        MethodCapture = $($doc).find('Interface').eq(0).attr('path');
                    }
                    if ($($doc).find('Interface').eq(1).attr('path') == "/rd/capture") {
                        MethodCapture = $($doc).find('Interface').eq(1).attr('path');
                    }

                    if ($($doc).find('Interface').eq(0).attr('path') == "/rd/info") {
                        MethodInfo = $($doc).find('Interface').eq(0).attr('path');
                    }
                    if ($($doc).find('Interface').eq(1).attr('path') == "/rd/info") {
                        MethodInfo = $($doc).find('Interface').eq(1).attr('path');
                    }

                    //< !--MethodInfo=$($doc).find('Interface').eq(0).attr('path'); -->
                    //< !--MethodCapture=$($doc).find('Interface').eq(1).attr('path'); -->

                    alert("RDSERVICE Discover Successfully");
                },
                error: function (jqXHR, ajaxOptions, thrownError) {
                    $('#txtDeviceInfo').val("");
                    //alert(thrownError);
                    res = { httpStaus: httpStaus, err: getHttpError(jqXHR) };
                },
            });

            return res;
        }








        function discoverAvdm() {

            //<!-- ddlAVDM.empty(); -->

            // New

            openNav();


            $('#txtWadh').val('');
            $('#txtDeviceInfo').val('');
            $('#txtPidOptions').val('');
            $('#txtPidData').val('');

            //


            var SuccessFlag = 0;
            var primaryUrl = "http://127.0.0.1:";

            try {
                var protocol = window.location.href;
                //if (protocol.indexOf("https") >= 0) {
                //    primaryUrl = "https://127.0.0.1:";
                //}
            } catch (e) { }


            url = "";
            $("#ddlAVDM").empty();
            //alert("Please wait while discovering port from 11100 to 11120.\nThis will take some time.");
            for (var i = 11100; i <= 11120; i++) {
                if (primaryUrl == "https://127.0.0.1:" && OldPort == true) {
                    i = "8005";
                }
                $("#lblStatus1").text("Discovering RD service on port : " + i.toString());

                var verb = "RDSERVICE";
                var err = "";
                SuccessFlag = 0;
                var res;
                $.support.cors = true;
                var httpStaus = false;
                var jsonstr = "";
                var data = new Object();
                var obj = new Object();



                $.ajax({

                    type: "RDSERVICE",
                    async: false,
                    crossDomain: true,
                    url: primaryUrl + i.toString(),
                    contentType: "text/xml; charset=utf-8",
                    processData: false,
                    cache: false,
                    crossDomain: true,

                    success: function (data) {

                        httpStaus = true;
                        res = { httpStaus: httpStaus, data: data };
                        //alert(data);
                        finalUrl = primaryUrl + i.toString();
                        var $doc = $.parseXML(data);
                        var CmbData1 = $($doc).find('RDService').attr('status');
                        var CmbData2 = $($doc).find('RDService').attr('info');
                        if (RegExp('\\b' + 'Mantra' + '\\b').test(CmbData2) == true) {
                            closeNav();
                            $("#txtDeviceInfo").val(data);

                            if ($($doc).find('Interface').eq(0).attr('path') == "/rd/capture") {
                                MethodCapture = $($doc).find('Interface').eq(0).attr('path');
                            }
                            if ($($doc).find('Interface').eq(1).attr('path') == "/rd/capture") {
                                MethodCapture = $($doc).find('Interface').eq(1).attr('path');
                            }
                            if ($($doc).find('Interface').eq(0).attr('path') == "/rd/info") {
                                MethodInfo = $($doc).find('Interface').eq(0).attr('path');
                            }
                            if ($($doc).find('Interface').eq(1).attr('path') == "/rd/info") {
                                MethodInfo = $($doc).find('Interface').eq(1).attr('path');
                            }

                            $("#ddlAVDM").append('<option value=' + i.toString() + '>(' + CmbData1 + ')' + CmbData2 + '</option>')
                            SuccessFlag = 1;
                            alert("RDSERVICE Discover Successfully");
                            return;

                        }

                        //alert(CmbData1);
                        //alert(CmbData2);

                    },
                    error: function (jqXHR, ajaxOptions, thrownError) {
                        if (i == "8005" && OldPort == true) {
                            OldPort = false;
                            i = "11099";
                        }
                        $('#txtDeviceInfo').val("");
                        //alert(thrownError);

                        //res = { httpStaus: httpStaus, err: getHttpError(jqXHR) };
                    },

                });



                if (SuccessFlag == 1) {
                    break;
                }

                //$("#ddlAVDM").val("0");

            }

            if (SuccessFlag == 0) {
                alert("Connection failed Please try again.");
            }

            $("select#ddlAVDM").prop('selectedIndex', 0);

            //$('#txtDeviceInfo').val(DataXML);

            //<!-- var PortVal= $('#ddlAVDM').val($('#ddlAVDM').find('option').first().val()).val(); -->

            //<!-- if(PortVal>11099) -->
            //<!-- { -->

            //   <!-- discoverAvdmFirstNode(PortVal); -->
            //<!-- } -->
            closeNav();
            return res;
        }


        function openNav() {
            //< !--document.getElementById("myNav").style.width = "100%"; -->
        }

        function closeNav() {
            //< !--document.getElementById("myNav").style.width = "0%"; -->
        }

        function deviceInfoAvdm() {
            //alert($("#ddlAVDM").val());
            //<!-- ddlAVDM.empty(); -->





            url = "";

            //< !--alert(i.toString()); -->
            // $("#lblStatus").text("Discovering RD Service on Port : " + i.toString());
            //Dynamic URL

            finalUrl = "http://127.0.0.1:" + $("#ddlAVDM").val();

            try {
                var protocol = window.location.href;
                //if (protocol.indexOf("https") >= 0) {
                //    finalUrl = "https://127.0.0.1:" + $("#ddlAVDM").val();
                //}
            } catch (e) { }

            //
            var verb = "DEVICEINFO";
            //alert(finalUrl);

            var err = "";

            var res;
            $.support.cors = true;
            var httpStaus = false;
            var jsonstr = "";
            ;
            $.ajax({

                type: "DEVICEINFO",
                async: false,
                crossDomain: true,
                url: finalUrl + MethodInfo,
                contentType: "text/xml; charset=utf-8",
                processData: false,
                success: function (data) {
                    //alert(data);
                    httpStaus = true;
                    res = { httpStaus: httpStaus, data: data };

                    $('#txtDeviceInfo').val(data);
                },
                error: function (jqXHR, ajaxOptions, thrownError) {
                    alert(thrownError);
                    res = { httpStaus: httpStaus, err: getHttpError(jqXHR) };
                },
            });

            return res;

        }



        function CaptureAvdm() {

            Demo();
            if ($("#txtWadh").val().trim() != "") {
                var XML = '<?xml version="1.0"?> <PidOptions ver="1.0"> <Opts fCount="' + $("#Fcount").val() + '" fType="' + $("#Ftype").val() + '" iCount="' + $("#Icount").val() + '" pCount="' + $("#Pcount").val() + '" format="' + $("#Dtype").val() + '"   pidVer="' + $("#Pidver").val() + '" timeout="' + $("#Timeout").val() + '" wadh="' + $("#txtWadh").val() + '" posh="UNKNOWN" env="' + $("#Env").val() + '" /> ' + DemoFinalString + '<CustOpts><Param name="mantrakey" value="' + $("#txtCK").val() + '" /></CustOpts> </PidOptions>';
            }
            else {
                var XML = '<?xml version="1.0"?> <PidOptions ver="1.0"> <Opts fCount="' + $("#Fcount").val() + '" fType="' + $("#Ftype").val() + '" iCount="' + $("#Icount").val() + '" pCount="' + $("#Pcount").val() + '" format="' + $("#Dtype").val() + '"   pidVer="' + $("#Pidver").val() + '" timeout="' + $("#Timeout").val() + '" posh="UNKNOWN" env="' + $("#Env").val() + '" /> ' + DemoFinalString + '<CustOpts><Param name="mantrakey" value="' + $("#txtCK").val() + '" /></CustOpts> </PidOptions>';
            }
            //alert(XML);

            //<!-- url = ""; -->

            var verb = "CAPTURE";


            var err = "";

            var res;
            $.support.cors = true;
            var httpStaus = false;
            var jsonstr = "";
            ;
            $.ajax({

                type: "CAPTURE",
                async: false,
                crossDomain: true,
                url: finalUrl + MethodCapture,
                data: XML,
                contentType: "text/xml; charset=utf-8",
                processData: false,
                success: function (data) {
                    //alert(data);
                    httpStaus = true;
                    res = { httpStaus: httpStaus, data: data };

                    $('#txtPidData').val(data);
                    $('#txtPidOptions').val(XML);

                    var $doc = $.parseXML(data);
                    var Message = $($doc).find('Resp').attr('errInfo');

                    $('#hidDtype').val($("#Dtype").val());
                    $('#hidPIDdata').val($($doc).find('Data').text());
                    $('#hidSessionKey').val($($doc).find('Skey').text());
                    $('#hidHMAC').val($($doc).find('Hmac').text());
                    $('#hiddpAVDM').val($($doc).find('DeviceInfo').attr('dpId'));
                    $('#hidrdsIdAVDM').val($($doc).find('DeviceInfo').attr('rdsId'));
                    $('#hidrdsVerAVDM').val($($doc).find('DeviceInfo').attr('rdsVer'));
                    $('#hiddcAVDM').val($($doc).find('DeviceInfo').attr('dc'));
                    $('#hidmiAVDM').val($($doc).find('DeviceInfo').attr('mi'));
                    $('#hidmcAVDM').val($($doc).find('DeviceInfo').attr('mc'));
                    //$('#hidSerialNumber').val('0636603');
                    $('#hidCI').val($($doc).find('Skey').attr('ci'));

                    var serialno = "";
                    var paramInfo = (($($doc).find('DeviceInfo')).find('additional_info')).find('Param');
                    $(paramInfo).each(function (id, item) {
                        if ($(item).attr('name') == "srno") {
                            serialno = $(item).attr('value');
                        }
                    });

                    $('#hidSerialNumber').val(serialno);

                    alert(Message);

                },
                error: function (jqXHR, ajaxOptions, thrownError) {
                    //$('#txtPidOptions').val(XML);
                    alert(thrownError);
                    res = { httpStaus: httpStaus, err: getHttpError(jqXHR) };
                },
            });

            return res;
        }
        function getHttpError(jqXHR) {
            var err = "Unhandled Exception";
            if (jqXHR.status === 0) {
                err = 'Service Unavailable';
            } else if (jqXHR.status == 404) {
                err = 'Requested page not found';
            } else if (jqXHR.status == 500) {
                err = 'Internal Server Error';
            } else if (thrownError === 'parsererror') {
                err = 'Requested JSON parse failed';
            } else if (thrownError === 'timeout') {
                err = 'Time out error';
            } else if (thrownError === 'abort') {
                err = 'Ajax request aborted';
            } else {
                err = 'Unhandled Error';
            }
            return err;
        }



        function verify() {

            var varAadhar = $("#txtAadharCardNo").val();
            if (varAadhar.length == 0) {
                alert("Please enter 12 digit Aadhaar ID");
                $("#txtAadharCardNo").focus();
                return false;
            }
            if (varAadhar.length != 12) {
                alert("Incorrect Aadhar No !");
                $("#txtAadharCardNo").val("");
                $("#txtAadharCardNo").focus();
                return false;
            }
            if ($("#txtPidData").val().length == 0) {
                alert("Please generate PidData.");
                return false;
            }
            $("#hidAadhaar").val(varAadhar);
            $("#hidUDC").val("TNUDC0000000029");

            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
