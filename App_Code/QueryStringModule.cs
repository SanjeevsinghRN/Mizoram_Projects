using Encrypt;
using System;
using System.Text;
using System.Web;

public class QueryStringModule
{
    static ASCIIEncoding encoding;

    static QueryStringModule()
    {
        encoding = new ASCIIEncoding();
    }
      
    public static string Encrypt(string url)
    {
        string cookedUrl = url;
        try
        {
            if (url != null && (url.Contains(".aspx?") || url.Contains(".ashx?")))
            {
                cookedUrl = url.Substring(0, url.IndexOf('?') + 1);

                string[] queryStrings = url.Substring(url.IndexOf('?') + 1).Split('&');

                foreach (string queryString in queryStrings)
                {
                    if (!string.IsNullOrEmpty(queryString))
                        cookedUrl += queryString.Split('=')[0] + "=" + EncryptParam(queryString.Split('=')[0], queryString.Split('=')[1]) + "&";
                }
                cookedUrl = cookedUrl.Substring(0, cookedUrl.Length - 1);
                //cookedUrl = cookedUrl.Replace("?", "?" + PARAMETER_NAME);
            }
        }
        catch { }
        return cookedUrl;
    }

    public static string Decrypt(string url)
    {
        if (url.Contains(".aspx?"))
        {
            string path = HttpContext.Current.Request.RawUrl;
            path = path.Substring(0, path.IndexOf("?", StringComparison.Ordinal) + 1);
            path = path.Substring(path.LastIndexOf("/", StringComparison.Ordinal) + 1);

            string[] queryStrings = url.Substring(url.IndexOf('?') + 1).Split('&');

            foreach (string queryString in queryStrings)
            {
                path += queryString.Split('=')[0] + "=" + DecryptParam(queryString.Split('=')[0], queryString.Substring(queryString.IndexOf('=') + 1)) + "&";
            }
            path = path.Substring(0, path.Length - 1);
            url = path;
        }
        return url;
    }

    public static  string EncryptParam(string key, string target)
    {
        try
        {
            FE_Symmetric encryptedPasswordObject = new FE_Symmetric();
            string encryptedPassword = encryptedPasswordObject.EncryptData(key ?? string.Empty, target ?? string.Empty);
            encryptedPassword = HttpUtility.UrlEncode(encryptedPassword);
            return encryptedPassword;
        }
        catch { }
        return null;
    }
   
    public static string DecryptParam(string key, string target)
    {
        try
        {
            FE_Symmetric encryptedPasswordObject = new FE_Symmetric();
            string decodedString = encryptedPasswordObject.DecryptData(key ?? string.Empty, target ?? string.Empty);
            //decodedString = HttpUtility.UrlDecode(decodedString);
            return decodedString;
        }
        catch { }
        return null;
    }
   
    public void Dispose()
    {
        // Do nothing
    }
}