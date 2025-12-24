using System;

/// <summary>
/// Summary description for PayerMOUBO
/// </summary>
public class PayerMOUBO
{
    #region CONSTRUCTOR
    public PayerMOUBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string vPAYERCODE = string.Empty;
    string vPROVIDERCODE = string.Empty;
    string vMOU_SDATE = string.Empty;
    string vMOU_ENDDATE = string.Empty;
    string vPARTNER = string.Empty;
    string vEMAIL = string.Empty;
    string vMOUFILE = string.Empty;
    string vMOUREMARKS = string.Empty;
   #endregion

    #region PROPERTIES
     public string PAYERCODE
    {
        get { return vPAYERCODE; }
        set { vPAYERCODE = value; }
    }

    public string PROVIDERCODE
    {
        get { return vPROVIDERCODE; }
        set { vPROVIDERCODE = value; }
    }

    public string MOU_SDATE
    {
        get { return vMOU_SDATE; }
        set { vMOU_SDATE = value; }
    }

    public string MOU_ENDDATE
    {
        get { return vMOU_ENDDATE; }
        set { vMOU_ENDDATE = value; }
    }

    public string PARTNER
    {
        get { return vPARTNER; }
        set { vPARTNER = value; }
    }

    public string EMAIL
    {
        get { return vEMAIL; }
        set { vEMAIL= value; }
    }

    public string MOUFILE
    {
        get { return vMOUFILE; }
        set { vMOUFILE = value; }
    }
    public string MOUREMARKS
    {
        get { return vMOUREMARKS; }
        set { vMOUREMARKS = value; }
    }

    #endregion

}
