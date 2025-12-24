using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for TransactionBO
/// </summary>
public class PmJayAttachmentDocBO
{
    public PmJayAttachmentDocBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PRIVATE VARIABLE    
    String _attachment_type = String.Empty;
    String _content_type = String.Empty;
    String _resource = String.Empty;    
    #endregion

    #region PROPERTY  

    public string attachment_type { get { return _attachment_type; } set { _attachment_type = value; } }
    public string content_type { get { return _content_type; } set { _content_type = value; } }
    public string resource { get { return _resource; } set { _resource = value; } }
    
    #endregion
}