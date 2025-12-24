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
/// Summary description for AadhaarIntegrationBO
/// </summary>
public class AadhaarIntegrationBO
{
    public AadhaarIntegrationBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    private string _AadhaarId;
    private string _Name;
    private string _DOB;
    private string _MobileNo;

    private string _Email;
    private string _BiomaticName;
    private string _Serial;
    private string _Model;

    private string _FingureDetail;
    private string _FingureCode;
    private string _Flag;
    private string _OTP;

    private string _PIN;
    private string _DEPT;
    private string _ResponseCode;
    private string _ErrorCode;

    private string _VendorId;

    public string AadhaarId
    {
        get { return _AadhaarId; }
        set { _AadhaarId = value; }
    }
    public string Name
    {
        get { return _Name; }
        set { _Name = value; }
    }
    public string DOB
    {
        get { return _DOB; }
        set { _DOB = value; }
    }
    public string MobileNo
    {
        get { return _MobileNo; }
        set { _MobileNo = value; }
    }

    public string Email
    {
        get { return _Email; }
        set { _Email = value; }
    }
    public string BiomaticName
    {
        get { return _BiomaticName; }
        set { _BiomaticName = value; }
    }
    public string Serial
    {
        get { return _Serial; }
        set { _Serial = value; }
    }
    public string Model
    {
        get { return _Model; }
        set { _Model = value; }
    }

    public string FingureDetail
    {
        get { return _FingureDetail; }
        set { _FingureDetail = value; }
    }
    public string FingureCode
    {
        get { return _FingureCode; }
        set { _FingureCode = value; }
    }
    public string Flag
    {
        get { return _Flag; }
        set { _Flag = value; }
    }
    public string OTP
    {
        get { return _OTP; }
        set { _OTP = value; }
    }

    public string PIN
    {
        get { return _PIN; }
        set { _PIN = value; }
    }
    public string DEPT
    {
        get { return _DEPT; }
        set { _DEPT = value; }
    }
    public string ResponseCode
    {
        get { return _ResponseCode; }
        set { _ResponseCode = value; }
    }
    public string ErrorCode
    {
        get { return _ErrorCode; }
        set { _ErrorCode = value; }
    }

    public string VendorId
    {
        get { return _VendorId; }
        set { _VendorId = value; }
    }
}
