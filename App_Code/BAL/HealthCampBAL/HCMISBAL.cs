using System;
using System.Data;
using System.Web;

public class HCMISBAL
{
    #region PRIVATE FILEDS
    HCMISDAL objHCMIS = null;
    #endregion

    #region CONSTRUCTOR
    public HCMISBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataSet BillMIS(string entitycode,string entitytype, string ToDate, string FromDate, string hospcode, string tpacode)
    {
      DataSet ds=null;
      try
      {
          objHCMIS = new HCMISDAL();
          ds = objHCMIS.BillMIS(entitycode, entitytype, ToDate, FromDate, hospcode, tpacode);
      }
      catch (Exception ex)
      {
          throw ex;
      }
      finally
      {
          if (objHCMIS != null) objHCMIS = null;
      }
      return ds;
      
    }

    public void GetFinalDiagnosis()
    {
        DataTable dt = null;
        try
        {
            objHCMIS = new HCMISDAL();
            dt = objHCMIS.GetFinalDiagnosis();
            string cachekey = "HCFinalDiagnosis_";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (objHCMIS != null) objHCMIS = null;
        }
    
    }

    public DataTable GenerateDefaultTPAReport(string entitycode)
    {
        DataTable dt = null;
        try
        {
            objHCMIS = new HCMISDAL();
            dt = objHCMIS.GenerateDefaultTPAReport(entitycode);
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHCMIS != null) objHCMIS = null;
        }
        return dt;
    }

    public DataTable GenerateDefaultHospReport(string entitycode)
    {
        DataTable dt = null;
        try
        {
            objHCMIS = new HCMISDAL();
            dt = objHCMIS.GenerateDefaultHospReport(entitycode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHCMIS != null) objHCMIS = null;
        }
        return dt;
    }

    public DataTable GenerateDefaultNCDTPAReport(string entitycode)
    {
        DataTable dt = null;
        try
        {
            objHCMIS = new HCMISDAL();
            dt = objHCMIS.GenerateDefaultNCDTPAReport(entitycode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHCMIS != null) objHCMIS = null;
        }
        return dt;
    }

    public DataTable GenerateDefaultNCDHospReport(string entitycode)
    {
        DataTable dt = null;
        try
        {
            objHCMIS = new HCMISDAL();
            dt = objHCMIS.GenerateDefaultNCDHospReport(entitycode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHCMIS != null) objHCMIS = null;
        }
        return dt;
    }

    public DataTable SearchMISReport(string entitycode, string entitytype, string hospzone, string CardType, string hospcode, string status, string Village, string Taluk, string TpaCode, string FromDate, string ToDate, string scheme, string Camptype, string campid)
    {
        DataTable dt = null;
        try
        {
            objHCMIS = new HCMISDAL();
            dt = objHCMIS.SearchMISReport(entitycode, entitytype, hospzone, CardType, hospcode, status, Village, Taluk, TpaCode, FromDate, ToDate, scheme, Camptype, campid);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHCMIS != null) objHCMIS = null;
        }
        return dt;
    }

    public DataTable SearchNCDMISReport(string entitycode, string entitytype, string hospzone, string CardType, string hospcode, string status, string Village, string Taluk, string TpaCode, string FromDate, string ToDate, string scheme, string Camptype, string campid)
    {
        DataTable dt = null;
        try
        {
            objHCMIS = new HCMISDAL();
            dt = objHCMIS.SearchNCDMISReport(entitycode, entitytype, hospzone, CardType, hospcode, status, Village, Taluk, TpaCode, FromDate, ToDate, scheme, Camptype, campid);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHCMIS != null) objHCMIS = null;
        }
        return dt;
    }

    public DataTable AttendeeMISReport(string entitycode, string entitytype, string TpaCode, string hospzone, string CardType, string hospcode, string Village, string Taluk, string FromDate, string ToDate, string scheme, string Camptype, string campid, string PatientType, string FinalDiag, string ProvDiag, string SpecialityId, string Gender, string Age1, string Age2)
    {
        DataTable dt = null;
        try
        {
            objHCMIS = new HCMISDAL();
            dt = objHCMIS.AttendeeMISReport(entitycode, entitytype, TpaCode, hospzone, CardType, hospcode, Village, Taluk, FromDate, ToDate, scheme, Camptype, campid, PatientType, FinalDiag, ProvDiag, SpecialityId, Gender, Age1, Age2);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHCMIS != null) objHCMIS = null;
        }
        return dt;
    }

    public DataTable ExpandMIS(string entitycode, string entitytype, string TpaCode, string hospzone, string CardType, string hospcode, string Village, string District, string FromDate, string ToDate, string scheme, string Camptype, string campid, string PatientType, string FinalDiag, string ProvDiag, string SpecialityId, string Gender, string Age1, string Age2)
    {
        DataTable dt = null;
        try
        {
            objHCMIS = new HCMISDAL();
            dt = objHCMIS.ExpandMIS(entitycode, entitytype,TpaCode,hospzone, CardType, hospcode, Village, District, FromDate, ToDate, scheme, Camptype, campid, PatientType, FinalDiag, ProvDiag, SpecialityId, Gender, Age1, Age2);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHCMIS != null) objHCMIS = null;
        }
        return dt;
    }

    public void GetHCTaluk(string Entitycode)
    {
        objHCMIS = new HCMISDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHCMIS.GetHCTaluk(Entitycode);
            string cachekey = "HCCampTaluk" + Entitycode;
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCMIS = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    public DataTable ReferredAttendeeMISReport(string entitycode, string entitytype, string hospzone, string CardType, string hospcode, string status, string Village, string Taluk, string TpaCode, string FromDate, string ToDate, string scheme, string Camptype, string campid)
    {
        DataTable dt = null;
        try
        {
            objHCMIS = new HCMISDAL();
            dt = objHCMIS.ReferredAttendeeMISReport(entitycode, entitytype, hospzone, CardType, hospcode, status, Village, Taluk, TpaCode, FromDate, ToDate, scheme, Camptype, campid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHCMIS != null) objHCMIS = null;
        }
        return dt;
    }
    public DataTable GetHcNotSubmittes(string fromdate, string todate, string tpacode)
    {
        DataTable dt = null;
        try
        {
            objHCMIS = new HCMISDAL();
            dt = objHCMIS.GetHcNotSubmittes(fromdate, todate, tpacode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHCMIS != null) objHCMIS = null;
        }
        return dt;
    }
    #endregion
}
