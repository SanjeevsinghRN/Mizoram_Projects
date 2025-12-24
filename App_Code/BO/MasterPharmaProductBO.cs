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
/// Summary description for MasterPharmaProductBO
/// </summary>
public class MasterPharmaProductBO
{
     #region CONSTRUCTOR
	public MasterPharmaProductBO()
	{
		//
		// TODO: Add constructor logic here
		//
	} 
    #endregion

    #region PRIVATE VARIABLE
    string vAID = string.Empty;
    string vANAME = string.Empty;
    string vGNAME = string.Empty;
    string vDRUGSTRENGTH = string.Empty;
    string vMANUFACTURER = string.Empty;
    string vDESCRIPTION = string.Empty;
    string vPACKAGING = string.Empty;
    string vCAVE = string.Empty;
    string vCATEGORY = string.Empty;
    double  vPICSPERORDER= 0;
    double vACOST = 0;
    double vPRICEPERSTRIP = 0;
    string vLICNO = string.Empty;
    string vINDUSTRYID = string.Empty;
    string vSTATUS= string.Empty;
    string vENTRYBY = string.Empty;
    string vENTRYDATE= string.Empty;
    string vEN_DIS_REM = string.Empty;
    string vEN_DIS_DATE	 = string.Empty;
    string vEN_DIS_BY = string.Empty;
     #endregion

    #region Properties
     public string AID
    {
        get { return vAID; }
        set { vAID = value; }
    }
    public string ANAME
    {
        get { return vANAME; }
        set { vANAME = value; }
    }

      public string GNAME
    {
        get { return vGNAME; }
        set { vGNAME = value; }
    }

      public string DRUGSTRENGTH
    {
        get { return vDRUGSTRENGTH; }
        set { vDRUGSTRENGTH = value; }
    }

    
      public string MANUFACTURER
    {
        get { return vMANUFACTURER; }
        set { vMANUFACTURER = value; }
    }

    
      public string DESCRIPTION
    {
        get { return vDESCRIPTION; }
        set { vDESCRIPTION = value; }
    }

    
      public string PACKAGING
    {
        get { return vPACKAGING; }
        set { vPACKAGING = value; }
    }

    
      public string CAVE
    {
        get { return vCAVE; }
        set { vCAVE = value; }
    }

    
      public string CATEGORY
    {
        get { return vCATEGORY; }
        set { vCATEGORY = value; }
    }


    public double PICSPERORDER
    {
        get { return vPICSPERORDER; }
        set { vPICSPERORDER = value; }
    }


    public double ACOST
    {
        get { return vACOST; }
        set { vACOST = value; }
    }

    
      public double PRICEPERSTRIP
    {
        get { return vPRICEPERSTRIP; }
        set { vPRICEPERSTRIP = value; }
    }
    public string  LICNO
    {
        get { return vLICNO; }
        set { vLICNO = value; }
    }
      public string INDUSTRYID
    {
        get { return vINDUSTRYID; }
        set { vINDUSTRYID = value; }
    }
        public string STATUS
    {
        get { return vSTATUS; }
        set { vSTATUS = value; }
    }

        public string ENTRYBY
    {
        get { return vENTRYBY; }
        set { vENTRYBY = value; }
    }

        public string ENTRYDATE
    {
        get { return vENTRYDATE; }
        set { vENTRYDATE = value; }
    }

        public string EN_DIS_REM
    {
        get { return vEN_DIS_REM; }
        set { vEN_DIS_REM = value; }
    }

        public string EN_DIS_DATE
    {
        get { return vEN_DIS_DATE; }
        set { vEN_DIS_DATE = value; }
    }

    public string EN_DIS_BY
    {
        get { return vEN_DIS_BY; }
        set { vEN_DIS_BY = value; }
    }

     #endregion
	
	
	
	
	
}
