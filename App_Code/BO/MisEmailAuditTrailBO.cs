using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for MisEmailAuditTrailBO
/// </summary>
public class MisEmailAuditTrailBO
{
    #region CONSTRUCTOR
    public MisEmailAuditTrailBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE

    string _PayerCode = string.Empty;
    string _ShemeCode = string.Empty;
    string _GovEmail = string.Empty;
    string _UiicEmail = string.Empty;
    string _StartTime = string.Empty;
    string _EndTime = string.Empty;
    string _AuditMessage = string.Empty;
    string _AttachFineName = string.Empty;
    #endregion

    #region PROPERTIES
    public string PayerCode
    {
        get { return _PayerCode; }
        set {  _PayerCode= value; }
    }
    public string ShemeCode
    {
        get { return _ShemeCode; }
        set { _ShemeCode = value; }
    }
    public string GovEmail 
    {
        get { return _GovEmail ; }
        set {  _GovEmail= value; }
    }
    public string UiicEmail 
    {
        get { return _UiicEmail ; }
        set { _UiicEmail = value; }
    }
    public string StartTime
    {
        get { return _StartTime  ; }
        set { _StartTime = value; }
    }
    public string EndTime
    {
        get {  return _EndTime; }
        set {  _EndTime= value; }
    }
    public string AuditMessage
    {
        get { return _AuditMessage; }
        set {  _AuditMessage= value; }
    }
    public string AttachFineName 
    {
        get { return _AttachFineName ; }
        set { _AttachFineName = value; }
    }
    #endregion
}
