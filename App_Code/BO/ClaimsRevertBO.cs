using System;

/// <summary>
/// Summary description for preauthDraftBO
/// </summary>
public class ClaimsRevertBO
{
    #region CONSTRUCTOR
    public ClaimsRevertBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _entitycode = string.Empty;
    string _Refno = string.Empty;
    string _Remarks = string.Empty;
    string _CreatedBy = string.Empty;
    string _UPloadFile1 = string.Empty;
    #endregion

    #region PROPERTIES
    public string ENTITYCODE
    {
        get { return _entitycode; }
        set { _entitycode = value; }
    }

    public string REFNO
    {
        get { return _Refno; }
        set { _Refno = value; }
    }

    public string REMARKS
    {
        get { return _Remarks; }
        set { _Remarks = value; }
    }

    public string CREATEDBY
    {
        get { return _CreatedBy; }
        set { _CreatedBy = value; }
    }

    public string UPLOADFILE1
    {
        get { return _UPloadFile1; }
        set { _UPloadFile1 = value; }
    }
    #endregion
}
