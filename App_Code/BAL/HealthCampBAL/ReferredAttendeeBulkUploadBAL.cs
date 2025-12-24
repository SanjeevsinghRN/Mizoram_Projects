using System;
using System.Data;
using System.Collections;

public class ReferredAttendeeBulkUploadBAL
{
    #region PRIVATE FIELDS
    ReferredAttendeeBulkUploadDAL ObjReferredAttendeeBulkUploadDAL = null;
    #endregion

    public ReferredAttendeeBulkUploadBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PUBLIC METHODS
    public DataTable getTemplate()
    {

        DataTable dt = null;
        try
        {
            ObjReferredAttendeeBulkUploadDAL = new ReferredAttendeeBulkUploadDAL();
            dt = ObjReferredAttendeeBulkUploadDAL.getTemplate();
        }

        catch (Exception ex)
        {
            throw (ex);
        }

        return dt;
    }

    public DataTable ExcelDt(string exl_conString, string qry)
    {
        ObjReferredAttendeeBulkUploadDAL = new ReferredAttendeeBulkUploadDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = ObjReferredAttendeeBulkUploadDAL.ExcelDt(exl_conString, qry);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjReferredAttendeeBulkUploadDAL = null;
        }
        return dt;
    }

    public ArrayList CreateDBStructure()
    {
        ObjReferredAttendeeBulkUploadDAL = new ReferredAttendeeBulkUploadDAL();
        ArrayList objArrayList = new ArrayList();
        try
        {
            objArrayList = ObjReferredAttendeeBulkUploadDAL.CreateDBStructure();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjReferredAttendeeBulkUploadDAL = null;
        }
        return objArrayList;
    }

    public void SaveExcelData(DataTable ValidDt)
    {

        try
        {
            ObjReferredAttendeeBulkUploadDAL = new ReferredAttendeeBulkUploadDAL();
            ObjReferredAttendeeBulkUploadDAL.SaveExcelData(ValidDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjReferredAttendeeBulkUploadDAL = null;
        }

    }


    public DataTable getExistingAttendee(string AttendeeID)
    {
        ObjReferredAttendeeBulkUploadDAL = new ReferredAttendeeBulkUploadDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = ObjReferredAttendeeBulkUploadDAL.getExistingAttendee(AttendeeID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjReferredAttendeeBulkUploadDAL = null;
        }
        return dt;
    }

    public void SaveAuditTrail(string entitytype, string entityCode, string hcampId, string filename, double filesize, string filetype, string uploadedBy)
    {

        try
        {
            ObjReferredAttendeeBulkUploadDAL = new ReferredAttendeeBulkUploadDAL();
            ObjReferredAttendeeBulkUploadDAL.SaveAuditTrail(entitytype, entityCode, hcampId, filename, filesize, filetype, uploadedBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    public DataTable GetHealthCampReferralDetails(string urnno, string rationcardno, string patientname)
    {
        ObjReferredAttendeeBulkUploadDAL = new ReferredAttendeeBulkUploadDAL();
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = ObjReferredAttendeeBulkUploadDAL.GetHealthCampReferralDetails(urnno, rationcardno, patientname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjReferredAttendeeBulkUploadDAL != null) { ObjReferredAttendeeBulkUploadDAL = null; }
        }
        return globalDataTable;

    }

    public DataTable FillAttendeeGrid(string AttendeeID)
    {
        ObjReferredAttendeeBulkUploadDAL = new ReferredAttendeeBulkUploadDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = ObjReferredAttendeeBulkUploadDAL.FillAttendeeGrid(AttendeeID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjReferredAttendeeBulkUploadDAL = null;
        }
        return dt;
    }

    public DataTable getAttendees(string uploadid)
    {
        ObjReferredAttendeeBulkUploadDAL = new ReferredAttendeeBulkUploadDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = ObjReferredAttendeeBulkUploadDAL.getAttendees(uploadid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjReferredAttendeeBulkUploadDAL = null;
        }
        return dt;
    }

    public DataTable getHealthCampDetailByID(int hcID)
    {

        ObjReferredAttendeeBulkUploadDAL = new ReferredAttendeeBulkUploadDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = ObjReferredAttendeeBulkUploadDAL.getHealthCampDetailByID(hcID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjReferredAttendeeBulkUploadDAL = null;
        }


        return dt;
    }

    #endregion
}
