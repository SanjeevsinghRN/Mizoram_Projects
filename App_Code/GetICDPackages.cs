using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services;
using IdentityModel.Client;
using System.Data;
[System.Web.Script.Services.ScriptService]


/// <summary>
/// Summary description for GetICDPackages
/// </summary>

public class GetICDPackages {

    public GetICDPackages () {
               
        //InitializeComponent(); 
    }

    /// <summary>
    /// Parameters
    /// </summary>
    internal class Token
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }
    }

    /// <summary>
    /// Call Webmethod
    /// </summary>
    /// <param name="prefixText">Pass Input parameter</param>
    /// <returns>ICD Package list</returns>
    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPackageIDC(string prefixText)
    {
        
        List<string> Idcpackagelist = Task.Run(() => GetICDPackagesList(prefixText)).GetAwaiter().GetResult();

        DataTable dt = new DataTable();
        dt.Columns.Add("ICD_package_list", typeof(string));
        foreach (string package in Idcpackagelist)
        {
            DataRow row = dt.NewRow();
            row["ICD_package_list"] = package;
            dt.Rows.Add(row);
        }

        List<string> packages = new List<string>();
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                packages.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["ICD_package_list"].ToString(), "- test"));
            }
        }

        return packages.ToArray();
    }

   
    /// <summary>
    /// Call IDC Api 
    /// </summary>
    /// <param name="prefixText">Pass Input parameter</param>
    /// <returns>Get package details</returns>
    public static async Task<List<string>> GetICDPackagesList(string prefixText)
    {
        try
        {
            HttpRequestMessage request;
            var client = new HttpClient();
            
            string baseAddress = @"https://icdaccessmanagement.who.int/connect/token";

            string grant_type = "client_credentials";
            string client_id = "f62abd51-470f-43ea-98d5-b7f21e9cd2e4_7ebec393-d2e5-4c6b-9e1d-9afda3c65de5";
            string client_secret = "g5boP/aPmZfbvjnIaQPOPxpCayLWQS2vpj0RAXF4fXc=";
            string scope = "icdapi_access";

            var form = new Dictionary<string, string>
                {
                    {"grant_type", grant_type},
                    {"scope" , scope},
                    {"client_id", client_id},                    
                    {"client_secret", client_secret},
                };

            HttpResponseMessage tokenResponse = await client.PostAsync(baseAddress, new FormUrlEncodedContent(form));
            var jsonContent = await tokenResponse.Content.ReadAsStringAsync();
            Token token = JsonConvert.DeserializeObject<Token>(jsonContent);


            client.SetBearerToken(token.AccessToken);

            request = new HttpRequestMessage(HttpMethod.Get, "https://id.who.int/icd/entity");

            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            request.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue("en"));
            request.Headers.Add("API-Version", "v2");
            var response = await client.SendAsync(request);
            var resultJson = response.Content.ReadAsStringAsync().Result;
            var prettyJson = JValue.Parse(resultJson).ToString(Formatting.Indented); //convert json to a more human readable fashion
            string package_search = "%" + prefixText + "%";
            var url = "https://id.who.int/icd/release/11/2022-02/mms/search?q=" + package_search;
            //  request = new HttpRequestMessage(HttpMethod.Get, "https://id.who.int/icd/release/11/2021-05/mms/search?q=" + term);
            // request = new HttpRequestMessage(HttpMethod.Get, "https://icd.who.int/ct11/Help?state=Release&lang=en");
            request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            request.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue("en"));
            request.Headers.Add("API-Version", "v2");
            response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine(response.StatusCode);
            }

            resultJson = response.Content.ReadAsStringAsync().Result; //Now resultJson has the resulting json string
            prettyJson = JValue.Parse(resultJson).ToString(Formatting.Indented); //convert json to a more human readable fashion            
            dynamic searchResult = JsonConvert.DeserializeObject(resultJson);
            var des = searchResult.destinationEntities;
            List<string> packagelist = new List<string>();
            foreach (var de in searchResult.destinationEntities)
            {
                var package = de.theCode + " " + de.title;
                string Icdpackage = Convert.ToString(package);
                packagelist.Add(Icdpackage);
            }
            return packagelist;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    
}
