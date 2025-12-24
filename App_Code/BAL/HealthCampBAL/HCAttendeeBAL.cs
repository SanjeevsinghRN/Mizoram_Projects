using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for HCAttendeeBAL
/// </summary>
public class HCAttendeeBAL
{
    #region PRIVATE FIELDS
    HCAttendeeDAL ObjHCAttendeeDAL = null;
    #endregion

    #region CONSTRUCTOR
    public HCAttendeeBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable GetHealthCampDetails(string entitytype, string entitycode, string refno)
    {
        DataTable dt = null;
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            dt = ObjHCAttendeeDAL.GetHealthCampDetails(entitytype, entitycode, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) { ObjHCAttendeeDAL = null; }
        }
        return dt;
    }

    public void InsertUpdateAttendeeDetails(HCAttendeeBO objHCAttendeeBO, DataTable DrugPrescribedTable, DataTable TestInvestigationTable, DataTable ProvDiagTable, string RefNo, string userid)
    {
        HCAttendeeDAL objHCAttendeeDAL = new HCAttendeeDAL();
        //string refid = "";
        try
        {
            objHCAttendeeDAL.InsertUpdateAttendeeDetails(objHCAttendeeBO, DrugPrescribedTable, TestInvestigationTable, ProvDiagTable, RefNo, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCAttendeeDAL = null;
        }        
    }

    public DataTable FillAttendeeDetails(string attendeeid)
    {
        DataTable dt = null;
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            dt = ObjHCAttendeeDAL.FillAttendeeDetails(attendeeid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) { ObjHCAttendeeDAL = null; }
        }
        return dt;
    }

    public DataTable FillDrugDetails(string attendeeid)
    {
        DataTable dt = null;
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            dt = ObjHCAttendeeDAL.FillDrugDetails(attendeeid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) { ObjHCAttendeeDAL = null; }
        }
        return dt;
    }

    public DataTable FillProvDiagDetails(string attendeeid)
    {
        DataTable dt = null;
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            dt = ObjHCAttendeeDAL.FillProvDiagDetails(attendeeid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) { ObjHCAttendeeDAL = null; }
        }
        return dt;
    }

    public DataTable FillTestsInvestDetails(string attendeeid)
    {
        DataTable dt = null;
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            dt = ObjHCAttendeeDAL.FillTestsInvestDetails(attendeeid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) { ObjHCAttendeeDAL = null; }
        }
        return dt;
    }

    public void DeleteDrugPres(string attendeeid, string druglistid)
    {
        ObjHCAttendeeDAL = new HCAttendeeDAL();
        try
        {
            ObjHCAttendeeDAL.DeleteDrugPres(attendeeid, druglistid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHCAttendeeDAL = null;
        }
    }

    public void DeleteTest(string attendeeid, string testid)
    {
        ObjHCAttendeeDAL = new HCAttendeeDAL();
        try
        {
            ObjHCAttendeeDAL.DeleteTest(attendeeid, testid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHCAttendeeDAL = null;
        }
    }

    public void DeleteProvDiag(string attendeeid, string icdCode)
    {
        ObjHCAttendeeDAL = new HCAttendeeDAL();
        try
        {
            ObjHCAttendeeDAL.DeleteProvDiag(attendeeid, icdCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHCAttendeeDAL = null;
        }
    }

    public DataTable FillAttendees(string refno,string entitycode)
    {
        DataTable dt = null;
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            dt = ObjHCAttendeeDAL.FillAttendees(refno,entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) { ObjHCAttendeeDAL = null; }
        }
        return dt;
    }

    public DataTable SearchAttendees(string refno, string searchstr,string entitycode)
    {
        DataTable dt = null;
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            dt = ObjHCAttendeeDAL.SearchAttendees(refno, searchstr,entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) { ObjHCAttendeeDAL = null; }
        }
        return dt;
    }

    public bool IsCampIdValid(string refno, string entitytype, string entitycode)
    {
        ObjHCAttendeeDAL = new HCAttendeeDAL();
        bool flag = false;
        try
        {
            flag = ObjHCAttendeeDAL.IsCampIdValid(refno,entitytype,entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
           if( ObjHCAttendeeDAL != null){ ObjHCAttendeeDAL = null;}
        }
        return flag;
    }

    public string GetPayerCode(string refno)
    {
        string payercode = "";
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            payercode = ObjHCAttendeeDAL.GetPayerCode(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) { ObjHCAttendeeDAL = null; }
        }
        return payercode;
    }
    #endregion

    #region AttendeeBulkUpload
    public string GetAttendeeBulkUploadMaxID(string entitycode)
    {
        string uploadmaxID = "";
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            uploadmaxID = ObjHCAttendeeDAL.GetAttendeeBulkUploadMaxID(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) { ObjHCAttendeeDAL = null; }
        }
        return uploadmaxID;
    }

    public void InsertAttendeeBulkUploadInfo(DataTable table, string entitycode, string UserID, int UploadID)
    {
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            ObjHCAttendeeDAL.InsertAttendeeBulkUploadInfo(table, entitycode, UserID, UploadID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHCAttendeeDAL = null;
        }
    }


    public void InsertHCExecelUploadInfo(string entitycode, string filename, string uplodedby, int ExlRowCount)
    {
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            ObjHCAttendeeDAL.InsertHCExecelUploadInfo(entitycode, filename, uplodedby, ExlRowCount);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHCAttendeeDAL = null;
        }
    }

    public DataTable GetFailureInfo(string entitycode, long UploadID)
    {
        DataTable dt = null;
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            dt = ObjHCAttendeeDAL.GetFailureInfo(entitycode, UploadID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) ObjHCAttendeeDAL = null;
        }
        return dt;
    }


    public void FillUploadedFiles(string entitycode)
    {
        DataTable dt = null;
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            dt = ObjHCAttendeeDAL.FillUploadedFiles(entitycode);

            string Cachekey = "HC_AttendeeUploadExcelFiles_" + entitycode;
            HttpRuntime.Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) ObjHCAttendeeDAL = null;
            if (dt != null) dt.Dispose();
        }
    }


    public DateTime GetScheduledDate(string refno)
    {
        DateTime HCDate ;
        try
        {
            ObjHCAttendeeDAL = new HCAttendeeDAL();
            HCDate = ObjHCAttendeeDAL.GetScheduledDate(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjHCAttendeeDAL != null) { ObjHCAttendeeDAL = null; }
        }
        return HCDate;
    }

    #endregion
}
