using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Collections;

/// <summary>
/// Summary description for UploadMemberExcelBAL
/// </summary>
public class UploadMemberExcelBAL
{
    #region CONSTRUCTOR
    public UploadMemberExcelBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillUploadedFiles(string entitycode)
    {
        UploadMemberExcelDAL OBJUploadMemberExcelDAL = new UploadMemberExcelDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = OBJUploadMemberExcelDAL.FillUploadedFiles(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            OBJUploadMemberExcelDAL = null;
        }
        return dt;
    }

    public DataTable UploadMemberExcel(string entitycode)
    {
        UploadMemberExcelDAL OBJUploadMemberExcelDAL = new UploadMemberExcelDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = OBJUploadMemberExcelDAL.UploadMemberExcel(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            OBJUploadMemberExcelDAL = null;
        }
        return dt;
    }

    public DataTable ExcelDt(string qry)
    {
        UploadMemberExcelDAL OBJUploadMemberExcelDAL = new UploadMemberExcelDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = OBJUploadMemberExcelDAL.ExcelDt(qry);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            OBJUploadMemberExcelDAL = null;
        }
        return dt;
    }

    public ArrayList CreateDBStructure()
    {
        UploadMemberExcelDAL OBJUploadMemberExcelDAL = new UploadMemberExcelDAL();
        ArrayList objArrayList = new ArrayList();          
        try
        {
            objArrayList = OBJUploadMemberExcelDAL.CreateDBStructure();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            OBJUploadMemberExcelDAL = null;
        }
        return objArrayList;
    }

    public void SaveExcelData(DataTable ValidDt,DataTable ValidDt1,DataTable ValidDt2,DataTable ValidDt3,DataTable ValidDt4,DataTable ValidDt5,DataTable ValidDtH,DataTable ValidDtH1,
               DataTable  ValidDtH2, DataTable ValidDtH3,DataTable ValidDtH4,DataTable ValidDtH5)
    {
        UploadMemberExcelDAL OBJUploadMemberExcelDAL = new UploadMemberExcelDAL();       
        try
        {
            OBJUploadMemberExcelDAL.SaveExcelData(ValidDt,ValidDt1,ValidDt2,ValidDt3,ValidDt4,ValidDt5,ValidDtH,ValidDtH1,
              ValidDtH2,ValidDtH3,ValidDtH4,ValidDtH5);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            OBJUploadMemberExcelDAL = null;
        }
        
    }

    public DataTable MemInvalidData(string qry)
    {
        UploadMemberExcelDAL OBJUploadMemberExcelDAL = new UploadMemberExcelDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = OBJUploadMemberExcelDAL.MemInvalidData(qry);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            OBJUploadMemberExcelDAL = null;
        }
        return dt;
    }

    public DataTable GetMemberid(string qry)
    {
        UploadMemberExcelDAL OBJUploadMemberExcelDAL = new UploadMemberExcelDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = OBJUploadMemberExcelDAL.GetMemberid(qry);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            OBJUploadMemberExcelDAL = null;
        }
        return dt;
    }

    public void BulkUpload(DataTable Dt)
    {
        UploadMemberExcelDAL OBJUploadMemberExcelDAL = new UploadMemberExcelDAL();
        DataTable dt = new DataTable();
        try
        {
            OBJUploadMemberExcelDAL.BulkUpload(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            OBJUploadMemberExcelDAL = null;
        }
    }

    public void UploadExcel(string entitycode, string filename, string uploadedby, int membersize)
    {
        UploadMemberExcelDAL OBJUploadMemberExcelDAL = new UploadMemberExcelDAL();
        try
        {
            OBJUploadMemberExcelDAL.UploadExcel(entitycode, filename, uploadedby, membersize);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {   
            OBJUploadMemberExcelDAL = null;
        }
    }

    #endregion
}
