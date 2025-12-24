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
/// Summary description for HospitalEmpanelmentProviderFunctionBO
/// </summary>
public class HospitalEmpanelmentProviderFunctionBO
{
    #region CONSTRUCTOR
    public HospitalEmpanelmentProviderFunctionBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE

    private string _REFNO = string.Empty;
    private long _HID = 0;
    private string _FUNCTIONARY_TYPE_ID = string.Empty;
    private string _FUNCTIONARY = string.Empty;

    private string _MOBILE = string.Empty;
    private string _FAX = string.Empty;
    private string _EMAIL = string.Empty;
    private string _CREATED_BY = string.Empty;

    private string _CREATED_ON = string.Empty;

    #endregion

    #region PUBLIC PROPERTIES

    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public long HID
    {
        get { return _HID; }
        set { _HID = value; }
    }
    public string FUNCTIONARY_TYPE_ID
    {
        get { return _FUNCTIONARY_TYPE_ID; }
        set { _FUNCTIONARY_TYPE_ID = value; }
    }
    public string FUNCTIONARY
    {
        get { return _FUNCTIONARY; }
        set { _FUNCTIONARY = value; }
    }

    public string MOBILE
    {
        get { return _MOBILE; }
        set { _MOBILE = value; }
    }
    public string FAX
    {
        get { return _FAX; }
        set { _FAX = value; }
    }
    public string EMAIL
    {
        get { return _EMAIL; }
        set { _EMAIL = value; }
    }
    public string CREATED_BY
    {
        get { return _CREATED_BY; }
        set { _CREATED_BY = value; }
    }

    public string CREATED_ON
    {
        get { return _CREATED_ON; }
        set { _CREATED_ON = value; }
    }
    
    #endregion
}
