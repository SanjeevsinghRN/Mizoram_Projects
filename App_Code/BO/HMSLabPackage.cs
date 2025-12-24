using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public class HMSLabPackage
{
    public HMSLabPackage()
	{
        
	}
    string vUserId = string.Empty;
    string vEntityCode = string.Empty;
    string vSearchStr = string.Empty;
    string vPackageId = string.Empty;
    string vPackageName = string.Empty;
    string vPackageDesc = string.Empty;
    string vPackageRate1 = string.Empty;
    string vPackageRate2 = string.Empty;
    string vPackageRate3 = string.Empty;
    string vPackageRate4 = string.Empty;
    string vPackageRate5 = string.Empty;
    string vItemId = string.Empty;
    string vStatus = string.Empty;
    string vRemarks = string.Empty;
    string vOrder = string.Empty;
    string vLabType = string.Empty;
    string vOpStatus = string.Empty;

    #region Propertiers
    
    public string SearchStr
    {
        get { return vSearchStr; }
        set { vSearchStr = value; }
    }
    public string EntityCode
    {
        get { return vEntityCode; }
        set { vEntityCode = value; }
    }
    public string PackageId
    {
        get { return vPackageId; }
        set { vPackageId = value; }
    }
    public string PackageName
    {
        get { return vPackageName; }
        set { vPackageName = value; }
    }
    public string PackageDesc
    {
        get { return vPackageDesc; }
        set { vPackageDesc = value; }
    }
    public string PackageRate1
    {
        get { return vPackageRate1; }
        set { vPackageRate1 = value; }
    }
    public string PackageRate2
    {
        get { return vPackageRate2; }
        set { vPackageRate2 = value; }
    }
    public string PackageRate3
    {
        get { return vPackageRate3; }
        set { vPackageRate3 = value; }
    }
    public string PackageRate4
    {
        get { return vPackageRate4; }
        set { vPackageRate4 = value; }
    }
    public string PackageRate5
    {
        get { return vPackageRate5; }
        set { vPackageRate5 = value; }
    }
    public string ItemId
    {
        get { return vItemId; }
        set { vItemId = value; }
    }
    public string Status
    {
        get { return vStatus; }
        set { vStatus = value; }
    }
    public string UserId
    {
        get { return vUserId; }
        set { vUserId = value; }
    }
    public string Remarks
    {
        get { return vRemarks; }
        set { vRemarks = value; }
    }
    public string Order
    {
        get { return vOrder; }
        set { vOrder = value; }
    }
    public string LabType
    {
        get { return vLabType; }
        set { vLabType = value; }
    }
    public string OpStatus
    {
        get { return vOpStatus; }
        set { vOpStatus = value; }
    } 
    #endregion Properties

}