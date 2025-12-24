using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for TransactionNewBO
/// </summary>
public class PmJayAttachmentBO
{
    public PmJayAttachmentBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PRIVATE VARIABLE    
    String _stateTrnId = String.Empty;    
    String _stateLgdCode = String.Empty;

    String _tpaCode = String.Empty;
    String _userId = String.Empty;
    String _cmchistnStatus = String.Empty;
    String _historyId = String.Empty;
    String _trnAmount = String.Empty;
    String _trnEventDate = String.Empty;

    PmJayAttachmentDocBO[] _attachments = null;
    #endregion

    #region PROPERTY    
    public string stateTrnId
    {
        get { return _stateTrnId; }
        set { _stateTrnId = value; }
    }

    public string stateLgdCode
    {
        get { return _stateLgdCode; }
        set { _stateLgdCode = value; }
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

    public string cmchistnStatus
    {
        get { return _cmchistnStatus; }
        set { _cmchistnStatus = value; }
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

    #endregion
}