using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization.Json;
//using System.Web.Script.Serialization;
using System.Text;
using System.Web.Http;
using Nancy.Json;
using RN.CLAIM_BOL;
using RN.CLAIM_COMMON;
using Newtonsoft.Json;

namespace WEBAPI.Controllers
{
    public class PREAUTHController : ApiController
    {
        // GET api/<controller>
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<controller>/5
        
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/getPreAuthInfo")]
        public HttpResponseMessage getPreAuthInfo(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            getPreAuthInfo objPreAuthInfo = null;
            DataTable dt = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objPreAuthInfo = new getPreAuthInfo();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objPreAuthInfo = JsonConvert.DeserializeObject<getPreAuthInfo>(value);

                obj = new PREAUTH();
                dt=obj.getPreAuthInfo(objPreAuthInfo.policyno, objPreAuthInfo.entitycode);
                response= Utils.Serialize(dt);
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "getPreAuthInfo");
            }
             return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/FillPreAuth")]
        public HttpResponseMessage FillPreAuth(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            FillPreAuth objFillPreAuth = null;
            DataTable dt = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objFillPreAuth = new FillPreAuth();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objFillPreAuth = JsonConvert.DeserializeObject<FillPreAuth>(value);
                //FillPreAuth(string memberid, string entitycode, string status, string claimsubmit, string claimhistory)
                obj = new PREAUTH();
                dt = obj.FillPreAuth(objFillPreAuth.memberid, objFillPreAuth.entitycode, objFillPreAuth.status, objFillPreAuth.claimsubmit, objFillPreAuth.claimhistory);
                response = Utils.Serialize(dt);
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "FillPreAuth");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/FillAdvanceSearchGridView")]
        public HttpResponseMessage FillAdvanceSearchGridView(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            FillAdvanceSearchGridView objFillAdvanceSearchGridView = null;
            DataTable dt = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objFillAdvanceSearchGridView = new FillAdvanceSearchGridView();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objFillAdvanceSearchGridView = JsonConvert.DeserializeObject<FillAdvanceSearchGridView>(value);
                //FillPreAuth(string memberid, string entitycode, string status, string claimsubmit, string claimhistory)
                obj = new PREAUTH();
                dt = obj.FillAdvanceSearchGridView(objFillAdvanceSearchGridView.hospcode, objFillAdvanceSearchGridView.tablename, objFillAdvanceSearchGridView.status, objFillAdvanceSearchGridView.username, objFillAdvanceSearchGridView.refno, objFillAdvanceSearchGridView.calender1, objFillAdvanceSearchGridView.calender2, objFillAdvanceSearchGridView.calender3, objFillAdvanceSearchGridView.package);
                response = Utils.Serialize(dt);
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "FillAdvanceSearchGridView");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/SendPreAuthRequest")]
        public HttpResponseMessage SendPreAuthRequest(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            preauthclass objpreauthclass = null;
            // DataTable dt = null;
            string refno = string.Empty;
            preauthclassResponse objresponse = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objpreauthclass = new preauthclass();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objpreauthclass = JsonConvert.DeserializeObject<preauthclass>(value);
                //FillPreAuth(string memberid, string entitycode, string status, string claimsubmit, string claimhistory)
                obj = new PREAUTH();
                refno = obj.SendPreAuthRequest(objpreauthclass);
                objresponse = new preauthclassResponse();
                objresponse.refno = refno;
                objresponse.status = "success";
                //response = Utils.Serialize(dt);
            }
            catch (Exception ex)
            {
                objresponse.refno = refno;
                objresponse.status = "Failed";
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "SendPreAuthRequest");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/SendPreAuthReRequest")]
        public HttpResponseMessage SendPreAuthReRequest(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            preauthclass objpreauthclass = null;
            // DataTable dt = null;
            string refno = string.Empty;
            preauthclassResponse objresponse = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objpreauthclass = new preauthclass();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objpreauthclass = JsonConvert.DeserializeObject<preauthclass>(value);
                //FillPreAuth(string memberid, string entitycode, string status, string claimsubmit, string claimhistory)
                obj = new PREAUTH();
                 obj.SendPreAuthReRequest(objpreauthclass);
                objresponse = new preauthclassResponse();
                objresponse.refno = refno;
                objresponse.status = "success";
                //response = Utils.Serialize(dt);
            }
            catch (Exception ex)
            {
                objresponse.refno = refno;
                objresponse.status = "Failed";
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "SendPreAuthReRequest");
            }
            return request.CreateResponse(responsestatus, objresponse);

        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdateBrowser")]
        public HttpResponseMessage UpdateBrowser(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            browser objbrowser = null;
            // DataTable dt = null;
            string refno = string.Empty;
            preauthclassResponse objresponse = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objbrowser = new browser();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objbrowser = JsonConvert.DeserializeObject<browser>(value);
                //FillPreAuth(string memberid, string entitycode, string status, string claimsubmit, string claimhistory)
                obj = new PREAUTH();
                obj.UpdateBrowser(objbrowser);
                objresponse = new preauthclassResponse();
                objresponse.refno = refno;
                objresponse.status = "success";
                //response = Utils.Serialize(dt);
            }
            catch (Exception ex)
            {
                objresponse.refno = refno;
                objresponse.status = "Failed";
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdateBrowser");
            }
            return request.CreateResponse(responsestatus, objresponse);

        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdateBrowserHistory")]
        public HttpResponseMessage UpdateBrowserHistory(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            browser objbrowser = null;
            // DataTable dt = null;
            string refno = string.Empty;
            preauthclassResponse objresponse = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objbrowser = new browser();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objbrowser = JsonConvert.DeserializeObject<browser>(value);
                //FillPreAuth(string memberid, string entitycode, string status, string claimsubmit, string claimhistory)
                obj = new PREAUTH();
                obj.UpdateBrowserHistory(objbrowser);
                objresponse = new preauthclassResponse();
                objresponse.refno = refno;
                objresponse.status = "success";
                //response = Utils.Serialize(dt);
            }
            catch (Exception ex)
            {
                objresponse.refno = refno;
                objresponse.status = "Failed";
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdateBrowserHistory");
            }
            return request.CreateResponse(responsestatus, objresponse);

        }

        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetBrowserDataByRefNo")]
        public HttpResponseMessage GetBrowserDataByRefNo(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;            
            DataTable dt = null;
            preauthclassResponse objresponse = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objresponse = JsonConvert.DeserializeObject<preauthclassResponse>(value);
                obj = new PREAUTH();
                dt = obj.GetBrowserDataByRefNo(objresponse.refno);
                response = Utils.Serialize(dt);
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetBrowserDataByRefNo");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetTpaResponse")]
        public HttpResponseMessage GetTpaResponse(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
           // DataTable dt = null;
            preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
                objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                obj = new PREAUTH();
                response = obj.GetTpaResponse(objcommon.refno, objcommon.historyid);
                //response = Utils.Serialize(dt);
                objresponse.status = response;
                objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetTpaResponse");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/getHistory")]
        public HttpResponseMessage getHistory(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
             DataTable dt = null;
            //preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
                //objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                obj = new PREAUTH();
                dt = obj.getHistory(objcommon.refno, objcommon.historyid);
                response = Utils.Serialize(dt);
               // objresponse.status = response;
               // objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "getHistory");
            }
            return request.CreateResponse(responsestatus, response);
        }

        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetTPAHistory")]
        public HttpResponseMessage GetTPAHistory(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            //preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
                //objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                obj = new PREAUTH();
                dt = obj.GetTPAHistory(objcommon.refno);
                response = Utils.Serialize(dt);
                // objresponse.status = response;
                // objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetTPAHistory");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetPreauthValidation")]
        public HttpResponseMessage GetPreauthValidation(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            //preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
                //objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                obj = new PREAUTH();
                dt = obj.GetPreauthValidation(objcommon.refno, objcommon.historyid);
                response = Utils.Serialize(dt);
                // objresponse.status = response;
                // objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetPreauthValidation");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/FillReportGridView")]
        public HttpResponseMessage FillReportGridView(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            //preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
                //objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                obj = new PREAUTH();
                dt = obj.FillReportGridView(objcommon.refno, objcommon.historyid);
                response = Utils.Serialize(dt);
                // objresponse.status = response;
                // objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "FillReportGridView");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetBrowserFiles")]
        public HttpResponseMessage GetBrowserFiles(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            //preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
                //objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                obj = new PREAUTH();
                dt = obj.GetBrowserFiles(objcommon.refno);
                response = Utils.Serialize(dt);
                // objresponse.status = response;
                // objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetBrowserFiles");
            }
            return request.CreateResponse(responsestatus, response);
        }

        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdateInsertCGHSPreauthValidation")]
        public HttpResponseMessage UpdateInsertCGHSPreauthValidation(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            preauthclassResponse objresponse = null;
            CGHSPreauthValidation objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new CGHSPreauthValidation();
                //objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<CGHSPreauthValidation>(value);
                obj = new PREAUTH();                
                obj.UpdateInsertCGHSPreauthValidation(objcommon.userid,objcommon.valRemarks,objcommon.refno,objcommon.hid,objcommon.isexist,objcommon.cancellationType);
               // response = Utils.Serialize(dt);
                 objresponse.status = "Success";
                objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdateInsertCGHSPreauthValidation");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }

        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdateInsertTPADetailsHistoryTable")]
        public HttpResponseMessage UpdateInsertTPADetailsHistoryTable(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            preauthclassResponse objresponse = null;
            TPADetailsHistoryTable objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new TPADetailsHistoryTable();
                //objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<TPADetailsHistoryTable>(value);
                obj = new PREAUTH();
                obj.UpdateInsertTPADetailsHistoryTable(objcommon.preauth_status, objcommon.refno, objcommon.hid,objcommon.cancellationType);
                // response = Utils.Serialize(dt);
                objresponse.status = "Success";
                objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdateInsertTPADetailsHistoryTable");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }

        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetNewsForTPA")]
        public HttpResponseMessage GetNewsForTPA(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            //preauthclassResponse objresponse = null;
           // TPADetailsHistoryTable objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
               // objcommon = new TPADetailsHistoryTable();
                //objresponse = new preauthclassResponse();
             //   string value = request.Content.ReadAsStringAsync().Result.Trim();
              //  objcommon = JsonConvert.DeserializeObject<TPADetailsHistoryTable>(value);
                obj = new PREAUTH();
                dt= obj.GetNewsForTPA();
                 response = Utils.Serialize(dt);
                //objresponse.status = "Success";
               // objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetNewsForTPA");
            }
            return request.CreateResponse(responsestatus, response);
        }

        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetPPNInternalMessage")]
        public HttpResponseMessage GetPPNInternalMessage(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            //preauthclassResponse objresponse = null;
            GetPPNInternalMessage objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                 objcommon = new GetPPNInternalMessage();
                //objresponse = new preauthclassResponse();
                 string value = request.Content.ReadAsStringAsync().Result.Trim();
                 objcommon = JsonConvert.DeserializeObject<GetPPNInternalMessage>(value);
                obj = new PREAUTH();
                dt = obj.GetPPNInternalMessage(objcommon.refno, objcommon.entitycode, objcommon.msgtype);
                response = Utils.Serialize(dt);
                //objresponse.status = "Success";
                // objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetPPNInternalMessage");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetPPNInternalMessageMIS")]
        public HttpResponseMessage GetPPNInternalMessageMIS(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            //preauthclassResponse objresponse = null;
            GetPPNInternalMessageMIS objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new GetPPNInternalMessageMIS();
                //objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<GetPPNInternalMessageMIS>(value);
                obj = new PREAUTH();
                dt = obj.GetPPNInternalMessageMIS(objcommon.entitycode, objcommon.msgtype, objcommon.fromdt, objcommon.enddt, objcommon.zone);
                response = Utils.Serialize(dt);
                //objresponse.status = "Success";
                // objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetPPNInternalMessageMIS");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdatePPNPatAddInfo")]
        public HttpResponseMessage UpdatePPNPatAddInfo(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
           // DataTable dt = null;
            preauthclassResponse objresponse = null;
            preauthclass objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthclass();
                objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthclass>(value);
                string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
               // dt = 
                    obj.UpdatePPNPatAddInfo(objcommon, hid);
               // response = Utils.Serialize(dt);
                objresponse.status = "Success";
                 objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdatePPNPatAddInfo");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdateFieldDoctorInfo")]
        public HttpResponseMessage UpdateFieldDoctorInfo(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            // DataTable dt = null;
            preauthclassResponse objresponse = null;
            preauthclass objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthclass();
                objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthclass>(value);
                string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                // dt = 
                obj.UpdateFieldDoctorInfo(objcommon.REMARKS,objcommon );
                // response = Utils.Serialize(dt);
                objresponse.status = "Success";
                objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdateFieldDoctorInfo");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetPPNMsgStatus")]
        public HttpResponseMessage GetPPNMsgStatus(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            //preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
               // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt =  obj.GetPPNMsgStatus(objcommon.refno);
                 response = Utils.Serialize(dt);
               // objresponse.status = "Success";
               // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetPPNMsgStatus");
            }
            return request.CreateResponse(responsestatus, response);
        }

        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/fillFieldDoctorPreauth")]
        public HttpResponseMessage fillFieldDoctorPreauth(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            //preauthclassResponse objresponse = null;
            FieldDoctorPreauth objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new FieldDoctorPreauth();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<FieldDoctorPreauth>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.fillFieldDoctorPreauth(objcommon.entitytype,objcommon.entitycode, objcommon.userRole, objcommon.searchType, objcommon.userid,objcommon.searchStr, objcommon.hospcode, objcommon.tpazone);
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "fillFieldDoctorPreauth");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdatePPNPatMsgStatus")]
        public HttpResponseMessage UpdatePPNPatMsgStatus(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            //DataTable dt = null;
            preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
                 objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
               // dt = 
                    obj.UpdatePPNPatMsgStatus(objcommon.refno);
               // response = Utils.Serialize(dt);
                 objresponse.status = "Success";
                 objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "fillFieldDoctorPreauth");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdateInsertPPNInternalMessage")]
        public HttpResponseMessage UpdateInsertPPNInternalMessage(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            //DataTable dt = null;
            preauthclassResponse objresponse = null;
            InternalMessage objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new InternalMessage();
                objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<InternalMessage>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                // dt = 
                obj.UpdateInsertPPNInternalMessage(objcommon.refno, objcommon.entitycode, objcommon.hid, objcommon.subject, objcommon.message, objcommon.userrole,objcommon.userid, objcommon.msgtype);
                // response = Utils.Serialize(dt);
                objresponse.status = "Success";
                objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdateInsertPPNInternalMessage");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetEmergencyData")]
        public HttpResponseMessage GetEmergencyData(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            //preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.GetEmergencyData(objcommon.refno);
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetEmergencyData");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetPreAuthData")]
        public HttpResponseMessage GetPreAuthData(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            GetPPNInternalMessage objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new GetPPNInternalMessage();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<GetPPNInternalMessage>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                ds = obj.GetPreAuthData(objcommon.refno, objcommon.entitycode, objcommon.msgtype);
                dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetPreAuthData");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/getCommeteeApprvd")]
        public HttpResponseMessage getCommeteeApprvd(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            GetPPNInternalMessage objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new GetPPNInternalMessage();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<GetPPNInternalMessage>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                response = obj.getCommeteeApprvd(objcommon.refno, objcommon.entitycode);
                //dt = ds.Tables[0];
               // response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "getCommeteeApprvd");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/FillTPAClaimsGridView")]
        public HttpResponseMessage FillTPAClaimsGridView(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            FillHOSPClaimsGridView objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new FillHOSPClaimsGridView();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<FillHOSPClaimsGridView>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.FillTPAClaimsGridView(objcommon.entitycode, objcommon.tablename, objcommon.username, objcommon.tpaname, objcommon.issearch);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "FillTPAClaimsGridView");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/FillHOSPClaimsGridView")]
        public HttpResponseMessage FillHOSPClaimsGridView(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            FillHOSPClaimsGridView objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new FillHOSPClaimsGridView();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<FillHOSPClaimsGridView>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.FillHOSPClaimsGridView(objcommon.entitycode, objcommon.tablename, objcommon.username, objcommon.tpaname, objcommon.issearch);
                //dt = ds.Tables[0];
                 response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "FillHOSPClaimsGridView");
            }
            return request.CreateResponse(responsestatus, response);
        }

        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/FillPreAuthGridView")]
        public HttpResponseMessage FillPreAuthGridView(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            FillPreAuthGridView objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new FillPreAuthGridView();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<FillPreAuthGridView>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.FillPreAuthGridView(objcommon.getview, objcommon.datequery, objcommon.searchQuery, objcommon.selectQuery, objcommon.Provoider, objcommon.ProvoiderIndex, objcommon.name);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "FillPreAuthGridView");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetOwnerTypeDAL")]
        public HttpResponseMessage GetOwnerTypeDAL(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            getPreAuthInfo objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new getPreAuthInfo();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<getPreAuthInfo>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.GetOwnerTypeDAL(objcommon.entitycode);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetOwnerTypeDAL");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetTPAOwnerTypeDAL")]
        public HttpResponseMessage GetTPAOwnerTypeDAL(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            getPreAuthInfo objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new getPreAuthInfo();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<getPreAuthInfo>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.GetTPAOwnerTypeDAL(objcommon.entitycode);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetTPAOwnerTypeDAL");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetTPAOwnerTypeDAL")]
        public HttpResponseMessage GetPeratuhInbox(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            GetPeratuhInbox objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new GetPeratuhInbox();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<GetPeratuhInbox>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.GetPeratuhInbox(objcommon.hospCode,objcommon.btnType,objcommon.entitycode);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetPeratuhInbox");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetPeratuhInbox_RTA")]
        public HttpResponseMessage GetPeratuhInbox_RTA(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            GetPeratuhInbox objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new GetPeratuhInbox();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<GetPeratuhInbox>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.GetPeratuhInbox_RTA(objcommon.hospCode, objcommon.btnType, objcommon.entitycode,objcommon.tpazone);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetPeratuhInbox_RTA");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetPeratuhInboxSearch")]
        public HttpResponseMessage GetPeratuhInboxSearch(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            GetPeratuhInbox objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new GetPeratuhInbox();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<GetPeratuhInbox>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.GetPeratuhInboxSearch(objcommon.hospCode, objcommon.refno, objcommon.name, objcommon.urnno, objcommon.cardno, objcommon.entitycode);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetPeratuhInboxSearch");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/GetPeratuhInboxSearch_RTA")]
        public HttpResponseMessage GetPeratuhInboxSearch_RTA(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            GetPeratuhInbox objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new GetPeratuhInbox();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<GetPeratuhInbox>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.GetPeratuhInboxSearch_RTA(objcommon.hospCode, objcommon.refno, objcommon.name, objcommon.urnno, objcommon.cardno, objcommon.entitycode, objcommon.tpazone);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetPeratuhInboxSearch_RTA");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/Updatepatientinfodetails")]
        public HttpResponseMessage Updatepatientinfodetails(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
                 objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                 obj.Updatepatientinfodetails(objcommon.refno);
                //dt = ds.Tables[0];
                //response = Utils.Serialize(dt);
                 objresponse.status = "Success";
                objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "Updatepatientinfodetails");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/messagebox")]
        public HttpResponseMessage messagebox(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            //preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.messagebox(objcommon.refno);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                // objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "GetPeratuhInboxSearch_RTA");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/InsertMessageboxDetails")]
        public HttpResponseMessage InsertMessageboxDetails(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            preauthclassResponse objresponse = null;
            InternalMessage objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new InternalMessage();
                objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<InternalMessage>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                obj.InsertMessageboxDetails(objcommon.refno,objcommon.message, objcommon.userid);
                //dt = ds.Tables[0];
                //response = Utils.Serialize(dt);
                objresponse.status = "Success";
                objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "InsertMessageboxDetails");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdateMessageboxDetails")]
        public HttpResponseMessage UpdateMessageboxDetails(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            preauthclassResponse objresponse = null;
            InternalMessage objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new InternalMessage();
                objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<InternalMessage>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                obj.UpdateMessageboxDetails(objcommon.userid, objcommon.refno);
                //dt = ds.Tables[0];
                //response = Utils.Serialize(dt);
                objresponse.status = "Success";
                objresponse.refno = objcommon.refno;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdateMessageboxDetails");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }

        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/InsertReRequestPreAuthdetails")]
        public HttpResponseMessage InsertReRequestPreAuthdetails(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
           // DataSet ds = null;
            preauthclassResponse objresponse = null;
            preauthclass objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthclass();
                objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthclass>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                obj.InsertReRequestPreAuthdetails(objcommon, dt);
                //dt = ds.Tables[0];
                //response = Utils.Serialize(dt);
                objresponse.status = "Success";
                objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "InsertReRequestPreAuthdetails");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/InsertReRequestPreAuthdetails_RTA")]
        public HttpResponseMessage InsertReRequestPreAuthdetails_RTA(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            // DataSet ds = null;
            preauthclassResponse objresponse = null;
            preauthclass objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthclass();
                objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthclass>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                obj.InsertReRequestPreAuthdetails_RTA(objcommon, dt);
                //dt = ds.Tables[0];
                //response = Utils.Serialize(dt);
                objresponse.status = "Success";
                objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "InsertReRequestPreAuthdetails_RTA");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdatePreAuthdetails")]
        public HttpResponseMessage UpdatePreAuthdetails(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            // DataSet ds = null;
           // preauthclassResponse objresponse = null;
            preauthclass objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthclass();
               // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthclass>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt=obj.UpdatePreAuthdetails(objcommon, dt);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                //objresponse.status = "Success";
               // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdatePreAuthdetails");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdatePreAuthdetails_RTA")]
        public HttpResponseMessage UpdatePreAuthdetails_RTA(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            // DataSet ds = null;
            // preauthclassResponse objresponse = null;
            preauthclass objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthclass();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthclass>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.UpdatePreAuthdetails_RTA(objcommon, dt);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                //objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdatePreAuthdetails_RTA");
            }
            return request.CreateResponse(responsestatus, response);
        }

        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdateMessageboxDetails")]
        public HttpResponseMessage UpdateBrowseDetails(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            preauthclassResponse objresponse = null;
            browser objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new browser();
                objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<browser>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                obj.UpdateBrowseDetails(objcommon);
                //dt = ds.Tables[0];
                //response = Utils.Serialize(dt);
                objresponse.status = "Success";
                objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdateBrowseDetails");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/UpdateBrowserVideo")]
        public HttpResponseMessage UpdateBrowserVideo(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            DataSet ds = null;
            preauthclassResponse objresponse = null;
            browser objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new browser();
                objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<browser>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                obj.UpdateBrowserVideo(objcommon);
                //dt = ds.Tables[0];
                //response = Utils.Serialize(dt);
                objresponse.status = "Success";
                objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "UpdateBrowserVideo");
            }
            return request.CreateResponse(responsestatus, objresponse);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/FillReRequestDetails")]
        public HttpResponseMessage FillReRequestDetails(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            // DataSet ds = null;
            // preauthclassResponse objresponse = null;
            GetPPNInternalMessage objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new GetPPNInternalMessage();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<GetPPNInternalMessage>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.FillReRequestDetails(objcommon.entitycode, objcommon.refno);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                //objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "FillReRequestDetails");
            }
            return request.CreateResponse(responsestatus, response);
        }
        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/FillBrowseData")]
        public HttpResponseMessage FillBrowseData(HttpRequestMessage request)
        {
            string response = string.Empty;
            PREAUTH obj = null;
            DataTable dt = null;
            // DataSet ds = null;
            // preauthclassResponse objresponse = null;
            preauthcommon objcommon = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            try
            {
                objcommon = new preauthcommon();
                // objresponse = new preauthclassResponse();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                objcommon = JsonConvert.DeserializeObject<preauthcommon>(value);
                //string hid = objcommon.HIST_TABLE_SIZE;
                obj = new PREAUTH();
                dt = obj.FillBrowseData(objcommon.refno);
                //dt = ds.Tables[0];
                response = Utils.Serialize(dt);
                //objresponse.status = "Success";
                // objresponse.refno = objcommon.REFNO;
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "FillBrowseData");
            }
            return request.CreateResponse(responsestatus, response);
        }

        [HttpPost]
        [System.Web.Http.Route("api/PREAUTHController/Logintoken")]
        public HttpResponseMessage Logintoken(HttpRequestMessage request)
        {
            string response = string.Empty;
            Logintoken objtoken = null;
            HttpStatusCode responsestatus = HttpStatusCode.OK;
            string URL = string.Empty;
            string token = string.Empty;
            try
            {
                URL = "https://dev.abdm.gov.in/gateway/v0.5/sessions";
                objtoken = new Logintoken();
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                //objtoken = JsonConvert.DeserializeObject<Logintoken>(value);
                response = POstRequestABDM(URL, value, token);
            }
            catch (Exception ex)
            {
                responsestatus = HttpStatusCode.BadRequest;
                RN_Logger.LogMessage(ex.ToString(), "API", "Logintoken");
            }
            return request.CreateResponse(responsestatus, response);
        }
        private string POstRequestABDM(string url, string postData, string token, string headers = null)
        {
            string result = string.Empty;
            WebResponse response;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                if (token != string.Empty)
                {
                    request.Headers.Add("Authorization", "Bearer " + token);
                }
                if (headers != string.Empty)
                {
                    if (headers == "1")
                    {
                        Guid uuid = Guid.NewGuid();
                        string uuidString = uuid.ToString();
                        DateTime datetime = DateTime.UtcNow;
                        string timestamp = datetime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                        request.Headers.Add("REQUEST-ID", uuidString);
                        request.Headers.Add("TIMESTAMP", timestamp);
                    }

                }
                byte[] byteArray = Encoding.UTF8.GetBytes(postData);
                request.ContentType = "application/json";
                if (postData != string.Empty)
                {
                    request.ContentLength = byteArray.Length;
                    Stream dataStream = request.GetRequestStream();
                    dataStream.Write(byteArray, 0, byteArray.Length);
                    dataStream.Close();
                }
                else
                {
                    request.ContentLength = 0;
                }

                response = request.GetResponse();

                using (Stream dataStream = response.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(dataStream);
                    result = reader.ReadToEnd();

                }
                response.Close();

            }
            catch (WebException wex)
            {
                string Output = string.Empty;


                if (wex.Response != null)
                {
                    using (var errorResponse = (HttpWebResponse)wex.Response)
                    {
                        using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                        {
                            string error = reader.ReadToEnd();
                            result = error;
                            Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
            }

            finally
            {


            }
            return result;
        }
    }
}