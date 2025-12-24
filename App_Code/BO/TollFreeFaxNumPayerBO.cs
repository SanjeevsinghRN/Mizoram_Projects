/*'**************************************************************************************************
'   File Name			: TollFreeFaxNumPayerBO.cs
'   Author Name		    : Rekha Singh
'   Date of creation	: 20/5/2011
'   Summary				: TollFree FaxNum Payer BO Details Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 20/5/2011          Rekha Singh           Created
' **************************************************************************************************/
using System;


/// <summary>
/// Summary description for TollFreeFaxNumPayerBO
/// </summary>
public class TollFreeFaxNumPayerBO
{
	public TollFreeFaxNumPayerBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    #region PRIVATE VARIABLE
    String _PAYERCODE = String.Empty;
   
    String _ZONE1 = String.Empty;
    String _TOLLFREEFAXNO = String.Empty;
    long _TELNO;
    String _PREAUTHEMAILID = String.Empty;
    String _UPDATEDBY = String.Empty;
    DateTime _UPDATEDON;
    String CurrentSortField = String.Empty;
    String CurrentSortDirection = String.Empty;
    #endregion

    #region PROPERTY
    public string PAYERCODE
    {
        get { return _PAYERCODE; }
        set { _PAYERCODE = value; }
    }


    public string ZONE1
    {
        get { return _ZONE1; }
        set { _ZONE1 = value; }
    }

    public string TOLLFREEFAXNO
    {
        get { return _TOLLFREEFAXNO; }
        set { _TOLLFREEFAXNO = value; }
    }

    public long TELNO
    {
        get { return _TELNO; }
        set { _TELNO = value; }
    }
    public string PREAUTHEMAILID
    {
        get { return _PREAUTHEMAILID; }
        set { _PREAUTHEMAILID = value; }
    }
    public string UPDATEDBY
    {
        get { return _UPDATEDBY; }
        set { _UPDATEDBY = value; }
    }
    public DateTime UPDATEDON
    {
        get { return _UPDATEDON; }
        set { _UPDATEDON = value; }
    }

  
    #endregion
}
