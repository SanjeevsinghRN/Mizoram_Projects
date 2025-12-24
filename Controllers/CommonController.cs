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

namespace WEBAPI.Controllers
{
    public class CommonController : ApiController
    {
        private Common_BOL common;
        string strerrorLogPath = ConfigurationManager.AppSettings["ErrorLogPath"].ToString();
        public CommonController()
        {
            common = new Common_BOL();
        }
        [HttpPost]
        [Route("api/CommonController/GETDataByTwoFields")]
        public IHttpActionResult GETTwoFieldsData([FromBody] List<InputData> objinput)
        {

            try
            {
                if (objinput == null)
                {
                    return BadRequest("The request body is not valid XML.");
                }
                List<TwoFieldData> data = common.GETTwoFieldsData(objinput);
                if (data != null)
                {

                    return Content(HttpStatusCode.OK, data);
                }
                else
                {
                    return Content(HttpStatusCode.NotFound, "No Data found");
                }

            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("login" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
        [HttpPost]
        [Route("api/CommonController/GETDataByThreeFields")]
        public IHttpActionResult GETThreeFieldsDaTa([FromBody] List<InputData> objinput)
        {

            try
            {
                if (objinput == null)
                {
                    return BadRequest("The request body is not valid XML.");
                }
                List <ThreeFieldData> data = common.GETThreeFieldsDaTa(objinput);
                if (data != null)
                {
                  return Content(HttpStatusCode.OK, data);
                }
                else
                {
                    return Content(HttpStatusCode.NotFound, "No Data found");
                }

            }
            catch (Exception ex)
            {
                RN_Logger.LogMessage("login" + ex.ToString(), "API", strerrorLogPath);
                return InternalServerError(ex);
            }
        }
        [HttpPost]
        [Route("api/CommonController/GETDataByFourFields")]
        public IHttpActionResult GETFourFieldsData([FromBody] List<InputData> objinput)
        {

            try
            {
                List<FourFieldData> data = common.GETFourFieldsData(objinput);
                if (data != null)
                {
                    return Content(HttpStatusCode.OK, data);
                }
                else
                {
                    return Content(HttpStatusCode.NotFound, "No Data found");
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
