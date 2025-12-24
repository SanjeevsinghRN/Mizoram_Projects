using System;
using System.Data;

/// <summary>
/// Summary description for BillCategoryBAL
/// </summary>
public class BillCategoryBAL
{
    #region CONSTRUCTOR
    public BillCategoryBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveBillCategory(string btnType, string entitycode, string billcategory, string Userid, string billcategoryid, string BillDocumentCategoryType)
    {
        BillCategoryDAL objBillCategoryDAL = new BillCategoryDAL();
        try
        {
            objBillCategoryDAL.SaveBillCategory(btnType, entitycode, billcategory, Userid, billcategoryid,BillDocumentCategoryType);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objBillCategoryDAL = null;
        }
    }

    public DataTable FillBillCategory(String entitycode,String BillDocumentCategoryType)
    {
        BillCategoryDAL objBillCategoryDAL = new BillCategoryDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objBillCategoryDAL.FillBillCategory(entitycode,BillDocumentCategoryType);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objBillCategoryDAL = null;
        }
        return dt;
    }

    public bool ExistsData(string entitycode, string category, string HealthCampCatergoryType)
    {
        BillCategoryDAL objBillCategoryDAL = new BillCategoryDAL();
        bool flag = false;
        try
        {
            flag = objBillCategoryDAL.ExistsData(entitycode, category, HealthCampCatergoryType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objBillCategoryDAL = null;
        }
        return flag;
    }
    #endregion
}
