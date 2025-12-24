using Newtonsoft.Json;
using RN.CLAIM_COMMON;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using RN.CLAIM_BOL;
using System.Data;
using System.Configuration;
using System.Resources;
using System.Reflection;

namespace WEBAPI.Controllers
{
    public class LoginController : ApiController
    {
        private HEM objHospitalEmpanelmentDAL;
        private Login login;
        string strerrorLogPath = ConfigurationManager.AppSettings["ErrorLogPath"].ToString();
        ResourceManager rm = new ResourceManager("WEBAPI.Response", typeof(Response).Assembly);

        public LoginController()
        {
            objHospitalEmpanelmentDAL = new HEM();
            login = new Login();
        }
        



        [HttpPost]
        [System.Web.Http.Route("api/LoginController/InsertHospitalEmpanelmentDemographic")]
        public HttpResponseMessage InsertHospitalEmpanelmentDemographic(HttpRequestMessage request)
        {
            string[] strValue = new string[2];
            HEM hEM = new HEM();
            HospitalEmpanelmentDataBO_v1 obj = null;

            try
            {
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                obj = JsonConvert.DeserializeObject<HospitalEmpanelmentDataBO_v1>(value);

                if (obj == null)
                {
                    return request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");
                }

                strValue = hEM.InsertHospitalEmpanelmentDemographic(obj);
                return request.CreateResponse(HttpStatusCode.OK, strValue);
            }
            catch (JsonException jsonEx)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelmentDemographic"+jsonEx.ToString(), "API", strerrorLogPath);
                return request.CreateResponse(HttpStatusCode.BadRequest, "Invalid JSON format");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelmentDemographic"+ex.ToString(), "API", strerrorLogPath);
                return request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while processing your request");
            }
        }


        //[HttpPost]
        //[System.Web.Http.Route("api/LoginController/InsertHospitalEmpanelEmployee")]
        //public HttpResponseMessage InsertHospitalEmpanelEmployee([FromBody] HospitalEmpanelEmployeeRequest request)
        //{
        //    if (request == null || request.DtEmp == null || string.IsNullOrEmpty(request.RefNo) || string.IsNullOrEmpty(request.Hid))
        //    {
        //        return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid input data");
        //    }

        //    try
        //    {
        //        var objHospitalEmpanelmentDAL = new HEM();
        //        objHospitalEmpanelmentDAL.InsertHospitalEmpanelEmployee(request.DtEmp, request.RefNo, request.Hid);
        //        return Request.CreateResponse(HttpStatusCode.OK, "Employee data inserted successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        RN_Logger.LogMessage("InsertHospitalEmpanelEmployee"+ex.ToString(), "API", strerrorLogPath);
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while inserting employee data");
        //    }
        //}


        [HttpGet]
        [Route("api/LoginController/GetEmpanelmentData")]
        public IHttpActionResult GetEmpanelmentData(string strRefId, string strHid)
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.GetEmpanelmentData(strRefId, strHid);
                if (dt == null || dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "Empanelment data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetEmpanelmentData"+ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("api/LoginController/GetEmpanelmentData_Employee")]
        public IHttpActionResult GetEmpanelmentData_Employee(string strRefId, string strHid)
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.GetEmpanelmentData_Employee(strRefId, strHid);
                if (dt == null || dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "EmpanelmentData_Employee data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetEmpanelmentData_Employee"+ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        //[HttpGet]
        //[Route("api/LoginController/getEntityName")]
        //public IHttpActionResult GetEntityName(string entityCode)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(entityCode))
        //        {
        //            return BadRequest("EntityCode cannot be null or empty.");
        //        }

        //        string entityName = objHospitalEmpanelmentDAL.getEntityName(entityCode);

        //        if (string.IsNullOrEmpty(entityName))
        //        {
        //            return NotFound();
        //        }

        //        return Ok(entityName);
        //    }
        //    catch (Exception ex)
        //    {
        //        RN_Logger.LogMessage("GetEntityName"+ex.ToString(), "API", strerrorLogPath);
        //        return InternalServerError(ex);
        //    }
        //}

        [HttpGet]
        [Route("api/LoginController/CheckAvailabePayerCode")]
        public IHttpActionResult CheckAvailablePayerCode(string entityCode)
        {
            try
            {
                if (string.IsNullOrEmpty(entityCode))
                {
                    return BadRequest("EntityCode cannot be null or empty.");
                }

                bool availability = objHospitalEmpanelmentDAL.CheckAvailabePayerCode(entityCode);

                return Ok(availability);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("CheckAvailablePayerCode"+ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }


        //[HttpGet]
        //[Route("api/LoginController/getMasterTypeDate")]
        //public IHttpActionResult getMasterTypeDate(string entitycode, string entityType, string MasterType)
        //{
        //    try
        //    {
        //        DataTable dt = objHospitalEmpanelmentDAL.getMasterTypeDate(entitycode, entityType, MasterType);
        //        if (dt == null || dt.Rows.Count == 0)
        //        {
        //            return NotFound();
        //        }

        //        var jsonData = new
        //        {
        //            Data = dt,
        //            Message = "MasterType data retrieved successfully"
        //        };

        //        return Ok(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        RN_Logger.LogMessage("getMasterTypeDate"+ex.ToString(), "API", strerrorLogPath);
        //        return InternalServerError(ex);
        //    }
        //}

        [HttpGet]
        [Route("api/LoginController/GetPayerHealthScheme")]
        public IHttpActionResult GetPayerHealthScheme(string entitycode)
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.GetPayerHealthScheme(entitycode);
                if (dt == null || dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "GetPayerHealthScheme data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetPayerHealthScheme"+ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("api/LoginController/GetHidwithdraft")]
        public IHttpActionResult GetHidwithdraft(string reffno)
        {
            try
            {
                string MaxHid = string.Empty;
                if (string.IsNullOrEmpty(reffno))
                {
                    return BadRequest("reffno cannot be null or empty.");
                }

                MaxHid = objHospitalEmpanelmentDAL.GetHidwithdraft(reffno);

                if (string.IsNullOrEmpty(MaxHid))
                {
                    return NotFound();
                }

                return Ok(MaxHid.Trim());
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetHidwithdraft"+ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("api/LoginController/GetPayerDistrict")]
        public IHttpActionResult GetPayerDistrict(string entitycode)
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.GetPayerDistrict(entitycode);
                if (dt == null || dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "PayerDistrict data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetPayerDistrict" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        //[HttpGet]
        //[Route("api/LoginController/GetEntityDistrict")]
        //public IHttpActionResult GetEntityDistrict(string entitycode)
        //{
        //    try
        //    {
        //        DataTable dt = objHospitalEmpanelmentDAL.GetEntityDistrict(entitycode);
        //        if (dt == null || dt.Rows.Count == 0)
        //        {
        //            return NotFound();
        //        }

        //        var jsonData = new
        //        {
        //            Data = dt,
        //            Message = "EntityDistrict data retrieved successfully"
        //        };

        //        return Ok(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        RN_Logger.LogMessage("GetPayerDistrict" + ex.ToString(), "API", strerrorLogPath);
        //        return InternalServerError(ex);
        //    }
        //}

        [HttpGet]
        [Route("api/LoginController/GetCurrentStatus")]
        public IHttpActionResult GetCurrentStatus(string strRefId, string strHid)
        {
            try
            {
                string strCurStatus = string.Empty;
                if (string.IsNullOrEmpty(strRefId) && string.IsNullOrEmpty(strHid))
                {
                    return BadRequest("strRefId and strHid cannot be null or empty.");
                }

                strCurStatus = objHospitalEmpanelmentDAL.GetCurrentStatus(strRefId, strHid);

                if (string.IsNullOrEmpty(strCurStatus))
                {
                    return NotFound();
                }

                return Ok(strCurStatus);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetCurrentStatus"+ ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [System.Web.Http.Route("api/LoginController/InsertUpdatePanTanDetail")]
        public HttpResponseMessage InsertUpdatePanTanDetail(HttpRequestMessage request)
        {
            HEM hEM = new HEM();
            HospitalEmpanelmentDataBO_v1 obj = null;

            try
            {
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                obj = JsonConvert.DeserializeObject<HospitalEmpanelmentDataBO_v1>(value);

                if (obj == null)
                {
                    return request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");
                }

                hEM.InsertUpdatePanTanDetail(obj);
                return request.CreateResponse(HttpStatusCode.OK, "1");
            }
            catch (JsonException jsonEx)
            {
                RN_Logger.LogMessage("InsertUpdatePanTanDetail"+jsonEx.ToString(), "API",  strerrorLogPath);
                return request.CreateResponse(HttpStatusCode.BadRequest, "Invalid JSON format");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertUpdatePanTanDetail" + ex.ToString(), "API",  strerrorLogPath);
                return request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while processing your request");
            }
        }

        [HttpPost]
        [System.Web.Http.Route("api/LoginController/InsertUpdateBankDetail")]
        public HttpResponseMessage InsertUpdateBankDetail(HttpRequestMessage request)
        {
            HEM hEM = new HEM();
            HospitalEmpanelmentDataBO_v1 obj = null;

            try
            {
                string value = request.Content.ReadAsStringAsync().Result.Trim();
                obj = JsonConvert.DeserializeObject<HospitalEmpanelmentDataBO_v1>(value);

                if (obj == null)
                {
                    return request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");
                }

                hEM.InsertUpdateBankDetail(obj);
                return request.CreateResponse(HttpStatusCode.OK, "1");
            }
            catch (JsonException jsonEx)
            {
                RN_Logger.LogMessage("InsertUpdateBankDetail" + jsonEx.ToString(), "API", strerrorLogPath);
                return request.CreateResponse(HttpStatusCode.BadRequest, "Invalid JSON format");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertUpdateBankDetail" + ex.ToString(), "API", strerrorLogPath);
                return request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while processing your request");
            }
        }

        [HttpGet]
        [Route("api/LoginController/isEmpanelmentExists")]
        public IHttpActionResult isEmpanelmentExists(string PAYERCODE, string PROVIDER_TYPE, string PINCODE, string MD_MOBILE, string MD_EMAIL, string REFNO)
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.isEmpanelmentExists(PAYERCODE, PROVIDER_TYPE, PINCODE, MD_MOBILE, MD_EMAIL, REFNO);
                if (dt == null || dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "isEmpanelmentExists data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("isEmpanelmentExists" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }


        //[HttpGet]
        //[Route("api/LoginController/GetMasterTypeData")]
        //public IHttpActionResult GetMasterTypeData(string MasterTypeCode, string entitycode)
        //{
        //    try
        //    {
        //        DataTable dt = objHospitalEmpanelmentDAL.GetMasterTypeData(MasterTypeCode, entitycode);
        //        if (dt == null || dt.Rows.Count == 0)
        //        {
        //            return NotFound();
        //        }

        //        var jsonData = new
        //        {
        //            Data = dt,
        //            Message = "GetMasterTypeData data retrieved successfully"
        //        };

        //        return Ok(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        RN_Logger.LogMessage("GetMasterTypeData" + ex.ToString(), "API", strerrorLogPath);
        //        return InternalServerError(ex);
        //    }
        //}

        [HttpPost]
        [Route("api/LoginController/BISLogin")]
        public IHttpActionResult BISLogin([FromBody]Login_BIS_Request request)
        {
            DateTime currentDT = DateTime.Now;
            string IsExists = "No";
            try
            {
                OTPDetails otpDetails = login.GetOTP(request.MobileNumber);
                if (otpDetails.OTP == request.OTP)
                {
                    if (otpDetails.OTPExpiryDate > currentDT)
                    {
                        login.UpdateUserLoginDetails(request);
                        login.InsertBISLoginAudit(request.MobileNumber, request.LoginAs);
                        int? Number= login.FindUserByMobileNumber(request.MobileNumber);
                        if (Number != 0)
                        {
                            IsExists = "Yes";
                        }
                        string strRespnseName = rm.GetString("LoginSuccessMsg");
                        var Response = new Login_BIS_Response
                        {
                            ResponseCode = HttpStatusCode.OK.ToString(),
                            ResponseMessage = strRespnseName,
                            IsExist=IsExists,
                            BeneficiaryType=Number

                        };
                        return Content(HttpStatusCode.OK, Response);

                    }
                    else
                    {
                        login.UpdateBISFailedAteempts(request.MobileNumber, request.LoginAs);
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
                    login.UpdateBISFailedAteempts(request.MobileNumber, request.LoginAs);
                    string strRespnseName = rm.GetString("InvalidOTP");
                    var Response = new Login_BIS_Response
                    {
                        ResponseCode = HttpStatusCode.OK.ToString(),
                        ResponseMessage = strRespnseName

                    };
                    return Content(HttpStatusCode.OK, Response);
                }

            }
            catch(Exception ex)
            {
                RN_Logger.LogMessage("login" + ex.ToString(), "API", strerrorLogPath);
                //return InternalServerError(ex);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpPost]
        [Route("api/LoginController/GenerateOTP")]
        public IHttpActionResult GenerateOTP([FromBody] Login_BIS_Request_OTP Request_OTP)
        {
            
            try
            {
                    int ReturnNumber = login.generateOTP(Request_OTP.MobileNumber);
                   if(ReturnNumber==1)
                  {
                    string strRespnseName = rm.GetString("OTPSentSuccesMsg");
                    //var Response = CommonRespose<string>.Respose(strRespnseName);
                    var Response = new Login_BIS_Response
                    {
                        ResponseCode = HttpStatusCode.OK.ToString(),
                        ResponseMessage = strRespnseName

                    };
                    return Content(HttpStatusCode.OK, Response);
                }
                else
                {
                    
                    string strRespnseName = rm.GetString("OOTPFailedtoSend");
                    //var Response = CommonRespose<string>.Respose(strRespnseName);
                    var Response = new Login_BIS_Response
                    {
                        ResponseCode = HttpStatusCode.InternalServerError.ToString(),
                        ResponseMessage = strRespnseName

                    };
                    return Content(HttpStatusCode.InternalServerError,Response);
                }
                
              
            }
            catch(Exception ex)
            {
                RN_Logger.LogMessage("login" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
        [Route("api/LoginController/BISUserDetails")]
        public IHttpActionResult GetBISUserDetails(string MobileNumber)
        {

            try
            {
                UserDetails userDetails = login.GetBISUserDetails(MobileNumber);
                if (userDetails!= null)
                {
                    var Response = CommonRespose<UserDetails>.Respose(userDetails);
                    return Content(HttpStatusCode.OK, Response);
                }
                else
                {
                    var Response = CommonRespose<string>.Respose("User Not Found");
                    return Content(HttpStatusCode.NotFound, Response);
                }


            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("login" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }


    }
}