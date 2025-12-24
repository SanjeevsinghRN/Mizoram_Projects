using Newtonsoft.Json;
using RN.CLAIM_BOL;
using RN.CLAIM_COMMON;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Resources;

namespace WEBAPI.Controllers
{
    public class GrievanceController : ApiController
    {
        private GrievanceComplaint_Regist _GrievanceComplaint;
        string strerrorLogPath = ConfigurationManager.AppSettings["ErrorLogPath"].ToString();
        ResourceManager rm = new ResourceManager("WEBAPI.Response", typeof(Response).Assembly);
        public GrievanceController()
        {
            _GrievanceComplaint = new GrievanceComplaint_Regist();
        }
        [HttpPost]
        [Route("api/GrievanceController/InsertGrievanceComplaintDetails")]
        public IHttpActionResult InsertGrievanceComplaintDetails([FromBody] List<Grievance_Complaint> lstDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                strOutput = _GrievanceComplaint.InsertGrievanceComplaintDetails(lstDetails);
                List<string> Message = new List<string>();
                Message.Add(strOutput.ToLower());
                return Content(HttpStatusCode.OK, Message);              
            }
            catch (Exception ex)
            {
                //throw ex;
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
        [HttpPost]
        [Route("api/GrievanceController/UpdateGrievanceComplaintDetails")]
        public IHttpActionResult UpdateGrievanceComplaintDetails([FromBody] List<Grievance_Complaint> lstDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                strOutput = _GrievanceComplaint.UpdateGrievanceComplaintDetails(lstDetails);
                List<string> Message = new List<string>();
                Message.Add(strOutput.ToLower());
                return Content(HttpStatusCode.OK, Message);
            }
            catch (Exception ex)
            {
                //throw ex;
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
        [HttpGet]
        [Route("api/GrievanceController/GetMasterData")]
        public IHttpActionResult GetMasterData()
        {
            try
            {
                DataTable dt = _GrievanceComplaint.GetMasterData();
                if (dt == null || dt.Rows.Count == 0)
                {
                    var jsonData1 = new
                    {
                        Data = dt,
                        Message = "Unsuccess"
                    };
                    return Ok(jsonData1);
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "success"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("isEmpanelmentExists" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
        //
        [HttpGet]
        [Route("api/GrievanceController/GetHistoryData")]
        public IHttpActionResult GetHistoryData(string refno, string hid)
        {
            try
            {
                DataTable dt = _GrievanceComplaint.GetHistoryData(refno, hid);
                if (dt == null || dt.Rows.Count == 0)
                {
                    var jsonData1 = new
                    {
                        Data = dt,
                        Message = "Unsuccess"
                    };
                    return Ok(jsonData1);
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "success"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("isEmpanelmentExists" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
        [HttpPost]
        [Route("api/GrievanceController/GenerateOTP")]
        public IHttpActionResult GenerateOTP([FromBody] Grievance_Request_OTP Request_OTP)
        {
            try
            {
                int ReturnNumber = _GrievanceComplaint.generateOTP(Request_OTP.MobileNumber);
                if (ReturnNumber == 1)
                {
                    string strRespnseName = rm.GetString("OTPSentSuccesMsg");                   
                    var Response = new Grievance_Response
                    {
                        ResponseCode = HttpStatusCode.OK.ToString(),
                        ResponseMessage = strRespnseName

                    };
                    return Content(HttpStatusCode.OK, Response);
                }
                else
                {

                    string strRespnseName = rm.GetString("OOTPFailedtoSend");                  
                    var Response = new Login_BIS_Response
                    {
                        ResponseCode = HttpStatusCode.InternalServerError.ToString(),
                        ResponseMessage = strRespnseName

                    };
                    return Content(HttpStatusCode.InternalServerError, Response);
                }
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("login" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("api/GrievanceController/Grievance_OtpDetails")]
        public IHttpActionResult BISLogin([FromBody] Grievance_OtpMatch_Request request)
        {
            DateTime currentDT = DateTime.Now;
            string IsExists = "No";
            try
            {
                OTPDetails otpDetails = _GrievanceComplaint.GetOTP(request.MobileNumber);
                if (otpDetails.OTP == request.OTP)
                {
                    if (otpDetails.OTPExpiryDate > currentDT)
                    {                        
                        int? Number = _GrievanceComplaint.FindUserByMobileNumber(request.MobileNumber);
                        if (Number != 2)
                        {
                            IsExists = "Yes";
                        }
                        string strRespnseName = rm.GetString("LoginSuccessMsg");
                        var Response = new Login_BIS_Response
                        {
                            ResponseCode = HttpStatusCode.OK.ToString(),
                            ResponseMessage = strRespnseName,
                            IsExist = IsExists,
                            BeneficiaryType = Number

                        };
                        return Content(HttpStatusCode.OK, Response);

                    }
                    else
                    {
                        _GrievanceComplaint.UpdateBISFailedAteempts(request.MobileNumber);
                        string strRespnseName = rm.GetString("ExpiredOTP");
                        var Response = new Login_BIS_Response
                        {
                            ResponseCode = HttpStatusCode.OK.ToString(),
                            ResponseMessage = strRespnseName

                        };
                        return Content(HttpStatusCode.OK, Response);
                    }

                }
                else
                {
                    _GrievanceComplaint.UpdateBISFailedAteempts(request.MobileNumber);
                    string strRespnseName = rm.GetString("InvalidOTP");
                    var Response = new Login_BIS_Response
                    {
                        ResponseCode = HttpStatusCode.OK.ToString(),
                        ResponseMessage = strRespnseName

                    };
                    return Content(HttpStatusCode.OK, Response);
                }

            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("login" + ex.ToString(), "API", strerrorLogPath);
                //return InternalServerError(ex);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }

        [HttpGet]
        [Route("api/GrievanceController/GetInboxData")]
        public IHttpActionResult GetInboxData(string refno, string comName, string mobileNo, string entitycode, string EsclatedTo, string userrole, string hospcode, string FromDate, string ToDate, string searchCC, string caseType)
        {
            try
            {
                DataTable dt = _GrievanceComplaint.GetInboxData(refno, comName, mobileNo, entitycode, EsclatedTo, userrole, hospcode, FromDate, ToDate,  searchCC, caseType);
                if (dt == null || dt.Rows.Count == 0)
                {
                    var jsonData1 = new
                    {
                        Data = dt,
                        Message = "Unsuccess"
                    };
                    return Ok(jsonData1);
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "success"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("isEmpanelmentExists" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
        [HttpPost]
        [Route("api/GrievanceController/SaveGrievanceFiles")]
        public IHttpActionResult SaveGrievanceFiles([FromBody] List<GrievanceFiles_Request> lstDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                strOutput = _GrievanceComplaint.SaveGrievanceFiles(lstDetails);
                List<string> Message = new List<string>();
                Message.Add(strOutput.ToLower());
                return Content(HttpStatusCode.OK, Message);
            }
            catch (Exception ex)
            {
                //throw ex;
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }

        [HttpGet]
        [Route("api/GrievanceController/GetTrakingData")]
        public IHttpActionResult GetTrakingData(string refno)
        {
            try
            {
                DataTable dt = _GrievanceComplaint.GetTrakingData(refno);
                if (dt == null || dt.Rows.Count == 0)
                {
                    var jsonData1 = new
                    {
                        Data = dt,
                        Message = "Unsuccess"
                    };
                    return Ok(jsonData1);
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "success"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("isEmpanelmentExists" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
    }
}