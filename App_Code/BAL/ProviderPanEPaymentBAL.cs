using System;
using System.Data;

/// <summary>
/// Summary description for PAN_TAN_ServiceTaxHospitalBAL
/// </summary>
public class ProviderPanEPaymentBAL
{
    #region PRIVATE FIELDS
    ProviderPanEPaymentDAL ObjPanServicHosDAL = new ProviderPanEPaymentDAL();
    #endregion

    #region CONSTRUCTOR
    public ProviderPanEPaymentBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    
    public DataTable FillProviderPanTanNo(string entitycode,string userid, string userRole,string reqtype, string hospName)
    {
        DataTable dt = null;
        try
        {
           dt = new DataTable();
           dt = ObjPanServicHosDAL.FillProviderPanTanNo(entitycode, userid, userRole, reqtype, hospName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void BtnUpdateTanPan(string sql, string sqlexempt, LABSYNC_ENTITIESBO ObjLabEntitBO, PayerTaxExemptBO ObjPayertaxBO, bool isZoneGroupExists)
    {
        try
        {
            ObjPanServicHosDAL.BtnUpdateTanPan(sql, sqlexempt, ObjLabEntitBO, ObjPayertaxBO, isZoneGroupExists);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void InsertAuditTrail(LABSYNC_ENTITIESBO ObjLabEntitBO, PayerTaxExemptBO ObjPayertaxBO, string requesttype)
    {
        try
        {
            ObjPanServicHosDAL.InsertProviderPanAudit(ObjLabEntitBO, ObjPayertaxBO, requesttype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillTdsGrid(string payercode, string providercode, string requesttype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPanServicHosDAL.FillTdsGrid(payercode, providercode, requesttype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public bool IsZoneGroupExists(string payercode, string providercode, string zonegroupid, string requesttype)
    {
        bool isexists = false;
        try
        {
            isexists = ObjPanServicHosDAL.IsZoneGroupExists(payercode, providercode, zonegroupid, requesttype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isexists;
    }

    public DataTable FillProvederPanAuditTrailGrid(string providercode, string payercode, string requesttype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPanServicHosDAL.FillProviderPANAuditTrailGrid(providercode, payercode, requesttype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public double getExemptedAmount(string entitycode, string providercode, string groupid , string fromDate, string toDate )
    {
        double exemptamount = 0;
        try
        {
            exemptamount = ObjPanServicHosDAL.getExemptedAmount(entitycode, providercode, groupid, fromDate,toDate);
        }
        catch(Exception ex)
        {
            throw ex;

        }
        return exemptamount;
    }

    public DataTable FillZoneGroupDetails(string payercode, string providercode, string zonegroupid,string requesttype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPanServicHosDAL.FillZoneGroupDetails(payercode, providercode, zonegroupid, requesttype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable FillProviderPan_Affilated(string reqtype, string entitycode, string userRole,  string userid, string ownertype, string zoneGroupId)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPanServicHosDAL.FillProviderPan_Affilated(reqtype, entitycode, userRole, userid, ownertype, zoneGroupId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public string SaveProviderPan_Affilated(string reqtype, string userRole, DataTable dtHosp, LABSYNC_ENTITIESBO ObjLabEntitBO, PayerTaxExemptBO ObjPayertaxBO)
    {
        string result = string.Empty;
        try
        {
            result = ObjPanServicHosDAL.SaveProviderPan_Affilated(reqtype, userRole, dtHosp, ObjLabEntitBO, ObjPayertaxBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    #endregion
}
