using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Resources;
using System.Web.Http;
using RN.CLAIM_BOL;
using RN.CLAIM_COMMON;

namespace WEBAPI.Controllers
{
    public class MenuController : ApiController
    {
        private MenuList _MenuList;
        string strerrorLogPath = ConfigurationManager.AppSettings["ErrorLogPath"].ToString();
        ResourceManager rm = new ResourceManager("WEBAPI.Response", typeof(Response).Assembly);

        public MenuController()
        {
            _MenuList = new MenuList();
        }

        [HttpGet]
        [Route("api/MenuController/GetUserMenuList")]
        public HttpResponseMessage GetUserMenuList(HttpRequestMessage request)
        {
            // Extract query parameters
            var queryParams = request.GetQueryNameValuePairs().ToDictionary(x => x.Key, x => x.Value);
            string RoleName = queryParams.ContainsKey("rolename") ? queryParams["rolename"] : null;
            string userId = queryParams.ContainsKey("userId") ? queryParams["userId"] : null;

            if (string.IsNullOrEmpty(userId))
            {
                return request.CreateResponse(HttpStatusCode.BadRequest, "Missing or invalid userId parameter");
            }

            try
            {
                // Call the GetUserMenuList method from MenuList
                MenuList menuList = new MenuList();
                DataSet menuData = menuList.GetUserMenuList(RoleName,userId);

                // Convert DataTable to a list of objects or any other format suitable for the response
                var menuItems = new List<object>();
                //foreach (DataRow row in menuData.Rows)
                //{
                //    menuItems.Add(new
                //    {
                //        DisplayName = row["DISPLAY_NAME"],
                //        MenuId = row["MENU_ID"],
                //        Url = row["URL"],
                //        Name = row["NAME"],
                //        DisplayOrder = row["DISPLAY_ORDER"],
                //        IsQuiclaims = row["IS_QUICLAIMS"],
                //        UrlV4 = row["URL_V4"],
                //        NaviV4Url = row["NAVI_V4_URL"]
                //    });
                //}

                return request.CreateResponse(HttpStatusCode.OK, menuData);
            }
            catch (Exception ex)
            {
                return request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("api/MenuController/GetUserModuleDetails")]
        public HttpResponseMessage GetUserModuleDetails(HttpRequestMessage request)
        {
            // Extract query parameters
            var queryParams = request.GetQueryNameValuePairs().ToDictionary(x => x.Key, x => x.Value);
            string RoleName = queryParams.ContainsKey("rolename") ? queryParams["rolename"] : null;
            string userId = queryParams.ContainsKey("userId") ? queryParams["userId"] : null;

            if (string.IsNullOrEmpty(userId))
            {
                return request.CreateResponse(HttpStatusCode.BadRequest, "Missing or invalid userId parameter");
            }

            try
            {
                MenuList menuList = new MenuList();
                DataTable menuData = menuList.GetUserModuleDetails(RoleName, userId);
                return request.CreateResponse(HttpStatusCode.OK, menuData);
            }
            catch (Exception ex)
            {
                return request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/MenuController/FetchUserRoles")]
        public IHttpActionResult FetchUserRoles(string strUserID)
        {
            try
            {
                DataTable dt = _MenuList.FetchUserRoles(strUserID);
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
    }
}
public class MenuItem
{
    public string DisplayName { get; set; }
    public int MenuId { get; set; }
    public string Url { get; set; }
    public string Name { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsQuiclaims { get; set; }
    public string UrlV4 { get; set; }
    public string NaviV4Url { get; set; }
}