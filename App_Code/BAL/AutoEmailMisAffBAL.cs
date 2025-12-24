using System;
using System.Data;
using System.Collections;
using System.Web;

/// <summary>
/// Summary description for AutoEmailMisAffBAL
/// </summary>
public class AutoEmailMisAffBAL
{
    #region PRIVATE FIELDS
    AutoEmailMisAffDAL objAutoEmailMisAffDAL = null;
    #endregion

    #region CONSTRUCTOR
    public AutoEmailMisAffBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public bool validatetpaname(string strtpa)
    {
        objAutoEmailMisAffDAL = new AutoEmailMisAffDAL();
        bool tpa = false;
        try
        {
            tpa = objAutoEmailMisAffDAL.validatetpaname(strtpa);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objAutoEmailMisAffDAL = null;
        }
        return tpa;
    }

    public bool validatetpanameScheme(string schemename)
    {
        objAutoEmailMisAffDAL = new AutoEmailMisAffDAL();
        bool tpa = false;
        try
        {
            tpa = objAutoEmailMisAffDAL.validatetpanameScheme(schemename);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objAutoEmailMisAffDAL = null;
        }
        return tpa;
    }

    public void SaveUpdateAutoEmailInfo(AutoEmailAffBO objAutoEmailAffBO, string Type, string rowid)
    {
        objAutoEmailMisAffDAL = new AutoEmailMisAffDAL();
        try
        {
            objAutoEmailMisAffDAL.SaveUpdateAutoEmailInfo(objAutoEmailAffBO, Type, rowid);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            objAutoEmailMisAffDAL = null;
        }
    }

    public void FillGridView()
    {
        objAutoEmailMisAffDAL = new AutoEmailMisAffDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = objAutoEmailMisAffDAL.FillGridView();
            string cachekay = "AutoMisEmailAffilictionCache";
            HttpRuntime.Cache.Insert(cachekay, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objAutoEmailMisAffDAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    public bool AutoEmailaffDataExist(string payerCode, string Schemecode, string RowId, string Btntxt, string reportType)
    {
        objAutoEmailMisAffDAL = new AutoEmailMisAffDAL();
        bool Exist = false;
        try
        {
            Exist = objAutoEmailMisAffDAL.AutoEmailaffDataExist(payerCode, Schemecode, RowId, Btntxt, reportType);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            objAutoEmailMisAffDAL = null;
        }
        return Exist;
    }

    public DataTable GetAffEntityEmail()
    {
        objAutoEmailMisAffDAL = new AutoEmailMisAffDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = objAutoEmailMisAffDAL.GetAffEntityEmail();
        }
        catch (Exception ex)
        {  
            throw ex;
        }
        return dt;
    }

    public string GetEntityName(string entitycode)
    {
        string StrName = "";
        objAutoEmailMisAffDAL=new AutoEmailMisAffDAL();
        try
        {
            StrName = Convert.ToString(objAutoEmailMisAffDAL.GetEntityName(entitycode));
        }
        catch (Exception ex)
        {     
            throw ex;
        }
        return StrName;
    }

    public string GetSchemeName(string entitycode,string schemecode)
    {
        string StrName = "";
        objAutoEmailMisAffDAL = new AutoEmailMisAffDAL();
        try
        {
            StrName = Convert.ToString(objAutoEmailMisAffDAL.GetSchemeName(entitycode, schemecode));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return StrName;
    }

    #region AuditTrailInfo

    public void InsertAuditTrailInfo(MisEmailAuditTrailBO objMisEmailAuditTrailBO)
    {
        objAutoEmailMisAffDAL = new AutoEmailMisAffDAL();
        try
        {
            objAutoEmailMisAffDAL.InsertAuditTrailInfo(objMisEmailAuditTrailBO);
        }
        catch (Exception ex)
        {    
            throw ex;
        }
    }

    public DataTable FillAuditTrailGridView(string EntityCode,string startTime,string EndTime)
    {
        objAutoEmailMisAffDAL = new AutoEmailMisAffDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = objAutoEmailMisAffDAL.FillAuditTrailGridView(EntityCode, startTime, EndTime);
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion

    #endregion
}
