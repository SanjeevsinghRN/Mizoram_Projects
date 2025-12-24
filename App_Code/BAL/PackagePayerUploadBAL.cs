using System;
using System.Data;
using System.Collections;


public class PackagePayerUploadBAL
{
    #region PRIVATE FIELDS
    PackagePayerUploadDAL ObjPackagePayerUploadDAL = null;
    #endregion 

	public PackagePayerUploadBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #region PUBLIC METHODS
    
    public ArrayList CreateDBStructure()
    {
        ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
        ArrayList objArrayList = new ArrayList();
        try
        {
            objArrayList = ObjPackagePayerUploadDAL.CreateDBStructure();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjPackagePayerUploadDAL = null;
        }
        return objArrayList;
    }

    public DataTable ExcelDt(string exl_conString, string qry)
    {
        ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = ObjPackagePayerUploadDAL.ExcelDt(exl_conString, qry);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjPackagePayerUploadDAL = null;
        }
        return dt;

    }

    public void SaveExcelData(DataTable ValidDt, string payercode, string userid, string mode)
    {

        try
        {
            ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
            ObjPackagePayerUploadDAL.SaveExcelData(ValidDt, payercode, userid, mode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjPackagePayerUploadDAL = null;
        }

    }

    public int getPayerTemplateMaxId(string payercode)
    {

        int maxId = 1000;
        try
        {
            ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
            maxId= ObjPackagePayerUploadDAL.getPayerTemplateMaxId(payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjPackagePayerUploadDAL = null;
        }
        return maxId;
    }

    public void SaveAuditTrail( string entityCode,  string filename, double hid,  string uploadedBy)
    {

        try
        {
            ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
            ObjPackagePayerUploadDAL.SaveAuditTrail(entityCode,filename,hid, uploadedBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    
    public void DeletePackageTemplate(string entityCode)
    {

        try
        {
            ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
            ObjPackagePayerUploadDAL.DeletePackageTemplate(entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    public double getHid(string entitycode)
    {
        double hid = 0;
        try
        {
            ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();

            hid = ObjPackagePayerUploadDAL.getHid(entitycode);
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return hid;
    }

    public DataTable getAudiTrail(string entitycode)
    {
        ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = ObjPackagePayerUploadDAL.getAudiTrail(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjPackagePayerUploadDAL = null;
        }
        return dt;
    }

    public DataTable getPackageData(string entitycode)
    {
        ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = ObjPackagePayerUploadDAL.getPackageData(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjPackagePayerUploadDAL = null;
        }
        return dt;
    }

    public DataTable getPackageDataByProcedureCode(string entitycode, string proc_code)
    {
        ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = ObjPackagePayerUploadDAL.getPackageDataByProcedureCode(entitycode, proc_code);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjPackagePayerUploadDAL = null;
        }
        return dt;
    }

    public void UpdatePackageData(string payercode, string procode, string procname, string category, ArrayList gradedata, ArrayList gradeValues, int procdeschid, int pkggradhid, string userid, string subtime, int categoryhid)
    {
        try
        {
            ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
            ObjPackagePayerUploadDAL.UpdatePackageData(payercode, procode, procname, category, gradedata, gradeValues, procdeschid, pkggradhid, userid, subtime, categoryhid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataSet getHids(string payercode, string procode)
    {
        DataSet ds = null;
        try
        {
            ds = new DataSet();
            ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
            ds = ObjPackagePayerUploadDAL.getHids(payercode, procode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjPackagePayerUploadDAL = null;
        }
        return ds;
    }

    public DataTable getPackageEditAuditrail(string entitycode, string proc_code)
    {
        ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = ObjPackagePayerUploadDAL.getPackageEditAuditrail(entitycode, proc_code);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjPackagePayerUploadDAL = null;
        }
        return dt;
    }

    public bool IsExistPackage(string entitycode, string proc_code, string proc_desc)
    {
            ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
            bool isPackg = false;
            try
            {
                isPackg = ObjPackagePayerUploadDAL.IsExistPackage(entitycode, proc_code, proc_desc);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                ObjPackagePayerUploadDAL = null;
            }
            return isPackg;
    }

    public void UpdateGovtProcedure(string payercode, string procode, string userid)
    {
        try
        {
            ObjPackagePayerUploadDAL = new PackagePayerUploadDAL();
            ObjPackagePayerUploadDAL.UpdateGovtProcedure(payercode, procode, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    #endregion
}
