using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for HCScheduleNew
/// </summary>
public class HCScheduleNewBAL
{
    #region CONSTRUCTOR
    public HCScheduleNewBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public void GetHCDoc(string Entitycode,string provoidercode)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHCScheduleNewDAL.GetHCDoc(Entitycode,provoidercode);
            string cachekey = "HCCampDoc_" + Entitycode;
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    public void GetHCTaluk(string Entitycode)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHCScheduleNewDAL.GetHCTaluk(Entitycode);
            string cachekey = "HCCampTaluk" + Entitycode;
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    public DataTable SaveHCPackages(string  pkgid)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHCScheduleNewDAL.SaveHCPackages(pkgid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;       
        }
        return dt;
    }

    public DataTable LoadStatus(string role)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHCScheduleNewDAL.LoadStatus(role);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
        }
        return dt;
    }

    public DataTable GetPackagesID(string pkid)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHCScheduleNewDAL.GetPackagesID(pkid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
        }
        return dt;
    }

    public string InsertScheduleNewDetails(HCScheduleBO objHCScheduleBO, DataTable SpDt, DataTable pkgDt,string userid,string type)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();
        string  refid = "";
        try
        {
            refid = objHCScheduleNewDAL.InsertScheduleNewDetails(objHCScheduleBO, SpDt, pkgDt, userid, type);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
        }
        return refid;
    }

    public string InsertNCDCamp(NCDScheduleBO objHCScheduleBO)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();
        string refid = "";
        try
        {
            refid = objHCScheduleNewDAL.InsertNCDCamp(objHCScheduleBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
        }
        return refid;
    }


    public string UploadNCDCampFile(string refno, int hid, string fileName, string remarks)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();
        string refid = "";
        try
        {
           objHCScheduleNewDAL.UploadNCDCampFile(refno, hid, fileName, remarks);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
        }
        return refid;
    }

    public void InsertScheduleCancelDetails(HCScheduleBO objHCScheduleBO, DataTable SpDt, DataTable pkgDt, string userid)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();
       
        try
        {
             objHCScheduleNewDAL.InsertScheduleCancelDetails(objHCScheduleBO, SpDt, pkgDt, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
        }
        
    }

    public void InsertScheduleResubmitDetails(HCScheduleBO objHCScheduleBO, DataTable SpDt, DataTable pkgDt, string userid)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();

        try
        {
            objHCScheduleNewDAL.InsertScheduleResubmitDetails(objHCScheduleBO, SpDt, pkgDt, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
        }

    }

    public void InsertImages(string img1, string remarks1, string img2, string remarks2, string Refno, int HID)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();        
        try
        {
            objHCScheduleNewDAL.InsertImages(img1, remarks1,img2,remarks2, Refno, HID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
        }     
    }

    public void InsertRescheduleDetails(string userid, string REFNO, int HID)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();
        try
        {
            objHCScheduleNewDAL.InsertRescheduleDetails( userid,REFNO,HID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
        }
    }

    public void DeletePackage(string refno, int hid, string packageid)
    {
        HCScheduleNewDAL objHCScheduleNewDAL = new HCScheduleNewDAL();
        try
        {
            objHCScheduleNewDAL.DeletePackage(refno,hid,packageid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHCScheduleNewDAL = null;
        }
    }
    #endregion
}

