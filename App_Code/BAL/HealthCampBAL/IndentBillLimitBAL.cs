using System;
using System.Data;


/// <summary>
/// Summary description for IndentBillLimitBAL
/// </summary>
public class IndentBillLimitBAL
{

	public IndentBillLimitBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #region PUBLIC METHODS

    public void InsertIndentBillLimit(string entitycode, double indentminvalue, double indentmaxvalue, double claimbillminvalue, double claimbillmaxvalue, string Userid)
    {
        IndentBillLimitDAL objIndentBillLimitDAL = new IndentBillLimitDAL();        
        try
        {
           objIndentBillLimitDAL.InsertIndentBillLimit(entitycode, indentminvalue, indentmaxvalue, claimbillminvalue, claimbillmaxvalue, Userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objIndentBillLimitDAL = null;            
        }       
    }

    public void UpdateIndentBillLimit(string entitycode, double indentminvalue, double indentmaxvalue, double claimbillminvalue, double claimbillmaxvalue, string Userid)
    {
        IndentBillLimitDAL objIndentBillLimitDAL = new IndentBillLimitDAL();        
        try
        {
            objIndentBillLimitDAL.UpdateIndentBillLimit(entitycode, indentminvalue, indentmaxvalue, claimbillminvalue, claimbillmaxvalue, Userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objIndentBillLimitDAL = null;
        }
    }

    public DataTable FillIndentBillLimit(string entitycode)
    {
        IndentBillLimitDAL objIndentBillLimitDAL = new IndentBillLimitDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objIndentBillLimitDAL.FillIndentBillLimit(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objIndentBillLimitDAL = null;
        }
        return dt;
    }

    #endregion
}
