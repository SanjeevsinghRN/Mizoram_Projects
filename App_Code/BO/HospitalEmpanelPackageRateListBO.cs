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
/// Summary description for HospitalEmpanelPackageRateListBO
/// </summary>
public class HospitalEmpanelPackageRateListBO
{
    #region CONSTRUCTOR
    public HospitalEmpanelPackageRateListBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _ENTITY_CODE=string.Empty;
    private string _PROVIDER_GRADE = string.Empty;
    private string _PACKAGE_RATELIST_FILE = string.Empty;
    private string _VALID_FROM = string.Empty;

    private string _VALID_TO = string.Empty;
    private string _CREATED_BY = string.Empty;
    private string _CREATED_ON = string.Empty;
    private string _PACKAGE_RATE_LIST_ID = string.Empty;
    #endregion

    #region PROPERTIES
    public string ENTITY_CODE
    {
        get { return _ENTITY_CODE; }
        set { _ENTITY_CODE = value; }
    }
    public string PROVIDER_GRADE
    {
        get { return _PROVIDER_GRADE; }
        set { _PROVIDER_GRADE = value; }
    }
    public string PACKAGE_RATELIST_FILE
    {
        get { return _PACKAGE_RATELIST_FILE; }
        set { _PACKAGE_RATELIST_FILE = value; }
    }
    public string VALID_FROM
    {
        get { return _VALID_FROM; }
        set { _VALID_FROM = value; }
    }

    public string VALID_TO
    {
        get { return _VALID_TO; }
        set { _VALID_TO = value; }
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
    public string PACKAGE_RATE_LIST_ID
    {
        get { return _PACKAGE_RATE_LIST_ID; }
        set { _PACKAGE_RATE_LIST_ID = value; }
    }
    #endregion
}
