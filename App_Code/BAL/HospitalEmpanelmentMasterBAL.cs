using System;
using System.Web;
using System.Data;

/// <summary>
/// Summary description for EmpanelmentMasterTypeBAL
/// </summary>
public class HospitalEmpanelmentMasterBAL
{
    #region PRIVATE FIELDS
    HospitalEmpanelmentMasterDAL objEmpanelmentMasterDAL = null;
    #endregion

    #region CONSTRUCTOR
    public HospitalEmpanelmentMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region Public Methods
    public string MasterText(string MasterType)
    {
        string MasterText = "";
        objEmpanelmentMasterDAL = new HospitalEmpanelmentMasterDAL();
        try
        {
            MasterText = objEmpanelmentMasterDAL.MasterText(MasterType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmpanelmentMasterDAL = null;
        }
        return MasterText;
    }

    public bool IsMasterTypeExiest(MasterTypeDataBaseBO ObjMasterTypeDataBaseBO,string BtnText)
    {
        objEmpanelmentMasterDAL = new HospitalEmpanelmentMasterDAL();
        bool falg = true;
        try
        {
            falg = objEmpanelmentMasterDAL.IsMasterTypeExiest(ObjMasterTypeDataBaseBO, BtnText);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmpanelmentMasterDAL = null;
        }
        return falg;
    }

    public void SaveUpdateMasterTypeData(MasterTypeDataBaseBO ObjMasterTypeDataBaseBO, string Btntext)
    {
        objEmpanelmentMasterDAL = new HospitalEmpanelmentMasterDAL();
        try
        {
            objEmpanelmentMasterDAL.SaveUpdateMasterTypeData(ObjMasterTypeDataBaseBO, Btntext); 
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmpanelmentMasterDAL = null;
        }
    }

    public void FillMasterTypeData(string Entitycode, string Mastertype, string userRole)
    {
        DataTable dt = null;
        objEmpanelmentMasterDAL = new HospitalEmpanelmentMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objEmpanelmentMasterDAL.FillMasterTypeData(Entitycode, Mastertype, userRole);

            string Cachekey = "EmpanelmentMaster_" + Mastertype + "_" + Entitycode;
            HttpRuntime.Cache.Insert(Cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmpanelmentMasterDAL = null;
        }
    }


    public void GetHCType(string Entitycode)
    {
        objEmpanelmentMasterDAL = new HospitalEmpanelmentMasterDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objEmpanelmentMasterDAL.GetHCType(Entitycode);
            string cachekey = "HCCampType_" + Entitycode;
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmpanelmentMasterDAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    public DataTable GetSpeciality(string entitycode, string hospcode)
    {
        DataTable dt = null;
        objEmpanelmentMasterDAL = new HospitalEmpanelmentMasterDAL();
        try
        {
            dt = objEmpanelmentMasterDAL.GetSpeciality(entitycode, hospcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmpanelmentMasterDAL = null;
        }
        return dt;
    }

    public DataTable GetSpecialist(string entitycode, string hospcode)
    {
        DataTable dt = null;
        objEmpanelmentMasterDAL = new HospitalEmpanelmentMasterDAL();
        try
        {
            dt = objEmpanelmentMasterDAL.GetSpecialist(entitycode, hospcode);
            string cachkey = "Specialist" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmpanelmentMasterDAL = null;
        }
        return dt;
    }
    #endregion
}
