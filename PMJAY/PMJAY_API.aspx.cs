using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Threading;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Configuration;
using System.Text;
using System.Net;
using System.IO;
using System.Security.Authentication;

public partial class PMJAY_PMJAY_API : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    string entitycode = string.Empty;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    string REST_SERVICE_MNP_DATA_URI =string.Empty;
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

    #endregion

    #region EVENT METHODS

    private void setPmJayURL()
    {
        if (optLiveLink.Checked == true)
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
            plainClientCredentials = QPM_USERNAME_TEST + ":" + QPM_PASSWORD_TEST;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            LBLmsg.Text = "";
            
            if (!IsPostBack)
            {
                DataTable dt = new DataTable();
                dt = getDataPackage();
                string sampleJsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);
                LBLPackageJson.Text = sampleJsonPackage;

                dt = new DataTable();
                dt = getDataTransaction();
                LBLTransJson.Text = DataTableToJSONWithJavaScriptSerializer(dt);

                dt = new DataTable();
                dt = getDataCheckWallet();
                LBLCheckWalletJson.Text = DataTableToJSONWithJavaScriptSerializer(dt);

                dt = new DataTable();
                dt = getDataFacility();
                LBLHospitalJson.Text = DataTableToJSONWithJavaScriptSerializer(dt);

                dt = new DataTable();
                dt = getDataManPower();
                LBLManPowerJson.Text = DataTableToJSONWithJavaScriptSerializer(dt);
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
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

    private string getHeadersWithClientCredentials()
    {
        string accessToken = string.Empty;
        try
        {            
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            ASCIIEncoding encoding = new ASCIIEncoding();
            HttpWebResponse response = null;
            
            string authInfoEnc = Convert.ToBase64String(Encoding.Default.GetBytes(plainClientCredentials));

            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(AUTH_SERVER_URI + QPM_PASSWORD_GRANT);
            request.Method = "POST";
            request.Accept = "application/json";

            request.Headers.Add("Authorization", "Basic " + authInfoEnc);
            request.Headers.Add("ContentType", "application/json");

            const SslProtocols _Tls12 = (SslProtocols)0x00000C00;
            const SecurityProtocolType Tls12 = (SecurityProtocolType)_Tls12;
            ServicePointManager.SecurityProtocol = Tls12;

            response = ((HttpWebResponse)(request.GetResponse()));

            string responseData = new StreamReader(response.GetResponseStream()).ReadToEnd();
            response.Close();

            if (!string.IsNullOrEmpty(responseData))
            {
                Dictionary<string, object> authToken = serializer.Deserialize<Dictionary<string, object>>(responseData);

                if (!string.IsNullOrEmpty(authToken["access_token"].ToString()))
                {
                    accessToken = authToken["access_token"].ToString();
                }
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("getHeadersWithClientCredentials() ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("getHeadersWithClientCredentials() ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {

        }
        return accessToken;
    }


    public DataTable getDataPackage()
    {
        string jsonPackage = "{ \"stateLgdCode\": \"33\"," +
                          "\"packageId\": \"H_1000\"," +
                          "\"nhpmPackageId\": \"M100001\"," +
                          "\"packageName\": \"GENERAL\"," +
                          "\"specialityCode\": \"M1\"," +
                          "\"noOfDaysHospitalization\": \"11\"," +
                          "\"packageBasePrice\": \"1000\"," +
                          "\"preAuthRequired\": \"no\"," +
                          "\"reservedForPublicFacilities\": \"YES\"," +
                          "\"packageType\": \"secondary\"," +
                          "\"packageUpdateDate\": \"2018-09-26 12:10:28\"" +
                       "}";

        DataTable dt = new DataTable();
        dt.Columns.Add("stateLgdCode", typeof(string));
        dt.Columns.Add("packageId", typeof(string));
        dt.Columns.Add("nhpmPackageId", typeof(string));
        dt.Columns.Add("packageName", typeof(string));
        dt.Columns.Add("specialityCode", typeof(string));
        dt.Columns.Add("noOfDaysHospitalization", typeof(string));
        dt.Columns.Add("packageBasePrice", typeof(string));
        dt.Columns.Add("preAuthRequired", typeof(string));
        dt.Columns.Add("reservedForPublicFacilities", typeof(string));
        dt.Columns.Add("packageType", typeof(string));
        dt.Columns.Add("packageUpdateDate", typeof(string));

        dt.Rows.Add("33", "H_1000", "M100001", "GENERAL", "M1", "11", "1000", "no", "YES", "secondary", "2018-09-26 12:10:28");

        return dt;
    }

    private void testPackageMstService(String tokenInfo)
    {
        try
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            ASCIIEncoding encoding = new ASCIIEncoding();

            //DataTable dt = new DataTable();
            //dt = getDataPackage();
            //string sampleJsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);
            //LBLJson.Text = sampleJsonPackage;

            string jsonPackage = txtJson.Text.Trim();

            byte[] dataPackage = encoding.GetBytes(jsonPackage);

            HttpWebRequest requestPackage = (HttpWebRequest)HttpWebRequest.Create(REST_SERVICE_PKG_DATA_URI + QPM_ACCESS_TOKEN + tokenInfo);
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
                LBLmsg.Text = responseDataPackage_json["message"].ToString();
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("testPackageMstService() ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("testPackageMstService() ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {

        }
    }       

    protected void btnPackageService_ServerClick(object sender, EventArgs e)
    {
        try
        {
            setPmJayURL();
            LBLApiName.Text = "Update Package API";
            string accessToken = getHeadersWithClientCredentials();
            if (!String.IsNullOrEmpty(accessToken))
            {
                testPackageMstService(accessToken);
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("btnPackageService_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("btnPackageService_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {

        }
    }


    public DataTable getDataPackageVO()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("packageId", typeof(string));
        dt.Columns.Add("packageName", typeof(string));
        dt.Columns.Add("packageAmount", typeof(string));
        dt.Columns.Add("approvedAmount", typeof(string));   

        dt.Rows.Add("S100001", "SECONDARY", "1000", "2000");
        dt.Rows.Add("S100002", "TERITIARY", "3000", "4000");

        return dt;
    }

    public DataTable getDataTransaction()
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

        DataTable dtPackageVo = new DataTable();
        dtPackageVo = getDataPackageVO();

        //string jsonPackageVo = "[{\"packageId\": \"P15\",\"packageName\": \"TERITIARY\",\"packageAmount\": \"3000\",\"approvedAmount\": \"4000\"}]";

        dt.Rows.Add("33", "M222", "H0100", "RS556", "RSBY", "123", "F123", "sireesha", "89", "FEMALE", dtPackageVo, "D555", "BP", "2018-09-26 15:25:30", "2018-09-26 15:25:30", "2018-09-26 15:25:30", "doc123", "SRILEKHA", "MD", "5000" , "PREAUTH_INIT", "2018-09-27 12:25:30", "no", "N","N");

        return dt;
    }

    private void testTransactionService(String tokenInfo)
    {
        try
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            ASCIIEncoding encoding = new ASCIIEncoding();

            //DataTable dt = new DataTable();
            //dt = getDataTransaction();
            //string jsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);

            string jsonPackage = txtJson.Text.Trim();

            byte[] dataPackage = encoding.GetBytes(jsonPackage);

            HttpWebRequest requestPackage = (HttpWebRequest)HttpWebRequest.Create(REST_SERVICE_TRN_DATA_URI  + QPM_ACCESS_TOKEN + tokenInfo);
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
                LBLmsg.Text = responseDataPackage_json["message"].ToString();
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("testTransactionService() ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("testTransactionService() ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {

        }
    }

    protected void btnTransactionService_ServerClick(object sender, EventArgs e)
    {
        try
        {
            setPmJayURL();
            LBLApiName.Text = "Update Transaction API";
            string accessToken = getHeadersWithClientCredentials();
            if (!String.IsNullOrEmpty(accessToken))
            {
                testTransactionService(accessToken);
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("btnTransactionService_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("btnTransactionService_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {

        }
    }


    public DataTable getDataFacility()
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

        dt.Rows.Add("33", "510", "H0100", "CMCHISTNHOSPITAL", "empanelled", "2018-09-27 11:21:51", "2018-09-27 11:21:51", "PRIVATE", "AZZ55", "CHENNAI", "CHEN123", "CHN123", "600010", "MULTI", "2018", "DH", "AVEPA1213P", "CMCHIS", "CMCHIS", "TN27092018", "2018-09-27 11:21:51", "PRIVATE", "CMCHIS", "", "999999999", "CMCHIS@GMAIL.COM", "", "", "999999999", "", "", "2018-09-27 11:21:51", "", "", "", "215", "110", "50");
        //dt.Rows.Add("33", "510", "9709", "CMCHISTNHOSPITAL", "Empanelled", "2018-09-27 11:21:51", "", "PRIVATE", "", "", "", "", "", "MULTI", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "215", "110", "50");

        return dt;
    }

    private void testFacilityListService(String tokenInfo)
    {
        try
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            ASCIIEncoding encoding = new ASCIIEncoding();

            //DataTable dt = new DataTable();
            //dt = getDataFacility();
            //string jsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);

            string jsonPackage = txtJson.Text.Trim();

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
                LBLmsg.Text = responseDataPackage_json["message"].ToString();
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("testFacilityListService() ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("testFacilityListService() ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {

        }
    }

    protected void btnHospitalService_ServerClick(object sender, EventArgs e)
    {
        try
        {
            setPmJayURL();
            LBLApiName.Text = "Update Hospital API";
            string accessToken = getHeadersWithClientCredentials();
            if (!String.IsNullOrEmpty(accessToken))
            {
                testFacilityListService(accessToken);
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("btnHospitalService_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("btnHospitalService_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {

        }
    }


    public DataTable getDataCheckWallet()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("stateLgdCode", typeof(string));
        dt.Columns.Add("nhpmBeneficiarySrcId", typeof(string));
        dt.Columns.Add("nhpmBeneficiaryFamilyId", typeof(string));
        dt.Columns.Add("nhpmSchemeRenewalId", typeof(string));
        dt.Columns.Add("requestedAmount", typeof(string));

        dt.Rows.Add("33", "RSBY", "F123", "123", "50000");

        return dt;
    }


    private void testWalletService(String tokenInfo)
    {
        try
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            ASCIIEncoding encoding = new ASCIIEncoding();

            //DataTable dt = new DataTable();
            //dt = getDataCheckWallet();
            //string jsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);

            string jsonPackage = txtJson.Text.Trim();

            byte[] dataPackage = encoding.GetBytes(jsonPackage);

            HttpWebRequest requestPackage = (HttpWebRequest)HttpWebRequest.Create(REST_SERVICE_WALLET_DATA_URI + QPM_ACCESS_TOKEN + tokenInfo);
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
                LBLmsg.Text = responseDataPackage_json["message"].ToString();
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("testWalletService() ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("testWalletService() ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {

        }
    }

    protected void btnCheckWalletService_ServerClick(object sender, EventArgs e)
    {
        try
        {
            setPmJayURL();
            LBLApiName.Text = "Check Wallet API";
            string accessToken = getHeadersWithClientCredentials();
            if (!String.IsNullOrEmpty(accessToken))
            {
                testWalletService(accessToken);
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("btnCheckWalletService_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("btnCheckWalletService_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {

        }
    }


    public DataTable getDataManPowerSubList()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("expertRegNo", typeof(string));
        dt.Columns.Add("expertiseType", typeof(string));
        dt.Columns.Add("expertName", typeof(string));
        dt.Columns.Add("expertEmail", typeof(string));
        dt.Columns.Add("expertMobileNo", typeof(string));
        dt.Columns.Add("expertExperience", typeof(string));
        dt.Columns.Add("expertHighestQualification", typeof(string));
        dt.Columns.Add("expert_Active_YN", typeof(string));

        dt.Rows.Add("R123", "A", "sarala", "sarala@gmail.com", "7878898978","10", "MBBS","Y");

        return dt;
    }

    public DataTable getDataManPower()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("stateLgdCode", typeof(string));
        dt.Columns.Add("hospCode", typeof(string));
        dt.Columns.Add("districtLgdCode", typeof(string));
        dt.Columns.Add("manpower", typeof(DataTable));

        DataTable dtmanpower = new DataTable();
        dtmanpower = getDataManPowerSubList();

        dt.Rows.Add("33", "H0099", "510", dtmanpower);

        return dt;
    }

    private void testManPowerService(String tokenInfo)
    {
        try
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            ASCIIEncoding encoding = new ASCIIEncoding();

            //DataTable dt = new DataTable();
            //dt = getDataManPower();
            //string jsonPackage = DataTableToJSONWithJavaScriptSerializer(dt);

            string jsonPackage = txtJson.Text.Trim();

            byte[] dataPackage = encoding.GetBytes(jsonPackage);

            HttpWebRequest requestPackage = (HttpWebRequest)HttpWebRequest.Create(REST_SERVICE_MNP_DATA_URI + QPM_ACCESS_TOKEN + tokenInfo);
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
                LBLmsg.Text = responseDataPackage_json["message"].ToString();                
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("testManPowerService() ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("testManPowerService() ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {

        }
    }

    protected void btnManPowerService_ServerClick(object sender, EventArgs e)
    {
        try
        {
            setPmJayURL();
            LBLApiName.Text = "Update Manpower API";
            string accessToken = getHeadersWithClientCredentials();
            if (!String.IsNullOrEmpty(accessToken))
            {
                testManPowerService(accessToken);
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("btnManPowerService_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString();
            appErr.Err_Log_Write("btnManPowerService_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {

        }
    }

    #endregion


}
