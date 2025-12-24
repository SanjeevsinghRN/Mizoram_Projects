using System;

/// <summary>
/// Summary description for TaxationMasterBO
/// </summary>
public class TaxationMasterBO
{
    #region CONSTRUCTOR
    public TaxationMasterBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE    
   string  vCOUNTRY	=string.Empty;    
   string  vFIN_YEAR=   string.Empty;	    
   double  vEDU_CESS	 =   0;	
   double  vOTHER_CESS=    0;
   double  vSURCHARGE	 =      0;
   double  vHIGH_SLAB	 =      0;
   string  vMALE_SLAB1=	    string.Empty;	    
   string  vMALE_SLAB2=	    string.Empty;	    
   string  vMALE_SLAB3=   string.Empty;	    
   string  vMALE_SLAB4=	    string.Empty;	    
   string  vMALE_SLAB5=	    string.Empty;	    
   string  vMALE_SLAB6=	    string.Empty;	    
   double  vMALE_TAX1	 =      0;	
   double  vMALE_TAX2	  =     0;	
   double  vMALE_TAX3	=       0;	
   double  vMALE_TAX4	 =      0;	
   double  vMALE_TAX5	=      0;	
   double  vMALE_TAX6	  =     0;	
   string  vFEMALE_SLAB1	=    string.Empty;    
   string  vFEMALE_SLAB2	=    string.Empty;   
   string  vFEMALE_SLAB3	=    string.Empty;	    
   string  vFEMALE_SLAB4=    string.Empty;	    
   string  vFEMALE_SLAB5	=    string.Empty;	    
   string  vFEMALE_SLAB6	=    string.Empty;	    
   double  vFEMALE_TAX1  =       0;	
   double  vFEMALE_TAX2 =        0;	
   double  vFEMALE_TAX3 =        0;	
   double  vFEMALE_TAX4  =       0;	
   double  vFEMALE_TAX5 =        0;	
   double  vFEMALE_TAX6 =        0;	
   double  vSENIORAGE	  =      0;	
   string  vSENIOR_SLAB1=	    string.Empty;	    
   string vSENIOR_SLAB2	=    string.Empty;	    
   string vSENIOR_SLAB3=	    string.Empty;	    
   string vSENIOR_SLAB4=	    string.Empty;	    
   string vSENIOR_SLAB5	=    string.Empty;	    
   string vSENIOR_SLAB6	=    string.Empty;	    
   double vSENIOR_TAX1	=    0;	
   double vSENIOR_TAX2	=    0;	
   double  vSENIOR_TAX3	=    0;	
   double  vSENIOR_TAX4=	    0;	
   double  vSENIOR_TAX5	=    0;	
   double  vSENIOR_TAX6=	    0;	
   string  vTAXDED_SEC1= string.Empty;	
   string  vTAXDED_SEC2=  string.Empty;	
   string  vTAXDED_SEC3= string.Empty;	
   string  vTAXDED_SEC4=  string.Empty;	
   string  vTAXDED_SEC5= string.Empty;
    double vDEDLIMIT1= 0;
    double vDEDLIMIT2 = 0;
    double vDEDLIMIT3 = 0;
    double vDEDLIMIT4 =0;
    double vDEDLIMIT5 = 0;	
   string  vDESC1= string.Empty;
    string vDESC2=string.Empty;	
    string vDESC3=	string.Empty;
    string vDESC4=  string.Empty;
    string vDESC5= string.Empty;


    #endregion

    #region PROPERTIES   
     public string COUNTRY{ get { return vCOUNTRY; } set { vCOUNTRY = value; } }
     public string FIN_YEAR{ get { return vFIN_YEAR; } set { vFIN_YEAR = value; } }
     public double EDU_CESS{ get { return vEDU_CESS; } set { vEDU_CESS = value; } }
     public double OTHER_CESS{ get { return vOTHER_CESS; } set { vOTHER_CESS = value; } }
     public double SURCHARGE{ get { return vSURCHARGE; } set { vSURCHARGE = value; } }
     public double HIGH_SLAB{ get { return vHIGH_SLAB; } set { vHIGH_SLAB = value; } }
     public string MALE_SLAB1{ get { return vMALE_SLAB1; } set { vMALE_SLAB1 = value; } }
     public string MALE_SLAB2{ get { return vMALE_SLAB2; } set { vMALE_SLAB2 = value; } }
     public string MALE_SLAB3{ get { return vMALE_SLAB3; } set { vMALE_SLAB3 = value; } }
     public string MALE_SLAB4{ get { return vMALE_SLAB4; } set { vMALE_SLAB4 = value; } }
     public string MALE_SLAB5{ get { return vMALE_SLAB5; } set { vMALE_SLAB5 = value; } }
     public string MALE_SLAB6{ get { return vMALE_SLAB6; } set { vMALE_SLAB6 = value; } }
     public string FEMALE_SLAB1{ get { return vFEMALE_SLAB1; } set { vFEMALE_SLAB1 = value; } }
     public string FEMALE_SLAB2{ get { return vFEMALE_SLAB2; } set { vFEMALE_SLAB2 = value; } }
     public string FEMALE_SLAB3{ get { return vFEMALE_SLAB3; } set { vFEMALE_SLAB3 = value; } }
     public string FEMALE_SLAB4{ get { return vFEMALE_SLAB4; } set { vFEMALE_SLAB4 = value; } }
     public string FEMALE_SLAB5{ get { return vFEMALE_SLAB5; } set { vFEMALE_SLAB5 = value; } }
     public string FEMALE_SLAB6{ get { return vFEMALE_SLAB6; } set { vFEMALE_SLAB6 = value; } }
     public double MALE_TAX1{ get { return vMALE_TAX1; } set { vMALE_TAX1 = value; } }
     public double MALE_TAX2{ get { return vMALE_TAX2; } set { vMALE_TAX2 = value; } }
     public double MALE_TAX3{ get { return vMALE_TAX3; } set { vMALE_TAX3 = value; } }
     public double MALE_TAX4{ get { return vMALE_TAX4; } set { vMALE_TAX4 = value; } }
     public double MALE_TAX5{ get { return vMALE_TAX5; } set { vMALE_TAX5 = value; } }
     public double MALE_TAX6{ get { return vMALE_TAX6; } set { vMALE_TAX6 = value; } }
     public double FEMALE_TAX1{ get { return vFEMALE_TAX1; } set { vFEMALE_TAX1 = value; } }
     public double FEMALE_TAX2{ get { return vFEMALE_TAX2; } set { vFEMALE_TAX2 = value; } }
     public double FEMALE_TAX3{ get { return vFEMALE_TAX3; } set { vFEMALE_TAX3 = value; } }
     public double FEMALE_TAX4{ get { return vFEMALE_TAX4; } set { vFEMALE_TAX4= value; } }
     public double FEMALE_TAX5{ get { return vFEMALE_TAX5; } set { vFEMALE_TAX5 = value; } }
     public double FEMALE_TAX6{ get { return vFEMALE_TAX6; } set { vFEMALE_TAX6 = value; } }
     public double SENIORAGE{ get { return vSENIORAGE; } set { vSENIORAGE = value; } }
     public string SENIOR_SLAB1{ get { return vSENIOR_SLAB1; } set { vSENIOR_SLAB1 = value; } }
     public string SENIOR_SLAB2{ get { return vSENIOR_SLAB2; } set { vSENIOR_SLAB2 = value; } }
     public string SENIOR_SLAB3{ get { return vSENIOR_SLAB3; } set { vSENIOR_SLAB3 = value; } }
     public string SENIOR_SLAB4{ get { return vSENIOR_SLAB4; } set { vSENIOR_SLAB4 = value; } }
     public string SENIOR_SLAB5{ get { return vSENIOR_SLAB5; } set { vSENIOR_SLAB5 = value; } }
     public string SENIOR_SLAB6{ get { return vSENIOR_SLAB6; } set { vSENIOR_SLAB6 = value; } }
     public double SENIOR_TAX1{ get { return vSENIOR_TAX1; } set { vSENIOR_TAX1 = value; } }
     public double SENIOR_TAX2{ get { return vSENIOR_TAX2; } set { vSENIOR_TAX2 = value; } }
     public double SENIOR_TAX3{ get { return vSENIOR_TAX3; } set { vSENIOR_TAX3 = value; } }
     public double SENIOR_TAX4{ get { return vSENIOR_TAX4; } set { vSENIOR_TAX4 = value; } }
     public double SENIOR_TAX5{ get { return vSENIOR_TAX5; } set { vSENIOR_TAX5 = value; } }
     public double SENIOR_TAX6{ get { return vSENIOR_TAX6; } set { vSENIOR_TAX6 = value; } }
     public string TAXDED_SEC1{ get { return vTAXDED_SEC1; } set { vTAXDED_SEC1 = value; } }
     public string TAXDED_SEC2{ get { return vTAXDED_SEC2; } set { vTAXDED_SEC2 = value; } }
     public string TAXDED_SEC3{ get { return vTAXDED_SEC3; } set { vTAXDED_SEC3 = value; } }
     public string TAXDED_SEC4{ get { return vTAXDED_SEC4; } set { vTAXDED_SEC4 = value; } }
     public string TAXDED_SEC5{ get { return vTAXDED_SEC5; } set { vTAXDED_SEC5 = value; } }
    public double DEDLIMIT1 { get { return vDEDLIMIT1; } set { vDEDLIMIT1 = value; } }
    public double DEDLIMIT2 { get { return vDEDLIMIT2; } set { vDEDLIMIT2 = value; } }
    public double DEDLIMIT3 { get { return vDEDLIMIT3; } set { vDEDLIMIT3 = value; } }
    public double DEDLIMIT4 { get { return vDEDLIMIT4; } set { vDEDLIMIT4 = value; } }
    public double DEDLIMIT5 { get { return vDEDLIMIT5; } set { vDEDLIMIT5 = value; } }    
     public string DESC1{ get { return vDESC1; } set { vDESC1 = value; } }
     public string DESC2{ get { return vDESC2; } set { vDESC2 = value; } }
     public string DESC3{ get { return vDESC3; } set { vDESC3 = value; } }
     public string DESC4{ get { return vDESC4; } set { vDESC4 = value; } }
     public string DESC5{ get { return vDESC5; } set { vDESC5 = value; } }
    
    #endregion
}
