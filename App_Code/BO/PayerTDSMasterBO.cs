using System;

public class PayerTDSMasterBO
{
    #region CONSTRUCTOR
    public PayerTDSMasterBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    #endregion
   
    #region PRIVATE VARIABLE
    string _COUNTRY = string.Empty;
    DateTime _FIN_YEAR_FROM ; 
    DateTime _FIN_YEAR_TO ; 
    string _TDSWITHPAN = string.Empty;
    string _TDSWITHOUTPAN = string.Empty;
    string _ST = string.Empty;
    string _EDUCESS = string.Empty;
    string _OTHERCESS = string.Empty;
    #endregion

    #region PROPERTY

    public string COUNTRY
    {
        get { return _COUNTRY; }
        set { _COUNTRY = value; }
    }
    public DateTime FIN_YEAR_FROM
    {
        get { return _FIN_YEAR_FROM; }
        set { _FIN_YEAR_FROM = value; }
    }
    public DateTime FIN_YEAR_TO
    {
        get { return _FIN_YEAR_TO; }
        set { _FIN_YEAR_TO = value; }
    }
    public string TDSWITHPAN
    {
        get { return _TDSWITHPAN; }
        set { _TDSWITHPAN = value; }
    }
    public string TDSWITHOUTPAN
    {
        get { return _TDSWITHOUTPAN; }
        set { _TDSWITHOUTPAN = value; }
    }
    public string ST
    {
        get { return _ST; }
        set { _ST = value; }
    }
    public string EDUCESS
    {
        get { return _EDUCESS; }
        set { _EDUCESS = value; }
    }
    public string OTHERCESS
    {
        get { return _OTHERCESS; }
        set { _OTHERCESS = value; }
    }
    


    #endregion
}
