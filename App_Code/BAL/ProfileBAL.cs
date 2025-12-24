using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for ProfileBal
/// </summary>
public class ProfileBAL
{
    #region PRIVATE FIELDS
    ProfileDAL ObjprofDal = new ProfileDAL();
    #endregion

    #region CONSTRUCTOR
    public ProfileBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
 
    #endregion

    #region PUBLIC METHODS
    public void UpdateLoginDetail(logindetails objlogin, LoginProfileBO objprofil)
    {
        try
        {
            ObjprofDal.UpdateLoginDetail(objlogin, objprofil);

        }
        catch(Exception ex)
        {
            throw ex;
        }
    }

    public void UpdateHealthProfileDetail(LoginProfileBO objprofil)
    {
        try
        {
            ObjprofDal.UpdateHealthProfileDetail(objprofil);
        }
        catch(Exception ex)
        {
            throw ex;
        }
    }

    public void InsertImageDetail(string userid)
    {
        try
        {
            ObjprofDal.InsertImageDetail(userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public string[] GetProfilePassword(string userid)
    {
        string[] StrArr = new string[2];
        try
        {
            StrArr = ObjprofDal.GetProfilePassword(userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return StrArr;
    }

    public void UploadImageDetail(string image, string userid)
    {
        try
        {
            ObjprofDal.UploadImageDetail(image, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetUserDetail(string userid)
    {
        DataTable dt = null;
        try
        {
           dt = new DataTable();
           dt= ObjprofDal.GetUserDetail(userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void UpdateAccountDetail(string encrypt_password, string secquestion, string secanswer, string userid, string email, string updatedBy)
    {
        try
        {
            ObjprofDal.UpdateAccountDetail(encrypt_password, secquestion, secanswer, userid, email, updatedBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    #endregion
}
