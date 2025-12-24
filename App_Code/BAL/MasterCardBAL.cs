using System;
using System.Data;

/// <summary>
/// Summary description for MasterCardBAL
/// </summary>
public class MasterCardBAL
{
   #region private fields
    DataTable dt = null;
   #endregion

    #region CONSTRUCTOR
    public MasterCardBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public DataTable CreateCardTypeCache(string entitycode)
    {
        dt = new DataTable();
        MasterCardDAL CardDAL = new MasterCardDAL();
        try
        {
            dt = CardDAL.CreateCardTypeCache(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            CardDAL = null;
        }
        return dt;
    }

    public void SaveCard(MasterCardType card)
    {
        MasterCardDAL CardDAL = new MasterCardDAL();
        try
        {
            CardDAL.SaveCard(card);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            CardDAL = null;
        }
    }

    public void GetCardType(string entitycode)
    {
        MasterCardDAL CardDAL = new MasterCardDAL();

        try
        {
            CardDAL.GetCardType(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            CardDAL = null;
        }
    }
    #endregion
}
