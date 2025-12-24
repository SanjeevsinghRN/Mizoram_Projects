using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for CampDoctorBAL
/// </summary>
public class CampDoctorBAL
{
    #region CONSTRUCTOR
    public CampDoctorBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable GetSubSpeciality(string  specialityid)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.GetSubSpeciality(specialityid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return dt;
    }

    public string[] SaveCampDoctor(CampDoctorBO objCampDoctorBO, string fielddocid, string encriptpassword, string creatorid, string creatorrole, string entitytype)
    {
        string[] str = new string[2];
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        //string DocID = "";
        try
        {
            str = objCampDoctorDAL.SaveCampDoctor(objCampDoctorBO, fielddocid, encriptpassword, creatorid, creatorrole, entitytype);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return str;
    }
    
    public DataTable CreateEntityEmailCOnfig(string entitycode)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.CreateEntityEmailCOnfig(entitycode);
            string cachekey = entitycode + "_HREmailConfig";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return dt;
    }

    public void ActivateCampDoctor(string status, string fielddocid)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        try
        {
            objCampDoctorDAL.ActivateCampDoctor(status, fielddocid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
    }

    public DataTable FillFieldDocDetails(string specialityid)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.FillFieldDocDetails(specialityid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return dt;
    }

    public DataTable SearchDetails(string entitycode, string searchstr)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.SearchDetails(entitycode,searchstr);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return dt;
    }

    public DataTable GetFieldDoctors(string entitycode)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.GetFieldDoctors(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return dt;
    }

    public DataTable FillAffiliationGrid(string fielddoc)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.FillAffiliationGrid(fielddoc);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return dt;
    }

    public DataTable FillAffiliationGrid1(string entitycode, string fielddoc)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.FillAffiliationGrid1(entitycode, fielddoc);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return dt;
    }

    public DataTable UpdateAffiliationGrid(string fielddoc)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.UpdateAffiliationGrid(fielddoc);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return dt;
    }

    public void UpdateDoctorAff(string EntityCode, DataTable Dt, string status)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        try
        {
            objCampDoctorDAL.UpdateDoctorAff(EntityCode,Dt,status);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
    }

    public void CreateFieldDoctor(string payercode, string providercode)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.CreateFieldDoctor(payercode, providercode);
            string cachkey = payercode + "_" + providercode + "_" + "FD";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }      
    }

    public DataTable getAffHospitals(string entitycode)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.getAffHospitals(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return dt;
    }

    public DataTable PrevAffiliationCount(string fielddoc)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.PrevAffiliationCount(fielddoc);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return dt;
    }

    public DataTable FillAffiliationProvoiderGrid(string entitycode, string docname)
    {
        CampDoctorDAL objCampDoctorDAL = new CampDoctorDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objCampDoctorDAL.FillAffiliationProvoiderGrid(entitycode,docname);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objCampDoctorDAL = null;
        }
        return dt;
    }

    #endregion

}
