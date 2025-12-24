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
/// Summary description for HospEmpanelCategWiseBedInfrastBO
/// </summary>
public class HospEmpanelCategWiseBedInfrastBO
{
    #region CONSTRUCTOR
    public HospEmpanelCategWiseBedInfrastBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _REFNO = string.Empty;
    private long _HID = 0;
    private string _CATEGORYID = string.Empty;
    private Boolean _AVAILABLE;

    private int _TOTAL_BEDS = 0;
    private int _NO_BEDS_FEMALE = 0;
    private int _NO_BEDS_MALE = 0;
    private String _EQUIPMENTS = String.Empty;

    private String _EQUPMENT_PHOTO_FILE = String.Empty;
    private String _CREATED_BY = String.Empty;
    private String _CREATED_ON = String.Empty;
    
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
    public string CATEGORYID
    {
        get { return _CATEGORYID; }
        set { _CATEGORYID = value; }
    }
    public Boolean AVAILABLE
    {
        get { return _AVAILABLE; }
        set { _AVAILABLE = value; }
    }

    public int TOTAL_BEDS
    {
        get { return _TOTAL_BEDS; }
        set { _TOTAL_BEDS = value; }
    }
    public int NO_BEDS_FEMALE
    {
        get { return _NO_BEDS_FEMALE; }
        set { _NO_BEDS_FEMALE = value; }
    }
    public int NO_BEDS_MALE
    {
        get { return _NO_BEDS_MALE; }
        set { _NO_BEDS_MALE = value; }
    }
    public string EQUIPMENTS
    {
        get { return _EQUIPMENTS; }
        set { _EQUIPMENTS = value; }
    }

    public string EQUPMENT_PHOTO_FILE
    {
        get { return _EQUPMENT_PHOTO_FILE; }
        set { _EQUPMENT_PHOTO_FILE = value; }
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
