using System;

/// <summary>
/// Summary description for EPaymentFailureBO
/// </summary>
public class EPaymentFailureBO
{
    #region CONSTRUCTOR
	public EPaymentFailureBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    #endregion
    
    #region PRIVATE VARIABLE

    string _Refno = string.Empty;
    string _Providercode = string.Empty;
    double _Billamt = 0;
    double _Historyid = 0;

    string _Eftstatus = string.Empty;
    string _Eftfileid = string.Empty;
    double _Netpayable = 0;
    string _Informby = string.Empty;

    string _Informtime = string.Empty;
    string _Failureentryby = string.Empty;
    string _Failureentrybytime = string.Empty;
    string _Failurereason = string.Empty;

    string _Failurecancelby = string.Empty;
    string _Failurecanceltime = string.Empty;
    string _Failurecancelrem = string.Empty;
    string _Failurestatus = string.Empty;

    string _Eftfileid1 = string.Empty;
    double _Netpayable1 = 0;
    string _Informby1 = string.Empty;
    string _Informtime1 = string.Empty;

    string _Failureentryby1 = string.Empty;
    string _Failureentrybytime1 = string.Empty;
    string _Failurereason1 = string.Empty;
    string _Failurecancelby1 = string.Empty;

    string _Failurecanceltime1 = string.Empty;
    string _Failurecancelrem1 = string.Empty;
    string _Failurestatus1 = string.Empty;
    string _Eftfileid2 = string.Empty;

    double _Netpayable2 =0;
    string _Informby2 = string.Empty;
    string _Informtime2 = string.Empty;
    string _Failureentryby2 = string.Empty;

    string _Failureentrybytime2 = string.Empty;
    string _Failurereason2 = string.Empty;
    string _Failurecancelby2 = string.Empty;
    string _Failurecanceltime2 = string.Empty;

    string _Failurecancelrem2 = string.Empty;
    string _Failurestatus2 = string.Empty;
    string _Eftfileid3 = string.Empty;
    double _Netpayable3 = 0;

    string _Informby3 = string.Empty;
    string _Informtime3 = string.Empty;
    string _Failureentryby3 = string.Empty;
    string _Failureentrybytime3 = string.Empty;

    string _Failurereason3 = string.Empty;
    string _Failurecancelby3 = string.Empty;
    string _Failurecanceltime3 = string.Empty;
    string _Failurecancelrem3 = string.Empty;

    string _Failurestatus3 = string.Empty;
    string _Eftfileid4 = string.Empty;
    double _Netpayable4 = 0;
    string _Informby4 = string.Empty;

    string _Informtime4 = string.Empty;
    string _Failureentryby4 = string.Empty;
    string _Failureentrybytime4 = string.Empty;
    string _Failurereason4 = string.Empty;

    string _Failurecancelby4 = string.Empty;
    string _Failurecanceltime4 = string.Empty;
    string _Failurecancelrem4 = string.Empty;
    string _Failurestatus4 = string.Empty;

    string _Eftfileid5 = string.Empty;
    double _Netpayable5 = 0;
    string _Informby5 = string.Empty;
    string _Informtime5 = string.Empty;

    string _Failureentryby5 = string.Empty;
    string _Failureentrybytime5 = string.Empty;
    string _Failurereason5 = string.Empty;
    string _Failurecancelby5 = string.Empty;

    string _Failurecanceltime5 = string.Empty;
    string _Failurecancelrem5 = string.Empty;
    string _Failurestatus5 = string.Empty;
    string _altRefno = string.Empty;
    #endregion

    #region Propertiers
    public string Refno { get { return _Refno; } set { _Refno = value; } }
    public string Providercode { get { return _Providercode; } set { _Providercode = value; } }
    public double Billamt { get { return _Billamt; } set { _Billamt = value; } }
    public double Historyid { get { return _Historyid; } set { _Historyid = value; } }
    
    public string Eftstatus { get { return _Eftstatus; } set { _Eftstatus = value; } }
    public string Eftfileid { get { return _Eftfileid; } set { _Eftfileid = value; } }
    public double Netpayable { get { return _Netpayable; } set { _Netpayable = value; } }
    public string Informby { get { return _Informby; } set { _Informby = value; } }
    
    public string Informtime { get { return _Informtime; } set { _Informtime = value; } }
    public string Failureentryby { get { return _Failureentryby; } set { _Failureentryby = value; } }
    public string Failureentrybytime { get { return _Failureentrybytime; } set { _Failureentrybytime = value; } }
    public string Failurereason { get { return _Failurereason; } set { _Failurereason = value; } }
    
    public string Failurecancelby { get { return _Failurecancelby; } set { _Failurecancelby = value; } }
    public string Failurecanceltime { get { return _Failurecanceltime; } set { _Failurecanceltime = value; } }
    public string Failurecancelrem { get { return _Failurecancelrem; } set { _Failurecancelrem = value; } }
    public string Failurestatus { get { return _Failurestatus; } set { _Failurestatus = value; } }
    
    public string Eftfileid1 { get { return _Eftfileid1; } set { _Eftfileid1 = value; } }
    public double Netpayable1 { get { return _Netpayable1; } set { _Netpayable1 = value; } }
    public string Informby1 { get { return _Informby1; } set { _Informby1 = value; } }
    public string Informtime1 { get { return _Informtime1; } set { _Informtime1 = value; } }
    
    public string Failureentryby1 { get { return _Failureentryby1; } set { _Failureentryby1 = value; } }
    public string Failureentrybytime1 { get { return _Failureentrybytime1; } set { _Failureentrybytime1 = value; } }
    public string Failurereason1 { get { return _Failurereason1; } set { _Failurereason1 = value; } }
    public string Failurecancelby1 { get { return _Failurecancelby1; } set { _Failurecancelby1 = value; } }
    
    public string Failurecanceltime1 { get { return _Failurecanceltime1; } set { _Failurecanceltime1 = value; } }
    public string Failurecancelrem1 { get { return _Failurecancelrem1; } set { _Failurecancelrem1 = value; } }
    public string Failurestatus1 { get { return _Failurestatus1; } set { _Failurestatus1 = value; } }
    public string Eftfileid2 { get { return _Eftfileid2; } set { _Eftfileid2 = value; } }
    
    public double Netpayable2{ get { return _Netpayable2; } set { _Netpayable2 = value    ; } }
    public string Informby2{ get { return _Informby2; } set { _Informby2 = value    ; } }
    public string Informtime2 { get { return _Informtime2 ; } set { _Informtime2 = value    ; } }
    public string Failureentryby2 { get { return _Failureentryby2 ; } set { _Failureentryby2 = value    ; } }
    
    public string Failureentrybytime2{ get { return _Failureentrybytime2; } set { _Failureentrybytime2 = value    ; } }
    public string Failurereason2 { get { return _Failurereason2 ; } set { _Failurereason2 = value    ; } }
    public string Failurecancelby2{ get { return _Failurecancelby2; } set { _Failurecancelby2 = value    ; } }
    public string Failurecanceltime2 { get { return _Failurecanceltime2 ; } set { _Failurecanceltime2 = value    ; } }
    
    public string Failurecancelrem2{ get { return _Failurecancelrem2; } set { _Failurecancelrem2 = value    ; } }
    public string Failurestatus2 { get { return _Failurestatus2 ; } set { _Failurestatus2 = value    ; } }
    public string Eftfileid3 { get { return _Eftfileid3 ; } set { _Eftfileid3 = value    ; } }
    public double Netpayable3{ get { return _Netpayable3; } set { _Netpayable3 = value    ; } }
    
    public string Informby3  { get { return _Informby3  ; } set { _Informby3 = value    ; } }
    public string Informtime3{ get { return _Informtime3; } set { _Informtime3 = value    ; } }
    public string Failureentryby3 { get { return _Failureentryby3; } set { _Failureentryby3 = value; } }
    public string Failureentrybytime3 { get { return _Failureentrybytime3; } set { _Failureentrybytime3 = value; } }
    
    public string Failurereason3 { get { return _Failurereason3; } set { _Failurereason3 = value; } }
    public string Failurecancelby3 { get { return _Failurecancelby3; } set { _Failurecancelby3 = value; } }
    public string Failurecanceltime3 { get { return _Failurecanceltime3; } set { _Failurecanceltime3 = value; } }
    public string Failurecancelrem3 { get { return _Failurecancelrem3; } set { _Failurecancelrem3 = value; } }
    
    public string Failurestatus3 { get { return _Failurestatus3; } set { _Failurestatus3 = value; } }
    public string Eftfileid4 { get { return _Eftfileid4; } set { _Eftfileid4 = value; } }
    public double Netpayable4 { get { return _Netpayable4; } set { _Netpayable4 = value; } }
    public string Informby4 { get { return _Informby4; } set { _Informby4 = value; } }
    
    public string Informtime4 { get { return _Informtime4; } set { _Informtime4 = value; } }
    public string Failureentryby4 { get { return _Failureentryby4; } set { _Failureentryby4 = value; } }
    public string Failureentrybytime4 { get { return _Failureentrybytime4; } set { _Failureentrybytime4 = value; } }
    public string Failurereason4 { get { return _Failurereason4; } set { _Failurereason4 = value; } }
    
    public string Failurecancelby4 { get { return _Failurecancelby4; } set { _Failurecancelby4 = value; } }
    public string Failurecanceltime4 { get { return _Failurecanceltime4; } set { _Failurecanceltime4 = value; } }
    public string Failurecancelrem4 { get { return _Failurecancelrem4; } set { _Failurecancelrem4 = value; } }
    public string Failurestatus4 { get { return _Failurestatus4; } set { _Failurestatus4 = value; } }
    
    public string Eftfileid5 { get { return _Eftfileid5; } set { _Eftfileid5 = value; } }
    public double Netpayable5 { get { return _Netpayable5; } set { _Netpayable5 = value; } }
    public string Informby5 { get { return _Informby5; } set { _Informby5 = value; } }
    public string Informtime5 { get { return _Informtime5; } set { _Informtime5 = value; } }
    
    public string Failureentryby5 { get { return _Failureentryby5; } set { _Failureentryby5 = value; } }
    public string Failureentrybytime5 { get { return _Failureentrybytime5; } set { _Failureentrybytime5 = value; } }
    public string Failurereason5 { get { return _Failurereason5; } set { _Failurereason5 = value; } }
    public string Failurecancelby5 { get { return _Failurecancelby5; } set { _Failurecancelby5 = value; } }
    
    public string Failurecanceltime5 { get { return _Failurecanceltime5; } set { _Failurecanceltime5 = value; } }
    public string Failurecancelrem5 { get { return _Failurecancelrem5; } set { _Failurecancelrem5 = value; } }
    public string Failurestatus5 { get { return _Failurestatus5; } set { _Failurestatus5 = value; } }
    public string AltRefno { get { return _altRefno; } set { _altRefno = value; } }
  #endregion
 
 
}
 







