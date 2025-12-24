using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlTypes;

/// <summary>
/// Summary description for PolicyMemberPremiumBO
/// </summary>
public class PolicyMemberPremiumBO
{
    #region CONSTRUCTOR
    public PolicyMemberPremiumBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _TRANSACTIONID = string.Empty;
    private string _ENTITYCODE = string.Empty;
    private string _POLICYNO = string.Empty;
    private string _MEMBERID = string.Empty;

    private string _PREM_AMT = string.Empty;
    private string _PREM_DATE;
    private string _PAY_METHOD = string.Empty;
    private string _CHEQUENO = string.Empty;

    private string _MICR = string.Empty;
    private string _BANKCODE = string.Empty;
    private string _PREM_DUEDATE;
    private string _CARDEXPIRY;
    #endregion

    #region PUBLIC PROPERTIES
    public string TRANSACTIONID
    {
        get { return _TRANSACTIONID; }
        set { _TRANSACTIONID = value; }
    }
    public string ENTITYCODE
    {
        get { return _ENTITYCODE; }
        set { _ENTITYCODE = value; }
    }
    public string POLICYNO
    {
        get { return _POLICYNO; }
        set { _POLICYNO = value; }
    }
    public string MEMBERID
    {
        get { return _MEMBERID; }
        set { _MEMBERID = value; }
    }

    public string PREM_AMT
    {
        get { return _PREM_AMT; }
        set { _PREM_AMT = value; }
    }
    public string PREM_DATE
    {
        get { return _PREM_DATE; }
        set { _PREM_DATE = value; }
    }
    public string PAY_METHOD
    {
        get { return _PAY_METHOD; }
        set { _PAY_METHOD = value; }
    }
    public string CHEQUENO
    {
        get { return _CHEQUENO; }
        set { _CHEQUENO = value; }
    }

    public string MICR
    {
        get { return _MICR; }
        set { _MICR = value; }
    }
    public string BANKCODE
    {
        get { return _BANKCODE; }
        set { _BANKCODE = value; }
    }
    public string PREM_DUEDATE
    {
        get { return _PREM_DUEDATE; }
        set { _PREM_DUEDATE = value; }
    }
    public string CARDEXPIRY
    {
        get { return _CARDEXPIRY; }
        set { _CARDEXPIRY = value; }
    }
    #endregion
}
