using System;
using System.Data;
using System.Web;
public class HCSignsSymptomsBAL
{

    #region PRIVATE FIELDS
    HCSignsSymptomsDAL objHCSignsSymptoms = new HCSignsSymptomsDAL();
    #endregion

    #region CONSTRUCTOR
    public HCSignsSymptomsBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertUpdateSignsSymptoms(string btnType, string entitycode, string SignsSymptoms, string UserId, string SignsSymptomsId)
    {
        try
        {
            objHCSignsSymptoms.InsertUpdateSignsSymptoms(btnType, entitycode, SignsSymptoms, UserId, SignsSymptomsId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable GetSignsSymptoms(String entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHCSignsSymptoms.GetSignsSymptoms(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public bool CheckSignsSymptoms(string entitycode, string SignsSymptoms)
    {
        bool flag = false;
        try
        {
            flag = objHCSignsSymptoms.CheckSignsSymptoms(entitycode, SignsSymptoms);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public DataTable GetSignsSymptomsAuto(string entitycode)
    {
        DataTable dt = null;
        objHCSignsSymptoms = new HCSignsSymptomsDAL();
        try
        {
            dt = new DataTable();
            dt = objHCSignsSymptoms.GetSignsSymptomsAuto(entitycode);
            string cachkey = "SignsSymptoms" +HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objHCSignsSymptoms != null) { objHCSignsSymptoms = null; }
        }
        return dt;
    }
    #endregion
}
