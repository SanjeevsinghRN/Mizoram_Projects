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
/// Summary description for PayerMembNomineeBO
/// </summary>
public class PayerMembNomineeBO
{
    #region CONSTRUCTOR
    public PayerMembNomineeBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _MEMBERID = string.Empty;
    private string _NOMINEE = string.Empty;
    private string _NOM_RELATION = string.Empty;
    private string _NOM_AGE = string.Empty;

    private string _NOM_IDCARD = string.Empty;
    private string _NOM_PHONE = string.Empty;
    private string _NOM_ADDRESS = string.Empty;
    private string _NOM_GUARDIAN = string.Empty;
    #endregion

    #region PUBLIC PROPERTIES
    public string MEMBERID
    {
        get { return _MEMBERID; }
        set { _MEMBERID = value; }
    }
    public string NOMINEE
    {
        get { return _NOMINEE; }
        set { _NOMINEE = value; }
    }
    public string NOM_RELATION
    {
        get { return _NOM_RELATION; }
        set { _NOM_RELATION = value; }
    }
    public string NOM_AGE
    {
        get { return _NOM_AGE; }
        set { _NOM_AGE = value; }
    }

    public string NOM_IDCARD
    {
        get { return _NOM_IDCARD; }
        set { _NOM_IDCARD = value; }
    }
    public string NOM_PHONE
    {
        get { return _NOM_PHONE; }
        set { _NOM_PHONE = value; }
    }
    public string NOM_ADDRESS
    {
        get { return _NOM_ADDRESS; }
        set { _NOM_ADDRESS = value; }
    }
    public string NOM_GUARDIAN
    {
        get { return _NOM_GUARDIAN; }
        set { _NOM_GUARDIAN = value; }
    }
    #endregion


}
