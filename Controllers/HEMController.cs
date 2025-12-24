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

namespace WEBAPI.Controllers
{
    public class HEMController : ApiController
    {
        private HEM objHospitalEmpanelmentDAL;
        string strerrorLogPath = ConfigurationManager.AppSettings["ErrorLogPath"].ToString();
        HEM hospitalEmpanel = new HEM();
        public HEMController()
        {
            objHospitalEmpanelmentDAL = new HEM();
        }
        
        [HttpPost]
        [System.Web.Http.Route("api/HEMController/InsertHospitalEmpanelmentDemographic")]
        public IHttpActionResult InsertHospitalEmpanelmentDemographic(HospitalEmpanelmentDataBO_v1 request)
        {
            string[] strValue = new string[2];
            HEM hEM = new HEM();
            HospitalEmpanelmentDataBO_v1 obj = null;

            try
            {
                //string value = request.Content.ReadAsStringAsync().Result.Trim();
                //obj = JsonConvert.DeserializeObject<HospitalEmpanelmentDataBO_v1>(value);

                //if (obj == null)
                //{
                //    return request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");
                //}

                strValue = hEM.InsertHospitalEmpanelmentDemographic(request);
                return Ok(strValue);
            }
            catch (JsonException jsonEx)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelmentDemographic"+jsonEx.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.BadRequest, "Invalid JSON format");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelmentDemographic"+ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, "An error occurred while processing your request");
            }
        }

        [HttpPost]
        [System.Web.Http.Route("api/HEMController/InsertHospitalEmpanelEmployee")]
        public HttpResponseMessage InsertHospitalEmpanelEmployee([FromBody] HospitalEmpanelEmployeeRequest request)
        {
            if (request == null || request.Employeelst.Count == 0 || string.IsNullOrEmpty(request.RefNo) || string.IsNullOrEmpty(request.Hid))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid input data");
            }

            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                objHospitalEmpanelmentDAL.InsertHospitalEmpanelEmployee(request);
                return Request.CreateResponse(HttpStatusCode.OK, "Employee data inserted successfully");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelEmployee"+ex.ToString(), "API", strerrorLogPath);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while inserting employee data");
            }
        }


        [HttpGet]
        [Route("api/HEMController/GetEmpanelmentData")]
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
        [Route("api/HEMController/GetEmpanelmentData_Employee")]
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

        [HttpGet]
        [Route("api/HEMController/GetEntityName")]
        public IHttpActionResult GetEntityName(string entityCode)
        {
            try
            {
                if (string.IsNullOrEmpty(entityCode))
                {
                    return BadRequest("EntityCode cannot be null or empty.");
                }

                string entityName = objHospitalEmpanelmentDAL.GetEntityName(entityCode);

                if (string.IsNullOrEmpty(entityName))
                {
                    return NotFound();
                }

                return Ok(entityName);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetEntityName"+ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("api/HEMController/CheckAvailabePayerCode")]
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


        [HttpGet]
        [Route("api/HEMController/GetMasterTypeDate")]
        public IHttpActionResult GetMasterTypeDate(string entitycode, string entityType, string MasterType)
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.GetMasterTypeDate(entitycode, entityType, MasterType);
                

                var jsonData = new
                {
                    Data = dt,
                    Message = "MasterType data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("getMasterTypeDate"+ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("api/HEMController/GetPayerHealthScheme")]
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
        [Route("api/HEMController/GetHidwithdraft")]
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
        [Route("api/HEMController/GetPayerDistrict")]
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
        [HttpGet]
        [Route("api/HEMController/GetEntityDistrict")]
        public IHttpActionResult GetEntityDistrict()
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.GetEntityDistrict();
                if (dt == null || dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "EntityDistrict data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetPayerDistrict" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
        [HttpGet]
        [Route("api/HEMController/GetCurrentStatus")]
        public IHttpActionResult GetCurrentStatus(string strRefId, string strHid)
        {
            try
            {
                string strCurStatus = "";
                strCurStatus = objHospitalEmpanelmentDAL.GetCurrentStatus(strRefId, strHid);             
                return Ok(strCurStatus);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetCurrentStatus"+ ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
        [HttpPost]
        [System.Web.Http.Route("api/HEMController/InsertUpdatePanTanDetail")]
        public IHttpActionResult InsertUpdatePanTanDetail([FromBody] HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataBO)
        {
            HEM hEM = new HEM();
            HospitalEmpanelmentDataBO_v1 obj = null;

            try
            {
                //string value = request.Content.ReadAsStringAsync().Result.Trim();
                //obj = JsonConvert.DeserializeObject<HospitalEmpanelmentDataBO_v1>(value);

                if (objHospitalEmpanelmentDataBO == null)
                {
                    return Content(HttpStatusCode.BadRequest, "Invalid data");
                }

                hEM.InsertUpdatePanTanDetail(objHospitalEmpanelmentDataBO);
                return Content(HttpStatusCode.OK, "1");
            }
            catch (JsonException jsonEx)
            {
                RN_Logger.LogMessage("InsertUpdatePanTanDetail"+jsonEx.ToString(), "API",  strerrorLogPath);
                return Content(HttpStatusCode.BadRequest, "Invalid JSON format");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertUpdatePanTanDetail" + ex.ToString(), "API",  strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, "An error occurred while processing your request");
            }
        }
        [HttpPost]
        [System.Web.Http.Route("api/HEMController/InsertUpdateBankDetail")]
        public IHttpActionResult InsertUpdateBankDetail([FromBody] HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataBO)
        {
            HEM hEM = new HEM();
            HospitalEmpanelmentDataBO_v1 obj = null;

            try
            {
                //string value = request.Content.ReadAsStringAsync().Result.Trim();
                //obj = JsonConvert.DeserializeObject<HospitalEmpanelmentDataBO_v1>(value);

                if (objHospitalEmpanelmentDataBO == null)
                {
                    return Content(HttpStatusCode.BadRequest, "Invalid data");
                }

                hEM.InsertUpdateBankDetail(objHospitalEmpanelmentDataBO);
                return Content(HttpStatusCode.OK, "1");
            }
            catch (JsonException jsonEx)
            {
                RN_Logger.LogMessage("InsertUpdateBankDetail" + jsonEx.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.BadRequest, "Invalid JSON format");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertUpdateBankDetail" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, "An error occurred while processing your request");
            }
        }
        [HttpGet]
        [Route("api/HEMController/isEmpanelmentExists")]
        public IHttpActionResult isEmpanelmentExists(string PAYERCODE, string PROVIDER_TYPE, string PINCODE, string MD_MOBILE, string MD_EMAIL, string REFNO)
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.isEmpanelmentExists(PAYERCODE, PROVIDER_TYPE, PINCODE, MD_MOBILE, MD_EMAIL, REFNO);           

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
        //[Route("api/HEMController/GetMasterTypeData")]
        //public IHttpActionResult GetMasterTypeData(string MasterTypeCode, string entitycode)
        //{
        //    try
        //    {
        //        DataTable dt = objHospitalEmpanelmentDAL.FetchMasterTypeData(MasterTypeCode, entitycode);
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
        [System.Web.Http.Route("api/HEMController/InsertAuthorizedApplicantInfo")]
        public HttpResponseMessage InsertAuthorizedApplicantInfo([FromBody] HospitalEmpanelmentDataBO_v1 hospitalEmpanelment)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                objHospitalEmpanelmentDAL.InsertAuthorizedApplicantInfo(hospitalEmpanelment);
                return Request.CreateResponse(HttpStatusCode.OK, "Employee data inserted successfully");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelEmployee" + ex.ToString(), "API", strerrorLogPath);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while inserting employee data");
            }
        }
        [HttpPost]
        [System.Web.Http.Route("api/HEMController/InsertEmpanelCriterion")]
        public HttpResponseMessage InsertEmpanelCriterion([FromBody] EmpanelCriterion empanelCriterion)
        {
            try
            {
                DataTable dt = new DataTable();
                var objHospitalEmpanelmentDAL = new HEM();
                objHospitalEmpanelmentDAL.InsertEmpanelCriterion(empanelCriterion.listCritera, empanelCriterion.RefNo, empanelCriterion.HID);
                return Request.CreateResponse(HttpStatusCode.OK, "Employee data inserted successfully");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelEmployee" + ex.ToString(), "API", strerrorLogPath);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while inserting employee data");
            }
        }
        [HttpPost]
        [System.Web.Http.Route("api/HEMController/InsertGeneralInfrastructure")]
        public HttpResponseMessage InsertGeneralInfrastructure([FromBody] GeneralInfrastructureInfo generalInfrastructure)
        {
            try
            {
                objHospitalEmpanelmentDAL.InsertGeneralInfrastructure(generalInfrastructure.lstCategories, generalInfrastructure.lstCritical_Facilities_Details, generalInfrastructure.lstEquipment_Details, generalInfrastructure.lstDesigns, generalInfrastructure.hospitalEmpanelmentDataBO);
                return Request.CreateResponse(HttpStatusCode.OK, "Employee data inserted successfully");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelEmployee" + ex.ToString(), "API", strerrorLogPath);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while inserting employee data");
            }
        }
        [HttpPost]
        [System.Web.Http.Route("api/HEMController/InsertUpdateHospitalSpecialistInfo")]
        public HttpResponseMessage InsertUpdateHospitalSpecialistInfo([FromBody] HospitalSpecialistInfo hospitalSpecialistInfo)
        {
            try
            {
                DataTable dt = new DataTable();
                var objHospitalEmpanelmentDAL = new HEM();
                objHospitalEmpanelmentDAL.InsertUpdateHospitalSpecialistInfo(hospitalSpecialistInfo.lstCriteria, hospitalSpecialistInfo.lstProc, hospitalSpecialistInfo.lstUnits, hospitalSpecialistInfo.lstICU, hospitalSpecialistInfo.hospEmpanelSpecialistsDetailBO, hospitalSpecialistInfo.HidFlag);
                return Request.CreateResponse(HttpStatusCode.OK, "Employee data inserted successfully");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelEmployee" + ex.ToString(), "API", strerrorLogPath);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while inserting employee data");
            }
        }
        [HttpGet]
        [Route("api/HEMController/FetchSpecialityCriteria")]
        public IHttpActionResult FetchSpecialityCriteria(string refNo, string hid, string specialityid)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = objHospitalEmpanelmentDAL.FetchSpecialityCriteria(refNo,hid, specialityid);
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
        [HttpGet]
        [Route("api/HEMController/FetchSpecialityProcedure")]
        public IHttpActionResult FetchSpecialityProcedure(string refNo, string hid, string specialityid)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = objHospitalEmpanelmentDAL.FetchSpecialityProcedure(refNo, hid, specialityid);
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
        [HttpGet]
        [Route("api/HEMController/SelectMedicalSpeciality")]
        public IHttpActionResult SelectMedicalSpeciality(string entityType)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = objHospitalEmpanelmentDAL.SelectMedicalSpeciality(entityType);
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


        [HttpGet]
        [Route("api/HEMController/FetchHospitalEmpanelSpecialistDetails")]
        public IHttpActionResult FetchHospitalEmpanelSpecialistDetails(string refNo, string hid)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = objHospitalEmpanelmentDAL.FetchHospitalEmpanelSpecialistDetails(refNo, hid);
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

        [HttpGet]
        [Route("api/HEMController/FetchSpecialityDetail")]
        public IHttpActionResult FetchSpecialityDetail(string refNo, string hid, string specialityid)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = objHospitalEmpanelmentDAL.FetchSpecialityDetail(refNo, hid, specialityid);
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
        [HttpGet]
        [Route("api/HEMController/FetchSpecialityUnit")]
        public IHttpActionResult FetchSpecialityUnit(string refNo, string hid, string specialityid, string Unit)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = objHospitalEmpanelmentDAL.FetchSpecialityUnit(refNo, hid, specialityid, Unit);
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
        [HttpGet]
        [Route("api/HEMController/FetchSpecialityICU")]
        public IHttpActionResult FetchSpecialityICU(string refNo, string hid, string specialityid, string Unit,string Designation)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = objHospitalEmpanelmentDAL.FetchSpecialityICU(refNo, hid, specialityid, Unit,Designation);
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
        [HttpGet]
        [Route("api/HEMController/FetchCriterion")]
        public IHttpActionResult FetchCriterion(string strRefId, string strHid, string entitytype, string entitycode, string masterType)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = objHospitalEmpanelmentDAL.FetchCriterion(strRefId, strHid, entitytype,entitycode, masterType);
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
        [HttpGet]
        [Route("api/HEMController/FetchPackageListFileName")]
        public IHttpActionResult FetchPackageListFileName(string entitycode)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                string str = objHospitalEmpanelmentDAL.FetchPackageListFileName(entitycode);
                if (str == null)
                {
                    var jsonData1 = new
                    {
                        Data = str,
                        Message = "Unsuccess"
                    };
                    return Ok(jsonData1);
                }

                var jsonData = new
                {
                    Data = str,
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
        [System.Web.Http.Route("api/HEMController/InsertEmpanalmentRequest")]
        public HttpResponseMessage InsertEmpanalmentRequest([FromBody] HospitalEmpanelmentDataBO_v1 hospitalEmpanelmentData)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                objHospitalEmpanelmentDAL.InsertEmpanalmentRequest(hospitalEmpanelmentData);
                return Request.CreateResponse(HttpStatusCode.OK, "Employee data inserted successfully");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelEmployee" + ex.ToString(), "API", strerrorLogPath);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while inserting employee data");
            }
        }
        [HttpPost]
        [System.Web.Http.Route("api/HEMController/InsertRehabdetails1")]
        public HttpResponseMessage InsertRehabdetails1([FromBody] HospEmpanelRehab2BO objHospEmpanelRehab2BO)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = new DataTable();
                objHospitalEmpanelmentDAL.InsertRehabdetails1(objHospEmpanelRehab2BO);
                return Request.CreateResponse(HttpStatusCode.OK, "Employee data inserted successfully");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelEmployee" + ex.ToString(), "API", strerrorLogPath);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while inserting employee data");
            }
        }
        [HttpPost]
        [System.Web.Http.Route("api/HEMController/InsertRehabdetails2")]
        public HttpResponseMessage InsertRehabdetails2([FromBody] HospEmpanelRehab1BO objHospEmpanelRehab1BO)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = new DataTable();
                objHospitalEmpanelmentDAL.InsertRehabdetails2(objHospEmpanelRehab1BO);
                return Request.CreateResponse(HttpStatusCode.OK, "Employee data inserted successfully");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelEmployee" + ex.ToString(), "API", strerrorLogPath);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while inserting employee data");
            }
        }
        [HttpPost]
        [System.Web.Http.Route("api/HEMController/InsertRehabdetails3")]
        public HttpResponseMessage InsertRehabdetails3([FromBody] HospEmpanelRehab3BO objHospEmpanelRehab3BO)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = new DataTable();
                objHospitalEmpanelmentDAL.InsertRehabdetails3(objHospEmpanelRehab3BO);
                return Request.CreateResponse(HttpStatusCode.OK, "Employee data inserted successfully");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelEmployee" + ex.ToString(), "API", strerrorLogPath);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while inserting employee data");
            }
        }

        [HttpPost]
        [System.Web.Http.Route("api/HEMController/InsertRehabdetails")]
        public HttpResponseMessage InsertRehabdetails([FromBody] HospEmpanelRehabBO objHospEmpanelRehabBO)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                DataTable dt = new DataTable();
                objHospitalEmpanelmentDAL.InsertRehabdetails(objHospEmpanelRehabBO);
                return Request.CreateResponse(HttpStatusCode.OK, "Employee data inserted successfully");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertHospitalEmpanelEmployee" + ex.ToString(), "API", strerrorLogPath);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while inserting employee data");
            }
        }
        [HttpPost]
        [Route("api/HEMController/ValidateDemographicFields")]
        public IHttpActionResult ValidateDemographicFields([FromBody] HospitalEmpanelmentDataBO_v1 Details)
        {
            List<string> ValidationMessage = new List<string>();
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                ValidationMessage = objHospitalEmpanelmentDAL.ValidateDemographicFields(Details);
                if (ValidationMessage.Count == 0)
                {
                    return Ok();
                }
                else
                {
                    return Content(HttpStatusCode.OK, ValidationMessage);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/ValidatePanTanDetails")]
        public IHttpActionResult ValidatePanTanDetails([FromBody] HospitalEmpanelmentDataBO_v1 Details)
        {
            List<string> ValidationMessage = new List<string>();
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                ValidationMessage = objHospitalEmpanelmentDAL.ValidatePanTanDetails(Details);
                if (ValidationMessage.Count == 0)
                {
                    return Ok();
                }
                else
                {
                    return Content(HttpStatusCode.OK, ValidationMessage);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/ValidateApplicantInfo")]
        public IHttpActionResult ValidateApplicantInfo([FromBody] HospitalEmpanelmentDataBO_v1 Details)
        {
            List<string> ValidationMessage = new List<string>();
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                ValidationMessage = objHospitalEmpanelmentDAL.ValidateApplicantInfo(Details);
                if (ValidationMessage.Count == 0)
                {
                    return Ok();
                }
                else
                {
                    return Content(HttpStatusCode.OK, ValidationMessage);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/ValidateEmapanelmentRequest")]
        public IHttpActionResult ValidateEmapanelmentRequest([FromBody] HospitalEmpanelmentDataBO_v1 Details)
        {
            List<string> ValidationMessage = new List<string>();
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                ValidationMessage = objHospitalEmpanelmentDAL.ValidateEmapanelmentRequest(Details);
                if (ValidationMessage.Count == 0)
                {
                    return Content(HttpStatusCode.OK, "success");
                }
                else
                {
                    return Content(HttpStatusCode.OK, ValidationMessage);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        [Route("api/HEMController/ValidateInfraFacilities")]
        public IHttpActionResult ValidateInfraFacilities([FromBody] GeneralInfrastructureInfo Details)
        {
            List<string> ValidationMessage = new List<string>();
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                ValidationMessage = objHospitalEmpanelmentDAL.ValidateInfraFacilities(Details);
                if (ValidationMessage.Count == 0)
                {
                    return Content(HttpStatusCode.OK, "success");
                }
                else
                {
                    return Content(HttpStatusCode.OK, ValidationMessage);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        [Route("api/HEMController/ValidateSpecialistInfo")]
        public IHttpActionResult ValidateSpecialistInfo([FromBody] HospitalSpecialistInfo Details)
        {
            List<string> ValidationMessage = new List<string>();
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                ValidationMessage = objHospitalEmpanelmentDAL.ValidateSpecialistInfo(Details);
                if (ValidationMessage.Count == 0)
                {
                    return Content(HttpStatusCode.OK, "success");
                }
                else
                {
                    return Content(HttpStatusCode.OK, ValidationMessage);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/FillEmpanelmentMIS")]
        public IHttpActionResult FillEmpanelmentMIS(string entitycode, string refno, string hospName, string providerType, string ownership, string hospType, string speciality, string state, string district, string city, string pincode, string mdMobile, string mdEmail, string datetype, string fromDate, string ToDate)
        {
            try
            {
                var hsopitalEmpanelDal = new HEM();
                DataTable dt = new DataTable();
                dt = hsopitalEmpanelDal.FillEmpanelmentMIS(entitycode, refno, hospName, providerType, ownership, hospType, speciality, state, district, city, pincode, mdMobile, mdEmail, datetype, fromDate, ToDate);
                if (dt.Rows.Count != 0)
                {
                  
                        var jsonData1 = new
                        {
                            Data = dt,
                            Message = "Success"
                        };
                        return Ok(jsonData1);
                    
                }
                else
                {
                    return Content(HttpStatusCode.OK, "Unsuccess");
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //Final Vlaidation Api needs to be created from stage test
        [HttpGet]
        [Route("api/HEMController/FetchInfraDesignation")]
        public IHttpActionResult FetchInfraDesignation(string refNo, string hid, string unit,string designation)
        {
            try
            {
                var hospitalEmpanel = new HEM();
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.FetchInfraDesignation(refNo, hid, unit, designation);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/FetchEmpanalMISExcelDetails")]
        public IHttpActionResult FetchEmpanalMISExcelDetails(string entitycode)
        {
            try
            {
                var hospitalEmpanel = new HEM();
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.FetchEmpanalMISExcelDetails(entitycode);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/FetchPayerProviderCode1")]
        public IHttpActionResult FetchPayerProviderCode1(string refNo)
        {
            try
            {
                var hospitalEmpanel = new HEM();
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.FetchPayerProviderCode1(refNo);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/EntityAffiliationAvailability")]
        public IHttpActionResult EntityAffiliationAvailability(string hospcode, string tpacode)
        {
            try
            {
                bool isAvailable;
                DataTable dt = new DataTable();
                isAvailable = hospitalEmpanel.EntityAffiliationAvailability(hospcode, tpacode);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = isAvailable,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/UnAffiliateEntity")]
        public IHttpActionResult UnAffiliateEntity(string hospcode, string tpacode, string refNo, string entitytype)
        {
            bool isAvailable;
            DataTable dt = new DataTable();
            try
            {
                string outputValue = hospitalEmpanel.UnAffiliateEntity(hospcode, tpacode, refNo, entitytype);
                if (outputValue =="Success")
                {
                    var Json = new
                    {
                        Data = outputValue,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = outputValue,
                        Message = "Not Found"
                    };
                    return Content(HttpStatusCode.NotFound,Json); ;
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/FetchAutoAffiliation")]
        public IHttpActionResult FetchAutoAffiliation(string entitycode)
        {
            try
            {
                bool isAvailable;
                DataTable dt = new DataTable();
                isAvailable = hospitalEmpanel.FetchAutoAffiliation(entitycode);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = isAvailable,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("api/HEMController/InsertEmpanelmentEntityAffiliation")]
        public IHttpActionResult InsertEmpanelmentEntityAffiliation(string hospcode, string tpacode, string entitytype, string refno)
        {
            try
            {
                string Message = hospitalEmpanel.InsertEmpanelmentEntityAffiliation(hospcode, tpacode, entitytype, refno);
                if (Message == "Success")
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "UnSuccess"
                    };
                    return Content(HttpStatusCode.NotFound, Json);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/InsertAutoEntityMaster")]
        public IHttpActionResult InsertAutoEntityMaster(string entitycode, int isauto, string createdby)
        {
            try
            {
                string Message = hospitalEmpanel.InsertAutoEntityMaster(entitycode, isauto, createdby);
                if (Message == "Success")
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "UnSuccess"
                    };
                    return Content(HttpStatusCode.NotFound, Json);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/NewVirtualEntityCreationEmpanalment")]
        public IHttpActionResult NewVirtualEntityCreationEmpanalment(string refno, string entity_type, string createdby)
        {
            try
            {
                string Message = hospitalEmpanel.NewVirtualEntityCreationEmpanalment(refno, entity_type, createdby);
                if (Message == "Success")
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "UnSuccess"
                    };
                    return Content(HttpStatusCode.NotFound, Json);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/GetAllPayerEmpanalmentStatus")]
        public IHttpActionResult GetAllPayerEmpanalmentStatus(string strRefId)
        {
            try
            {
                bool isAvailable;
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.GetAllPayerEmpanalmentStatus(strRefId);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/GetPayerResponse")]
        public IHttpActionResult GetPayerResponse(string refno, string historyId)
        {
            try
            {
                string isAvailable;
                //DataTable dt = new DataTable();
                isAvailable = hospitalEmpanel.GetPayerResponse(refno, historyId);
                if (isAvailable != null)
                {
                    var Json = new
                    {
                        Data = isAvailable,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/GetTpaLogo")]
        public IHttpActionResult GetTpaLogo(string refno, string historyId)
        {
            try
            {
                bool isAvailable;
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.GetTpaLogo(refno, historyId);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/FetchDetailsBasedOnTheType")]
        public IHttpActionResult FetchDetailsBasedOnTheType(string strRefId, string strHid, string type)
        {
            try
            {
                bool isAvailable;
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.FetchDetailsBasedOnTheType(strRefId, strHid, type);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/FetchDetailsBasedOnEntityType")]
        public IHttpActionResult FetchDetailsBasedOnEntityType(string refno, string hid, string entitytype, string entitycode, string Type)
        {
            try
            {
                bool isAvailable;
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.FetchDetailsBasedOnEntityType(refno, hid, entitytype, entitycode, Type);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/GetAuthorizationTypeOrValidationType")]
        public IHttpActionResult GetAuthorizationTypeOrValidationType(string Reffno, string Hid, string entitytype, string entitycode, string Type)
        {
            try
            {
                bool isAvailable;
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.GetAuthorizationTypeOrValidationType(Reffno, Hid, entitytype, entitycode, Type);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/Create_NewEntityWithLogin")]
        public IHttpActionResult Create_NewEntityWithLogin( PowerEntityViewBO powerEntityViewBO)
        {
            try
            {
                string Message = hospitalEmpanel.Create_NewEntityWithLogin(powerEntityViewBO);
                if (Message == "Success")
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "UnSuccess"
                    };
                    return Content(HttpStatusCode.NotFound, Json);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/CreateNewEntityEmpanalment")]
        public IHttpActionResult CreateNewEntityEmpanalment(string Refno, string hid, string createdBy)
        {
            try
            {
                string Message = hospitalEmpanel.CreateNewEntityEmpanalment(Refno, hid, createdBy);
                if (Message == "Success")
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "UnSuccess"
                    };
                    return Content(HttpStatusCode.NotFound, Json);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/ApproverHospitalEmpRequest")]
        public IHttpActionResult ApproverHospitalEmpRequest([FromBody] HospitalEmpRequest hospitalEmp)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.ApproverHospitalEmpRequest(hospitalEmp);
                string Message = hospitalEmpanel.ApproverHospitalEmpRequest(dt, hospitalEmp.ReffNo, hospitalEmp.strHid, hospitalEmp.Status, hospitalEmp.Remark, hospitalEmp.UpdatedBy, hospitalEmp.FileName);
                if (Message == "Success")
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "UnSuccess"
                    };
                    return Content(HttpStatusCode.NotFound, Json);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/ValidateHospitalEmpRequest")]
        public IHttpActionResult ValidateHospitalEmpRequest([FromBody] HospitalEmpRequest hospitalEmp)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.ApproverHospitalEmpRequest(hospitalEmp);
                string Message = hospitalEmpanel.ValidateHospitalEmpRequest(dt, hospitalEmp.ReffNo, hospitalEmp.strHid, hospitalEmp.Status, hospitalEmp.Remark, hospitalEmp.UpdatedBy);
                if (Message == "Success")
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "UnSuccess"
                    };
                    return Content(HttpStatusCode.NotFound, Json);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/UpdateSplInfDetailsByValidatorApprover")]
        public IHttpActionResult UpdateSplInfDetailsByValidatorApprover(string StrChk, string ReffNo, string strHid,string Type)
        {
            try
            {
                string Message = hospitalEmpanel.UpdateSplInfDetailsByValidatorApprover(StrChk, ReffNo, strHid, Type);
                if (Message == "Success")
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "UnSuccess"
                    };
                    return Content(HttpStatusCode.NotFound, Json);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/UpdateCatVDetailsByValidatorApprover")]
        public IHttpActionResult UpdateCatVDetailsByValidatorApprover(string StrChk, string ReffNo, string strHid,string type)
        {
            try
            {
                string Message = hospitalEmpanel.UpdateCatVDetailsByValidatorApprover(StrChk, ReffNo, strHid, type);
                if (Message == "Success")
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "UnSuccess"
                    };
                    return Content(HttpStatusCode.NotFound, Json);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/InsertProviderPastPerformance")]
        public IHttpActionResult InsertProviderPastPerformance([FromBody] ProviderPastPerformance pastPerformance)
        {
            DataTable dt = new DataTable();
            dt = hospitalEmpanel.InsertProviderPastPerformance(pastPerformance.pastPerformance);
            string Message = hospitalEmpanel.InsertProviderPastPerformance(dt, pastPerformance.hospitalEmpanelmentDataBO);
            if (Message == "Success")
            {
                var Json = new
                {
                    Data = Message,
                    Message = "Success"
                };
                return Content(HttpStatusCode.OK, Json);
            }
            else
            {
                var Json = new
                {
                    Data = Message,
                    Message = "UnSuccess"
                };
                return Content(HttpStatusCode.NotFound, Json);
            }
        }
        [HttpPost]
        [Route("api/HEMController/ProviderSpecialityDetails")]
        public IHttpActionResult ProviderSpecialityDetails([FromBody] SpecialityDetails specialityDetails)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.ProviderSpecialityDetails(specialityDetails.empanelSpecialityDetails);
                string Message = hospitalEmpanel.ProviderSpecialityDetails(dt, specialityDetails.ReffNo, specialityDetails.strHid);
                if (Message == "Success")
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "UnSuccess"
                    };
                    return Content(HttpStatusCode.NotFound, Json);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpPost]
        [Route("api/HEMController/InsertProviderFunctionaries")]
        public IHttpActionResult InsertProviderFunctionaries([FromBody] ProviderFunctionaries providerFunctionaries)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.InsertProviderFunctionaries(providerFunctionaries.empanelProvider);
                string Message = hospitalEmpanel.InsertProviderFunctionaries(dt, providerFunctionaries.RefNo, providerFunctionaries.HID);
                if (Message == "Success")
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                }
                else
                {
                    var Json = new
                    {
                        Data = Message,
                        Message = "UnSuccess"
                    };
                    return Content(HttpStatusCode.NotFound, Json);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/DeleteSpecistDetailsBasedOnType")]
        public IHttpActionResult DeleteSpecistDetailsBasedOnType(string refno, string hid, string specialityId, string type)
        {
            try
            {
                DataTable dt = new DataTable();
                string Message = hospitalEmpanel.DeleteSpecistDetailsBasedOnType(refno, hid, specialityId, type);
              
                    var Json = new
                    {
                        Data = Message,
                        Message = "Success"
                    };
                    return Content(HttpStatusCode.OK, Json);
                
               
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        //Medical Registration
        [HttpPost]
        [Route("api/HEMController/InsertMedicalCareEstablishmentRegistrationDetails")]
        public IHttpActionResult InsertMedicalCareEstablishmentRegistrationDetails([FromBody] MedicalCareEstablishmentRegistrationDetails medicalCareEstablishment)
        {
            DataTable dt = new DataTable();
            dt = hospitalEmpanel.InsertMedicalCareEstablishmentRegistrationDetails(medicalCareEstablishment.empanelAccount);
            string Message = hospitalEmpanel.InsertMedicalCareEstablishmentRegistrationDetails(medicalCareEstablishment.hospitalEmpanelmentDataBO, dt);
            if (Message == "Success")
            {
                var Json = new
                {
                    Data = Message,
                    Message = "Success"
                };
                return Content(HttpStatusCode.OK, Json);
            }
            else
            {
                var Json = new
                {
                    Data = Message,
                    Message = "UnSuccess"
                };
                return Content(HttpStatusCode.NotFound, Json);
            }
        }
        [HttpPost]
        [Route("api/HEMController/InsertUpdateHospitalStaffInfo")]
        public IHttpActionResult InsertUpdateHospitalStaffInfo([FromBody] HospEmpanelOtherStaffDetailsBO empanelOtherStaffDetailsBO)
        {
            string Message = hospitalEmpanel.InsertUpdateHospitalStaffInfo(empanelOtherStaffDetailsBO); ;
            if (Message == "Success")
            {
                var Json = new
                {
                    Data = Message,
                    Message = "Success"
                };
                return Content(HttpStatusCode.OK, Json);
            }
            else
            {
                var Json = new
                {
                    Data = Message,
                    Message = "UnSuccess"
                };
                return Content(HttpStatusCode.NotFound, Json);
            }
        }
        [HttpPost]
        [Route("api/HEMController/DeleteStaffInfo")]
        public IHttpActionResult DeleteStaffInfo(long staffId)
        {
            string Message = hospitalEmpanel.DeleteStaffInfo(staffId); ;
            if (Message == "Success")
            {
                var Json = new
                {
                    Data = Message,
                    Message = "Success"
                };
                return Content(HttpStatusCode.OK, Json);
            }
            else
            {
                var Json = new
                {
                    Data = Message,
                    Message = "UnSuccess"
                };
                return Content(HttpStatusCode.NotFound, Json);
            }
        }

        [HttpPost]
        [Route("api/HEMController/CreateNewHistoryId")]
        public IHttpActionResult CreateNewHistoryId([FromBody] NewHistoryDetails newHistoryDetails)
        {
            
            var dtMedical = hospitalEmpanel.InsertMedicalCareEstablishmentRegistrationDetails(newHistoryDetails.empanelAccountCertificate);
            var dtProvider = hospitalEmpanel.InsertProviderFunctionaries(newHistoryDetails.providerFunctionaries);           
            var dtinfrastructure = hospitalEmpanel.ProviderSpecialityDetails(newHistoryDetails.specialityDetails);
            var dtCategories = hospitalEmpanel.InsertCategories(newHistoryDetails.categories);
            var dtCrititcals = hospitalEmpanel.InsertCriticalFacilities(newHistoryDetails.critical_Facilities_);
            var dtPastPerformance = hospitalEmpanel.InsertProviderPastPerformance(newHistoryDetails.providerPastPerformance);
            var dtequipments = hospitalEmpanel.InsertEquipments(newHistoryDetails.equipment_Details);
            var dtSpecilist = hospitalEmpanel.InsertSpecilistDetails(newHistoryDetails.specilistDetails);
            var dtOtherStaff = hospitalEmpanel.InsertOtherStaffDetails(newHistoryDetails.OtherStaffDetails);
            string Message=string.Empty;
            Message = hospitalEmpanel.CreateNewHistoryId(newHistoryDetails.objHospitalEmpanelmentDataBO,dtMedical,dtProvider,dtinfrastructure,dtCategories, dtCrititcals, dtequipments, dtPastPerformance, dtSpecilist, dtOtherStaff);
            if (Message != null)
            {
                var Json = new
                {
                    Data = Message,
                    Message = "Success"
                };
                return Content(HttpStatusCode.OK, Json);
            }
            else
            {
                var Json = new
                {
                    Data = "Something went wrong",
                    Message = "Something went wrong"
                };
                return Content(HttpStatusCode.NotFound, Json);
            };

        }

        [HttpGet]
        [Route("api/HEMController/FetchAccreditationsCertifications")]
        public IHttpActionResult FetchAccreditationsCertifications(string strRefno, string strHid, string strentitytype, string strentitycode)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.FetchAccreditationsCertifications(strRefno, strHid, strentitytype, strentitycode);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("api/HEMController/GetAutoAffiliation")]
        public IHttpActionResult GetAutoAffiliation(string entitycode)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.GetAutoAffiliation(entitycode);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("api/HEMController/existHopitalregNO")]
        public IHttpActionResult existHopitalregNO(string regno, string tpacode, string type)
        {
            try
            {
                DataTable dt = new DataTable();
                string approved_date = hospitalEmpanel.existHopitalregNO(regno,tpacode,type);
                if (string.IsNullOrEmpty(approved_date))
                {
                    return NotFound();
                }

                return Ok(approved_date);             
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("api/HEMController/GetMasterTypeData")]
        public IHttpActionResult GetMasterTypeData(string MasterTypeCode, string entitycode)
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.FetchMasterTypeData(MasterTypeCode, entitycode);
                if (dt == null || dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "GetMasterTypeData data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetMasterTypeData" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("api/HEMController/FillEmpSpecialistInfoGrid")]
        public IHttpActionResult FillEmpSpecialistInfoGrid(string Reffno, string Hid)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.FillEmpSpecialistInfoGrid(Reffno, Hid);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("api/HEMController/GetSpecialityCriteria")]
        public IHttpActionResult GetSpecialityCriteria(string refNo, string hid, string SPECIALITYID)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.GetSpecialityCriteria(refNo, hid, SPECIALITYID);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/GetSpecialityProcedure")]
        public IHttpActionResult GetSpecialityProcedure(string refNo, string hid, string SPECIALITYID)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.GetSpecialityProcedure(refNo, hid, SPECIALITYID);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("api/HEMController/GetSpecialityDetail")]
        public IHttpActionResult GetSpecialityDetail(string refNo, string hid, string SPECIALITYID)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.GetSpecialityDetail(refNo, hid, SPECIALITYID);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("api/HEMController/SelectCategoriesWiseBedInfrastructure")]
        public IHttpActionResult SelectCategoriesWiseBedInfrastructure(string REFNO, string HID, string entitytype, string entitycode)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.SelectCategoriesWiseBedInfrastructure(REFNO, HID, entitytype, entitycode);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/GetPackageListFileName")]
        public IHttpActionResult GetPackageListFileName(string entitycode)
        {
            try
            {
                DataTable dt = new DataTable();
                string approved_date = hospitalEmpanel.GetPackageListFileName(entitycode);
                if (string.IsNullOrEmpty(approved_date))
                {
                    return NotFound();
                }

                return Ok(approved_date);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("api/HEMController/SearchEmpanelmentdata")]
        public IHttpActionResult SearchEmpanelmentdata(string Refno, string CEOMobile, string CEOEmail, string EntityPANNo, string EntityREGNo)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = hospitalEmpanel.SearchEmpanelmentdata(Refno, CEOMobile, CEOEmail, EntityPANNo, EntityREGNo);
                if (dt != null || dt.Rows.Count != 0)
                {
                    var Json = new
                    {
                        Data = dt,
                        Message = "Success"
                    };
                    return Ok(Json);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [HttpGet]
        [Route("api/HEMController/GetRegistrationDetails")]
        public IHttpActionResult GetRegistrationDetails(string tabname)
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.GetRegistrationDetails(tabname);
                if (dt == null || dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "GetRegistrationDetails data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetRegistrationDetails" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("api/HEMController/UpdateRegistrationStatus")]
        public IHttpActionResult UpdateRegistrationStatus(UpdateRegistrationStatus updateRegistrationStatus)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                objHospitalEmpanelmentDAL.UpdateRegistrationStatus(updateRegistrationStatus.Refno, updateRegistrationStatus.Action, updateRegistrationStatus.Remarks);
                return Ok("success");//Request.CreateResponse(HttpStatusCode.OK, "Registration Status Upadated Successfully !!");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("UpdateRegistrationStatus" + ex.ToString(), "API", strerrorLogPath);
                return NotFound();//Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while Updating Registration Status");
            }
        }

        [HttpGet]
        [Route("api/HEMController/GetSVCRegistrationDetails")]
        public IHttpActionResult GetSVCRegistrationDetails()
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.GetSVCRegistrationDetails();
                if (dt == null || dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "GetSVCRegistrationDetails data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetSVCRegistrationDetails" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
        [HttpGet]
        [Route("api/HEMController/GetDVCRegistrationDetails")]
        public IHttpActionResult GetDVCRegistrationDetails()
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.GetDVCRegistrationDetails();
                if (dt == null || dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "GetDVCRegistrationDetails data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetDVCRegistrationDetails" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("api/HEMController/UpdateVerificationStatus")]
        public IHttpActionResult UpdateVerificationStatus(UpdateVerificationStatus updateVerificationStatus)
        {
            try
            {
                var objHospitalEmpanelmentDAL = new HEM();
                objHospitalEmpanelmentDAL.UpdateVerificationStatus( updateVerificationStatus.Refno, updateVerificationStatus.isVerified, updateVerificationStatus.Status,updateVerificationStatus.Remarks,updateVerificationStatus.userRole);
                return Ok("success");//Request.CreateResponse(HttpStatusCode.OK, "Registration Status Upadated Successfully !!");
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("UpdateVerificationStatus" + ex.ToString(), "API", strerrorLogPath);
                return NotFound();//Request.CreateResponse(HttpStatusCode.InternalServerError, "An error occurred while Updating Registration Status");
            }
        }

        [HttpGet]
        [Route("api/HEMController/GetProviderStatus")]
        public IHttpActionResult GetProviderStatus(string userrole, string lookup_type_id)
        {
            try
            {
                DataTable dt = objHospitalEmpanelmentDAL.GetProviderStatus(userrole, lookup_type_id);
                if (dt == null || dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var jsonData = new
                {
                    Data = dt,
                    Message = "GetProviderStatusDetails data retrieved successfully"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("GetProviderStatus" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
    }
}