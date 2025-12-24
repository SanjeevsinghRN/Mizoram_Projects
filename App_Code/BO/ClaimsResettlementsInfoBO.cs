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
/// Summary description for ClaimsResettlementsInfo
/// </summary>
public class ClaimsResettlementsInfoBO
{
    public ClaimsResettlementsInfoBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #region PRIVATE VARIABLE

    private string _REFNO = string.Empty;
    private string _RESET_REFNO = string.Empty;
    private string _ENTITYCODE = string.Empty;
    private double _RESETTLEMENT_AMT = 0;
    private string _REMARKS = string.Empty;
    private string _RESETTLEMENT_FILE = string.Empty;
    private string _CREATEDBY = string.Empty;
    private double _BALANCEAMT = 0;
    private string _Verify_FirstPreAuthSubmit_REST = string.Empty;

    private double _ACTUAL_CLAIMAPPAMOUNT_CH = 0;
    private double _ADDITIONAL_CLAIMPERCENTAGE_CH = 0;
    private double _ADDITIONAL_CLAIMAMOUNT_CH = 0;
    #endregion

    #region PROPERTIES

    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string RESET_REFNO
    {
        get { return _RESET_REFNO; }
        set { _RESET_REFNO = value; }
    }
    public string ENTITYCODE
    {
        get { return _ENTITYCODE; }
        set { _ENTITYCODE = value; }
    }
    public double RESETTLEMENT_AMT
    {
        get { return _RESETTLEMENT_AMT; }
        set { _RESETTLEMENT_AMT = value; }    
    }
    public string REMARKS
    {
        get { return _REMARKS; }
        set { _REMARKS = value; }    
    }
    public string RESETTLEMENT_FILE
    {
        get { return _RESETTLEMENT_FILE; }
        set { _RESETTLEMENT_FILE = value; }    
    }
    public string CREATEDBY
    {
        get { return _CREATEDBY; }
        set { _CREATEDBY = value; }    
    }
    public double BALANCEAMT
    {
        get { return _BALANCEAMT; }
        set { _BALANCEAMT = value; }    
    }
    public string Verify_FirstPreAuthSubmit_REST
    {
        get { return _Verify_FirstPreAuthSubmit_REST; }
        set { _Verify_FirstPreAuthSubmit_REST = value; }
    }
    public double ACTUAL_CLAIMAPPAMOUNT_CH
    {
        get { return _ACTUAL_CLAIMAPPAMOUNT_CH; }
        set { _ACTUAL_CLAIMAPPAMOUNT_CH = value; }
    }
    public double ADDITIONAL_CLAIMPERCENTAGE_CH
    {
        get { return _ADDITIONAL_CLAIMPERCENTAGE_CH; }
        set { _ADDITIONAL_CLAIMPERCENTAGE_CH = value; }
    }
    public double ADDITIONAL_CLAIMAMOUNT_CH
    {
        get { return _ADDITIONAL_CLAIMAMOUNT_CH; }
        set { _ADDITIONAL_CLAIMAMOUNT_CH = value; }
    }

    #endregion
}
