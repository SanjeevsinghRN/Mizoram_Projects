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
/// Summary description for HospEmpanelEquipmentDetailsBO
/// </summary>
public class HospEmpanelEquipmentDetailsBO
{
    #region CONSTRUCTOR
    public HospEmpanelEquipmentDetailsBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _REFNO = string.Empty;
    private long _HID = 0;
    private string _EQUIPMENT_TYPEID = string.Empty;
    private int _NO_EQUIPMENTS = 0;

    private string _EQUIPMENT_MODELS = string.Empty;
    private string _UPLOAD_FILE = string.Empty;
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
    public string EQUIPMENT_TYPEID
    {
        get { return _EQUIPMENT_TYPEID; }
        set { _EQUIPMENT_TYPEID = value; }
    }
    public int NO_EQUIPMENTS
    {
        get { return _NO_EQUIPMENTS; }
        set { _NO_EQUIPMENTS = value; }
    }

    public string EQUIPMENT_MODELS
    {
        get { return _EQUIPMENT_MODELS; }
        set { _EQUIPMENT_MODELS = value; }
    }
    public string UPLOAD_FILE
    {
        get { return _UPLOAD_FILE; }
        set { _UPLOAD_FILE = value; }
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
