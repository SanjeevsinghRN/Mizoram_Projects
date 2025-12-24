using System;
using System.Data;
using System.Web;

public class HCChiefComplaintMasterBAL
{
    #region PRIVATE FIELDS
    HCChiefComplaintMasterDAL objHCChiefComp = new HCChiefComplaintMasterDAL();
    #endregion

    #region CONSTRUCTOR
    public HCChiefComplaintMasterBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertUpdateChiefComplaint(string btnType, string entitycode, string ChiefComplaint, string UserId, string ChiefComplaintId)
    {
        try
        {
            objHCChiefComp.InsertUpdateChiefComplaint(btnType, entitycode, ChiefComplaint, UserId, ChiefComplaintId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable GetChiefComplaint(String entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHCChiefComp.GetChiefComplaint(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public bool CheckChiefComplaint(string entitycode, string ChiefComplaint)
    {
        bool flag = false;
        try
        {
            flag = objHCChiefComp.CheckChiefComplaint(entitycode, ChiefComplaint);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    public DataTable GetChiefComplaintsAuto(string entitycode)
    {
        DataTable dt = null;
        objHCChiefComp = new HCChiefComplaintMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objHCChiefComp.GetChiefComplaintsAuto(entitycode);
            string cachkey = "ChiefComplaint"+HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objHCChiefComp != null) { objHCChiefComp = null; }
        }
        return dt;
    }
    #endregion
}
