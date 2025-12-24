using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

/// <summary>
/// Summary description for PostResponse
/// </summary>
public class PostResponse
{
	public PostResponse()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public string PostRequest(string url, String postData)
    {
        string result = string.Empty;
        WebResponse response;
        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            byte[] byteArray = Encoding.UTF8.GetBytes(postData);
            request.ContentType = "application/json";
            request.ContentLength = byteArray.Length;      
            

            //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Ssl3;
            //System.Net.ServicePointManager.Expect100Continue = true;
            //ServicePointManager.ServerCertificateValidationCallback +=
            //    (sender, cert, chain, sslPolicyErrors) => { return true; };

            Stream dataStream = request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();
            var task = System.Threading.Tasks.Task.Run(() =>
            {
                response = request.GetResponse();
                using (dataStream = response.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(dataStream);
                    result = reader.ReadToEnd();
                }
                response.Close();
            });
            if (!task.Wait(TimeSpan.FromSeconds(90)))
            {
                throw new Exception("Timeout");
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }
}