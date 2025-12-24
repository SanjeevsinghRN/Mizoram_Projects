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
/// Summary description for HospEmpanelSpecWiseInfDetailsBO
/// </summary>
public class HospEmpanelSpecWiseInfDetailsBO
{
    #region CONSTRUCTOR
    public HospEmpanelSpecWiseInfDetailsBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion 

    #region PRIVATE VARIABLE
    private string _REFNO = string.Empty;
    private long _HID = 0;
    private string _SPECIALITY = string.Empty;
    private string _SPECIALITY_CODE = string.Empty;

    private Boolean _AVAILABLE;
    private Boolean _AVAILABE_CAMP;
    private Boolean _ANESTHETIST_24BY7 ;
    private Boolean _OT;

    private Boolean _STERILLITY;
    private int _TOTAL_BEDS = 0;
    private int _ICU_BEDS = 0;
    private int _NO_BEDS_POST_OP_FACILITY = 0;

    private int _NO_BEDS_STEP_DOWN_FACILITY = 0;
    private int _EQUIPMENT_IN_THEATRES = 0;
    private string _CREATED_BY = string.Empty;
    private string _CREATED_ON = string.Empty;

    #endregion

    #region PUBLIC METHODS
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
    public string SPECIALITY
    {
        get { return _SPECIALITY; }
        set { _SPECIALITY = value; }
    }
    public string SPECIALITY_CODE
    {
        get { return _SPECIALITY_CODE; }
        set { _SPECIALITY_CODE = value; }
    }

    public Boolean AVAILABLE
    {
        get { return _AVAILABLE; }
        set { _AVAILABLE = value; }
    }
    public Boolean AVAILABE_CAMP
    {
        get { return _AVAILABE_CAMP; }
        set { _AVAILABE_CAMP = value; }
    }
    public Boolean ANESTHETIST_24BY7
    {
        get { return _ANESTHETIST_24BY7; }
        set { _ANESTHETIST_24BY7 = value; }
    }
    public Boolean OT
    {
        get { return _OT; }
        set { _OT = value; }
    }

    public Boolean STERILLITY
    {
        get { return _STERILLITY; }
        set { _STERILLITY = value; }
    }
    public int TOTAL_BEDS
    {
        get { return _TOTAL_BEDS; }
        set { _TOTAL_BEDS = value; }
    }
    public int ICU_BEDS
    {
        get { return _ICU_BEDS; }
        set { _ICU_BEDS = value; }
    }
    public int NO_BEDS_POST_OP_FACILITY
    {
        get { return _NO_BEDS_POST_OP_FACILITY; }
        set { _NO_BEDS_POST_OP_FACILITY = value; }
    }

    public int NO_BEDS_STEP_DOWN_FACILITY
    {
        get { return _NO_BEDS_STEP_DOWN_FACILITY; }
        set { _NO_BEDS_STEP_DOWN_FACILITY = value; }
    }
    public int EQUIPMENT_IN_THEATRES
    {
        get { return _EQUIPMENT_IN_THEATRES; }
        set { _EQUIPMENT_IN_THEATRES = value; }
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
