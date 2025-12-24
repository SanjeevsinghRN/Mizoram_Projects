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
/// Summary description for PayerMembDependantBO
/// </summary>
public class PayerMembDependantBO
{
    #region CONSTRUCTOR
    public PayerMembDependantBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _MEMBERID = string.Empty;
    private string _DEPENDANT = string.Empty;
    private string _DEP_RELATION = string.Empty;
    private string _DEP_AGE = string.Empty;

    private string _DEP_IDCARD = string.Empty;
    private string _DEP_PHONE = string.Empty;
    private string _DEP_ADDRESS = string.Empty;
    private string _DEP_GUARDIAN = string.Empty;

    private string _DEPENDANTIDS = string.Empty;
    #endregion

    #region PUBLIC PROPERTIES
    public string MEMBERID
    {
        get { return _MEMBERID; }
        set { _MEMBERID = value; }
    }
    public string DEPENDANT
    {
        get { return _DEPENDANT; }
        set { _DEPENDANT = value; }
    }
    public string DEP_RELATION
    {
        get { return _DEP_RELATION; }
        set { _DEP_RELATION = value; }
    }
    public string DEP_AGE
    {
        get { return _DEP_AGE; }
        set { _DEP_AGE = value; }
    }

    public string DEP_IDCARD
    {
        get { return _DEP_IDCARD; }
        set { _DEP_IDCARD = value; }
    }
    public string DEP_PHONE
    {
        get { return _DEP_PHONE; }
        set { _DEP_PHONE = value; }
    }
    public string DEP_ADDRESS
    {
        get { return _DEP_ADDRESS; }
        set { _DEP_ADDRESS = value; }
    }
    public string DEP_GUARDIAN
    {
        get { return _DEP_GUARDIAN; }
        set { _DEP_GUARDIAN = value; }
    }

    public string DEPENDANTIDS
    {
        get { return _DEPENDANTIDS; }
        set { _DEPENDANTIDS = value; }
    }

    #endregion

}
