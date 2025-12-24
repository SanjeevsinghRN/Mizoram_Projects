/*'**************************************************************************************************
'   File Name			: EmployeeGradeMasterBAL.cs
'   Author Name		    :   
'   Date of creation	: 21/04/2011
'   Summary				: Business Acess Layer For Employee Grade Master
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 *  21/04/2011          Bipin                   Created
' **************************************************************************************************/

using System;
using System.Data;

/// <summary>
/// Summary description for EmployeeGradeMasterBAL
/// </summary>
public class EmployeeGradeMasterBAL
{
    #region PUBLIC METHODS
    public EmployeeGradeMasterBAL()
	{
	}

    public DataTable GetEmployeeGrade()
    {
        EmployeeGradeMasterDAL objDAL = null;
        DataTable dt = null;

        try
        {
            objDAL = new EmployeeGradeMasterDAL();
            dt = objDAL.GetEmployeeGrade();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }

        return dt;
    }

    public DataTable GetEmployeeGradeByCorpID(String CorpID)
    {
        EmployeeGradeMasterDAL objDAL = null;
        DataTable dt = null;

        try
        {
            objDAL = new EmployeeGradeMasterDAL();
            dt = objDAL.GetEmployeeGradeByCorpID(CorpID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }

        return dt;
    }

    public void InsertUpdateEmployeeGrade(EmployeeGradeMasterBO objBO, bool IsInsert)
    {
        EmployeeGradeMasterDAL objDAL = null;

        try
        {
            objDAL = new EmployeeGradeMasterDAL();
            objDAL.InsertUpdateEmployeeGrade(objBO, IsInsert);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }
    }

    public void DeleteEmployeeGrade(String GradeID)
    {
        EmployeeGradeMasterDAL objDAL = null;

        try
        {
            objDAL = new EmployeeGradeMasterDAL();
            objDAL.DeleteEmployeeGrade(GradeID);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }
    }

    public String GetGradeName(String GradeID)
    {
        EmployeeGradeMasterDAL objDAL = null;
        String Grade = "";

        try
        {
            objDAL = new EmployeeGradeMasterDAL();
            Grade = objDAL.GetGradeName(GradeID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }

        return Grade;
    }

    

    public bool ValidateCorpName(String CorpName)
    {
        EmployeeGradeMasterDAL objDAL = null;
        bool IsCorpExist = false;

        try
        {
            objDAL = new EmployeeGradeMasterDAL();
            IsCorpExist = objDAL.ValidateCorpName(CorpName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }

        return IsCorpExist;
    }
    #endregion

    #region check Grade method
    public bool CheckAffGradeName(String GradeName, String Corp)
    {
        EmployeeGradeMasterDAL objDAL = null;
        bool GradeExist = false;

        try
        {
            objDAL = new EmployeeGradeMasterDAL();
            GradeExist = objDAL.CheckAffGradeName(GradeName, Corp);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }

        return GradeExist;
    }

    #endregion
}
