//using System;
//using System.Data;
//using System.Configuration;
//using System.Web;
//using System.Web.Security;
//using System.Web.UI;
//using System.Web.UI.WebControls;
//using System.Web.UI.WebControls.WebParts;
//using System.Web.UI.HtmlControls;

///// <summary>
///// Summary description for HospEmpanelSpecialistsDetailBO
///// </summary>
//public class HospEmpanelSpecialistsDetailBO
//{
//    #region CONSTRUCTOR
//    public HospEmpanelSpecialistsDetailBO()
//	{
//		//
//		// TODO: Add constructor logic here
//		//
//    }
//    #endregion

//    #region PRIVATE VARIABLE
//    private string _REFNO = string.Empty;
//    private long _HID = 0;
//    private string _SPECIALITY = string.Empty;
//    private long _SPECIALIST_ID = 0;

//    private string _SPECIALIST_NAME = string.Empty;
//    private string _REGISTRATION_NO = string.Empty;
//    private string _QUALIFICATION = string.Empty;
//    private int _EXPERIENCE = 0;

//    private double _NO_CASES_HANDLED = 0;
//    private string _CONTRACT_TYPE = string.Empty;
//    private string _MOBILE_NO = string.Empty;
//    private string _CREATED_BY = string.Empty;

//    private string _CREATED_ON = string.Empty;

//    private string _SPECIALIST_CERTIFICATE = string.Empty;
//    private string _SPECIALIST_REMARKS = string.Empty;
//    private string _SPECIALIST_OTHER_PRACTICING_HOSPITALS = string.Empty;
   
//    private string _ICU = string.Empty;

//    private string _DOCUEMNT1 = string.Empty;
//    private string _DOCUEMNT1_REMARKS = string.Empty;

//    private string _DOCUEMNT2 = string.Empty;
//    private string _DOCUEMNT2_REMARKS = string.Empty;

//    private string _DOCUEMNT3 = string.Empty;
//    private string _DOCUEMNT3_REMARKS = string.Empty;

//    private string _DOCUEMNT4 = string.Empty;
//    private string _DOCUEMNT4_REMARKS = string.Empty;

//    private string _DOCUEMNT5 = string.Empty;
//    private string _DOCUEMNT5_REMARKS = string.Empty;
//    #endregion

//    #region PUBLIC PROPERTIES
//    public string REFNO
//    {
//        get { return _REFNO; }
//        set { _REFNO = value; }
//    }
//    public long HID
//    {
//        get { return _HID; }
//        set { _HID = value; }
//    }
//    public string SPECIALITY
//    {
//        get { return _SPECIALITY; }
//        set { _SPECIALITY = value; }
//    }
//    public long SPECIALIST_ID
//    {
//        get { return _SPECIALIST_ID; }
//        set { _SPECIALIST_ID = value; }
//    }

//    public string SPECIALIST_NAME
//    {
//        get { return _SPECIALIST_NAME; }
//        set { _SPECIALIST_NAME = value; }
//    }
//    public string REGISTRATION_NO
//    {
//        get { return _REGISTRATION_NO; }
//        set { _REGISTRATION_NO = value; }
//    }
//    public string QUALIFICATION
//    {
//        get { return _QUALIFICATION; }
//        set { _QUALIFICATION = value; }
//    }
//    public int EXPERIENCE
//    {
//        get { return _EXPERIENCE; }
//        set { _EXPERIENCE = value; }
//    }

//    public double NO_CASES_HANDLED
//    {
//        get { return _NO_CASES_HANDLED; }
//        set { _NO_CASES_HANDLED = value; }
//    }
//    public string CONTRACT_TYPE
//    {
//        get { return _CONTRACT_TYPE; }
//        set { _CONTRACT_TYPE = value; }
//    }
//    public string MOBILE_NO
//    {
//        get { return _MOBILE_NO; }
//        set { _MOBILE_NO = value; }
//    }
//    public string CREATED_BY
//    {
//        get { return _CREATED_BY; }
//        set { _CREATED_BY = value; }
//    }

//    public string CREATED_ON
//    {
//        get { return _CREATED_ON; }
//        set { _CREATED_ON = value; }
//    }

//    public string SPECIALIST_CERTIFICATE
//    {
//        get { return _SPECIALIST_CERTIFICATE; }
//        set { _SPECIALIST_CERTIFICATE = value; }
//    }

//    public string SPECIALIST_REMARKS
//    {
//        get { return _SPECIALIST_REMARKS; }
//        set { _SPECIALIST_REMARKS = value; }
//    }

//    public string SPECIALIST_OTHER_PRACTICING_HOSPITALS
//    {
//        get { return _SPECIALIST_OTHER_PRACTICING_HOSPITALS; }
//        set { _SPECIALIST_OTHER_PRACTICING_HOSPITALS = value; }
//    }

//    public string ICU
//    {
//        get { return _ICU; }
//        set { _ICU = value; }
//    }

//    public string DOCUEMNT1
//    {
//        get { return _DOCUEMNT1; }
//        set { _DOCUEMNT1 = value; }
//    }

//    public string DOCUEMNT1_REMARKS
//    {
//        get { return _DOCUEMNT1_REMARKS; }
//        set { _DOCUEMNT1_REMARKS = value; }
//    }

//    public string DOCUEMNT2
//    {
//        get { return _DOCUEMNT2; }
//        set { _DOCUEMNT2 = value; }
//    }

//    public string DOCUEMNT2_REMARKS
//    {
//        get { return _DOCUEMNT2_REMARKS; }
//        set { _DOCUEMNT2_REMARKS = value; }
//    }
    
//    public string DOCUEMNT3
//    {
//        get { return _DOCUEMNT3; }
//        set { _DOCUEMNT3 = value; }
//    }

//    public string DOCUEMNT3_REMARKS
//    {
//        get { return _DOCUEMNT3_REMARKS; }
//        set { _DOCUEMNT3_REMARKS = value; }
//    }

//    public string DOCUEMNT4
//    {
//        get { return _DOCUEMNT4; }
//        set { _DOCUEMNT4 = value; }
//    }

//    public string DOCUEMNT4_REMARKS
//    {
//        get { return _DOCUEMNT4_REMARKS; }
//        set { _DOCUEMNT4_REMARKS = value; }
//    }

//    public string DOCUEMNT5
//    {
//        get { return _DOCUEMNT5; }
//        set { _DOCUEMNT5 = value; }
//    }

//    public string DOCUEMNT5_REMARKS
//    {
//        get { return _DOCUEMNT5_REMARKS; }
//        set { _DOCUEMNT5_REMARKS = value; }
//    }

//    #endregion
//}
