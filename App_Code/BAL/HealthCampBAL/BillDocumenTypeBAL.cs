using System;
using System.Data;

/// <summary>
/// Summary description for BillDocumenTypeBAL
/// </summary>
public class BillDocumenTypeBAL
{
	public BillDocumenTypeBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    #region PUBLIC METHODS
    public void SaveBillDocumentType(string btnType, string entitycode, int doccategoryid, string doctype, string Userid, string billdocumenttypeid)
    {
        BillDocumenTypeDAL objBillDocumenTypeDAL = new BillDocumenTypeDAL();
        try
        {
            objBillDocumenTypeDAL.SaveBillDocumentType(btnType, entitycode, doccategoryid, doctype, Userid, billdocumenttypeid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objBillDocumenTypeDAL = null;
        }
    }

    public DataTable FillBillDocumentType(String entitycode)
    {
        BillDocumenTypeDAL objBillDocumenTypeDAL = new BillDocumenTypeDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objBillDocumenTypeDAL.FillBillDocumentType(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objBillDocumenTypeDAL = null;
        }
        return dt;
    }

    public string[] GetBillDocumentType(String billdocumenttypeid)
    {
        string[] str = new string[2];
        BillDocumenTypeDAL objBillDocumenTypeDAL = new BillDocumenTypeDAL();       
        try
        {
            
            str = objBillDocumenTypeDAL.GetBillDocumentType(billdocumenttypeid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objBillDocumenTypeDAL = null;
        }
        return str;
    }

    public DataTable FillBillDocumentCategory(String entitycode)
    {
        BillDocumenTypeDAL objBillDocumenTypeDAL = new BillDocumenTypeDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objBillDocumenTypeDAL.FillBillDocumentCategory(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objBillDocumenTypeDAL = null;
        }
        return dt;
    }

    public bool ExistsData(string entitycode, string doc, string doctype)
    {
        BillDocumenTypeDAL objBillDocumenTypeDAL = new BillDocumenTypeDAL();
        bool flag = false;
        try
        {
            flag = objBillDocumenTypeDAL.ExistsData(entitycode, doc,doctype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objBillDocumenTypeDAL = null;
        }
        return flag;
    }
    #endregion
}
