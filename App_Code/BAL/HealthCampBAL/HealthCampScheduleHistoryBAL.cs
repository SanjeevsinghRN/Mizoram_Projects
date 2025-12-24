using System;
using System.Data;

/// <summary>
/// Summary description for HealthCampScheduleHistoryBAL
/// </summary>
public class HealthCampScheduleHistoryBAL
{
    #region CONSTRUCTOR
    public HealthCampScheduleHistoryBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #endregion

    #region PUBLIC METHODS

    public DataTable GetScheduleHistory(string refno, int HID)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryDAL.GetScheduleHistory(refno,HID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return dt;
    }

    public DataTable GetNCDScheduleHistory(string refno, int HID)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryDAL.GetNCDScheduleHistory(refno, HID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return dt;
    }

    public DataTable LoadHistoryGv(string refno)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryDAL.LoadHistoryGv(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return dt;
    }

    public DataTable LoadNCDHistoryGv(string refno)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryDAL.LoadNCDHistoryGv(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return dt;
    }


    public DataTable LoadSpecialiyGv(string refno, int HID)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryDAL.LoadSpecialiyGv(refno,HID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return dt;
    }

    public DataTable LoadUploadFilesGv(string refno, int HID)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryDAL.LoadUploadFilesGv(refno,HID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return dt;
    }

    public DataTable LoadPackagesGv(string refno, int HID, string pkgid)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryDAL.LoadPackagesGv(refno, HID, pkgid);           
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return dt;
    }

    public DataTable LoadPackageName(string refno,int HID)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryDAL.LoadPackageName(refno, HID);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return dt;
    }

    public void InsertScheduleResponseDetails(HCScheduleBO objHCScheduleBO, DataTable pkgDt, string userid)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();    
        try
        {
            objHealthCampScheduleHistoryDAL.InsertScheduleResponseDetails(objHCScheduleBO, pkgDt, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }       
    }

    public void InsertResponseDetails(HCScheduleBO objHCScheduleBO, string userid)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        try
        {
            objHealthCampScheduleHistoryDAL.InsertResponseDetails(objHCScheduleBO, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
    }

    public void InsertScheduleIndentResponseDetails(HCScheduleBO objHCScheduleBO, DataTable pkgDt, string userid)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        try
        {
            objHealthCampScheduleHistoryDAL.InsertScheduleIndentResponseDetails(objHCScheduleBO, pkgDt, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
    }

    public void InsertCancelDetails(HCScheduleBO objHCScheduleBO, string userid)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        try
        {
            objHealthCampScheduleHistoryDAL.InsertCancelDetails(objHCScheduleBO, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
    }


    public void InsertIndentInfo(string status, string refno)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        try
        {
            objHealthCampScheduleHistoryDAL.InsertIndentInfo(status,refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
    }

    public int  getMaxHid(string Refno)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        int Hid = 0;
        try
        {            
            Hid = objHealthCampScheduleHistoryDAL.getMaxHid(Refno);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return Hid;
    }

    public int getNCDCampMaxHid(string Refno)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        int Hid = 0;
        try
        {
            Hid = objHealthCampScheduleHistoryDAL.getNCDCampMaxHid(Refno);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return Hid;
    }

    public int CheckIndentation(string refno)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        int cnt = 0;
        try
        {
           cnt= objHealthCampScheduleHistoryDAL.CheckIndentation(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return cnt;
    }

    public void InsertScheduleNewIndent(HCScheduleBO objHCScheduleBO, DataTable SpDt, DataTable PkgDt, string userid, string type)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        string refid = "";
        try
        {
            objHealthCampScheduleHistoryDAL.InsertScheduleNewIndent(objHCScheduleBO, SpDt, PkgDt, userid, type);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }       
    }


    public DataTable GetHistSpeaciality(string HospName, string PAYERCODE, string refno, int Hid)
    {
        HealthCampScheduleHistoryDAL objHealthCampScheduleHistoryDAL = new HealthCampScheduleHistoryDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryDAL.GetHistSpeaciality(HospName, PAYERCODE, refno, Hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHealthCampScheduleHistoryDAL = null;
        }
        return dt;
    }

    #endregion
}
