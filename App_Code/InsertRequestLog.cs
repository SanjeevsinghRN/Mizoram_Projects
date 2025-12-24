using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
//using System.Text.Json;
using System.Web;
//using System.Xml;

/// <summary>
/// Summary description for InsertRequestLog
/// </summary>
public class InsertRequestLog
{
   // PreAuthBAL objPreAuthBAL = null;
    public InsertRequestLog()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public string  InsertReqLog(string Entitycode, string methodName, string doc, string aadhar,string URL)
    {
        #region declare variable
        string  RequestId = null;
        ABDMLogBAL objPreAuthBAL = new ABDMLogBAL();
       // QuiClaimsIntegration objQuiClaimsIntegration = null;
        #endregion
        try
        {
           // objQuiClaimsIntegration = new QuiClaimsIntegration();
           RequestId = objPreAuthBAL.InsertDataTransaction(Entitycode, methodName,"0","", URL);            
            if (!string.IsNullOrEmpty( RequestId) )
            {
                int SequenceNo = Convert.ToInt32(RequestId);
                #region declare and define json file save path and save json
                string logPath = ConfigurationManager.AppSettings.Get("RequestLogPath") + Entitycode + "/" + DateTime.Now.ToString("dd-MM-yyyy") + "/" + methodName + "/";
                string fileName = Path.Combine(logPath, "Request_" + SequenceNo + "_" + aadhar +  ".json");
                if (!Directory.Exists(logPath))
                    Directory.CreateDirectory(logPath);
                // xdoc.Save(fileName);
              //  string json = JsonSerializer.Serialize(doc);
                File.WriteAllText(fileName, doc);
                #endregion
                #region insert request data
                objPreAuthBAL.UpdateRequestFilePath(Convert.ToInt32(RequestId), fileName);
                #endregion
            }
        }
        catch (Exception ex)
        {
            //RN_Logger.LogMessage(ex.Message);
            //throw new Exception(global::Resources.IntegrationMessages.FailedtoSaveRequestPath);
        }
        finally
        {
           
        }
        return RequestId;
    }
    public void  InsertResponseLog(string requestid, string entityCode, string methodName, string doc,string aadhar,string status)
    {
        #region declare variable
        int RequestId = Convert.ToInt32(requestid);
    ABDMLogBAL objPreAuthBAL = new ABDMLogBAL();
        // QuiClaimsIntegration objQuiClaimsIntegration = null;
        #endregion
        try
        {
            // objQuiClaimsIntegration = new QuiClaimsIntegration();
           
            if (!string.IsNullOrEmpty(requestid))
            {
              #region declare and define xml file save path and save xml
              string logPath = ConfigurationManager.AppSettings.Get("ResponseLogPath") + entityCode + "/" + DateTime.Now.ToString("dd-MM-yyyy") + "/" + methodName + "/";
            string fileName = Path.Combine(logPath, "Response_" + RequestId +"_"+ aadhar+ ".json");
            if (!Directory.Exists(logPath))
                Directory.CreateDirectory(logPath);
            // xdoc.Save(fileName);
            //  string json = JsonSerializer.Serialize(doc);
            File.WriteAllText(fileName, doc);
                #endregion
                #region insert request data
                objPreAuthBAL.UpdateDataTransaction(Convert.ToInt32(requestid), fileName, status);
                #endregion
            }
        }
        catch (Exception ex)
        {
            //RN_Logger.LogMessage(ex.Message);
            //throw new Exception(global::Resources.IntegrationMessages.FailedtoSaveRequestPath);
        }
        finally
        {

        }
       
    }
}