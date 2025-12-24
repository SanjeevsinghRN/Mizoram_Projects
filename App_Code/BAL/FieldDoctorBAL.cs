using System;
using System.Data;
using System.Web;

public class FieldDoctorBAL
{
    #region PRIVATE FIELDS
    FieldDoctorDAL objFieldDoctor = new FieldDoctorDAL();
    #endregion

    #region PUBLIC METHODS

    public FieldDoctorBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public void CreateFieldDoctor(string payercode, string providercode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objFieldDoctor.CreateFieldDoctor(payercode,providercode);
            string cachkey = payercode + "_" + providercode + "_" + "FD";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }

    }

    public void GetEnablePayerFieldDoctor(string entityCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objFieldDoctor.GetEnablePayerFieldDoctor(entityCode);
            string cachekey = entityCode + "EnablePayerFieldDoctor";
            if (dt.Rows.Count > 1)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }

    }

    public void GetFieldDoctorDetails(string payercode, string providercode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objFieldDoctor = new FieldDoctorDAL();
            dt = objFieldDoctor.GetFieldDoctorDetails(payercode, providercode);
            string cachkey = payercode + "_" + providercode + "_" + "FD";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    public DataTable FillReportTemplate()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objFieldDoctor.FillReportTemplate();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void InsertReportTemplate(string LBPatSatLetter, string LBDisSummary, string LBFieldReport, string LBDeathDetails, string userid, string[] FileName, string entitycode)
    {
        try
        {
            objFieldDoctor.InsertReportTemplate(LBPatSatLetter, LBDisSummary, LBFieldReport, LBDeathDetails,FileName, userid,  entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

    }
    #endregion
}
