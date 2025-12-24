using System;
using System.Data;

/// <summary>
/// Summary description for UpdateLockTimeBAL
/// </summary>
public class UpdateLockTimeBAL
{
    #region CONSTRUCTOR
    public UpdateLockTimeBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
        #endregion

    #region PUBLIC METHODS
    public string[] GetLoadLockTime(string entitycode)
    {
        string[] StrArr = new string[2]; 
        UpdateLockTimeDAL LockDAL = new UpdateLockTimeDAL();
        try
        {
            StrArr = LockDAL.LoadLockTime(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            LockDAL = null;
        }
        return StrArr;
    }

    public void SaveLockTime(string preauth, string claims, string entitycode, string flag)
    {
        UpdateLockTimeDAL LockDAL = new UpdateLockTimeDAL();
        try
        {
            LockDAL.SaveLockTime(preauth, claims, entitycode, flag);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            LockDAL = null;
        }
    }

    #endregion
}
