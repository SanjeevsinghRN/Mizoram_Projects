using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ABDMLogBAL
/// </summary>
public class ABDMLogBAL
{
    ABDMLogDAL objABDMLogDAL = null;
    public ABDMLogBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public string InsertDataTransaction(string entitycode, string methodName, string status, string requestPath,string URL)
    {
        objABDMLogDAL = new ABDMLogDAL();
        string ReturnData = string.Empty;
        try
        {
            ReturnData = objABDMLogDAL.InsertDataTransaction( entitycode, methodName, status, requestPath,URL);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            objABDMLogDAL = null;
        }
        return ReturnData;
    }
    public void UpdateDataTransaction(int sequenceNo, string responsePATH, string  status)
    {
        try
        {
            objABDMLogDAL = new ABDMLogDAL();
            objABDMLogDAL.UpdateDataTransaction(sequenceNo, responsePATH, status);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    public void UpdateRequestFilePath(int sequenceNo, string  RequestPath)
    {
        try
        {
            objABDMLogDAL = new ABDMLogDAL();
            objABDMLogDAL.UpdateRequestFilePath(sequenceNo, RequestPath);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
}