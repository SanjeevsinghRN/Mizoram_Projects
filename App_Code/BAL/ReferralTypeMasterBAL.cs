using System;
using System.Data;
using System.Web;


/// <summary>
/// Summary description for ReferralTypeMasterBAL
/// </summary>
public class ReferralTypeMasterBAL
{
	#region PRIVATE FIELDS
    ReferralTypeMasterDAL objReferralTypeMasterDAL = null;
    #endregion

    #region CONSTRUCTOR
    public ReferralTypeMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveUpdateItem(string btnType, string Id, string ReferralType, string EntryBy, string entitycode)
    {
        objReferralTypeMasterDAL = new ReferralTypeMasterDAL();
        try
        {
            objReferralTypeMasterDAL.SaveUpdateItem(btnType, Id, ReferralType, EntryBy,entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objReferralTypeMasterDAL = null;
        }
    }

    public DataTable FillReferralTypeDetails(string entitycode)
    {
        DataTable dt = null;
        objReferralTypeMasterDAL = new ReferralTypeMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objReferralTypeMasterDAL.FillReferralTypeDetails(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objReferralTypeMasterDAL != null) { objReferralTypeMasterDAL = null; }
        }
        return dt;
    }

    public bool CheckIfExists(string entitycode, string ReferralType)
    {
        objReferralTypeMasterDAL = new ReferralTypeMasterDAL();
        bool flag = false;
        try
        {
            flag = objReferralTypeMasterDAL.CheckIfExists(entitycode, ReferralType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objReferralTypeMasterDAL != null) { objReferralTypeMasterDAL = null; }
        }
        return flag;
    }

    public DataTable GetAllReferralTypes()
    {
        DataTable dt = null;
        objReferralTypeMasterDAL = new ReferralTypeMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objReferralTypeMasterDAL.GetAllReferralTypes();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objReferralTypeMasterDAL != null) { objReferralTypeMasterDAL = null; }
        }
        return dt;
    }
    #endregion
}
