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
/// Summary description for HospEmapnelProviderPastPerformanceBO
/// </summary>
public class HospEmapnelProviderPastPerformanceBO
{
    #region CONSTRUCTOR
    public HospEmapnelProviderPastPerformanceBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _REFNO = string.Empty;
    private long _HID = 0;
    private string _SPECIALITY_CODE = string.Empty;
    private string _SPECIALITY = string.Empty;

    private int _NO_CASES_CURRENT_YEAR = 0;
    private int _NO_CASES_PREVIOUS_YEAR = 0;
    private int _NO_CASES2YEAR_IN_PAST = 0;
    private long _OVERALL_PERC_BED_OCCUP_SPEC_WISE = 0;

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
    public string SPECIALITY_CODE
    {
        get { return _SPECIALITY_CODE; }
        set { _SPECIALITY_CODE = value; }
    }
    public string SPECIALITY
    {
        get { return _SPECIALITY; }
        set { _SPECIALITY = value; }
    }

    public int NO_CASES_CURRENT_YEAR
    {
        get { return _NO_CASES_CURRENT_YEAR; }
        set { _NO_CASES_CURRENT_YEAR = value; }
    }
    public int NO_CASES_PREVIOUS_YEAR
    {
        get { return _NO_CASES_PREVIOUS_YEAR; }
        set { _NO_CASES_PREVIOUS_YEAR = value; }
    }
    public int NO_CASES2YEAR_IN_PAST
    {
        get { return _NO_CASES2YEAR_IN_PAST; }
        set { _NO_CASES2YEAR_IN_PAST = value; }
    }
    public long OVERALL_PERC_BED_OCCUP_SPEC_WISE
    {
        get { return _OVERALL_PERC_BED_OCCUP_SPEC_WISE; }
        set { _OVERALL_PERC_BED_OCCUP_SPEC_WISE = value; }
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
