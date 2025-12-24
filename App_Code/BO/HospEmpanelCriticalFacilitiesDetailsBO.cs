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
/// Summary description for HospEmpanelCriticalFacilitiesDetailsBO
/// </summary>
public class HospEmpanelCriticalFacilitiesDetailsBO
{
    #region CONSTRUCTOR
    public HospEmpanelCriticalFacilitiesDetailsBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _REFNO = string.Empty;
    private long _HID = 0;
    private string _CRITICAL_FACILITIESID = string.Empty;
    private Boolean _AVAILABLE;

    private Boolean _TWENTY4BY7;
    private string _WORKING_HOURS_FROM = string.Empty;
    private Boolean _IS_INHOUSE;
    private string _UPLOAD_AFFIDAVIT_FILE = string.Empty;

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
    public string CRITICAL_FACILITIESID
    {
        get { return _CRITICAL_FACILITIESID; }
        set { _CRITICAL_FACILITIESID = value; }
    }
    public Boolean AVAILABLE
    {
        get { return _AVAILABLE; }
        set { _AVAILABLE = value; }
    }

    public Boolean TWENTY4BY7
    {
        get { return _TWENTY4BY7; }
        set { _TWENTY4BY7 = value; }
    }
    public string WORKING_HOURS_FROM
    {
        get { return _WORKING_HOURS_FROM; }
        set { _WORKING_HOURS_FROM = value; }
    }
    public Boolean IS_INHOUSE
    {
        get { return _IS_INHOUSE; }
        set { _IS_INHOUSE = value; }
    }
    public string UPLOAD_AFFIDAVIT_FILE
    {
        get { return _UPLOAD_AFFIDAVIT_FILE; }
        set { _UPLOAD_AFFIDAVIT_FILE = value; }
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
