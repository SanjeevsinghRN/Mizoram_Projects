using System;
using System.Data;

/// <summary>
/// Summary description for ChargeTypeBAL
/// </summary>
public class ChargeTypeBAL
{
    #region CONSTRUCTOR
    public ChargeTypeBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillBillCategory(String entitycode)
    {
        ChargeTypeDAL objChargeTypeDAL = new ChargeTypeDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objChargeTypeDAL.FillBillCategory(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objChargeTypeDAL = null;
        }
        return dt;
    }

    public void SaveBillCategory(string btnType, string entitycode, int billcategory, string billchargetype, string Userid, string chargetypeid)
    {
        ChargeTypeDAL objChargeTypeDAL = new ChargeTypeDAL();
        try
        {
            objChargeTypeDAL.SaveBillCategory(btnType, entitycode, billcategory, billchargetype, Userid, chargetypeid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objChargeTypeDAL = null;
        }
    }

    public DataTable FillBillCategoryGrid(String entitycode)
    {
        ChargeTypeDAL objChargeTypeDAL = new ChargeTypeDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objChargeTypeDAL.FillBillCategoryGrid(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objChargeTypeDAL = null;
        }
        return dt;
    }

    public string[] GetBillChargeType(String chargetypeid)
    {
        string[] str = new string[2];
        ChargeTypeDAL objChargeTypeDAL = new ChargeTypeDAL();
        try
        {

            str = objChargeTypeDAL.GetBillChargeType(chargetypeid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objChargeTypeDAL = null;
        }
        return str;
    }

    public bool ExistsData(string entitycode, string billcategoryid, string chargetype)
    {
        ChargeTypeDAL objChargeTypeDAL = new ChargeTypeDAL();
        bool flag = false;
        try
        {
            flag = objChargeTypeDAL.ExistsData(entitycode, billcategoryid, chargetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objChargeTypeDAL = null;
        }
        return flag;
    }
    #endregion
}
