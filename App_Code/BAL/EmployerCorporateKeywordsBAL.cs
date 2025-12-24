/*'**************************************************************************************************
'   File Name			: EmployerCorporateKeywordsBAL.cs
'   Author Name		    : Rekha singh
'   Date of creation	: 12/5/2011
'   Summary				: Employer Corporate Keywords BAL Details Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 12/5/2011          RekhaSingh           Created
' **************************************************************************************************/

using System;
using System.Data;

/// <summary>
/// Summary description for EmployerCorporateKeywordsBAL
/// </summary>
public class EmployerCorporateKeywordsBAL
{
    #region PUBLIC METHODS


    public EmployerCorporateKeywordsBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable GetEmployerKeyword()
    {
        EmployerCorporateKeywordsDAL objDAL = null;
        DataTable dt = null;

        try
        {
            objDAL = new EmployerCorporateKeywordsDAL();
            dt = objDAL.GetEmployerKeyword();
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

    public DataTable GetEmployerKeywordByCorpID(String CorpID)
    {
        EmployerCorporateKeywordsDAL objDAL = null;
        DataTable dt = null;

        try
        {
            objDAL = new EmployerCorporateKeywordsDAL();
            dt = objDAL.GetEmployerKeywordByCorpID(CorpID);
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

    public void InsertUpdateEmployerKeyword(EmployerCorporateKeywordsBO objBO, bool IsInsert)
    {
        EmployerCorporateKeywordsDAL objDAL = null;

        try
        {
            objDAL = new EmployerCorporateKeywordsDAL();
            objDAL.InsertUpdateEmployerKeyword(objBO, IsInsert);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }
    }

    public void DeleteEmployerKeyword(String KeywordID)
    {
        EmployerCorporateKeywordsDAL objDAL = null;

        try
        {
            objDAL = new EmployerCorporateKeywordsDAL();
            objDAL.DeleteEmployerKeyword(KeywordID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }
    }

    public String GetKeywordName(String KeywordID)
    {
        EmployerCorporateKeywordsDAL objDAL = null;
        String Keyword = "";

        try
        {
            objDAL = new EmployerCorporateKeywordsDAL();
            Keyword = objDAL.GetKeywordName(KeywordID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }

        return Keyword;
    }
    #endregion

    

    #region
    public bool ValidateCorpName(String CorpName)
    {
        EmployerCorporateKeywordsDAL objDAL = null;
        bool IsCorpExist = false;

        try
        {
            objDAL = new EmployerCorporateKeywordsDAL();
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

    #region check keyword method
    public bool CheckAffKeywordName(String KeywordName, String Corp)
    {
        EmployerCorporateKeywordsDAL objDAL = null;
        bool KeywordExist = false;

        try
        {
            objDAL = new EmployerCorporateKeywordsDAL();
            KeywordExist = objDAL.CheckAffKeywordName(KeywordName, Corp);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }

        return KeywordExist;
    }
    #endregion

    
}
