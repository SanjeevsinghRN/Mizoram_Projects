using System;
using System.Data;
using System.Web;

public class ADDDiagnosticTestBAL
{
	
    #region PRIVATE FIELDS
    ADDDiagnosticTestDAL objADDDiagnosticTestDAL = null;
    #endregion

    #region CONSTRUCTOR
    public ADDDiagnosticTestBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    public void UpdateInsertDiagnosticsTest(string DCTESTNAME, string DESCRIPTION, int SPECIALITYID, int DCTESTID, string FLAG, string entitycode, string CREATEDBY)
    {
        objADDDiagnosticTestDAL = new ADDDiagnosticTestDAL();

        try
        {
            objADDDiagnosticTestDAL.UpdateInsertDiagnosticsTest(DCTESTNAME, DESCRIPTION, SPECIALITYID, DCTESTID, FLAG, entitycode, CREATEDBY);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objADDDiagnosticTestDAL != null) { objADDDiagnosticTestDAL = null; }
        }
    }

    public DataTable FillDctestGrid(string  specialityId)
    {
        objADDDiagnosticTestDAL = new ADDDiagnosticTestDAL();
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = objADDDiagnosticTestDAL.FillDctestGrid(specialityId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objADDDiagnosticTestDAL != null) { objADDDiagnosticTestDAL = null; }
        }
        return globalDataTable;

    }

    public string[] DctestInfo(int Dctestid)
    {
        string[] DctestInfo = new string[2];
        objADDDiagnosticTestDAL = new ADDDiagnosticTestDAL();
        try
        {
            DctestInfo = objADDDiagnosticTestDAL.DctestInfo(Dctestid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objADDDiagnosticTestDAL != null) { objADDDiagnosticTestDAL = null; }
        }
        return DctestInfo;
    }

    public bool CheckDiagnosticsTest(string entitycode, string DCTESTNAME, int SPECIALITYID)
    {
        bool flag = false;
        objADDDiagnosticTestDAL = new ADDDiagnosticTestDAL();
        try
        {
            flag = objADDDiagnosticTestDAL.CheckDiagnosticsTest(entitycode, DCTESTNAME, SPECIALITYID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objADDDiagnosticTestDAL != null) { objADDDiagnosticTestDAL = null; }
        }
        return flag;
    }

    public DataTable GetTestsInvestigationsAuto(String entitycode)
    {
        DataTable dt = null;
        objADDDiagnosticTestDAL = new ADDDiagnosticTestDAL();
        try
        {
            dt = objADDDiagnosticTestDAL.GetTestsInvestigationsAuto(entitycode);
            string cachkey = "TestsInvestigations"+HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objADDDiagnosticTestDAL != null) { objADDDiagnosticTestDAL = null; }
        }
        return dt;
    }

    #endregion
}
