using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for TransactionNewBO
/// </summary>
public class PmJayAttachmentHospEmpanelBO
{
    public PmJayAttachmentHospEmpanelBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PRIVATE VARIABLE    
    String _hospCode = String.Empty;    
    String _stateLgdCode = String.Empty;
    String _districtLgdCode = String.Empty;

    String _tpaCode = String.Empty;
    String _userId = String.Empty;
    String _hospStatus = String.Empty;
    String _historyId = String.Empty;
    String _trnAmount = String.Empty;
    String _trnEventDate = String.Empty;
    String _empanelRefNo = String.Empty;

    PmJayAttachmentDocBO[] _attachments = null;
    #endregion

    #region PROPERTY    
    public string hospCode
    {
        get { return _hospCode; }
        set { _hospCode = value; }
    }

    public string stateLgdCode
    {
        get { return _stateLgdCode; }
        set { _stateLgdCode = value; }
    }

    public string districtLgdCode
    {
        get { return _districtLgdCode; }
        set { _districtLgdCode = value; }
    }

    public string tpaCode
    {
        get { return _tpaCode; }
        set { _tpaCode = value; }
    }

    public string userId
    {
        get { return _userId; }
        set { _userId = value; }
    }

    public string hospStatus
    {
        get { return _hospStatus; }
        set { _hospStatus = value; }
    }

    public string HISTORYID
    {
        get { return _historyId; }
        set { _historyId = value; }
    }

    public string trnAmount
    {
        get { return _trnAmount; }
        set { _trnAmount = value; }
    }

    public string trnEventDate
    {
        get { return _trnEventDate; }
        set { _trnEventDate = value; }
    }

    public PmJayAttachmentDocBO[] attachments
    {
        get { return _attachments; }
        set { _attachments = value; }
    }

    public string empanelRefNo
    {
        get { return _empanelRefNo; }
        set { _empanelRefNo = value; }
    }

    #endregion
}