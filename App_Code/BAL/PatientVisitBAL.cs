using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for PatientVisitBAL
/// </summary>
public class PatientVisitBAL
{
    PatientVisitDAL objPatientVisitDAL = null;
    public PatientVisitBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable FillPatintVisitInbox(string entitycode, string Status)
    {
        DataTable dt = null;
        try
        {
            objPatientVisitDAL = new PatientVisitDAL();
            dt = objPatientVisitDAL.FillPatintVisitInbox(entitycode, Status);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillPatintVisitInboxSearch(string entitycode, string visitId, string cmchisRefId, string patientName, string submittedBy, string district, string hospName, string status, string visitDateFrom, string visitDateTo, string submitDateFrom, string submitDateTo)
    {
        DataTable dt = null;
        try
        {
            objPatientVisitDAL = new PatientVisitDAL();
            dt = objPatientVisitDAL.FillPatintVisitInboxSearch(entitycode, visitId, cmchisRefId, patientName, submittedBy, district, hospName, status, visitDateFrom, visitDateTo, submitDateFrom, submitDateTo);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillHospitalVisitMIS(string entitycode, string Status, string fromDate, string ToDate)
    {
        DataTable dt = null;
        try
        {
            objPatientVisitDAL = new PatientVisitDAL();
            dt = objPatientVisitDAL.FillHospitalVisitMIS(entitycode, Status, fromDate, ToDate);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillPatintVisitData(string VisitId)
    {
        DataTable dt = null;
        try
        {
            objPatientVisitDAL = new PatientVisitDAL();
            dt = objPatientVisitDAL.FillPatintVisitData(VisitId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    public void InsertPatintVisitProcess(string status, string remarks, string userid, string visitId)
    {
        try
        {
            objPatientVisitDAL = new PatientVisitDAL();
            objPatientVisitDAL.InsertPatintVisitProcess(status, remarks, userid, visitId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
}
