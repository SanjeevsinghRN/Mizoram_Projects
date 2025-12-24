using Microsoft.AspNetCore.Http;
using RN.CLAIM_BOL;
using RN.CLAIM_COMMON;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Resources;
using System.Web;
using System.Web.Http;

namespace WEBAPI.Controllers
{
    public class BISRegistrationController : ApiController
    {
        private BISRegistration _bISRegistration;
        string strerrorLogPath = ConfigurationManager.AppSettings["ErrorLogPath"].ToString();
        ResourceManager rm = new ResourceManager("WEBAPI.Response", typeof(Response).Assembly);
        public BISRegistrationController()
        {
            _bISRegistration = new BISRegistration();
        }
        [HttpPost]
        [Route("api/BISRegistrationController/InsertBISMemberDetails")]
        public IHttpActionResult InsertBISmemberDetails([FromBody] List<BIS_MemberRegistrationDetails> lstDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                List<BIS_Member_Enrollment_Response> data = new List<BIS_Member_Enrollment_Response>();
                data = _bISRegistration.InsertBISmemberDetails(lstDetails);              
                return Content(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("ValidateMemberDetails_Create" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
        [HttpPost]
        [Route("api/BISRegistrationController/BlockBISMemberDetails")]
        public IHttpActionResult BlockBISMemberDetails([FromBody] List<BISMembersStatus> lstDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                List<BISMembersStatus> data = new List<BISMembersStatus>();
                data = _bISRegistration.BlockMembers(lstDetails);
                return Content(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("BlockBISMemberDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
        [HttpPost]
        [Route("api/BISRegistrationController/ValidateMemberDetails_Create")]
        public IHttpActionResult ValidateMemberDetails_Create([FromBody] List<BIS_MemberRegistrationDetails> lstDetails)
        {
            List<string> ValidationMessage = new List<string>();
            try
            {
                ValidationMessage = _bISRegistration.ValidateMemberDetails_Create(lstDetails);
                string strRespnseName = rm.GetString("success");
                if (ValidationMessage.Count == 0)
                {
                    return Content(HttpStatusCode.OK, strRespnseName);
                }
                else
                {
                    return Content(HttpStatusCode.OK, ValidationMessage);
                }
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("ValidateMemberDetails_Create" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.NotFound, ex.ToString());
            }
        }
        [HttpPost]
        [Route("api/BISRegistrationController/ValidateMemberDetails_Verify")]
        public IHttpActionResult ValidateMemberDetails_Verify([FromBody] List<BIS_MemberRegistrationDetails> Details)
        {
            List<string> ValidationMessage = new List<string>();
            try
            {
                ValidationMessage = _bISRegistration.ValidateMemberDetails_Verify(Details);
                string strRespnseName = rm.GetString("success");
                if (ValidationMessage.Count == 0)
                {
                    return Content(HttpStatusCode.OK, strRespnseName);
                }
                else
                {
                    return Content(HttpStatusCode.OK, ValidationMessage);
                }
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("FindUserWithrationCard" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.NotFound, ex.ToString());
               
            }
        }
        [HttpGet]
        [Route("api/BISRegistrationController/FindUserWithrationCard")]
        public IHttpActionResult FindUserWithrationCard(string cardId,string cardType)
        {
            try
            {
                if(_bISRegistration.FindMemberbyRationCardNumber(cardId, cardType))
                {
                    //string strRespnseName = rm.GetString("DataFound");
                    //var respose = CommonRespose<string>.Respose(strRespnseName);
                    //return Content(HttpStatusCode.OK, respose);
                    return Content(HttpStatusCode.OK, "true");
                }
                else
                {
                    //string strRespnseName = rm.GetString("DataNotFound");
                    //var respose = CommonRespose<string>.Respose(strRespnseName);
                    //return Content(HttpStatusCode.OK, respose);
                    return Content(HttpStatusCode.OK, "false");
                }
            }
            catch(Exception ex)
            {
                RN_Logger.LogMessage("FindUserWithrationCard" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpGet]
        [Route("api/BISRegistrationController/FetchMembersVerification")]
        public IHttpActionResult FetchMembersVerification(string entitycode, string EnrollmentID, string MemberID, string RationCardNo, string MembName, int Gender, string Mobile, int District, int Taluk, int Village, string PinCode,string SearchAll,string BeneficiaryType,string BeneficiaryMobile,string SearchBy=null,string SearchValue=null)
        {
            try
            {
                DataTable dt = _bISRegistration.FetchMembers_Verification(entitycode, EnrollmentID, MemberID, RationCardNo, MembName, Gender, Mobile, District, Taluk, Village, PinCode, SearchAll,BeneficiaryType, BeneficiaryMobile, SearchBy, SearchValue);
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
                RN_Logger.LogMessage("FetchMembersVerification" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }

        [HttpGet]
        [Route("api/BISRegistrationController/FetchRedoKYC_Members")]
        public IHttpActionResult FetchRedoKYC_Members(string entitycode, string EnrollmentID, string MemberID, string RationCardNo, string MembName, int? Gender, string Mobile, int? District, int? Taluk, int? Village, string PinCode, string SearchAll, string BeneficiaryType, string BeneficiaryMobile)
        
        {
            try
            {
                DataTable dt = _bISRegistration.FetchRedoKYC_Members(entitycode, EnrollmentID, MemberID, RationCardNo, MembName, Gender, Mobile, District, Taluk, Village, PinCode, SearchAll, BeneficiaryType, BeneficiaryMobile);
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
                RN_Logger.LogMessage("FetchMembersRedoEKYC" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpGet]
        [Route("api/BISRegistrationController/DataValidationWithAadharDetails")]
        public IHttpActionResult DataValidationWithAadharDetails(string registrationNumber)
        {
            decimal percentage = 0;
            try
            {
                percentage = _bISRegistration.DataValidationWithAadharDetails(registrationNumber);
                if (percentage>=80)
                {
                    //call main SP
                    var jsonData = new
                    {
                        Percentage = percentage,
                        Message = "true"
                    };
                    return Content(HttpStatusCode.OK, jsonData);
                }
                else
                {
                    var jsonData = new
                    {
                        Percentage = percentage,
                        Message = "false"
                    };
                    return Content(HttpStatusCode.OK, jsonData);
                }
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("DataValidationWithAadharDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
        [HttpPost]
        [Route("api/BISRegistrationController/InsertBISAadhaarDetails")]
        public IHttpActionResult InsertBISAadhaarDetails([FromBody] List<BIS_MemberAadhaarDetails> lstDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                strOutput = _bISRegistration.InsertBISAadhaarDetails(lstDetails);
                List<string> Message = new List<string>();
                Message.Add(strOutput.ToLower());
                return Content(HttpStatusCode.OK, Message);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertBISAadhaarDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
        [HttpPost]
        [Route("api/BISRegistrationController/InsertDataToMemberDetailsBasedOnAction")]
        public IHttpActionResult InsertDataToMemberDetailsBasedOnAction([FromBody] InsertDataToMemberDetails Details)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                strOutput = _bISRegistration.InsertBISDetails(Details);
                List<string> Message = new List<string>();
                Message.Add(strOutput.ToLower());
                return Content(HttpStatusCode.OK, Message);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertDataToMemberDetailsBasedOnAction" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
        [HttpGet]
        [Route("api/BISRegistrationController/FetchGovEmployeeDetails")]
        public IHttpActionResult FetchGovEmployeeDetails(string GovId, string AadharId)
        {
            try
            {
                DataTable dt = _bISRegistration.FetchGovEmployeeDetails(GovId, AadharId);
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
                RN_Logger.LogMessage("FetchGovEmployeeDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpGet]
        [Route("api/BISRegistrationController/FetchMemberNFSADetails")]
        public IHttpActionResult FetchMemberNFSADetails(string FamilyId, string AadharNumber)
        {
            try
            {
                DataTable dt = _bISRegistration.FetchMemberNFSADetails(FamilyId, AadharNumber);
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
                RN_Logger.LogMessage("FetchMemberNFSADetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpGet]
        [Route("api/BISRegistrationController/FetchGovMusterEmployeeDetails")]
        public IHttpActionResult FetchGovMusterEmployeeDetails(string GovId, string AadharId)
        {
            try
            {
                DataTable dt = _bISRegistration.FetchGovMusterEmployeeDetails(GovId, AadharId);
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
                RN_Logger.LogMessage("FetchGovMusterEmployeeDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpGet]
        [Route("api/BISRegistrationController/FetchPensionerDetails")]
        public IHttpActionResult FetchPensionerDetails(string GovId, string AadharId)
        {
            try
            {
                DataTable dt = _bISRegistration.FetchPensionerDetails(GovId, AadharId);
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
                RN_Logger.LogMessage("FetchPensionerDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpGet]
        [Route("api/BISRegistrationController/VerifyUserByRefernceNo")]
        public IHttpActionResult VerifyUserByRefernceNo(string SourceType, string ReferenceNumber)
        {
            try
            {
                if (_bISRegistration.FindUserByReferenceNumber(SourceType, ReferenceNumber))
                {
 
                    return Content(HttpStatusCode.OK, "true");
                }
                else
                {
                    return Content(HttpStatusCode.OK, "false");
                }
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("VerifyUserByRefernceNo" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpGet]
        [Route("api/BISRegistrationController/FetchMemberAadhaarOrPMJAYDetails")]
        public IHttpActionResult FetchMemberAadhaarOrPMJAYDetails(string MemberRegNo, string MemberAadhaarNo, string DetailsType)
        {
            try
            {
                DataTable dt = _bISRegistration.FetchMemberAadhaarOrPMJAYDetails(MemberRegNo, MemberAadhaarNo, DetailsType);
                if (dt == null || dt.Rows.Count == 0)
                {
                    var jsonData1= new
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
                RN_Logger.LogMessage("FetchMemberAadhaarOrPMJAYDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpPost]
        [Route("api/BISRegistrationController/InsertBISPMJAYDetails")]
        public IHttpActionResult InsertBISPMJAYDetails([FromBody] List<BIS_MemberAadhaarDetails> lstDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                strOutput = _bISRegistration.InsertBISPMJAYDetails(lstDetails);
                List<string> Message = new List<string>();
                Message.Add(strOutput.ToLower());
                return Content(HttpStatusCode.OK, Message);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertBISPMJAYDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
        [HttpGet]
        [Route("api/BISRegistrationController/FetchMembersTransaction")]
        public IHttpActionResult FetchMembersTransaction(string userId, string EnrollmentID, string MemberID, string RationCardNo, string MembName, int? Gender, string Mobile, int? District, int? Taluk, int? Village, string PinCode,string Level,string status,DateTime? FromDate=null ,DateTime? ToDate = null)
        {
            try
            {
                DataSet dt = _bISRegistration.FetchMembers_Transaction(userId,EnrollmentID, MemberID, RationCardNo, MembName, Gender, Mobile, District, Taluk, Village, PinCode, Level, status,FromDate,ToDate);
                if (dt == null || dt.Tables.Count==0)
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
                    Data = new
                    {
                        PendingData = dt.Tables[0],  // First DataTable
                         RejectedData= dt.Tables.Count > 1 ? dt.Tables[1] : new DataTable(), // Second DataTable (if exists)
                        ApprovedData = dt.Tables.Count > 2 ? dt.Tables[2] : new DataTable() ,// Third DataTable (if exists)
                        PendingDataFromISA = dt.Tables.Count > 2 ? dt.Tables[2] : new DataTable() // Third DataTable (if exists)
                    },
                    Message = "success"
                };

                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("FetchMembersTransaction" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }

        [HttpPost]
        [Route("api/BISRegistrationController/InsertBISApprovalDetails")]
        public IHttpActionResult InsertBISApprovalDetails([FromBody] List<BIS_MemberApprovalDetails> lstDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                strOutput = _bISRegistration.InsertBISApprovalDetails(lstDetails);
                List<string> Message = new List<string>();
                Message.Add(strOutput.ToLower());
                return Content(HttpStatusCode.OK, Message);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertBISApprovalDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
        [HttpGet]
        [Route("api/BISRegistrationController/FetchMasterAttachmentDetails")]
        public IHttpActionResult FetchMasterAttachmentDetails(string CategoryType)
        {
            try
            {
                DataTable dt = _bISRegistration.FetchMasterAttachmentDetails(CategoryType);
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
                RN_Logger.LogMessage("FetchMasterAttachmentDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpPost]
        [Route("api/BISRegistrationController/InsertAttchmentCategory")]
        public IHttpActionResult InsertAttchmentCategory([FromBody] List<BIS_Attachment_Category> lstDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                strOutput = _bISRegistration.InsertAttchmentCategory(lstDetails);
                List<string> Message = new List<string>();
                Message.Add(strOutput.ToLower());
                return Content(HttpStatusCode.OK, Message);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertAttchmentCategory" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
        [HttpPost]
        [Route("api/BISRegistrationController/InsertAttchmentMaster")]
        public IHttpActionResult InsertAttchmentMaster([FromBody] List<BIS_Member_Attachment_Master> lstDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                strOutput = _bISRegistration.InsertAttchmentMaster(lstDetails);
                List<string> Message = new List<string>();
                Message.Add(strOutput.ToLower());
                return Content(HttpStatusCode.OK, Message);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertAttchmentMaster" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }

        //Vignesh
        [HttpGet]
        [Route("api/BISRegistrationController/FetchBeneficiaryCategoryType")]
        public IHttpActionResult FetchBeneficiaryCategoryType(string strMobileNumber)
        {
            try
            {
                DataTable dt = _bISRegistration.FetchBeneficiaryCategoryType(strMobileNumber);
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
                RN_Logger.LogMessage("FetchBeneficiaryCategoryType" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpPost]
        [Route("api/BISRegistrationController/InsertBisMemberPaymentDetails")]
        public IHttpActionResult InsertBisMemberPaymentDetails([FromBody] BIS_MEMBER_PAYMENT_DETAILS PaymentDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                strOutput = _bISRegistration.InserBISMemberPaymentDetails(PaymentDetails);
                return Content(HttpStatusCode.OK, strOutput);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("InsertAttchmentMaster" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
        [HttpGet]
        [Route("api/BISRegistrationController/FetchMemberPaymentDetails")]
        public IHttpActionResult FetchMemberPaymentDetails(string strRefID, string strAadhaarNo, string strFamilyID)
        {
            try
            {
                DataTable dt = _bISRegistration.FetchMemberPaymentDetails(strRefID,strAadhaarNo,strFamilyID);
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
                RN_Logger.LogMessage("FetchMemberPaymentDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }

        [HttpGet]
        [Route("api/BISRegistrationController/FetchBISMemberAttachmentDetails")]
        public IHttpActionResult FetchBISMemberAttachmentDetails(string MemberRegistrationNumber)
        {
            try
            {
                DataTable dt = _bISRegistration.FetchBISMemberAttachmentDetails(MemberRegistrationNumber);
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
                RN_Logger.LogMessage("FetchMemberPaymentDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }

        [HttpGet]
        [Route("api/BISRegistrationController/BIS_AssignCase")]
        public IHttpActionResult BIS_AssignCase(string UserID, string USerRole, string Level, string status)
        {
            try
            {
                DataSet dt = _bISRegistration.BIS_AssignCase(UserID, USerRole, Level, status);
                if (dt == null || dt.Tables[0].Rows.Count == 0)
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
                RN_Logger.LogMessage("BIS_AssignCase" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("api/BISRegistrationController/FetchPendingcount")]
        public int FetchPendingcount(string Level)
        {
            int count = 0;
            try
            {
                count = _bISRegistration.FetchPendingcount(Level);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("FetchPendingcount" + ex.ToString(), "API", strerrorLogPath);
                //return InternalServerError(ex);
            }
            return count;
        }

        [HttpGet]
        [Route("api/BISRegistrationController/BIS_AllocatedCase")]
        public IHttpActionResult BIS_AllocatedCase(string UserID, string USerRole, string Level, string status)
        {
            try
            {
                DataSet dt = _bISRegistration.BIS_AllocatedCase(UserID, USerRole, Level, status);
                if (dt == null || dt.Tables[0].Rows.Count == 0)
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
                RN_Logger.LogMessage("BIS_AllocatedCase" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
        [HttpGet]
        [Route("api/BISRegistrationController/FetchBlocklistMembers")]
        public IHttpActionResult FetchBlocklistMembers(string entitycode, string EnrollmentID, string MemberID, string RationCardNo, string MembName, int? Gender, string Mobile, int? District, int? Taluk, int? Village, string PinCode, string MUHSID, string BeneficiaryType, string BeneficiaryMobile)

        {
            try
            {
                DataTable dt = _bISRegistration.FetchBlocklistMembers(entitycode, EnrollmentID, MemberID, RationCardNo, MembName, Gender, Mobile, District, Taluk, Village, PinCode, MUHSID, BeneficiaryType, BeneficiaryMobile);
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
                RN_Logger.LogMessage("FetchBlocklistMembers" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }
        [HttpGet]
        [Route("api/BISRegistrationController/FetchAuditMembersDetails")]
        public IHttpActionResult FetchAuditMembersDetails(string entitycode, string EnrollmentID, string MemberID, string RationCardNo, string MembName, int? Gender, string Mobile, int? District, int? Taluk, int? Village, string PinCode, string MUHSID, string BeneficiaryType, string BeneficiaryMobile)

        {
            try
            {
                DataTable dt = _bISRegistration.FetchAuditMemberDetails(entitycode, EnrollmentID, MemberID, RationCardNo, MembName, Gender, Mobile, District, Taluk, Village, PinCode, MUHSID, BeneficiaryType, BeneficiaryMobile);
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
                RN_Logger.LogMessage("FetchBlocklistMembers" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }
        }


        [HttpPost]
        [Route("api/BISRegistrationController/BISEnableOrDisableMembers")]
        public IHttpActionResult BISEnableOrDisableMembers([FromBody] List<BISMembersStatus> lstDetails)
        {
            string strOutput = rm.GetString("Unsuccess");
            try
            {
                List<BISMembersStatus> data = new List<BISMembersStatus>();
                data = _bISRegistration.BISEnableOrDisableMembers(lstDetails);
                return Content(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("BlockBISMemberDetails" + ex.ToString(), "API", strerrorLogPath);
                return Content(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }
    }
}
