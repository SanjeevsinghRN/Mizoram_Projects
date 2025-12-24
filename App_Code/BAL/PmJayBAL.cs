using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Authentication;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

/// <summary>
/// Summary description for PmJayBAL
/// </summary>
public class PmJayBAL
{

    PmJayDAL objPmJayDAL = null;

    public static string stateLgdCode = "33";
    public string nhpmSchemeRenewalId_Year = "0";
    string REST_SERVICE_ENABLE = "Y";
    string REST_SERVICE_CALL = "N";
    string REST_SERVICE_LIVEURL = "Y";
    public static string PREAUTH_FIRSTSUBMIT_DATE_ENABLE = "Y";
    public static DateTime PREAUTH_FIRSTSUBMIT_DATE = Convert.ToDateTime("2018-09-23");

    string REST_SERVICE_MNP_DATA_URI = string.Empty;
    string REST_SERVICE_TRN_DATA_URI = string.Empty;
    string REST_SERVICE_WALLET_DATA_URI = string.Empty;
    string REST_SERVICE_PKG_DATA_URI = string.Empty;
    string REST_SERVICE_FACILITY_LIST_URI = string.Empty;
    string AUTH_SERVER_URI = string.Empty;
    string QPM_USERNAME = string.Empty;
    string QPM_PASSWORD = string.Empty;
    string QPM_PASSWORD_GRANT = string.Empty;
    string QPM_ACCESS_TOKEN = string.Empty;
    string plainClientCredentials = string.Empty;
    string plainClientCredentials_newTran = string.Empty;
    string REST_SERVICE_TRN_DATA_URI_NewTran = string.Empty;
    string REST_SERVICE_FACILITY_LIST_ADDLN_URI = string.Empty;

    string REST_SERVICE_MNP_DATA_URI_TEST = "http://testapis.abnhpm.gov.in/nhpmapi/v0.1/apis/updatemanpower";
    string REST_SERVICE_TRN_DATA_URI_TEST = "http://testapis.abnhpm.gov.in/nhpmapi/v0.1/apis/updatetransaction";
    string REST_SERVICE_WALLET_DATA_URI_TEST = "http://testapis.abnhpm.gov.in/nhpmapi/v0.1/apis/checkwallet";
    string REST_SERVICE_PKG_DATA_URI_TEST = "http://testapis.abnhpm.gov.in/nhpmapi/v0.1/apis/updatepackage";
    string REST_SERVICE_FACILITY_LIST_URI_TEST = "http://testapis.abnhpm.gov.in/nhpmapi/v0.1/apis/updatehospital";
    string AUTH_SERVER_URI_TEST = "https://testapis.abnhpm.gov.in/nhpmapi/oauth/token";
    static string QPM_USERNAME_TEST = "api_gateway_admin";
    static string QPM_PASSWORD_TEST = "ab07$6";
    string QPM_PASSWORD_GRANT_TEST = "?grant_type=password&username=" + QPM_USERNAME_TEST + "&password=" + QPM_PASSWORD_TEST + "&client_id=" + QPM_USERNAME_TEST;
    string QPM_ACCESS_TOKEN_TEST = "?access_token=";

    string REST_SERVICE_TRN_DATA_URI_TEST_NewTran = "http://testapis.abnhpm.gov.in/nhpmapi/v0.1/apis/updatetransaction";
    static string QPM_USERNAME_TEST_NewTran = "api_gateway_admin";
    static string QPM_PASSWORD_TEST_NewTran = "ab07$6";

    string REST_SERVICE_MNP_DATA_URI_LIVE = "https://dwapi.pmjay.gov.in/nhpmapi/v0.1/apis/updatemanpower";
    string REST_SERVICE_TRN_DATA_URI_LIVE = "https://dwapi.pmjay.gov.in/nhpmapi/v0.1/apis/updatetransaction";
    string REST_SERVICE_WALLET_DATA_URI_LIVE = "https://dwapi.pmjay.gov.in/nhpmapi/v0.1/apis/checkwallet";
    string REST_SERVICE_PKG_DATA_URI_LIVE = "https://dwapi.pmjay.gov.in/nhpmapi/v0.1/apis/updatepackage";
    string REST_SERVICE_FACILITY_LIST_URI_LIVE = "https://dwapi.pmjay.gov.in/nhpmapi/v0.1/apis/updatehospital";
    string AUTH_SERVER_URI_LIVE = "https://dwapi.pmjay.gov.in/nhpmapi/oauth/token";
    static string QPM_USERNAME_LIVE = "sha_tn_admin";
    static string QPM_PASSWORD_LIVE = "dYKa5gGnLeNsehksU";
    string QPM_PASSWORD_GRANT_LIVE = "?grant_type=password&username=" + QPM_USERNAME_LIVE + "&password=" + QPM_PASSWORD_LIVE + "&client_id=" + QPM_USERNAME_LIVE;
    string QPM_ACCESS_TOKEN_LIVE = "?access_token=";

    string REST_SERVICE_TRN_DATA_URI_LIVE_NewTran = "https://dwapi.pmjay.gov.in/nhpmapi/v0.1/apis/updatetransaction";
    static string QPM_USERNAME_LIVE_NewTran = "api_gateway_admin";
    static string QPM_PASSWORD_LIVE_NewTran = "ab07$6";

    string REST_SERVICE_FACILITY_LIST_URI_LIVE_ADDLN = "https://testapis.abnhpm.gov.in/nhpmapi/v0.2/apis/test/updatehospitaladditionaldtls";
    string REST_SERVICE_FACILITY_LIST_URI_TEST_ADDLN = "https://testapis.abnhpm.gov.in/nhpmapi/v0.2/apis/test/updatehospitaladditionaldtls";

    string REST_SERVICE_HOSPITAL_ATTACHMENT_URI_LIVE = "https://testapis.abnhpm.gov.in/nhpmapi/v0.2/apis/test/updatehospitaladditionaldtls";
    string REST_SERVICE_HOSPITAL_ATTACHMENT_URI_TEST = "https://testapis.abnhpm.gov.in/nhpmapi/v0.2/apis/test/updatehospitaladditionaldtls";
    string REST_SERVICE_HOSPITAL_ATTACHMENT_URI = string.Empty;

    string REST_SERVICE_HOSPITAL_INFRA_DATA_URI_LIVE = "https://testapis.abnhpm.gov.in/nhpmapi/v0.2/apis/test/updatehospitalinfradtls";
    string REST_SERVICE_HOSPITAL_INFRA_DATA_URI_TEST = "https://testapis.abnhpm.gov.in/nhpmapi/v0.2/apis/test/updatehospitalinfradtls";
    string REST_SERVICE_HOSPITAL_INFRA_DATA_URI = string.Empty;

    public PmJayBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public string getPmJayTransactionStatus(string module, string cmchisntStatus)
    {
        string trnStatus = string.Empty;
        if (module == "PREAUTH")
        {
            if (cmchisntStatus == "SUBMITTED" || cmchisntStatus == "EMERGENCY")
            {
                trnStatus = "PRE_AUTH_INIT";
            }
            else if (cmchisntStatus == "INFO SUBMITTED"  || cmchisntStatus == "ENHANCE" || cmchisntStatus == "RECONSIDER")
            {
                trnStatus = "PRE_AUTH_UPD";
            }
            else if (cmchisntStatus == "APPROVED" || cmchisntStatus == "APPROVED-CMO")
            {
                trnStatus = "PRE_AUTH_APPR";
            }
            else if (cmchisntStatus == "ENHANCED" || cmchisntStatus == "ENHANCED-CMO")
            {
                trnStatus = "PRE_AUTH_APPR";
            }
            else if (cmchisntStatus == "NEED MORE INFO" || cmchisntStatus == "NEED MORE INFO-CMO")
            {
                trnStatus = "PRE_AUTH_PNDNG";
            }
            else if (cmchisntStatus == "ENHANCE-DENIED" || cmchisntStatus == "ENHANCE-DENIED-CMO")
            {
                trnStatus = "PRE_AUTH_RJCT";
            }
            else if (cmchisntStatus == "DENIED" || cmchisntStatus == "DENIED-CMO")
            {
                trnStatus = "PRE_AUTH_RJCT";
            }
            else if (cmchisntStatus == "CANCEL" || cmchisntStatus == "CANCELLED" || cmchisntStatus == "CANCELLED-CMO" || cmchisntStatus == "CANCELLED-CLAIMS HEAD")
            {
                trnStatus = "PRE_AUTH_CNCL";
            }
            else
            {
                trnStatus = cmchisntStatus;
            }
        }
        if (module == "CLAIMS")
        {
            if (cmchisntStatus == "SUBMITTED")
            {
                trnStatus = "CLAIM_INIT";
            }
            else if (cmchisntStatus == "INFO SUBMITTED" || cmchisntStatus == "RECONSIDER")
            {
                trnStatus = "CLAIM_UPD";
            }
            else if (cmchisntStatus == "APPROVED" || cmchisntStatus == "APPROVED-CMO" || cmchisntStatus == "APPROVED-CLAIMS HEAD")
            {
                trnStatus = "CLAIM_APPR";
            }
            else if (cmchisntStatus == "NEED MORE INFO" || cmchisntStatus == "NEED MORE INFO-CMO" || cmchisntStatus == "NEED MORE INFO-CLAIMS HEAD")
            {
                trnStatus = "CLAIM_PNDNG";
            }
            else if (cmchisntStatus == "DENIED" || cmchisntStatus == "DENIED-CMO" || cmchisntStatus == "DENIED-CLAIMS HEAD")
            {
                trnStatus = "CLAIM_RJCT";
            }       
            else
            {
                trnStatus = cmchisntStatus;
            }
        }
        return trnStatus;
    }

    public string DataTableToJSONWithJavaScriptSerializer_List(DataTable table)
    {
        JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
        List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
        Dictionary<string, object> childRow;
        foreach (DataRow row in table.Rows)
        {
            childRow = new Dictionary<string, object>();
            foreach (DataColumn col in table.Columns)
            {
                childRow.Add(col.ColumnName, row[col]);
            }
            parentRow.Add(childRow);
        }
        return jsSerializer.Serialize(parentRow);
    }

    public string DataTableToJSONWithJavaScriptSerializer(DataTable table)
    {
        JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
        Dictionary<string, object> childRow = new Dictionary<string, object>();
        foreach (DataRow row in table.Rows)
        {
            foreach (DataColumn col in table.Columns)
            {
                if (col.DataType.ToString() == "System.Data.DataTable")
                {
                    DataTable dt = (DataTable)row[col];

                    List<Dictionary<string, object>> subParentRow = new List<Dictionary<string, object>>();
                    Dictionary<string, object> subChildRow;
                    foreach (DataRow subRow in dt.Rows)
                    {
                        subChildRow = new Dictionary<string, object>();
                        foreach (DataColumn subCol in dt.Columns)
                        {
                            subChildRow.Add(subCol.ColumnName, subRow[subCol]);
                        }
                        subParentRow.Add(subChildRow);
                    }
                    childRow.Add(col.ColumnName, subParentRow);
                }
                else
                {
                    childRow.Add(col.ColumnName, row[col]);
                }
            }
        }
        return jsSerializer.Serialize(childRow);
    }

    private string getHeadersWithClientCredentials(string serviceName)
    {
        string accessToken = string.Empty;
        try
        {
            setPmJayURL();

            string strPlainClientCredentials = string.Empty;
            if (serviceName.Equals("TRANSACTION_ADDLN") || serviceName.Equals("HOSPITAL_ADDLN") || serviceName.Equals("HOSPITAL_INFRA") || serviceName.Equals("HOSPITAL_FILE"))
            {
                strPlainClientCredentials = plainClientCredentials_newTran;
            }
            else
            {
                strPlainClientCredentials = plainClientCredentials;
            }

            /*
            //New Service - OAuth2.0 Implementation
            using (HttpClient clientHttp = new HttpClient())
            {
                string authInfoEnc = Convert.ToBase64String(Encoding.Default.GetBytes(strPlainClientCredentials));
                clientHttp.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authInfoEnc);
                clientHttp.DefaultRequestHeaders.Add("ContentType", "application/x-www-form-urlencoded");

                var postMessage = new Dictionary<string, string>();
                postMessage.Add("grant_type", "client_credentials");

                const SslProtocols _Tls12 = (SslProtocols)0x00000C00;
                const System.Net.SecurityProtocolType Tls12 = (System.Net.SecurityProtocolType)_Tls12;
                System.Net.ServicePointManager.SecurityProtocol = Tls12;

                var tokenResponse = clientHttp.PostAsync(AUTH_SERVER_URI, new System.Net.Http.FormUrlEncodedContent(postMessage)).Result;
                if (tokenResponse.IsSuccessStatusCode)
                {
                    var token = tokenResponse.Content.ReadAsStringAsync().Result;

                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    Dictionary<string, object> responseData = serializer.Deserialize<Dictionary<string, object>>(token);

                    if (responseData != null && responseData["access_token"] != null)
                    {
                        accessToken = responseData["access_token"].ToString();
                    }
                }
            }
            */
        }
        catch (HttpException ex)
        {
            throw ex;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

        }
        return accessToken;
    }

    public DataTable getDataTransaction(PmJayTransactionBO objPmJayTranBO)
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("stateLgdCode", typeof(string));
        dt.Columns.Add("stateTrnId", typeof(string));
        dt.Columns.Add("hospitalId", typeof(string));
        dt.Columns.Add("nhpmBeneficiaryId", typeof(string));
        dt.Columns.Add("nhpmBeneficiarySrcId", typeof(string));
        dt.Columns.Add("nhpmSchemeRenewalId", typeof(string));
        dt.Columns.Add("nhpmBeneficiaryFamilyId", typeof(string));
        dt.Columns.Add("nhpmPatientName", typeof(string));
        dt.Columns.Add("nhpmPatientAge", typeof(string));
        dt.Columns.Add("nhpmPatientGender", typeof(string));
        dt.Columns.Add("packageVO", typeof(DataTable));
        dt.Columns.Add("nhpmDiagnosisCode", typeof(string));
        dt.Columns.Add("nhpmDiagnosisName", typeof(string));
        dt.Columns.Add("admissionDate", typeof(string));
        dt.Columns.Add("treatmentDate", typeof(string));
        dt.Columns.Add("dischargeDate", typeof(string));
        dt.Columns.Add("treatingDoctorRegNo", typeof(string));
        dt.Columns.Add("treatingDoctorName", typeof(string));
        dt.Columns.Add("treatingDoctorQualification", typeof(string));
        dt.Columns.Add("trnAmount", typeof(string));
        dt.Columns.Add("trnStatus", typeof(string));
        dt.Columns.Add("trnEventDate", typeof(string));
        dt.Columns.Add("trnDetails", typeof(string));
        dt.Columns.Add("aadharVerifiedYN", typeof(string));
        dt.Columns.Add("enhancementFlag", typeof(string));

        string stateLgdCode = PmJayBAL.stateLgdCode;
        string stateTrnId = objPmJayTranBO.stateTrnId;
        string hospitalId = objPmJayTranBO.hospitalId;
        string nhpmBeneficiaryId = objPmJayTranBO.nhpmBeneficiaryId;
        string nhpmBeneficiarySrcId = objPmJayTranBO.nhpmBeneficiarySrcId;
        string nhpmSchemeRenewalId = nhpmSchemeRenewalId_Year;
        if (objPmJayTranBO.stateTrnId.StartsWith("7"))
            nhpmSchemeRenewalId = "1";
        else if (objPmJayTranBO.stateTrnId.StartsWith("8"))
            nhpmSchemeRenewalId = "2";
        else if (objPmJayTranBO.stateTrnId.StartsWith("9"))
            nhpmSchemeRenewalId = "3";

        string nhpmBeneficiaryFamilyId = objPmJayTranBO.nhpmBeneficiaryFamilyId;
        string nhpmPatientName = objPmJayTranBO.nhpmPatientName;

        int int_age = 0;
        string[] age = Convert.ToString(objPmJayTranBO.nhpmPatientAge).Split(' ');
        if (age.Length == 2)
        {
            string pr_age = age[0].Trim();
            Int32.TryParse(pr_age, out int_age);
        }
        string nhpmPatientAge = int_age.ToString();

        string nhpmPatientGender = objPmJayTranBO.nhpmPatientGender;
        string nhpmDiagnosisCode = objPmJayTranBO.nhpmDiagnosisCode;
        string nhpmDiagnosisName = objPmJayTranBO.nhpmDiagnosisName;

        string admissionDate = objPmJayTranBO.admissionDate;        
        string treatmentDate = objPmJayTranBO.admissionDate;
        string dischargeDate = objPmJayTranBO.dischargeDate;

        string treatingDoctorRegNo = !String.IsNullOrEmpty(objPmJayTranBO.treatingDoctorRegNo) ? objPmJayTranBO.treatingDoctorRegNo : "0";
        string treatingDoctorName = objPmJayTranBO.treatingDoctorName;
        string treatingDoctorQualification = objPmJayTranBO.treatingDoctorQualification;
        string trnAmount = !String.IsNullOrEmpty(objPmJayTranBO.trnAmount) ? objPmJayTranBO.trnAmount : "0";
        string trnStatus = objPmJayTranBO.trnStatus;
        string trnEventDate = objPmJayTranBO.trnEventDate;

        string trnDetails = string.Empty; //objPmJayTranBO.trnDetails;
        string aadharVerifiedYN = "0"; //objPmJayTranBO.aadharVerifiedYN;
        string enhancementFlag = objPmJayTranBO.enhancementFlag;

        DataTable packageVO = new DataTable();
        packageVO = getDataPackageVO(objPmJayTranBO);

        dt.Rows.Add(stateLgdCode, stateTrnId, hospitalId, nhpmBeneficiaryId, nhpmBeneficiarySrcId, nhpmSchemeRenewalId, nhpmBeneficiaryFamilyId, nhpmPatientName, nhpmPatientAge, nhpmPatientGender, packageVO, nhpmDiagnosisCode, nhpmDiagnosisName, admissionDate, treatmentDate, dischargeDate, treatingDoctorRegNo, treatingDoctorName, treatingDoctorQualification, trnAmount, trnStatus, trnEventDate, trnDetails, aadharVerifiedYN, enhancementFlag);

        return dt;
    }

    public DataTable getDataPackageVO(PmJayTransactionBO objPmJayTranBO)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("packageId", typeof(string));
        dt.Columns.Add("packageName", typeof(string));
        dt.Columns.Add("packageAmount", typeof(string));
        dt.Columns.Add("approvedAmount", typeof(string));
     
        if (objPmJayTranBO.PACKAGE_PRO.Length > 3)
        {
            string[] package = Convert.ToString(objPmJayTranBO.PACKAGE_PRO).Split(':');
            string packageCode = package.Length >= 2 ? package[0].Trim() : objPmJayTranBO.PACKAGE_PRO;
            string pmjayPackageCode = getPmJayPackageCode(objPmJayTranBO.tpaCode, packageCode);
            dt.Rows.Add(pmjayPackageCode, objPmJayTranBO.PACKAGE_PRO, objPmJayTranBO.PACKAGE_RATE, objPmJayTranBO.PACKAGE_RATE);
        }

        if (objPmJayTranBO.PACKAGE_PROC2.Length > 3)
        {
            string[] package = Convert.ToString(objPmJayTranBO.PACKAGE_PROC2).Split(':');
            string packageCode = package.Length >= 2 ? package[0].Trim() : objPmJayTranBO.PACKAGE_PROC2;
            string pmjayPackageCode = getPmJayPackageCode(objPmJayTranBO.tpaCode, packageCode);
            dt.Rows.Add(pmjayPackageCode, objPmJayTranBO.PACKAGE_PROC2, objPmJayTranBO.PACKAGE_RATE2, objPmJayTranBO.PACKAGE_RATE2);
        }

        if (objPmJayTranBO.PACKAGE_PROC3.Length > 3)
        {
            string[] package = Convert.ToString(objPmJayTranBO.PACKAGE_PROC3).Split(':');
            string packageCode = package.Length >= 2 ? package[0].Trim() : objPmJayTranBO.PACKAGE_PROC3;
            string pmjayPackageCode = getPmJayPackageCode(objPmJayTranBO.tpaCode, packageCode);
            dt.Rows.Add(pmjayPackageCode, objPmJayTranBO.PACKAGE_PROC3, objPmJayTranBO.PACKAGE_RATE3, objPmJayTranBO.PACKAGE_RATE3);
        }

        if (objPmJayTranBO.PACKAGE_PROC4.Length > 3)
        {
            string[] package = Convert.ToString(objPmJayTranBO.PACKAGE_PROC4).Split(':');
            string packageCode = package.Length >= 2 ? package[0].Trim() : objPmJayTranBO.PACKAGE_PROC4;
            string pmjayPackageCode = getPmJayPackageCode(objPmJayTranBO.tpaCode, packageCode);
            dt.Rows.Add(pmjayPackageCode, objPmJayTranBO.PACKAGE_PROC4, objPmJayTranBO.PACKAGE_RATE4, objPmJayTranBO.PACKAGE_RATE4);
        }

        if (objPmJayTranBO.PACKAGE_PROC5.Length > 3)
        {
            string[] package = Convert.ToString(objPmJayTranBO.PACKAGE_PROC5).Split(':');
            string packageCode = package.Length >= 2 ? package[0].Trim() : objPmJayTranBO.PACKAGE_PROC5;
            string pmjayPackageCode = getPmJayPackageCode(objPmJayTranBO.tpaCode, packageCode);
            dt.Rows.Add(pmjayPackageCode, objPmJayTranBO.PACKAGE_PROC5, objPmJayTranBO.PACKAGE_RATE5, objPmJayTranBO.PACKAGE_RATE5);
        }

        if (objPmJayTranBO.PACKAGE_PROC6.Length > 3)
        {
            string[] package = Convert.ToString(objPmJayTranBO.PACKAGE_PROC6).Split(':');
            string packageCode = package.Length >= 2 ? package[0].Trim() : objPmJayTranBO.PACKAGE_PROC6;
            string pmjayPackageCode = getPmJayPackageCode(objPmJayTranBO.tpaCode, packageCode);
            dt.Rows.Add(pmjayPackageCode, objPmJayTranBO.PACKAGE_PROC6, objPmJayTranBO.PACKAGE_RATE6, objPmJayTranBO.PACKAGE_RATE6);
        }
        if (objPmJayTranBO.PACKAGE_PROC7.Length > 3)
        {
            string[] package = Convert.ToString(objPmJayTranBO.PACKAGE_PROC7).Split(':');
            string packageCode = package.Length >= 2 ? package[0].Trim() : objPmJayTranBO.PACKAGE_PROC7;
            string pmjayPackageCode = getPmJayPackageCode(objPmJayTranBO.tpaCode, packageCode);
            dt.Rows.Add(pmjayPackageCode, objPmJayTranBO.PACKAGE_PROC7, objPmJayTranBO.PACKAGE_RATE7, objPmJayTranBO.PACKAGE_RATE7);
        }
        if (objPmJayTranBO.PACKAGE_PROC8.Length > 3)
        {
            string[] package = Convert.ToString(objPmJayTranBO.PACKAGE_PROC8).Split(':');
            string packageCode = package.Length >= 2 ? package[0].Trim() : objPmJayTranBO.PACKAGE_PROC8;
            string pmjayPackageCode = getPmJayPackageCode(objPmJayTranBO.tpaCode, packageCode);
            dt.Rows.Add(pmjayPackageCode, objPmJayTranBO.PACKAGE_PROC8, objPmJayTranBO.PACKAGE_RATE8, objPmJayTranBO.PACKAGE_RATE8);
        }
        if (objPmJayTranBO.PACKAGE_PROC9.Length > 3)
        {
            string[] package = Convert.ToString(objPmJayTranBO.PACKAGE_PROC9).Split(':');
            string packageCode = package.Length >= 2 ? package[0].Trim() : objPmJayTranBO.PACKAGE_PROC9;
            string pmjayPackageCode = getPmJayPackageCode(objPmJayTranBO.tpaCode, packageCode);
            dt.Rows.Add(pmjayPackageCode, objPmJayTranBO.PACKAGE_PROC9, objPmJayTranBO.PACKAGE_RATE9, objPmJayTranBO.PACKAGE_RATE9);
        }
        if (objPmJayTranBO.PACKAGE_PROC10.Length > 3)
        {
            string[] package = Convert.ToString(objPmJayTranBO.PACKAGE_PROC10).Split(':');
            string packageCode = package.Length >= 2 ? package[0].Trim() : objPmJayTranBO.PACKAGE_PROC10;
            string pmjayPackageCode = getPmJayPackageCode(objPmJayTranBO.tpaCode, packageCode);
            dt.Rows.Add(pmjayPackageCode, objPmJayTranBO.PACKAGE_PROC10, objPmJayTranBO.PACKAGE_RATE10, objPmJayTranBO.PACKAGE_RATE10);
        }


        return dt;
    }

    public string getTransactionJson(PmJayTransactionBO objPmJayTranBO)
    {
        DataTable dt = new DataTable();
        dt = getDataTransaction(objPmJayTranBO);
        string jsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);
        return jsonPackage;
    }

    public void testTransactionService(string module, PmJayTransactionBO objPmJayTranBO, string sequenceNo)
    {
        string response = string.Empty;
        string responseCode = string.Empty;
        string jsonPackage = string.Empty;
        try
        {
            if (String.IsNullOrEmpty(sequenceNo))
            {
                jsonPackage = getTransactionJson(objPmJayTranBO);
                sequenceNo = InsertPmjayService("TRANSACTION", objPmJayTranBO.tpaCode, objPmJayTranBO.stateTrnId, objPmJayTranBO.cmchistnStatus, module, jsonPackage, REST_SERVICE_ENABLE, objPmJayTranBO.userId, objPmJayTranBO.RESET_REFNO, objPmJayTranBO.HISTORYID, objPmJayTranBO.trnEventDate, objPmJayTranBO.trnAmount);
            }

            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                string tokenInfo = getHeadersWithClientCredentials("TRANSACTION");
                if (!String.IsNullOrEmpty(tokenInfo))
                {
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    ASCIIEncoding encoding = new ASCIIEncoding();

                    byte[] dataPackage = encoding.GetBytes(jsonPackage);

                    HttpWebRequest requestPackage = (HttpWebRequest)HttpWebRequest.Create(REST_SERVICE_TRN_DATA_URI + QPM_ACCESS_TOKEN + tokenInfo);
                    requestPackage.Method = "POST";
                    requestPackage.ContentType = "application/json";
                    requestPackage.MediaType = "application/json";
                    requestPackage.Accept = "application/json";

                    requestPackage.ContentLength = dataPackage.Length;
                    Stream stream = requestPackage.GetRequestStream();
                    stream.Write(dataPackage, 0, dataPackage.Length);
                    stream.Close();

                    HttpWebResponse responsePackage = ((HttpWebResponse)(requestPackage.GetResponse()));

                    string responseDataPackage = new StreamReader(responsePackage.GetResponseStream()).ReadToEnd();
                    responsePackage.Close();

                    Dictionary<string, object> responseDataPackage_json = serializer.Deserialize<Dictionary<string, object>>(responseDataPackage);
                    if (responseDataPackage_json != null)
                    {
                        response = responseDataPackage_json["message"].ToString();
                        responseCode = responseDataPackage_json["statusCode"].ToString();                        
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            responseCode = "-100";
            response = ex.Message.ToString();
        }
        catch (Exception ex)
        {
            responseCode = "-101";
            response = ex.Message.ToString();
        }
        finally
        {
            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                UpdatePmjayService(sequenceNo.ToString(), response, responseCode);
            }
        }
    }

    public string InsertPmjayService(string serviceName, string entitycode, string refno, string status, string module, string json,  string enable, string userid, string resetRefno, string historyID, string trnEventDate, string tranAmount)
    {
        objPmJayDAL = new PmJayDAL();
        string result = string.Empty;
        try
        {
            result = objPmJayDAL.InsertPmjayService(serviceName, entitycode, refno, status, module,  json, enable, userid, resetRefno, historyID, trnEventDate, tranAmount);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }

        return result;
    }

    public void UpdatePmjayService(string sequenceNo, string response, string responseCode)
    {
        objPmJayDAL = new PmJayDAL();
        try
        {
           objPmJayDAL.UpdatePmjayService(sequenceNo, response, responseCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
    }

    public DataTable getPmjayMappedPackages(string entitycode)
    {
        objPmJayDAL = new PmJayDAL();
        DataTable dt = null;
        try
        {
            dt = objPmJayDAL.getPmjayMappedPackages(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dt;
    }

    public string getPmJayPackageCode(string entitycode, string packageCode)
    {
        string pmjayCode = packageCode;

        string Cachekey = entitycode + "_PmjayMappedPackages";
        if (HttpRuntime.Cache[Cachekey] == null)
        {
            DataTable dtP = getPmjayMappedPackages(entitycode);
            HttpRuntime.Cache.Insert(Cachekey, dtP, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
       
        DataTable dtPack = (DataTable)HttpRuntime.Cache[Cachekey];
        if (dtPack.Rows.Count > 0)
        {
            DataView dv = new DataView(dtPack);
            dv.RowFilter = " CMCHISTNCODE = '" + packageCode + "'";
            if (dv.Count > 0)
            {
                DataTable dtPmjay = dv.ToTable();
                pmjayCode = dtPmjay.Rows.Count > 0 ? dtPmjay.Rows[0]["PMJAYCODE"].ToString() : packageCode;
            }
        }

        return pmjayCode;
    }

    private void setPmJayURL()
    {
        if (REST_SERVICE_LIVEURL.Equals("Y"))
        {
            REST_SERVICE_MNP_DATA_URI = REST_SERVICE_MNP_DATA_URI_LIVE;
            REST_SERVICE_TRN_DATA_URI = REST_SERVICE_TRN_DATA_URI_LIVE;            
            REST_SERVICE_WALLET_DATA_URI = REST_SERVICE_WALLET_DATA_URI_LIVE;
            REST_SERVICE_PKG_DATA_URI = REST_SERVICE_PKG_DATA_URI_LIVE;
            REST_SERVICE_FACILITY_LIST_URI = REST_SERVICE_FACILITY_LIST_URI_LIVE;
            AUTH_SERVER_URI = AUTH_SERVER_URI_LIVE;
            QPM_USERNAME = QPM_USERNAME_LIVE;
            QPM_PASSWORD = QPM_PASSWORD_LIVE;
            QPM_PASSWORD_GRANT = QPM_PASSWORD_GRANT_LIVE;
            QPM_ACCESS_TOKEN = QPM_ACCESS_TOKEN_LIVE;
            plainClientCredentials = QPM_USERNAME_LIVE + ":" + QPM_PASSWORD_LIVE;
            plainClientCredentials_newTran = QPM_USERNAME_LIVE_NewTran + ":" + QPM_PASSWORD_LIVE_NewTran;
            REST_SERVICE_TRN_DATA_URI_NewTran = REST_SERVICE_TRN_DATA_URI_LIVE_NewTran;
            REST_SERVICE_FACILITY_LIST_ADDLN_URI = REST_SERVICE_FACILITY_LIST_URI_LIVE_ADDLN;
            REST_SERVICE_HOSPITAL_ATTACHMENT_URI = REST_SERVICE_HOSPITAL_ATTACHMENT_URI_LIVE;
            REST_SERVICE_HOSPITAL_INFRA_DATA_URI = REST_SERVICE_HOSPITAL_INFRA_DATA_URI_LIVE;
        }
        else
        {
            REST_SERVICE_MNP_DATA_URI = REST_SERVICE_MNP_DATA_URI_TEST;
            REST_SERVICE_TRN_DATA_URI = REST_SERVICE_TRN_DATA_URI_TEST;
            REST_SERVICE_WALLET_DATA_URI = REST_SERVICE_WALLET_DATA_URI_TEST;
            REST_SERVICE_PKG_DATA_URI = REST_SERVICE_PKG_DATA_URI_TEST;
            REST_SERVICE_FACILITY_LIST_URI = REST_SERVICE_FACILITY_LIST_URI_TEST;
            AUTH_SERVER_URI = AUTH_SERVER_URI_TEST;
            QPM_USERNAME = QPM_USERNAME_TEST;
            QPM_PASSWORD = QPM_PASSWORD_TEST;
            QPM_PASSWORD_GRANT = QPM_PASSWORD_GRANT_TEST;
            QPM_ACCESS_TOKEN = QPM_ACCESS_TOKEN_TEST;
            plainClientCredentials = QPM_USERNAME_TEST_NewTran + ":" + QPM_PASSWORD_TEST_NewTran;
            plainClientCredentials_newTran = QPM_USERNAME_TEST_NewTran + ":" + QPM_PASSWORD_TEST_NewTran;
            REST_SERVICE_TRN_DATA_URI_NewTran = REST_SERVICE_TRN_DATA_URI_TEST_NewTran;
            REST_SERVICE_FACILITY_LIST_ADDLN_URI = REST_SERVICE_FACILITY_LIST_URI_TEST_ADDLN;
            REST_SERVICE_HOSPITAL_ATTACHMENT_URI = REST_SERVICE_HOSPITAL_ATTACHMENT_URI_TEST;
            REST_SERVICE_HOSPITAL_INFRA_DATA_URI = REST_SERVICE_HOSPITAL_INFRA_DATA_URI_TEST;
        }
    }


    public string getHospitalJson(PmJayHospitalBO objPmJayHospBO)
    {
        DataTable dt = new DataTable();
        dt = getDataHospital(objPmJayHospBO);
        string jsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);
        return jsonPackage;
    }

    public DataTable getDataHospital(PmJayHospitalBO objPmJayHospBO)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("stateLgdCode", typeof(string));
        dt.Columns.Add("districtLgdCode", typeof(string));
        dt.Columns.Add("hospCode", typeof(string));
        dt.Columns.Add("hospName", typeof(string));
        dt.Columns.Add("hospStatus", typeof(string));
        dt.Columns.Add("hospEmpnlDate", typeof(string));
        dt.Columns.Add("hospStatusUpdtDate", typeof(string));
        dt.Columns.Add("hospType", typeof(string));
        dt.Columns.Add("rohiniNinId", typeof(string));
        dt.Columns.Add("hospAddressLine1", typeof(string));
        dt.Columns.Add("hospBlockUlbCode", typeof(string));
        dt.Columns.Add("hospVillageCode", typeof(string));
        dt.Columns.Add("pincode", typeof(string));
        dt.Columns.Add("hospSpecialityType", typeof(string));
        dt.Columns.Add("hospEstablishmentYear", typeof(string));
        dt.Columns.Add("hospSubType", typeof(string));
        dt.Columns.Add("pancardNo", typeof(string));
        dt.Columns.Add("pancardHolderName", typeof(string));
        dt.Columns.Add("hospLegalEntityName", typeof(string));
        dt.Columns.Add("hospLegalEntityRegNo", typeof(string));
        dt.Columns.Add("hospLegalEntityRegDate", typeof(string));
        dt.Columns.Add("hospOwnershipType", typeof(string));
        dt.Columns.Add("hospHeadName", typeof(string));
        dt.Columns.Add("hospHeadIdProofNo", typeof(string));
        dt.Columns.Add("hospHeadContactNo", typeof(string));
        dt.Columns.Add("hospHeadEmail", typeof(string));
        dt.Columns.Add("hospSpocName", typeof(string));
        dt.Columns.Add("hospSpocIdProofNo", typeof(string));
        dt.Columns.Add("hospSpocContactNo", typeof(string));
        dt.Columns.Add("hospSpocEmail", typeof(string));
        dt.Columns.Add("nabhAccrediationNo", typeof(string));
        dt.Columns.Add("nabhAccrediationValidUpto", typeof(string));
        dt.Columns.Add("rsbyRegNo", typeof(string));
        dt.Columns.Add("esicRegNo", typeof(string));
        dt.Columns.Add("cghsRegNo", typeof(string));
        dt.Columns.Add("totalBedStrength", typeof(string));
        dt.Columns.Add("inPatientBeds", typeof(string));
        dt.Columns.Add("generalWardBeds", typeof(string));

        string stateLgdCode = PmJayBAL.stateLgdCode;
        string districtLgdCode = objPmJayHospBO.districtLgdCode;
        string hospCode = objPmJayHospBO.hospCode;
        string hospName = objPmJayHospBO.hospName;
        string hospStatus = objPmJayHospBO.hospStatus;
        string hospEmpnlDate = objPmJayHospBO.hospEmpnlDate;
        string hospStatusUpdtDate = objPmJayHospBO.hospStatusUpdtDate;
        string hospType = objPmJayHospBO.hospType;
        string rohiniNinId = objPmJayHospBO.rohiniNinId;
        string hospAddressLine1 = objPmJayHospBO.hospAddressLine1;
        string hospBlockUlbCode = objPmJayHospBO.hospBlockUlbCode;
        string hospVillageCode = objPmJayHospBO.hospVillageCode;
        string pincode = objPmJayHospBO.pincode;
        string hospSpecialityType = objPmJayHospBO.hospSpecialityType;
        string hospEstablishmentYear = objPmJayHospBO.hospEstablishmentYear;
        string hospSubType = objPmJayHospBO.hospSubType;
        string pancardNo = objPmJayHospBO.pancardNo;
        string pancardHolderName = objPmJayHospBO.pancardHolderName;
        string hospLegalEntityName = objPmJayHospBO.hospLegalEntityName;
        string hospLegalEntityRegNo = objPmJayHospBO.hospLegalEntityRegNo;
        string hospLegalEntityRegDate = objPmJayHospBO.hospLegalEntityRegDate;
        string hospOwnershipType = objPmJayHospBO.hospOwnershipType;
        string hospHeadName = objPmJayHospBO.hospHeadName;
        string hospHeadIdProofNo = objPmJayHospBO.hospHeadIdProofNo;
        string hospHeadContactNo = objPmJayHospBO.hospHeadContactNo;
        string hospHeadEmail = objPmJayHospBO.hospHeadEmail;
        string hospSpocName = objPmJayHospBO.hospSpocName;
        string hospSpocIdProofNo = objPmJayHospBO.hospSpocIdProofNo;
        string hospSpocContactNo = objPmJayHospBO.hospSpocContactNo;
        string hospSpocEmail = objPmJayHospBO.hospSpocEmail;
        string nabhAccrediationNo = objPmJayHospBO.nabhAccrediationNo;
        string nabhAccrediationValidUpto = objPmJayHospBO.nabhAccrediationValidUpto;
        string rsbyRegNo = objPmJayHospBO.rsbyRegNo;
        string esicRegNo = objPmJayHospBO.esicRegNo;
        string cghsRegNo = objPmJayHospBO.cghsRegNo;
        string totalBedStrength = objPmJayHospBO.totalBedStrength;
        string inPatientBeds = objPmJayHospBO.inPatientBeds;
        string generalWardBeds = objPmJayHospBO.generalWardBeds;

        dt.Rows.Add(stateLgdCode, districtLgdCode, hospCode, hospName, hospStatus, hospEmpnlDate, hospStatusUpdtDate, hospType, rohiniNinId, hospAddressLine1, hospBlockUlbCode, hospVillageCode, pincode, hospSpecialityType, hospEstablishmentYear, hospSubType, pancardNo, pancardHolderName, hospLegalEntityName, hospLegalEntityRegNo, hospLegalEntityRegDate, hospOwnershipType, hospHeadName, hospHeadIdProofNo, hospHeadContactNo, hospHeadEmail, hospSpocName, hospSpocIdProofNo, hospSpocContactNo, hospSpocEmail, nabhAccrediationNo, nabhAccrediationValidUpto, rsbyRegNo, esicRegNo, cghsRegNo, totalBedStrength, inPatientBeds, generalWardBeds);
        
        return dt;
    }


    public void testHospitalService(string module, PmJayHospitalBO objPmJayHospBO)
    {
        string response = string.Empty;
        string responseCode = string.Empty;
        string jsonPackage = string.Empty;
        string sequenceNo = string.Empty;
        try
        {
                jsonPackage = getHospitalJson(objPmJayHospBO);
                sequenceNo = InsertPmjayService("HOSPITAL", objPmJayHospBO.tpaCode, objPmJayHospBO.hospCode, objPmJayHospBO.hospStatus, module, jsonPackage, REST_SERVICE_ENABLE, objPmJayHospBO.userId, string.Empty, string.Empty, string.Empty,string.Empty);

            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                string tokenInfo = getHeadersWithClientCredentials("HOSPITAL");
                if (!String.IsNullOrEmpty(tokenInfo))
                {
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    ASCIIEncoding encoding = new ASCIIEncoding();

                    byte[] dataPackage = encoding.GetBytes(jsonPackage);

                    HttpWebRequest requestPackage = (HttpWebRequest)HttpWebRequest.Create(REST_SERVICE_FACILITY_LIST_URI + QPM_ACCESS_TOKEN + tokenInfo);
                    requestPackage.Method = "POST";
                    requestPackage.ContentType = "application/json";
                    requestPackage.MediaType = "application/json";
                    requestPackage.Accept = "application/json";

                    requestPackage.ContentLength = dataPackage.Length;
                    Stream stream = requestPackage.GetRequestStream();
                    stream.Write(dataPackage, 0, dataPackage.Length);
                    stream.Close();

                    HttpWebResponse responsePackage = ((HttpWebResponse)(requestPackage.GetResponse()));

                    string responseDataPackage = new StreamReader(responsePackage.GetResponseStream()).ReadToEnd();
                    responsePackage.Close();

                    Dictionary<string, object> responseDataPackage_json = serializer.Deserialize<Dictionary<string, object>>(responseDataPackage);
                    if (responseDataPackage_json != null)
                    {
                        response = responseDataPackage_json["message"].ToString();
                        responseCode = responseDataPackage_json["statusCode"].ToString();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            responseCode = "-100";
            response = ex.Message.ToString();
        }
        catch (Exception ex)
        {
            responseCode = "-101";
            response = ex.Message.ToString();
        }
        finally
        {
            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                UpdatePmjayService(sequenceNo.ToString(), response, responseCode);
            }
        }
    }

    public DataTable getPaidCases(string module)
    {
        DataTable dtTable = null;
        objPmJayDAL = new PmJayDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objPmJayDAL.getPaidCases(module, PREAUTH_FIRSTSUBMIT_DATE.ToString("dd/MM/yyyy"));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dtTable;
    }

    public DataTable getPaidDcCases()
    {
        DataTable dtTable = null;
        objPmJayDAL = new PmJayDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objPmJayDAL.getPaidDcCases(PREAUTH_FIRSTSUBMIT_DATE.ToString("dd/MM/yyyy"));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dtTable;
    }

    public DataTable getPreauthCasesNotinPmjay(string module)
    {
        DataTable dtTable = null;
        objPmJayDAL = new PmJayDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objPmJayDAL.getPreauthCasesNotinPmjay(module,PREAUTH_FIRSTSUBMIT_DATE.ToString("dd/MM/yyyy"));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dtTable;
    }

    public DataTable getClaimCasesNotinPmjay(string module)
    {
        DataTable dtTable = null;
        objPmJayDAL = new PmJayDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objPmJayDAL.getClaimCasesNotinPmjay(module, PREAUTH_FIRSTSUBMIT_DATE.ToString("dd/MM/yyyy"));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dtTable;
    }


    public DataTable getPreauthTotalAppAmount(string module, string refno, string historyid)
    {
        DataTable dtTable = null;
        objPmJayDAL = new PmJayDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objPmJayDAL.getPreauthTotalAppAmount(module, refno, historyid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dtTable;
    }

    public string getTransactionNewJson(PmJayTransactionNewBO objPmJayTranNewBO)
    {
        DataTable dt = new DataTable();
        dt = getDataTransactionNew(objPmJayTranNewBO);
        string jsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);
        return jsonPackage;
    }

    public DataTable getHospgrupcode(string hospgrpcode)
    {
        DataTable dt = null;
        objPmJayDAL = new PmJayDAL();
        try
        {
            dt = new DataTable();
            dt = objPmJayDAL.getHospgrupcode(hospgrpcode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dt;
    }


    public DataTable getDataTransactionNew(PmJayTransactionNewBO objPmJayTranBO)
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("stateTrnId", typeof(string));
        dt.Columns.Add("patientName", typeof(string));
        dt.Columns.Add("patientGender", typeof(string));
        dt.Columns.Add("patientAge", typeof(string));
        dt.Columns.Add("patientBirthYear", typeof(string));
        dt.Columns.Add("patientContact", typeof(string));
        dt.Columns.Add("stateLgdCode", typeof(string));
        dt.Columns.Add("districtLgdCode", typeof(string));
        dt.Columns.Add("patientAddress", typeof(string));
        dt.Columns.Add("patientBlock", typeof(string));
        dt.Columns.Add("patientVillage", typeof(string));
        dt.Columns.Add("patientBlockorULB", typeof(string));
        dt.Columns.Add("patientCityortown", typeof(string));
        dt.Columns.Add("memberType", typeof(string));
        dt.Columns.Add("pincode", typeof(string));
        dt.Columns.Add("dateOfRegistration", typeof(string));
        dt.Columns.Add("admissionDate", typeof(string));
        dt.Columns.Add("treatmentOrSurgeryDate", typeof(string));
        dt.Columns.Add("surgeryStartTime", typeof(string));
        dt.Columns.Add("surgeryEndTime", typeof(string));
        dt.Columns.Add("deathDate", typeof(string));
        dt.Columns.Add("billAmount", typeof(string));
        dt.Columns.Add("billDate", typeof(string));
        dt.Columns.Add("totalClaimAmount", typeof(string));
        dt.Columns.Add("insuranceApprovedAmount", typeof(string));
        dt.Columns.Add("trustApprovedAmount", typeof(string));
        dt.Columns.Add("penaltyAmount", typeof(string));
        dt.Columns.Add("specialCase", typeof(string));
        dt.Columns.Add("diagnosisSupportedEvidence", typeof(string));
        dt.Columns.Add("casemanagementAtStandardtreatmentprotocols", typeof(string));
        dt.Columns.Add("evidenceOfTherapy", typeof(string));
        dt.Columns.Add("mandatoryReportsAttached", typeof(string));
        dt.Columns.Add("doctorType", typeof(string));
        dt.Columns.Add("docRegnNo", typeof(string));
        dt.Columns.Add("docQualification", typeof(string));
        dt.Columns.Add("docContact", typeof(string));
        dt.Columns.Add("anesthetistName", typeof(string));
        dt.Columns.Add("anesthetistRegNo", typeof(string));
        dt.Columns.Add("anesthetistContact", typeof(string));
        dt.Columns.Add("anesthesiaType", typeof(string));
        dt.Columns.Add("paramedicName", typeof(string));
        dt.Columns.Add("nurseName", typeof(string));
        dt.Columns.Add("expectedHospStay", typeof(string));
        dt.Columns.Add("incisionType", typeof(string));
        dt.Columns.Add("opPhotosWebExTaken", typeof(string));
        dt.Columns.Add("videoRecordingDone", typeof(string));
        dt.Columns.Add("swabInstrumentsCount", typeof(string));
        dt.Columns.Add("suturesLigatures", typeof(string));
        dt.Columns.Add("specimenRemoved", typeof(string));
        dt.Columns.Add("drainageCount", typeof(string));
        dt.Columns.Add("bloodLoss", typeof(string));
        dt.Columns.Add("postOperativeInstructions", typeof(string));
        dt.Columns.Add("patientCondition", typeof(string));
        dt.Columns.Add("complicationsRemarks", typeof(string));
        dt.Columns.Add("treatmentGiven", typeof(string));
        dt.Columns.Add("operativeFindings", typeof(string));
        dt.Columns.Add("postOperativePeriod", typeof(string));
        dt.Columns.Add("postSurgeryTherapySpecialInvestigationsGiven", typeof(string));
        dt.Columns.Add("dischargeStatus", typeof(string));
        dt.Columns.Add("dischargeReview", typeof(string));
        dt.Columns.Add("dischargeAdvice", typeof(string));
        dt.Columns.Add("causeOfDeath", typeof(string));
        dt.Columns.Add("admissionType", typeof(string));
        dt.Columns.Add("proposedSurgeryOrTreatmentDate", typeof(string));
        dt.Columns.Add("remarks", typeof(string));
        dt.Columns.Add("procedureConsent", typeof(string));
        dt.Columns.Add("patientDiagnosedBy", typeof(string));
        dt.Columns.Add("doctorName", typeof(string));
        dt.Columns.Add("medcoLegalCase", typeof(string));
        dt.Columns.Add("clinicalNotes", typeof(DataTable));

        string stateTrnId = objPmJayTranBO.stateTrnId;       
        string patientName = objPmJayTranBO.patientName;
        string patientGender = objPmJayTranBO.patientGender;
        int int_age = 0;
        string[] age = Convert.ToString(objPmJayTranBO.patientAge).Split(' ');
        if (age.Length == 2)
        {
            string pr_age = age[0].Trim();
            Int32.TryParse(pr_age, out int_age);
        }
        string patientAge = int_age.ToString();


        string patientBirthYear = objPmJayTranBO.patientBirthYear;
        string patientContact = objPmJayTranBO.patientContact;
        string stateLgdCode = PmJayBAL.stateLgdCode;
        string districtLgdCode = objPmJayTranBO.districtLgdCode;
        string patientAddress = objPmJayTranBO.patientAddress;
        string patientBlock = objPmJayTranBO.patientBlock;
        string patientVillage = objPmJayTranBO.patientVillage;
        string patientBlockorULB = objPmJayTranBO.patientBlockorULB;
        string patientCityortown = objPmJayTranBO.patientCityortown;
        string memberType = objPmJayTranBO.memberType;
        string pincode = objPmJayTranBO.pincode;
        string dateOfRegistration = objPmJayTranBO.dateOfRegistration;
        string admissionDate = objPmJayTranBO.admissionDate;
        string treatmentOrSurgeryDate = objPmJayTranBO.treatmentOrSurgeryDate;
        string surgeryStartTime = objPmJayTranBO.surgeryStartTime;
        string surgeryEndTime = objPmJayTranBO.surgeryEndTime;
        string deathDate = objPmJayTranBO.deathDate;
        string billAmount = objPmJayTranBO.billAmount;
        string billDate = objPmJayTranBO.billDate;
        string totalClaimAmount = objPmJayTranBO.totalClaimAmount;
        string insuranceApprovedAmount = objPmJayTranBO.insuranceApprovedAmount;
        string trustApprovedAmount = objPmJayTranBO.trustApprovedAmount;
        string penaltyAmount = objPmJayTranBO.penaltyAmount;
        string specialCase = objPmJayTranBO.specialCase;
        string diagnosisSupportedEvidence = objPmJayTranBO.diagnosisSupportedEvidence;
        string casemanagementAtStandardtreatmentprotocols = objPmJayTranBO.casemanagementAtStandardtreatmentprotocols;
        string evidenceOfTherapy = objPmJayTranBO.evidenceOfTherapy;
        string mandatoryReportsAttached = objPmJayTranBO.mandatoryReportsAttached;
        string doctorType = objPmJayTranBO.doctorType;
        string docRegnNo = objPmJayTranBO.docRegnNo;
        string docQualification = objPmJayTranBO.docQualification;
        string docContact = objPmJayTranBO.docContact;
        string anesthetistName = objPmJayTranBO.anesthetistName;
        string anesthetistRegNo = objPmJayTranBO.anesthetistRegNo;
        string anesthetistContact = objPmJayTranBO.anesthetistContact;
        string anesthesiaType = objPmJayTranBO.anesthesiaType;
        string paramedicName = objPmJayTranBO.paramedicName;
        string nurseName = objPmJayTranBO.nurseName;
        string expectedHospStay = objPmJayTranBO.expectedHospStay;
        string incisionType = objPmJayTranBO.incisionType;
        string opPhotosWebExTaken = objPmJayTranBO.opPhotosWebExTaken;
        string videoRecordingDone = objPmJayTranBO.videoRecordingDone;
        string swabInstrumentsCount = objPmJayTranBO.swabInstrumentsCount;
        string suturesLigatures = objPmJayTranBO.suturesLigatures;
        string specimenRemoved = objPmJayTranBO.specimenRemoved;
        string drainageCount = objPmJayTranBO.drainageCount;
        string bloodLoss = objPmJayTranBO.bloodLoss;
        string postOperativeInstructions = objPmJayTranBO.postOperativeInstructions;
        string patientCondition = objPmJayTranBO.patientCondition;
        string complicationsRemarks = objPmJayTranBO.complicationsRemarks;
        string treatmentGiven = objPmJayTranBO.treatmentGiven;
        string operativeFindings = objPmJayTranBO.operativeFindings;
        string postOperativePeriod = objPmJayTranBO.postOperativePeriod;
        string postSurgeryTherapySpecialInvestigationsGiven = objPmJayTranBO.postSurgeryTherapySpecialInvestigationsGiven;
        string dischargeStatus = objPmJayTranBO.dischargeStatus;
        string dischargeReview = objPmJayTranBO.dischargeReview;
        string dischargeAdvice = objPmJayTranBO.dischargeAdvice;
        string causeOfDeath = objPmJayTranBO.causeOfDeath;
        string admissionType = objPmJayTranBO.admissionType;
        string proposedSurgeryOrTreatmentDate = objPmJayTranBO.proposedSurgeryOrTreatmentDate;
        string remarks = objPmJayTranBO.remarks;
        string procedureConsent = objPmJayTranBO.procedureConsent;
        string patientDiagnosedBy = objPmJayTranBO.patientDiagnosedBy;
        string doctorName = objPmJayTranBO.doctorName;
        string medcoLegalCase = objPmJayTranBO.medcoLegalCase;

        DataTable clinicalNotes = new DataTable();
        clinicalNotes = getDataClinicalNotes(objPmJayTranBO.clinicalNotes);

        dt.Rows.Add(stateTrnId, patientName, patientGender, patientAge, patientBirthYear, patientContact, stateLgdCode, districtLgdCode, patientAddress, patientBlock, patientVillage, patientBlockorULB, patientCityortown, memberType, pincode, dateOfRegistration, admissionDate, treatmentOrSurgeryDate, surgeryStartTime, surgeryEndTime, deathDate, billAmount, billDate, totalClaimAmount, insuranceApprovedAmount, trustApprovedAmount, penaltyAmount, specialCase, diagnosisSupportedEvidence, casemanagementAtStandardtreatmentprotocols, evidenceOfTherapy, mandatoryReportsAttached, doctorType, docRegnNo, docQualification, docContact, anesthetistName, anesthetistRegNo, anesthetistContact, anesthesiaType, paramedicName, nurseName, expectedHospStay, incisionType, opPhotosWebExTaken, videoRecordingDone, swabInstrumentsCount, suturesLigatures, specimenRemoved, drainageCount, bloodLoss, postOperativeInstructions, patientCondition, complicationsRemarks, treatmentGiven, operativeFindings, postOperativePeriod, postSurgeryTherapySpecialInvestigationsGiven, dischargeStatus, dischargeReview, dischargeAdvice, causeOfDeath, admissionType, proposedSurgeryOrTreatmentDate, remarks, procedureConsent, patientDiagnosedBy, doctorName, medcoLegalCase, clinicalNotes);

        return dt;
    }

    public DataTable getDataClinicalNotes(PmJayTransactionNewClinicalNotesBO[] objPmJayTranBO)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("clinicalDate", typeof(string));
        dt.Columns.Add("height", typeof(string));
        dt.Columns.Add("weight", typeof(string));
        dt.Columns.Add("bmi", typeof(string));
        dt.Columns.Add("pallor", typeof(string));
        dt.Columns.Add("cyanosis", typeof(string));
        dt.Columns.Add("clubbingOfFingersAndToes", typeof(string));
        dt.Columns.Add("lymphadenopathy", typeof(string));
        dt.Columns.Add("oedemaInFeet", typeof(string));
        dt.Columns.Add("malnutrition", typeof(string));
        dt.Columns.Add("dehydration", typeof(string));
        dt.Columns.Add("bp77", typeof(string));
        dt.Columns.Add("pulseRate", typeof(string));
        dt.Columns.Add("temperature", typeof(string));
        dt.Columns.Add("wardType", typeof(string));
        dt.Columns.Add("respiratoryRate", typeof(string));
        dt.Columns.Add("heartSounds", typeof(string));
        dt.Columns.Add("lungs", typeof(string));
        dt.Columns.Add("fluidInput", typeof(string));
        dt.Columns.Add("fluidOutput", typeof(string));
        dt.Columns.Add("opNo", typeof(string));
        dt.Columns.Add("ipNo", typeof(string));
        dt.Columns.Add("remarks", typeof(string));
        dt.Columns.Add("pulseRatePerMinute", typeof(string));
        dt.Columns.Add("respirationRate", typeof(string));
        dt.Columns.Add("bpltArm", typeof(string));
        dt.Columns.Add("bprtArm", typeof(string));
        dt.Columns.Add("appetite", typeof(string));
        dt.Columns.Add("diet", typeof(string));
        dt.Columns.Add("bowels", typeof(string));
        dt.Columns.Add("nutrition", typeof(string));
        dt.Columns.Add("knownAllergies", typeof(string));
        dt.Columns.Add("habitsOrAddictions", typeof(string));
        dt.Columns.Add("historyOfPastIllness", typeof(string));
        dt.Columns.Add("familyHistory", typeof(string));
        dt.Columns.Add("mainSymptomName", typeof(string));
        dt.Columns.Add("subSymptomName", typeof(string));
        dt.Columns.Add("symptomName", typeof(string));
        dt.Columns.Add("investigationBlockName", typeof(string));
        dt.Columns.Add("investigationName", typeof(string));
        dt.Columns.Add("primaryDiagnosis", typeof(string));
        dt.Columns.Add("category", typeof(string));
        dt.Columns.Add("procedure", typeof(string));
        dt.Columns.Add("treatingDoctor", typeof(string));
        dt.Columns.Add("investigations", typeof(string));
        dt.Columns.Add("inestigationDoctorName", typeof(string));
        dt.Columns.Add("doctorDailyNotes", typeof(string));
        dt.Columns.Add("bbf", typeof(string));
        dt.Columns.Add("bl", typeof(string));
        dt.Columns.Add("bd", typeof(string));
        dt.Columns.Add("mn", typeof(string));
        dt.Columns.Add("insulinDosage", typeof(string));
        dt.Columns.Add("mainGroupName", typeof(string));
        dt.Columns.Add("therapeuticMainGroupName", typeof(string));
        dt.Columns.Add("pharmacologicalSubGrpName", typeof(string));
        dt.Columns.Add("chemicalSubGroupName", typeof(string));
        dt.Columns.Add("chemicalSubstanceName", typeof(string));
        dt.Columns.Add("routeType", typeof(string));
        dt.Columns.Add("routeName", typeof(string));
        dt.Columns.Add("strengthType", typeof(string));
        dt.Columns.Add("strengthName", typeof(string));
        dt.Columns.Add("dosagePerday", typeof(string));
        dt.Columns.Add("medicationPeriod", typeof(string));

        if (objPmJayTranBO != null)
        {
            for (int i = 0; i < objPmJayTranBO.Length; i++)
            {
                string clinicalDate = objPmJayTranBO[i].clinicalDate;
                string height = objPmJayTranBO[i].height;
                string weight = objPmJayTranBO[i].weight;
                string bmi = objPmJayTranBO[i].bmi;
                string pallor = objPmJayTranBO[i].pallor;
                string cyanosis = objPmJayTranBO[i].cyanosis;
                string clubbingOfFingersAndToes = objPmJayTranBO[i].clubbingOfFingersAndToes;
                string lymphadenopathy = objPmJayTranBO[i].lymphadenopathy;
                string oedemaInFeet = objPmJayTranBO[i].oedemaInFeet;
                string malnutrition = objPmJayTranBO[i].malnutrition;
                string dehydration = objPmJayTranBO[i].dehydration;
                string bp77 = objPmJayTranBO[i].bp77;
                string pulseRate = objPmJayTranBO[i].pulseRate;
                string temperature = objPmJayTranBO[i].temperature;
                string wardType = objPmJayTranBO[i].wardType;
                string respiratoryRate = objPmJayTranBO[i].respiratoryRate;
                string heartSounds = objPmJayTranBO[i].heartSounds;
                string lungs = objPmJayTranBO[i].lungs;
                string fluidInput = objPmJayTranBO[i].fluidInput;
                string fluidOutput = objPmJayTranBO[i].fluidOutput;
                string opNo = objPmJayTranBO[i].opNo;
                string ipNo = objPmJayTranBO[i].ipNo;
                string remarks = objPmJayTranBO[i].remarks;
                string pulseRatePerMinute = objPmJayTranBO[i].pulseRatePerMinute;
                string respirationRate = objPmJayTranBO[i].respirationRate;
                string bpltArm = objPmJayTranBO[i].bpltArm;
                string bprtArm = objPmJayTranBO[i].bprtArm;
                string appetite = objPmJayTranBO[i].appetite;
                string diet = objPmJayTranBO[i].diet;
                string bowels = objPmJayTranBO[i].bowels;
                string nutrition = objPmJayTranBO[i].nutrition;
                string knownAllergies = objPmJayTranBO[i].knownAllergies;
                string habitsOrAddictions = objPmJayTranBO[i].habitsOrAddictions;
                string historyOfPastIllness = objPmJayTranBO[i].historyOfPastIllness;
                string familyHistory = objPmJayTranBO[i].familyHistory;
                string mainSymptomName = objPmJayTranBO[i].mainSymptomName;
                string subSymptomName = objPmJayTranBO[i].subSymptomName;
                string symptomName = objPmJayTranBO[i].symptomName;
                string investigationBlockName = objPmJayTranBO[i].investigationBlockName;
                string investigationName = objPmJayTranBO[i].investigationName;
                string primaryDiagnosis = objPmJayTranBO[i].primaryDiagnosis;
                string category = objPmJayTranBO[i].category;
                string procedure = objPmJayTranBO[i].procedure;
                string treatingDoctor = objPmJayTranBO[i].treatingDoctor;
                string investigations = objPmJayTranBO[i].investigations;
                string inestigationDoctorName = objPmJayTranBO[i].inestigationDoctorName;
                string doctorDailyNotes = objPmJayTranBO[i].doctorDailyNotes;
                string bbf = objPmJayTranBO[i].bbf;
                string bl = objPmJayTranBO[i].bl;
                string bd = objPmJayTranBO[i].bd;
                string mn = objPmJayTranBO[i].mn;
                string insulinDosage = objPmJayTranBO[i].insulinDosage;
                string mainGroupName = objPmJayTranBO[i].mainGroupName;
                string therapeuticMainGroupName = objPmJayTranBO[i].therapeuticMainGroupName;
                string pharmacologicalSubGrpName = objPmJayTranBO[i].pharmacologicalSubGrpName;
                string chemicalSubGroupName = objPmJayTranBO[i].pharmacologicalSubGrpName;
                string chemicalSubstanceName = objPmJayTranBO[i].chemicalSubstanceName;
                string routeType = objPmJayTranBO[i].routeType;
                string routeName = objPmJayTranBO[i].routeName;
                string strengthType = objPmJayTranBO[i].strengthType;
                string strengthName = objPmJayTranBO[i].strengthName;
                string dosagePerday = objPmJayTranBO[i].dosagePerday;
                string medicationPeriod = objPmJayTranBO[i].medicationPeriod;

                dt.Rows.Add(clinicalDate, height, weight, bmi, pallor, cyanosis, clubbingOfFingersAndToes, lymphadenopathy, oedemaInFeet, malnutrition, dehydration, bp77, pulseRate, temperature, wardType, respiratoryRate, heartSounds, lungs, fluidInput, fluidOutput, opNo, ipNo, remarks, pulseRatePerMinute, respirationRate, bpltArm, bprtArm, appetite, diet, bowels, nutrition, knownAllergies, habitsOrAddictions, historyOfPastIllness, familyHistory, mainSymptomName, subSymptomName, symptomName, investigationBlockName, investigationName, primaryDiagnosis, category, procedure, treatingDoctor, investigations, inestigationDoctorName, doctorDailyNotes, bbf, bl, bd, mn, insulinDosage, mainGroupName, therapeuticMainGroupName, pharmacologicalSubGrpName, chemicalSubGroupName, chemicalSubstanceName, routeType, routeName, strengthType, strengthName, dosagePerday, medicationPeriod);
            }
        }

        return dt;
    }

    public void testTransactionNewService(string module, PmJayTransactionBO objPmJayTranBO, PmJayTransactionNewBO objPmJayTranNewBO, string sequenceNo)
    {
        string response = string.Empty;
        string responseCode = string.Empty;
        string jsonPackage = string.Empty;
        try
        {
            if (String.IsNullOrEmpty(sequenceNo))
            {
                jsonPackage = getTransactionNewJson(objPmJayTranNewBO);
                sequenceNo = InsertPmjayService("TRANSACTION_ADDLN", objPmJayTranBO.tpaCode, objPmJayTranBO.stateTrnId, objPmJayTranBO.cmchistnStatus, module, jsonPackage, REST_SERVICE_ENABLE, objPmJayTranBO.userId, objPmJayTranBO.RESET_REFNO, objPmJayTranBO.HISTORYID, objPmJayTranBO.trnEventDate, objPmJayTranBO.trnAmount);
            }

            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                string tokenInfo = getHeadersWithClientCredentials("TRANSACTION_ADDLN");
                if (!String.IsNullOrEmpty(tokenInfo))
                {
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    ASCIIEncoding encoding = new ASCIIEncoding();

                    byte[] dataPackage = encoding.GetBytes(jsonPackage);

                    HttpWebRequest requestPackage = (HttpWebRequest)HttpWebRequest.Create(REST_SERVICE_TRN_DATA_URI_NewTran + QPM_ACCESS_TOKEN + tokenInfo);
                    requestPackage.Method = "POST";
                    requestPackage.ContentType = "application/json";
                    requestPackage.MediaType = "application/json";
                    requestPackage.Accept = "application/json";

                    requestPackage.ContentLength = dataPackage.Length;
                    Stream stream = requestPackage.GetRequestStream();
                    stream.Write(dataPackage, 0, dataPackage.Length);
                    stream.Close();

                    HttpWebResponse responsePackage = ((HttpWebResponse)(requestPackage.GetResponse()));

                    string responseDataPackage = new StreamReader(responsePackage.GetResponseStream()).ReadToEnd();
                    responsePackage.Close();

                    Dictionary<string, object> responseDataPackage_json = serializer.Deserialize<Dictionary<string, object>>(responseDataPackage);
                    if (responseDataPackage_json != null)
                    {
                        response = responseDataPackage_json["message"].ToString();
                        responseCode = responseDataPackage_json["statusCode"].ToString();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            responseCode = "-100";
            response = ex.Message.ToString();
        }
        catch (Exception ex)
        {
            responseCode = "-101";
            response = ex.Message.ToString();
        }
        finally
        {
            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                UpdatePmjayService(sequenceNo.ToString(), response, responseCode);
            }
        }
    }

    public DataTable getPaidCasesNew(string module)
    {
        DataTable dtTable = null;
        objPmJayDAL = new PmJayDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objPmJayDAL.getPaidCasesNew(module, PREAUTH_FIRSTSUBMIT_DATE.ToString("dd/MM/yyyy"));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dtTable;
    }

    public DataTable getAttachments(string module)
    {
        DataTable dtTable = null;
        objPmJayDAL = new PmJayDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objPmJayDAL.getAttachments(module, PREAUTH_FIRSTSUBMIT_DATE.ToString("dd/MM/yyyy"));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dtTable;
    }

    public void testAttachmentService(string module, PmJayAttachmentBO objPmJayFileBO, string sequenceNo)
    {
        string response = string.Empty;
        string responseCode = string.Empty;
        string jsonPackage = string.Empty;
        try
        {
            if (String.IsNullOrEmpty(sequenceNo))
            {
                jsonPackage = getAttachmentJson(objPmJayFileBO);
                sequenceNo = InsertPmjayService("TRANSACTION_FILE", objPmJayFileBO.tpaCode, objPmJayFileBO.stateTrnId, objPmJayFileBO.cmchistnStatus, module, jsonPackage, REST_SERVICE_ENABLE, objPmJayFileBO.userId, string.Empty, objPmJayFileBO.HISTORYID, objPmJayFileBO.trnEventDate, objPmJayFileBO.trnAmount);
            }

            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                string tokenInfo = getHeadersWithClientCredentials("TRANSACTION_ADDLN");
                if (!String.IsNullOrEmpty(tokenInfo))
                {
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    ASCIIEncoding encoding = new ASCIIEncoding();

                    byte[] dataPackage = encoding.GetBytes(jsonPackage);

                    HttpWebRequest requestPackage = (HttpWebRequest)HttpWebRequest.Create(REST_SERVICE_TRN_DATA_URI + QPM_ACCESS_TOKEN + tokenInfo);
                    requestPackage.Method = "POST";
                    requestPackage.ContentType = "application/json";
                    requestPackage.MediaType = "application/json";
                    requestPackage.Accept = "application/json";

                    requestPackage.ContentLength = dataPackage.Length;
                    Stream stream = requestPackage.GetRequestStream();
                    stream.Write(dataPackage, 0, dataPackage.Length);
                    stream.Close();

                    HttpWebResponse responsePackage = ((HttpWebResponse)(requestPackage.GetResponse()));

                    string responseDataPackage = new StreamReader(responsePackage.GetResponseStream()).ReadToEnd();
                    responsePackage.Close();

                    Dictionary<string, object> responseDataPackage_json = serializer.Deserialize<Dictionary<string, object>>(responseDataPackage);
                    if (responseDataPackage_json != null)
                    {
                        response = responseDataPackage_json["message"].ToString();
                        responseCode = responseDataPackage_json["statusCode"].ToString();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            responseCode = "-100";
            response = ex.Message.ToString();
        }
        catch (Exception ex)
        {
            responseCode = "-101";
            response = ex.Message.ToString();
        }
        finally
        {
            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                UpdatePmjayService(sequenceNo.ToString(), response, responseCode);
            }
        }
    }

    public string getAttachmentJson(PmJayAttachmentBO objPmJayAttachBO)
    {
        DataTable dt = new DataTable();
        dt = getDataAttachmentJson(objPmJayAttachBO);
        string jsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);
        return jsonPackage;
    }

    public DataTable getDataAttachmentJson(PmJayAttachmentBO objPmJayTranBO)
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("state_trn_id", typeof(string));
        dt.Columns.Add("state_lgd_code", typeof(string));        
        dt.Columns.Add("attachments", typeof(DataTable));

        string stateTrnId = objPmJayTranBO.stateTrnId;
        string state_lgd_code = objPmJayTranBO.stateLgdCode;
        

        DataTable dt_attachments = new DataTable();
        dt_attachments = getAttachedFiles(objPmJayTranBO.attachments);

        dt.Rows.Add(stateTrnId, state_lgd_code, dt_attachments);

        return dt;
    }

    public DataTable getAttachedFiles(PmJayAttachmentDocBO[] objPmJayDocBO)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("attachment_type", typeof(string));
        dt.Columns.Add("content-type", typeof(string));
        dt.Columns.Add("resource", typeof(string));        

        if (objPmJayDocBO != null)
        {
            for (int i = 0; i < objPmJayDocBO.Length; i++)
            {
                if (objPmJayDocBO[i] != null)
                {
                    string attachmentType = objPmJayDocBO[i].attachment_type;
                    string contentType = objPmJayDocBO[i].content_type;
                    string resource = objPmJayDocBO[i].resource;

                    dt.Rows.Add(attachmentType, contentType, resource);
                }
            }
        }

        return dt;
    }

    public string getHospitalAdditionalJson(PmJayHospitalAdditionalBO objPmJayHospBO)
    {
        DataTable dt = new DataTable();
        dt = getDataHospitalAdditional(objPmJayHospBO);
        string jsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);
        return jsonPackage;
    }

    public DataTable getDataHospitalAdditional(PmJayHospitalAdditionalBO objPmJayHospBO)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("hospCode", typeof(string));
        dt.Columns.Add("hospitalAddress", typeof(string));
        dt.Columns.Add("stateLgdCode", typeof(string));
        dt.Columns.Add("districtLgdCode", typeof(string));
        dt.Columns.Add("blockOrULB", typeof(string));
        dt.Columns.Add("block", typeof(string));
        dt.Columns.Add("village", typeof(string));
        dt.Columns.Add("cityOrTown", typeof(string));
        dt.Columns.Add("hospitalPincode", typeof(string));
        dt.Columns.Add("geographicCodeLatitude", typeof(string));
        dt.Columns.Add("geographicCodeLongitude", typeof(string));
        dt.Columns.Add("hospitalSpecialtyType", typeof(string));
        dt.Columns.Add("establishmentYear", typeof(string));
        dt.Columns.Add("panCardHolderName", typeof(string));
        dt.Columns.Add("legalEntityName", typeof(string));
        dt.Columns.Add("hospitalOwnershipType", typeof(string));
        dt.Columns.Add("legalEntityRegistrationNumber", typeof(string));
        dt.Columns.Add("legalEntityRegistrationDate", typeof(string));
        dt.Columns.Add("hospitalSubType", typeof(string));
        dt.Columns.Add("organisationHeadName", typeof(string));
        dt.Columns.Add("idProofType", typeof(string));
        dt.Columns.Add("organisationHeadIDProofNumber", typeof(string));
        dt.Columns.Add("organisationHeadContactNumber", typeof(string));
        dt.Columns.Add("organisationHeadFAXNumber", typeof(string));
        dt.Columns.Add("organisationHeadEmailID", typeof(string));
        dt.Columns.Add("contactPersonName", typeof(string));
        dt.Columns.Add("contactPersonPhoneNumber", typeof(string));
        dt.Columns.Add("contactPersonEmailID", typeof(string));
        dt.Columns.Add("nameOfAccreditationBoard", typeof(string));
        dt.Columns.Add("validUpto", typeof(string));
        dt.Columns.Add("accreditationLevel", typeof(string));
        dt.Columns.Add("accreditationIdentificationNumber", typeof(string));
        dt.Columns.Add("delistedFromGovHealthSchemes", typeof(string));
        dt.Columns.Add("reasonsForDeEmpanelmentFromGovSchemes", typeof(string));
        dt.Columns.Add("empanelledWithOtherGovSchemes", typeof(string));
        dt.Columns.Add("cghsRegistrationNumber", typeof(string));
        dt.Columns.Add("rsbyRegistrationNumber", typeof(string));
        dt.Columns.Add("esicRegistrationNumber", typeof(string));
        dt.Columns.Add("otherSchemeRegistrationNumber", typeof(string));
        dt.Columns.Add("nameOfTheAuthorizedSignatoryToTheHospitalBankAccount", typeof(string));
        dt.Columns.Add("nameOfTheBankAccountOfHospital", typeof(string));
        dt.Columns.Add("hospitalAccountNumber", typeof(string));
        dt.Columns.Add("ifscCode", typeof(string));
        dt.Columns.Add("bankName", typeof(string));
        dt.Columns.Add("branchName", typeof(string));
        dt.Columns.Add("tdsExemption", typeof(string));
        dt.Columns.Add("cancelledCheque", typeof(string));
        dt.Columns.Add("buildingPlanApproval", typeof(string));
        dt.Columns.Add("fireDepartmentClearanceCertificate", typeof(string));
        dt.Columns.Add("pollutionControlBoardCertificate", typeof(string));
        dt.Columns.Add("liftLicence", typeof(string));
        dt.Columns.Add("occupancyCertificate", typeof(string));
        dt.Columns.Add("opiumLicence", typeof(string));
        dt.Columns.Add("hospitalRegistrationCertificate", typeof(string));
        dt.Columns.Add("stateMedicalCouncilOrAssociationRegistration", typeof(string));
        dt.Columns.Add("morphineLicence", typeof(string));
        dt.Columns.Add("pcpntdActRegistration", typeof(string));
        dt.Columns.Add("surgicalSpiritLicence", typeof(string));
        dt.Columns.Add("bioMedicalWasteManagement", typeof(string));
        dt.Columns.Add("aerb", typeof(string));
        dt.Columns.Add("tldBadge", typeof(string));

        string stateLgdCode = PmJayBAL.stateLgdCode;
        string districtLgdCode = objPmJayHospBO.districtLgdCode;
        string hospCode = objPmJayHospBO.hospCode;
        string hospitalAddress = objPmJayHospBO.hospitalAddress;
        string blockOrULB = objPmJayHospBO.blockOrULB;
        string block = objPmJayHospBO.block;
        string village = objPmJayHospBO.village;
        string cityOrTown = objPmJayHospBO.cityOrTown;
        string hospitalPincode = objPmJayHospBO.hospitalPincode;
        string geographicCodeLatitude = objPmJayHospBO.geographicCodeLatitude;
        string geographicCodeLongitude = objPmJayHospBO.geographicCodeLongitude;
        string hospitalSpecialtyType = objPmJayHospBO.hospitalSpecialtyType;
        string establishmentYear = objPmJayHospBO.establishmentYear;
        string panCardHolderName = objPmJayHospBO.panCardHolderName;
        string legalEntityName = objPmJayHospBO.legalEntityName;
        string hospitalOwnershipType = objPmJayHospBO.hospitalOwnershipType;
        string legalEntityRegistrationNumber = objPmJayHospBO.legalEntityRegistrationNumber;
        string legalEntityRegistrationDate = objPmJayHospBO.legalEntityRegistrationDate;
        string hospitalSubType = objPmJayHospBO.hospitalSubType;
        string organisationHeadName = objPmJayHospBO.organisationHeadName;
        string idProofType = objPmJayHospBO.idProofType;
        string organisationHeadIDProofNumber = objPmJayHospBO.organisationHeadIDProofNumber;
        string organisationHeadContactNumber = objPmJayHospBO.organisationHeadContactNumber;
        string organisationHeadFAXNumber = objPmJayHospBO.organisationHeadFAXNumber;
        string organisationHeadEmailID = objPmJayHospBO.organisationHeadEmailID;
        string contactPersonName = objPmJayHospBO.contactPersonName;
        string contactPersonPhoneNumber = objPmJayHospBO.contactPersonPhoneNumber;
        string contactPersonEmailID = objPmJayHospBO.contactPersonEmailID;
        string nameOfAccreditationBoard = objPmJayHospBO.nameOfAccreditationBoard;
        string validUpto = objPmJayHospBO.validUpto;
        string accreditationLevel = objPmJayHospBO.accreditationLevel;
        string accreditationIdentificationNumber = objPmJayHospBO.accreditationIdentificationNumber;
        string delistedFromGovHealthSchemes = objPmJayHospBO.delistedFromGovHealthSchemes;
        string reasonsForDeEmpanelmentFromGovSchemes = objPmJayHospBO.reasonsForDeEmpanelmentFromGovSchemes;
        string empanelledWithOtherGovSchemes = objPmJayHospBO.empanelledWithOtherGovSchemes;
        string cghsRegistrationNumber = objPmJayHospBO.cghsRegistrationNumber;
        string rsbyRegistrationNumber = objPmJayHospBO.rsbyRegistrationNumber;
        string esicRegistrationNumber = objPmJayHospBO.esicRegistrationNumber;
        string otherSchemeRegistrationNumber = objPmJayHospBO.otherSchemeRegistrationNumber;
        string nameOfTheAuthorizedSignatoryToTheHospitalBankAccount = objPmJayHospBO.nameOfTheAuthorizedSignatoryToTheHospitalBankAccount;
        string nameOfTheBankAccountOfHospital = objPmJayHospBO.nameOfTheBankAccountOfHospital;
        string hospitalAccountNumber = objPmJayHospBO.hospitalAccountNumber;
        string ifscCode = objPmJayHospBO.ifscCode;
        string bankName = objPmJayHospBO.bankName;
        string branchName = objPmJayHospBO.branchName;
        string tdsExemption = objPmJayHospBO.tdsExemption;
        string cancelledCheque = objPmJayHospBO.cancelledCheque;
        string buildingPlanApproval = objPmJayHospBO.buildingPlanApproval;
        string fireDepartmentClearanceCertificate = objPmJayHospBO.fireDepartmentClearanceCertificate;
        string pollutionControlBoardCertificate = objPmJayHospBO.pollutionControlBoardCertificate;
        string liftLicence = objPmJayHospBO.liftLicence;
        string occupancyCertificate = objPmJayHospBO.occupancyCertificate;
        string opiumLicence = objPmJayHospBO.opiumLicence;
        string hospitalRegistrationCertificate = objPmJayHospBO.hospitalRegistrationCertificate;
        string stateMedicalCouncilOrAssociationRegistration = objPmJayHospBO.stateMedicalCouncilOrAssociationRegistration;
        string morphineLicence = objPmJayHospBO.morphineLicence;
        string pcpntdActRegistration = objPmJayHospBO.pcpntdActRegistration;
        string surgicalSpiritLicence = objPmJayHospBO.surgicalSpiritLicence;
        string bioMedicalWasteManagement = objPmJayHospBO.bioMedicalWasteManagement;
        string aerb = objPmJayHospBO.aerb;
        string tldBadge = objPmJayHospBO.tldBadge;

        dt.Rows.Add(hospCode, hospitalAddress, stateLgdCode, districtLgdCode, blockOrULB, block, village, cityOrTown, hospitalPincode, geographicCodeLatitude, geographicCodeLongitude, hospitalSpecialtyType, establishmentYear, panCardHolderName, legalEntityName, hospitalOwnershipType, legalEntityRegistrationNumber, legalEntityRegistrationDate, hospitalSubType, organisationHeadName, idProofType, organisationHeadIDProofNumber, organisationHeadContactNumber, organisationHeadFAXNumber, organisationHeadEmailID, contactPersonName, contactPersonPhoneNumber, contactPersonEmailID, nameOfAccreditationBoard, validUpto, accreditationLevel, accreditationIdentificationNumber, delistedFromGovHealthSchemes, reasonsForDeEmpanelmentFromGovSchemes, empanelledWithOtherGovSchemes, cghsRegistrationNumber, rsbyRegistrationNumber, esicRegistrationNumber, otherSchemeRegistrationNumber, nameOfTheAuthorizedSignatoryToTheHospitalBankAccount, nameOfTheBankAccountOfHospital, hospitalAccountNumber, ifscCode, bankName, branchName, tdsExemption, cancelledCheque, buildingPlanApproval, fireDepartmentClearanceCertificate, pollutionControlBoardCertificate, liftLicence, occupancyCertificate, opiumLicence, hospitalRegistrationCertificate, stateMedicalCouncilOrAssociationRegistration, morphineLicence, pcpntdActRegistration, surgicalSpiritLicence, bioMedicalWasteManagement, aerb, tldBadge);

        return dt;
    }


    public void testHospitalAdditionalService(string module, PmJayHospitalAdditionalBO objPmJayHospBO)
    {
        string response = string.Empty;
        string responseCode = string.Empty;
        string jsonPackage = string.Empty;
        string sequenceNo = string.Empty;
        try
        {
            jsonPackage = getHospitalAdditionalJson(objPmJayHospBO);
            sequenceNo = InsertPmjayService("HOSPITAL_ADDLN", objPmJayHospBO.tpaCode, objPmJayHospBO.hospCode, objPmJayHospBO.hospStatus, module, jsonPackage, REST_SERVICE_ENABLE, objPmJayHospBO.userId, objPmJayHospBO.empanelRefNo, objPmJayHospBO.historyId, objPmJayHospBO.tranDate, string.Empty);

            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                string tokenInfo = getHeadersWithClientCredentials("HOSPITAL_ADDLN");
                if (!String.IsNullOrEmpty(tokenInfo))
                {
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    ASCIIEncoding encoding = new ASCIIEncoding();

                    byte[] dataPackage = encoding.GetBytes(jsonPackage);

                    HttpWebRequest requestPackage = (HttpWebRequest)HttpWebRequest.Create(REST_SERVICE_FACILITY_LIST_ADDLN_URI + QPM_ACCESS_TOKEN + tokenInfo);
                    requestPackage.Method = "POST";
                    requestPackage.ContentType = "application/json";
                    requestPackage.MediaType = "application/json";
                    requestPackage.Accept = "application/json";

                    requestPackage.ContentLength = dataPackage.Length;
                    Stream stream = requestPackage.GetRequestStream();
                    stream.Write(dataPackage, 0, dataPackage.Length);
                    stream.Close();

                    HttpWebResponse responsePackage = ((HttpWebResponse)(requestPackage.GetResponse()));

                    string responseDataPackage = new StreamReader(responsePackage.GetResponseStream()).ReadToEnd();
                    responsePackage.Close();

                    Dictionary<string, object> responseDataPackage_json = serializer.Deserialize<Dictionary<string, object>>(responseDataPackage);
                    if (responseDataPackage_json != null)
                    {
                        response = responseDataPackage_json["message"].ToString();
                        responseCode = responseDataPackage_json["statusCode"].ToString();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            responseCode = "-100";
            response = ex.Message.ToString();
        }
        catch (Exception ex)
        {
            responseCode = "-101";
            response = ex.Message.ToString();
        }
        finally
        {
            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                UpdatePmjayService(sequenceNo.ToString(), response, responseCode);
            }
        }
    }

    public DataTable getHospitalAdditionalData(string module)
    {
        DataTable dtTable = null;
        objPmJayDAL = new PmJayDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objPmJayDAL.getHospitalAdditionalData(module, PREAUTH_FIRSTSUBMIT_DATE.ToString("dd/MM/yyyy"));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dtTable;
    }

    //public DataTable getAttachmentsHospEmpanel(string module)
    //{
    //    DataTable dtTable = null;
    //    objPmJayDAL = new PmJayDAL();
    //    try
    //    {
    //        dtTable = new DataTable();
    //        dtTable = objPmJayDAL.getAttachmentsHospEmpanel(module, PREAUTH_FIRSTSUBMIT_DATE.ToString("dd/MM/yyyy"));
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        objPmJayDAL = null;
    //    }
    //    return dtTable;
    //}

    public void testAttachmentService_HospEmpanel(string module, PmJayAttachmentHospEmpanelBO objPmJayFileBO, string sequenceNo)
    {
        string response = string.Empty;
        string responseCode = string.Empty;
        string jsonPackage = string.Empty;
        try
        {
            if (String.IsNullOrEmpty(sequenceNo))
            {
                jsonPackage = getAttachmentJson_HospEmpanel(objPmJayFileBO);
                sequenceNo = InsertPmjayService("HOSPITAL_FILE", objPmJayFileBO.tpaCode, objPmJayFileBO.hospCode, objPmJayFileBO.hospStatus, module, jsonPackage, REST_SERVICE_ENABLE, objPmJayFileBO.userId, objPmJayFileBO.empanelRefNo, objPmJayFileBO.HISTORYID, objPmJayFileBO.trnEventDate, objPmJayFileBO.trnAmount);
            }

            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                string tokenInfo = getHeadersWithClientCredentials("HOSPITAL_FILE");
                if (!String.IsNullOrEmpty(tokenInfo))
                {
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    ASCIIEncoding encoding = new ASCIIEncoding();

                    byte[] dataPackage = encoding.GetBytes(jsonPackage);

                    HttpWebRequest requestPackage = (HttpWebRequest)HttpWebRequest.Create(REST_SERVICE_HOSPITAL_ATTACHMENT_URI + QPM_ACCESS_TOKEN + tokenInfo);
                    requestPackage.Method = "POST";
                    requestPackage.ContentType = "application/json";
                    requestPackage.MediaType = "application/json";
                    requestPackage.Accept = "application/json";

                    requestPackage.ContentLength = dataPackage.Length;
                    Stream stream = requestPackage.GetRequestStream();
                    stream.Write(dataPackage, 0, dataPackage.Length);
                    stream.Close();

                    HttpWebResponse responsePackage = ((HttpWebResponse)(requestPackage.GetResponse()));

                    string responseDataPackage = new StreamReader(responsePackage.GetResponseStream()).ReadToEnd();
                    responsePackage.Close();

                    Dictionary<string, object> responseDataPackage_json = serializer.Deserialize<Dictionary<string, object>>(responseDataPackage);
                    if (responseDataPackage_json != null)
                    {
                        response = responseDataPackage_json["message"].ToString();
                        responseCode = responseDataPackage_json["statusCode"].ToString();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            responseCode = "-100";
            response = ex.Message.ToString();
        }
        catch (Exception ex)
        {
            responseCode = "-101";
            response = ex.Message.ToString();
        }
        finally
        {
            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                UpdatePmjayService(sequenceNo.ToString(), response, responseCode);
            }
        }
    }

    public string getAttachmentJson_HospEmpanel(PmJayAttachmentHospEmpanelBO objPmJayAttachBO)
    {
        DataTable dt = new DataTable();
        dt = getDataAttachmentJson_HospEmpanel(objPmJayAttachBO);
        string jsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);
        return jsonPackage;
    }

    public DataTable getDataAttachmentJson_HospEmpanel(PmJayAttachmentHospEmpanelBO objPmJayTranBO)
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("hospCode", typeof(string));
        dt.Columns.Add("stateLgdCode", typeof(string));
        dt.Columns.Add("districtLgdCode", typeof(string));
        dt.Columns.Add("hospAttachments", typeof(DataTable));

        string stateTrnId = objPmJayTranBO.hospCode;
        string state_lgd_code = objPmJayTranBO.stateLgdCode;
        string district_lgd_code = objPmJayTranBO.districtLgdCode;

        DataTable dt_attachments = new DataTable();
        dt_attachments = getAttachedFiles_HospEmpanel(objPmJayTranBO.attachments);

        dt.Rows.Add(stateTrnId, state_lgd_code, district_lgd_code, dt_attachments);

        return dt;
    }

    public DataTable getAttachedFiles_HospEmpanel(PmJayAttachmentDocBO[] objPmJayDocBO)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("attachmentType", typeof(string));
        dt.Columns.Add("contentType", typeof(string));
        dt.Columns.Add("resource", typeof(string));

        if (objPmJayDocBO != null)
        {
            for (int i = 0; i < objPmJayDocBO.Length; i++)
            {
                if (objPmJayDocBO[i] != null)
                {
                    string attachmentType = objPmJayDocBO[i].attachment_type;
                    string contentType = objPmJayDocBO[i].content_type;
                    string resource = objPmJayDocBO[i].resource;

                    dt.Rows.Add(attachmentType, contentType, resource);
                }
            }
        }

        return dt;
    }

    public DataTable getHospitalEmpanelInfraData(string module)
    {
        DataTable dtTable = null;
        objPmJayDAL = new PmJayDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objPmJayDAL.getHospitalEmpanelInfraData(module, PREAUTH_FIRSTSUBMIT_DATE.ToString("dd/MM/yyyy"));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dtTable;
    }

    public void testHospitalEmpanelInfraService(string module, PmJayHospitalEmpanelBO objPmJayHospBO)
    {
        string response = string.Empty;
        string responseCode = string.Empty;
        string jsonPackage = string.Empty;
        string sequenceNo = string.Empty;
        try
        {
            jsonPackage = getHospitalEmpanelInfraJson(objPmJayHospBO);
            sequenceNo = InsertPmjayService("HOSPITAL_INFRA", objPmJayHospBO.tpaCode, objPmJayHospBO.hospCode, objPmJayHospBO.hospStatus, module, jsonPackage, REST_SERVICE_ENABLE, objPmJayHospBO.userId, objPmJayHospBO.empanelRefNo, objPmJayHospBO.historyId, objPmJayHospBO.tranDate, string.Empty);

            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                string tokenInfo = getHeadersWithClientCredentials("HOSPITAL_INFRA");
                if (!String.IsNullOrEmpty(tokenInfo))
                {
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    ASCIIEncoding encoding = new ASCIIEncoding();

                    byte[] dataPackage = encoding.GetBytes(jsonPackage);

                    HttpWebRequest requestPackage = (HttpWebRequest)HttpWebRequest.Create(REST_SERVICE_HOSPITAL_INFRA_DATA_URI + QPM_ACCESS_TOKEN + tokenInfo);
                    requestPackage.Method = "POST";
                    requestPackage.ContentType = "application/json";
                    requestPackage.MediaType = "application/json";
                    requestPackage.Accept = "application/json";

                    requestPackage.ContentLength = dataPackage.Length;
                    Stream stream = requestPackage.GetRequestStream();
                    stream.Write(dataPackage, 0, dataPackage.Length);
                    stream.Close();

                    HttpWebResponse responsePackage = ((HttpWebResponse)(requestPackage.GetResponse()));

                    string responseDataPackage = new StreamReader(responsePackage.GetResponseStream()).ReadToEnd();
                    responsePackage.Close();

                    Dictionary<string, object> responseDataPackage_json = serializer.Deserialize<Dictionary<string, object>>(responseDataPackage);
                    if (responseDataPackage_json != null)
                    {
                        response = responseDataPackage_json["message"].ToString();
                        responseCode = responseDataPackage_json["statusCode"].ToString();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            responseCode = "-100";
            response = ex.Message.ToString();
        }
        catch (Exception ex)
        {
            responseCode = "-101";
            response = ex.Message.ToString();
        }
        finally
        {
            if (REST_SERVICE_CALL.Equals("Y") && !String.IsNullOrEmpty(sequenceNo))
            {
                UpdatePmjayService(sequenceNo.ToString(), response, responseCode);
            }
        }
    }

    public string getHospitalEmpanelInfraJson(PmJayHospitalEmpanelBO objPmJayHospBO)
    {
        DataTable dt = new DataTable();
        dt = getDataHospitalEmpanelInfra(objPmJayHospBO);
        string jsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);
        return jsonPackage;
    }

    public DataTable getDataHospitalEmpanelInfra(PmJayHospitalEmpanelBO objPmJayHospBO)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("hospCode", typeof(string));
        dt.Columns.Add("stateLgdCode", typeof(string));
        dt.Columns.Add("districtLgdCode", typeof(string));
        dt.Columns.Add("standardisedArchitecturalDesign", typeof(string));
        dt.Columns.Add("fireFightingSystem", typeof(string));
        dt.Columns.Add("bioMedicalWasteManagement", typeof(string));
        dt.Columns.Add("dutyStaffRoom", typeof(string));
        dt.Columns.Add("cattleTrapAtEntranceAndExit", typeof(string));
        dt.Columns.Add("areaOrBed", typeof(string));
        dt.Columns.Add("backUpElectrcitySupply", typeof(string));
        dt.Columns.Add("numberofFloors", typeof(string));
        dt.Columns.Add("liftProvision", typeof(string));
        dt.Columns.Add("rampProvision", typeof(string));
        dt.Columns.Add("totalBedStrength", typeof(string));
        dt.Columns.Add("numberofInPatientBeds", typeof(string));
        dt.Columns.Add("fullyEquipedOperationTheatre", typeof(string));
        dt.Columns.Add("opd", typeof(string));
        dt.Columns.Add("hdu", typeof(string));
        dt.Columns.Add("generalWard", typeof(string));
        dt.Columns.Add("existenceOfIcuWithAC", typeof(string));
        dt.Columns.Add("casualty", typeof(string));
        dt.Columns.Add("labourRoom", typeof(string));
        dt.Columns.Add("bloodBank", typeof(string));
        dt.Columns.Add("cssd", typeof(string));
        dt.Columns.Add("linenAndLaundry", typeof(string));
        dt.Columns.Add("stores", typeof(string));
        dt.Columns.Add("medicalRecordsDepartment", typeof(string));
        dt.Columns.Add("ambulatoryService", typeof(string));
        dt.Columns.Add("patientAttendantFacility", typeof(string));
        dt.Columns.Add("diagnosticCentreRadiologyBasic", typeof(string));
        dt.Columns.Add("diagnosticCentreRadiologyAdvanced", typeof(string));
        dt.Columns.Add("diagnosticCentreClinicalLabAndDiagnostics", typeof(string));
        dt.Columns.Add("ent", typeof(string));
        dt.Columns.Add("generalMedicine", typeof(string));
        dt.Columns.Add("ophthalmology", typeof(string));
        dt.Columns.Add("obstetricsAndGynecology", typeof(string));
        dt.Columns.Add("chestDiseasesAndRespiratoryMedicine", typeof(string));
        dt.Columns.Add("radiationOncology", typeof(string));
        dt.Columns.Add("surgicalOncology", typeof(string));
        dt.Columns.Add("medicalOncology", typeof(string));
        dt.Columns.Add("cardiology", typeof(string));
        dt.Columns.Add("nephrology", typeof(string));
        dt.Columns.Add("nonatalogy", typeof(string));
        dt.Columns.Add("neurology", typeof(string));
        dt.Columns.Add("generalSurgery", typeof(string));
        dt.Columns.Add("cardioThoracicSurgery", typeof(string));
        dt.Columns.Add("paediatricSurgery", typeof(string));
        dt.Columns.Add("genitourinarySurgery", typeof(string));
        dt.Columns.Add("neuroSurgery", typeof(string));
        dt.Columns.Add("burnsPlasticReconstructiveSurgery", typeof(string));
        dt.Columns.Add("dentalSurgery", typeof(string));
        dt.Columns.Add("polytrauma", typeof(string));
        dt.Columns.Add("medicalInfrastructure", typeof(string));
        dt.Columns.Add("itInfrastructure", typeof(string));
        dt.Columns.Add("operationTheatre", typeof(string));
        dt.Columns.Add("emergencyOperatingTheatre", typeof(string));
        dt.Columns.Add("intensiveCareUnit", typeof(string));
        dt.Columns.Add("medicalRecords", typeof(string));
        dt.Columns.Add("receptionAndBillingTieup", typeof(string));
        dt.Columns.Add("laboratoryServicesTieup", typeof(string));
        dt.Columns.Add("storesTieup", typeof(string));
        dt.Columns.Add("wardsTieup", typeof(string));
        dt.Columns.Add("diagnosticCentresRadiologyBasicTieup", typeof(string));
        dt.Columns.Add("environmentAndSanitationAndWaterSupplyTieup", typeof(string));
        dt.Columns.Add("sterilisationTieup", typeof(string));
        dt.Columns.Add("emergencyFirstAidTieup", typeof(string));
        dt.Columns.Add("dentalClinicTieup", typeof(string));
        dt.Columns.Add("linenAndLaundryTieup", typeof(string));
        dt.Columns.Add("physiotherapyTieup", typeof(string));
        dt.Columns.Add("bloodBankTieup", typeof(string));
        dt.Columns.Add("patientAttendantFacilityTieup", typeof(string));
        dt.Columns.Add("dietAndKitchenFacilityTieup", typeof(string));
        dt.Columns.Add("dietAndKitchenFacility", typeof(string));
        dt.Columns.Add("pharmacyTieup", typeof(string));
        dt.Columns.Add("ambulanceServicesTieup", typeof(string));
        dt.Columns.Add("medicalGasesAndManifoldRoomTieup", typeof(string));
        dt.Columns.Add("powerBackUpTieup", typeof(string));
        dt.Columns.Add("airConditionSystemTieup", typeof(string));
        dt.Columns.Add("basicSignagesTieup", typeof(string));
        dt.Columns.Add("waitingAreaWithPublicUtilitiesTieup", typeof(string));

        string hospCode = objPmJayHospBO.hospCode;
        string stateLgdCode = PmJayBAL.stateLgdCode;
        string districtLgdCode = objPmJayHospBO.districtLgdCode;
        string standardisedArchitecturalDesign = objPmJayHospBO.standardisedArchitecturalDesign;
        string fireFightingSystem = objPmJayHospBO.fireFightingSystem;
        string bioMedicalWasteManagement = objPmJayHospBO.bioMedicalWasteManagement;
        string dutyStaffRoom = objPmJayHospBO.dutyStaffRoom;
        string cattleTrapAtEntranceAndExit = objPmJayHospBO.cattleTrapAtEntranceAndExit;
        string areaOrBed = objPmJayHospBO.areaOrBed;
        string backUpElectrcitySupply = objPmJayHospBO.backUpElectrcitySupply;
        string numberofFloors = objPmJayHospBO.numberofFloors;
        string liftProvision = objPmJayHospBO.liftProvision;
        string rampProvision = objPmJayHospBO.rampProvision;
        string totalBedStrength = objPmJayHospBO.totalBedStrength;
        string numberofInPatientBeds = objPmJayHospBO.numberofInPatientBeds;
        string fullyEquipedOperationTheatre = objPmJayHospBO.fullyEquipedOperationTheatre;
        string opd = objPmJayHospBO.opd;
        string hdu = objPmJayHospBO.hdu;
        string generalWard = objPmJayHospBO.generalWard;
        string existenceOfIcuWithAC = objPmJayHospBO.existenceOfIcuWithAC;
        string casualty = objPmJayHospBO.casualty;
        string labourRoom = objPmJayHospBO.labourRoom;
        string bloodBank = objPmJayHospBO.bloodBank;
        string cssd = objPmJayHospBO.cssd;
        string linenAndLaundry = objPmJayHospBO.linenAndLaundry;
        string stores = objPmJayHospBO.stores;
        string medicalRecordsDepartment = objPmJayHospBO.medicalRecordsDepartment;
        string ambulatoryService = objPmJayHospBO.ambulatoryService;
        string patientAttendantFacility = objPmJayHospBO.patientAttendantFacility;
        string diagnosticCentreRadiologyBasic = objPmJayHospBO.diagnosticCentreRadiologyBasic;
        string diagnosticCentreRadiologyAdvanced = objPmJayHospBO.diagnosticCentreRadiologyAdvanced;
        string diagnosticCentreClinicalLabAndDiagnostics = objPmJayHospBO.diagnosticCentreClinicalLabAndDiagnostics;
        string ent = objPmJayHospBO.ent;
        string generalMedicine = objPmJayHospBO.generalMedicine;
        string ophthalmology = objPmJayHospBO.ophthalmology;
        string obstetricsAndGynecology = objPmJayHospBO.obstetricsAndGynecology;
        string chestDiseasesAndRespiratoryMedicine = objPmJayHospBO.chestDiseasesAndRespiratoryMedicine;
        string radiationOncology = objPmJayHospBO.radiationOncology;
        string surgicalOncology = objPmJayHospBO.surgicalOncology;
        string medicalOncology = objPmJayHospBO.medicalOncology;
        string cardiology = objPmJayHospBO.cardiology;
        string nephrology = objPmJayHospBO.nephrology;
        string nonatalogy = objPmJayHospBO.nonatalogy;
        string neurology = objPmJayHospBO.neurology;
        string generalSurgery = objPmJayHospBO.generalSurgery;
        string cardioThoracicSurgery = objPmJayHospBO.cardioThoracicSurgery;
        string paediatricSurgery = objPmJayHospBO.paediatricSurgery;
        string genitourinarySurgery = objPmJayHospBO.genitourinarySurgery;
        string neuroSurgery = objPmJayHospBO.neuroSurgery;
        string burnsPlasticReconstructiveSurgery = objPmJayHospBO.burnsPlasticReconstructiveSurgery;
        string dentalSurgery = objPmJayHospBO.dentalSurgery;
        string polytrauma = objPmJayHospBO.polytrauma;
        string medicalInfrastructure = objPmJayHospBO.medicalInfrastructure;
        string itInfrastructure = objPmJayHospBO.itInfrastructure;
        string operationTheatre = objPmJayHospBO.operationTheatre;
        string emergencyOperatingTheatre = objPmJayHospBO.emergencyOperatingTheatre;
        string intensiveCareUnit = objPmJayHospBO.intensiveCareUnit;
        string medicalRecords = objPmJayHospBO.medicalRecords;
        string receptionAndBillingTieup = objPmJayHospBO.receptionAndBillingTieup;
        string laboratoryServicesTieup = objPmJayHospBO.laboratoryServicesTieup;
        string storesTieup = objPmJayHospBO.storesTieup;
        string wardsTieup = objPmJayHospBO.wardsTieup;
        string diagnosticCentresRadiologyBasicTieup = objPmJayHospBO.diagnosticCentresRadiologyBasicTieup;
        string environmentAndSanitationAndWaterSupplyTieup = objPmJayHospBO.environmentAndSanitationAndWaterSupplyTieup;
        string sterilisationTieup = objPmJayHospBO.sterilisationTieup;
        string emergencyFirstAidTieup = objPmJayHospBO.emergencyFirstAidTieup;
        string dentalClinicTieup = objPmJayHospBO.dentalClinicTieup;
        string linenAndLaundryTieup = objPmJayHospBO.linenAndLaundryTieup;
        string physiotherapyTieup = objPmJayHospBO.physiotherapyTieup;
        string bloodBankTieup = objPmJayHospBO.bloodBankTieup;
        string patientAttendantFacilityTieup = objPmJayHospBO.patientAttendantFacilityTieup;
        string dietAndKitchenFacilityTieup = objPmJayHospBO.dietAndKitchenFacilityTieup;
        string dietAndKitchenFacility = objPmJayHospBO.dietAndKitchenFacility;
        string pharmacyTieup = objPmJayHospBO.pharmacyTieup;
        string ambulanceServicesTieup = objPmJayHospBO.ambulanceServicesTieup;
        string medicalGasesAndManifoldRoomTieup = objPmJayHospBO.medicalGasesAndManifoldRoomTieup;
        string powerBackUpTieup = objPmJayHospBO.powerBackUpTieup;
        string airConditionSystemTieup = objPmJayHospBO.airConditionSystemTieup;
        string basicSignagesTieup = objPmJayHospBO.basicSignagesTieup;
        string waitingAreaWithPublicUtilitiesTieup = objPmJayHospBO.waitingAreaWithPublicUtilitiesTieup;

        dt.Rows.Add(hospCode, stateLgdCode, districtLgdCode, standardisedArchitecturalDesign, fireFightingSystem, bioMedicalWasteManagement, dutyStaffRoom, cattleTrapAtEntranceAndExit, areaOrBed, backUpElectrcitySupply, numberofFloors, liftProvision, rampProvision, totalBedStrength, numberofInPatientBeds, fullyEquipedOperationTheatre, opd, hdu, generalWard, existenceOfIcuWithAC, casualty, labourRoom, bloodBank, cssd, linenAndLaundry, stores, medicalRecordsDepartment, ambulatoryService, patientAttendantFacility, diagnosticCentreRadiologyBasic, diagnosticCentreRadiologyAdvanced, diagnosticCentreClinicalLabAndDiagnostics, ent, generalMedicine, ophthalmology, obstetricsAndGynecology, chestDiseasesAndRespiratoryMedicine, radiationOncology, surgicalOncology, medicalOncology, cardiology, nephrology, nonatalogy, neurology, generalSurgery, cardioThoracicSurgery, paediatricSurgery, genitourinarySurgery, neuroSurgery, burnsPlasticReconstructiveSurgery, dentalSurgery, polytrauma, medicalInfrastructure, itInfrastructure, operationTheatre, emergencyOperatingTheatre, intensiveCareUnit, medicalRecords, receptionAndBillingTieup, laboratoryServicesTieup, storesTieup, wardsTieup, diagnosticCentresRadiologyBasicTieup, environmentAndSanitationAndWaterSupplyTieup, sterilisationTieup, emergencyFirstAidTieup, dentalClinicTieup, linenAndLaundryTieup, physiotherapyTieup, bloodBankTieup, patientAttendantFacilityTieup, dietAndKitchenFacilityTieup, dietAndKitchenFacility, pharmacyTieup, ambulanceServicesTieup, medicalGasesAndManifoldRoomTieup, powerBackUpTieup, airConditionSystemTieup, basicSignagesTieup, waitingAreaWithPublicUtilitiesTieup);

        return dt;
    }

    public DataTable getPmjayResponse(string entitycode)
    {
        DataTable dtTable = null;
        objPmJayDAL = new PmJayDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objPmJayDAL.getPmjayResponse(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return dtTable;
    }

    public bool RePushPmjayResponse(string entitycode,string response)
    {
        objPmJayDAL = new PmJayDAL();
        bool flag = false;
        try
        {
            flag= objPmJayDAL.RePushPmjayResponse(entitycode, response);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPmJayDAL = null;
        }
        return flag;
    }
}