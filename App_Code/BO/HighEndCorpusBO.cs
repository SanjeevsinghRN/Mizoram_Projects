using System;

/// <summary>
/// Summary description for HignEndDraftBO
/// </summary>
public class HighEndCorpusBO
{
    #region CONSTRUCTOR
    public HighEndCorpusBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    
    string _Refno = string.Empty;
    string _HistoryId = string.Empty;
    string _CurrentStatus = string.Empty;
    string _tpaCode = string.Empty;
    string _createddate = string.Empty;
    string _committe_package_rate = string.Empty;
    string _corpus_amount_mo = string.Empty;
    string CORPUS_RELEASED_DATE_MO = string.Empty;
    string CORPUS_STATUS_MO = string.Empty;
    string CORPUS_REMARKS_MO = string.Empty;
    string CORPUS_MO_BY = string.Empty;
    string CORPUS_MO_DATE = string.Empty;
    
    //End
    #endregion

    #region PROPERTIES  


    

    public string REFNO
    {
        get { return _Refno; }
        set { _Refno = value; }
    }

    public string HISTORYID
    {
        get { return _HistoryId; }
        set { _HistoryId = value; }
    }

    public string TPACODE
    {
        get { return _tpaCode; }
        set { _tpaCode = value; }
    }


    public string CURRENTSTATUS
    {
        get { return _CurrentStatus; }
        set { _CurrentStatus = value; }
    }

    public string CREATEDDATE
    {
        get { return _createddate; }
        set { _createddate = value; }
    }

    public string COMMITTEPACKAGERATE
    {
        get { return _committe_package_rate; }
        set { _committe_package_rate = value; }
    }

    public string CORPUSAMOUNT_MO
    {
        get { return _corpus_amount_mo; }
        set { _corpus_amount_mo = value; }
    }

    public string CORPUSRELEASEDDATE_MO
    {
        get { return CORPUS_RELEASED_DATE_MO; }
        set { CORPUS_RELEASED_DATE_MO = value; }
    }

    public string CORPUSSTATUS_MO
    {
        get { return CORPUS_STATUS_MO; }
        set { CORPUS_STATUS_MO = value; }
    }

    public string CORPUSREMARKS_MO
    {
        get { return CORPUS_REMARKS_MO; }
        set { CORPUS_REMARKS_MO = value; }
    }

    public string CORPUS_MOBY
    {
        get { return CORPUS_MO_BY; }
        set { CORPUS_MO_BY = value; }
    }

    public string CORPUS_MODATE
    {
        get { return CORPUS_MO_DATE; }
        set { CORPUS_MO_DATE = value; }
    }


    
    //End
    #endregion
}
