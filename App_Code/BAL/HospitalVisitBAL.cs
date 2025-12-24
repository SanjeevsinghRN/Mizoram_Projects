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
/// Summary description for HospitalVisitBAL
/// </summary>
public class HospitalVisitBAL
{
    HospitalVisitDAL objHospitalVisitDAL = null;

	public HospitalVisitBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable FillHospitalVisitInbox(string entitycode, string Status)
    {
        DataTable dt = null;
        try
        {
            objHospitalVisitDAL = new HospitalVisitDAL();
            dt = objHospitalVisitDAL.FillHospitalVisitInbox(entitycode, Status);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    public DataTable FillHospitalVisitInboxSearch(string entitycode, string visitId, string submittedBy, string district, string hospName, string status, string visitDateFrom, string visitDateTo, string submitDateFrom, string submitDateTo)
    {
        DataTable dt = null;
        try
        {
            objHospitalVisitDAL = new HospitalVisitDAL();
            dt = objHospitalVisitDAL.FillHospitalVisitInboxSearch(entitycode, visitId, submittedBy, district, hospName, status, visitDateFrom, visitDateTo, submitDateFrom, submitDateTo);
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
            objHospitalVisitDAL = new HospitalVisitDAL();
            dt = objHospitalVisitDAL.FillHospitalVisitMIS(entitycode, Status, fromDate, ToDate);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void InsertHospitavVisitProcess(string status, string remarks, string userid, string visitId)
    {
        try
        {
            objHospitalVisitDAL = new HospitalVisitDAL();
            objHospitalVisitDAL.InsertHospitavVisitProcess(status, remarks, userid, visitId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillHospitalVisitData(string entitycode, string VisitId)
    {
        DataTable dt = null;
        try
        {
            objHospitalVisitDAL = new HospitalVisitDAL();
            dt = objHospitalVisitDAL.FillHospitalVisitData(entitycode, VisitId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
}
