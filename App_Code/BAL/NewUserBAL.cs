using System;
using System.Data;
using System.Web;

public class NewUserBAL
{
	
#region PRIVATE FIELDS
    NewUserDAL DAL=null;
    logindetails BO = new logindetails();
#endregion

#region Public Methods
    public NewUserBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public bool IsUserAvailable(string UserId)
    {
        bool flag = true;
        DAL = new NewUserDAL();
        try
        {
            flag = DAL.IsUserAvailable(UserId);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return flag;
    }

    public bool IsUserProfileAvailable(string UserId)
    {
        bool flag = true;
        DAL = new NewUserDAL();
        try
        {
            flag = DAL.IsUserProfileAvailable(UserId);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return flag;
    }

    public void InsertUpdatePowerUser(logindetails BO, string flag)
    {
        DAL = new NewUserDAL();
        try
        {
            DAL.InsertUpdatePowerUser(BO, flag);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public void ResetPowerUserStatus(string UserID, string Status, string updatedBy)
   {
       DAL = new NewUserDAL();
       try
       {
           DAL.ResetPowerUserStatus(UserID, Status, updatedBy);
           
       }
       catch (Exception ex)
       {
           throw (ex);
       }
   }

    public void ResetPowerUserPasswd(string UserID, string Passwd, string updatedBy)
   {

       DAL = new NewUserDAL();
       try
       {
           DAL.ResetPowerUserPasswd(UserID, Passwd, updatedBy);

       }
       catch (Exception ex)
       {
           throw (ex);
       }
   }

    public logindetails RetrivePowerUser(string UserID)
    {
       BO = new logindetails();
       DAL = new NewUserDAL();
       try
       {
           BO = DAL.RetrivePowerUser(UserID);
       }
       catch (Exception ex)
       {
           throw (ex);
       }
       return BO;
    }

    public DataTable getUserRole(string entitytype,string entitycode, string userRole)
    {
       DataTable dt = null;
       DAL = new NewUserDAL();
       try
       {
           dt = new DataTable();
           dt=DAL.getUserRole(entitytype,entitycode,userRole);

       }
       catch (Exception ex)
       {
           throw (ex);
       }
       return dt;
    }

    public void InsertAgentLoginDetailBal(logindetails LoginBo)
    {
        DAL = new NewUserDAL();
        try
        {
            DAL.InsertAgentLoginDetailDal(LoginBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            DAL = null;
        }
    } 

	public DataTable getHospitalMobileNo(string Hospcode)
    {
       DataTable dt = null;
       DAL = new NewUserDAL();
       try
       {
           dt = new DataTable();
           dt = DAL.getHospitalMobileNo(Hospcode);

       }
       catch (Exception ex)
       {
           throw (ex);
       }
       return dt;
    }
    public string getEmailorMob(string mobile, string Email)
    {
        string msg = string.Empty;
        DAL = new NewUserDAL();
        try
        {
            msg = DAL.CheckHospitalMobileOrEmail(mobile, Email);

        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return msg;
    }
    #endregion
}
