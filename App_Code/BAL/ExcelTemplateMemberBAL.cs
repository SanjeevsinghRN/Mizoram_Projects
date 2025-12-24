using System;
using System.Data;

/// <summary>
/// Summary description for ExcelTemplateMemberBAL
/// </summary>
public class ExcelTemplateMemberBAL
{
	public ExcelTemplateMemberBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #region PUBLIC METHODS
    public DataTable GetColumns()
    {
        DataTable Dt = null;
        ExcelTemplateMemberDAL objExcelTemplateMemberDAL = new ExcelTemplateMemberDAL();
        try
        {
            Dt = new DataTable();
            Dt = objExcelTemplateMemberDAL.GetColumns();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExcelTemplateMemberDAL = null;
        }
        return Dt;
    }
    public void CreateColumns(string btnType, string mapfield, string mandatory, string header, string payercode, string excelcolumn)
    {      
        ExcelTemplateMemberDAL objExcelTemplateMemberDAL = new ExcelTemplateMemberDAL();
        try
        {
            objExcelTemplateMemberDAL.CreateColumns(btnType, mapfield, mandatory, header, payercode, excelcolumn);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExcelTemplateMemberDAL = null;
        }        
    }

    public DataTable FillTemplate(string payercode)
    {
        DataTable Dt = null;
        ExcelTemplateMemberDAL objExcelTemplateMemberDAL = new ExcelTemplateMemberDAL();
        try
        {
            Dt = new DataTable();
            Dt = objExcelTemplateMemberDAL.FillTemplate(payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExcelTemplateMemberDAL = null;
        }
        return Dt;
    }

    #endregion
}
