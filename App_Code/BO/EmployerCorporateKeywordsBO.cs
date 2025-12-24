
/*'**************************************************************************************************
'   File Name			: EmployerCorporateKeywordsBO.cs
'   Author Name		    : Rekha Singh
'   Date of creation	: 12/5/2011
'   Summary				: Employee Corporate Keywords BO Details Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 12/5/2011          Rekha Singh           Created
' **************************************************************************************************/
using System;

/// <summary>
/// Summary description for EmployerCorporateKeywordsBO
/// </summary>
public class EmployerCorporateKeywordsBO
{
    #region CONSTRUCTOR
    public EmployerCorporateKeywordsBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    String m_KeywordID = String.Empty;
    String m_Corp = String.Empty;
    String m_Keyword = String.Empty;
    String m_UpdatedBy = String.Empty;
    #endregion

    #region PROPERTY
    public string KeywordID
    {
        get { return m_KeywordID; }
        set { m_KeywordID = value; }
    }

    public string Corp
    {
        get { return m_Corp; }
        set { m_Corp = value; }
    }

    public string Keyword
    {
        get { return m_Keyword; }
        set { m_Keyword = value; }
    }

    public string UpdatedBy
    {
        get { return m_UpdatedBy; }
        set { m_UpdatedBy = value; }
    }
    #endregion
}
