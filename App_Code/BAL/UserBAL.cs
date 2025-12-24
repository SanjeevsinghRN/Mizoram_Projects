using System;
using System.Data;
using System.Web;

public class UserBAL
{
    #region PRIVATE FIELDS
    UserDAL objUserDAL = null;
    #endregion

    #region CONSTRUCTOR
    public UserBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    public void UpdateUserLoginDetails(logindetails objlogindetailsBO)
    {
        objUserDAL = new UserDAL();
        try
        {
            objUserDAL.UpdateUserLoginDetails(objlogindetailsBO);
			string cachekey = "HRProductivityIbx_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Remove(cachekey);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
    }

	public void UpdateUserLoginDetails(logindetails objlogindetailsBO, string idAddr)
    {
        objUserDAL = new UserDAL();
        try
        {
            objUserDAL.UpdateUserLoginDetails(objlogindetailsBO, idAddr);
            string cachekey = "HRProductivityIbx_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Remove(cachekey);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
    }
    
    public void SetFailedAttempt(string userid)
    {
        objUserDAL = new UserDAL();
        try
        {
            objUserDAL.SetFailedAttempt(userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
    }

    public string GetUrl(string entitytype, string userRole)
    {
        objUserDAL = new UserDAL();
        string URL = "";
        try
        {
            URL = objUserDAL.GetUrl(entitytype, userRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return URL;
    }

    public logindetails GetUserInfo(string userid)
    {
        objUserDAL = new UserDAL();
        logindetails Objlogindetails = null;
        try
        {
            Objlogindetails = objUserDAL.GetUserInfo(userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return Objlogindetails;
    }

    public void UpdateUserActivation(string userid)
    {
        objUserDAL = new UserDAL();
        try
        {
            objUserDAL.UpdateUserActivation(userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
    }

    public void UpdateFailedAttempt(string noOfAttempts, string userid)
    {
        objUserDAL = new UserDAL();
        try
        {
            objUserDAL.UpdateFailedAttempt(noOfAttempts, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
    }

    public void UpdateLogintrail(string userid)
    {
        objUserDAL = new UserDAL();
        try
        {
            objUserDAL.UpdateLogintrail(userid);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
    }

    public void SavePassword(string userid, string EncriptedPassword, int failedattempt,string secQue, string secAns, string email)
    {
        objUserDAL = new UserDAL();
        try
        {
            objUserDAL.SavePassword(userid, EncriptedPassword, failedattempt,secQue, secAns, email);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
    }

    public string EncryptPassword(string password)
    {
        objUserDAL = new UserDAL();
        string EncryptPassword = "";
        try
        {
           EncryptPassword=objUserDAL.EncryptPassword(password);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return EncryptPassword;
    }

    public logindetails CheckID(string userid)
    {
        logindetails objlogindetails = null;
        objUserDAL = new UserDAL();
        try
        {
            objlogindetails = objUserDAL.CheckID(userid);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return objlogindetails;
    }

 #region USER_ATTENDANCE

    public void UserAttendaceAffiliation(string entitycode, string userid, string createdby)
    {
        objUserDAL = new UserDAL();
        try
        {
           objUserDAL.UserAttendaceAffiliation(entitycode, userid, createdby);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objUserDAL != null) objUserDAL = null;
        }
       
    }

    public DataTable fillGrid(string entitycode)
    {
        objUserDAL = new UserDAL();
        DataTable dt = null;
        try
        {
            dt = objUserDAL.fillGrid(entitycode);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objUserDAL != null) objUserDAL = null;
        }
        return dt;
    }

    public void DeleteUserAff(string entitycode, string userid)
    {
        objUserDAL = new UserDAL();
        try
        {
            objUserDAL.DeleteUserAff(entitycode, userid);

        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objUserDAL != null) objUserDAL = null;
        }
    }

    public void CreateAllUserID_Cache()
    {
        objUserDAL = new UserDAL();
        DataTable dt = null;
        try
        {
            dt = objUserDAL.CreateAllUserID_Cache();
            if (dt.Rows.Count > 0)
            {
                string cachekey = "ALL_USERID";
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objUserDAL != null) objUserDAL = null;
            if (dt != null) dt.Dispose();
        }
    }

    public void AffiliatedUserAttendanceMIS(string Isaff, string entitycode, string conqry, string transqry, string transqry1,string totaldays)
    {
        objUserDAL = new UserDAL();
        DataTable dt = null;
        try
        {
            dt = objUserDAL.UserAttendanceMIS(Isaff, entitycode, conqry, transqry, transqry1, totaldays);
            string cachekey = "HRProductivityIbx_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objUserDAL != null) objUserDAL = null;
            if (dt != null) dt.Dispose();
        }
    }

    public DataTable AffiliatedUserAttendance(string entitycode, string fromDate, string toDate, string searchKey)
    {
        objUserDAL = new UserDAL();
        DataTable dt = null;
        try
        {           
            dt = new DataTable();
            dt = objUserDAL.AffiliatedUserAttendance(entitycode, fromDate, toDate, searchKey);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return dt;
    }

    public DataTable AllUserAttendance(string entitycode, string fromDate, string toDate, string searchKey)
    {
        objUserDAL = new UserDAL();
        DataTable dt = null;
        try
        {           
            dt = new DataTable();
            dt = objUserDAL.AllUserAttendance(entitycode, fromDate, toDate, searchKey);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return dt;
    }

    public DataTable UserProductivityInfo(string userid, int duration)
    {
        objUserDAL = new UserDAL();
        DataTable dt = null;
        try
        {
            dt = objUserDAL.UserProductivityInfo(userid, duration);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objUserDAL != null) objUserDAL = null;
        }
        return dt;
    }

    public DataTable UserAttendanceInfo(string userid,int duration)
    {
        objUserDAL = new UserDAL();
        DataTable dt = null;
        try
        {
            dt = objUserDAL.UserAttendanceInfo(userid,duration);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objUserDAL != null) objUserDAL = null;
        }
        return dt;
    }
    
    public void UserAttendanceMIS(string Isaff, string entitycode, string conqry, string transqry, string transqry1, string totaldays)
    {
        objUserDAL = new UserDAL();
        DataTable dt = null;
        try
        {
             dt = objUserDAL.UserAttendanceMIS(Isaff, entitycode, conqry, transqry, transqry1, totaldays);
            string cachekey = "UserAttandanceMISIbx_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objUserDAL != null) objUserDAL = null;
            if (dt != null) dt.Dispose();
        }

    }
    #endregion
    
    public string GetUserZoneGroupAff(string entitycode)
    {
        objUserDAL = new UserDAL();
        string URL = "";
        try
        {
            URL = objUserDAL.GetUserZoneGroupAff(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return URL;
    }

    public int GetUserZoneGroupCount(string entitycode, string USERID)
    {
        objUserDAL = new UserDAL();
        int URL = 0;
        try
        {
            URL =(int) objUserDAL.GetUserZoneGroupCount(entitycode, USERID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return URL;
    }


    public bool isPageExits(string entitytype, string userRole, string url)
    {
        objUserDAL = new UserDAL();
        bool result = false;
        try
        {
            result = (bool)objUserDAL.isPageExits(entitytype, userRole, url);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return result;
    }

    public DataTable getAllUrlPath()
    {
        objUserDAL = new UserDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = objUserDAL.getAllUrlPath();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return dt;
    }

    public DataTable UserAttendance_Productivity(string searchKey, string fromDate, string toDate)
    {
        objUserDAL = new UserDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserDAL.UserAttendance_Productivity(searchKey, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return dt;
    }

    public DataTable UserAttendance_Productivity_Cases(string searchKey, string fromDate, string toDate)
    {
        objUserDAL = new UserDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserDAL.UserAttendance_Productivity_Cases(searchKey, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserDAL = null;
        }
        return dt;
    }
    #endregion
	
}
