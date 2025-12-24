using System;

/// <summary>
/// Summary description for EPaymentRefund
/// </summary>
public class EPaymentRefundBO
{
    #region CONSTRUCTOR
    public EPaymentRefundBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    string _Refno = string.Empty;
    string _Providercode = string.Empty;
    double _Hid = 0;
    double _Paidamt = 0;
    double _Refundreqamt = 0;
    string _Reqremarks = string.Empty;
    string _Reqby = string.Empty;
    string _Reqtime = string.Empty;
    double _Refundedamt =0;
    double _Refundedst = 0;
    double _Refundedtds =0;
    string _Refundconfrem = string.Empty;
    string _Refundconfby = string.Empty;
    string _Refundconftime = string.Empty;
    string _Bankcode = string.Empty;
    string _Eftcheckno = string.Empty;
    string _Eftchecktime = string.Empty;
    string _Refundcancelrem = string.Empty;
    string _Refundcancelfby = string.Empty;
    string _Refundcanceltime = string.Empty;
    string _Refundtstatus = string.Empty;
    double _Paidamt1 = 0;
    double _Refundreqamt1 =0;
    string _Reqremarks1 = string.Empty;
    string _Reqby1 = string.Empty;
    string _Reqtime1 = string.Empty;
    double _Refundedamt1 =0;
    double _Refundedst1 = 0;
    double _Refundedtds1 =0;
    string _Refundconfrem1 = string.Empty;
    string _Refundconfby1 = string.Empty;
    string _Refundconftime1 = string.Empty;
    string _Bankcode1 = string.Empty;
    string _Eftcheckno1 = string.Empty;
    string _Eftchecktime1 = string.Empty;
    string _Refundcancelrem1 = string.Empty;
    string _Refundcancelfby1 = string.Empty;
    string _Refundcanceltime1 = string.Empty;
    string _Refundtstatus1 = string.Empty;
    double _Paidamt2 = 0;
    double _Refundreqamt2 = 0;
    string _Reqremarks2 = string.Empty;
    string _Reqby2 = string.Empty;
    string _Reqtime2 = string.Empty;
    double _Refundedamt2 = 0;
    double _Refundedst2 = 0;
    double _Refundedtds2 = 0;
    string _Refundconfrem2 = string.Empty;
    string _Refundconfby2 = string.Empty;
    string _Refundconftime2 = string.Empty;
    string _Bankcode2 = string.Empty;
    string _Eftcheckno2 = string.Empty;
    string _Eftchecktime2 = string.Empty;
    string _Refundcancelrem2 = string.Empty;
    string _Refundcancelfby2 = string.Empty;
    string _Refundcanceltime2 = string.Empty;
    string _Refundtstatus2 = string.Empty;
    double _Paidamt3 = 0;
    double _Refundreqamt3 = 0;
    string _Reqremarks3 = string.Empty;
    string _Reqby3 = string.Empty;
    string _Reqtime3 = string.Empty;
    double _Refundedamt3 = 0;
    double _Refundedst3 =0;
    double _Refundedtds3 = 0;
    string _Refundconfrem3 = string.Empty;
    string _Refundconfby3 = string.Empty;
    string _Refundconftime3 = string.Empty;
    string _Bankcode3 = string.Empty;
    string _Eftcheckno3 = string.Empty;
    string _Eftchecktime3 = string.Empty;
    string _Refundcancelrem3 = string.Empty;
    string _Refundcancelfby3 = string.Empty;
    string _Refundcanceltime3 = string.Empty;
    string _Refundtstatus3 = string.Empty;
    double _Paidamt4 =0;
    double _Refundreqamt4 = 0;
    string _Reqremarks4 = string.Empty;
    string _Reqby4 = string.Empty;
    string _Reqtime4 = string.Empty;
    double _Refundedamt4 = 0;
    double _Refundedst4 = 0;
    double _Refundedtds4 =0;
    string _Refundconfrem4 = string.Empty;
    string _Refundconfby4 = string.Empty;
    string _Refundconftime4 = string.Empty;
    string _Bankcode4 = string.Empty;
    string _Eftcheckno4 = string.Empty;
    string _Eftchecktime4 = string.Empty;
    string _Refundcancelrem4 = string.Empty;
    string _Refundcancelfby4 = string.Empty;
    string _Refundcanceltime4 = string.Empty;
    string _Refundtstatus4 = string.Empty;
    double _Paidamt5 =0;
    double _Refundreqamt5 = 0;
    string _Reqremarks5 = string.Empty;
    string _Reqby5 = string.Empty;
    string _Reqtime5 = string.Empty;
    double  _Refundedamt5 = 0;
    double _Refundedst5 = 0;
    double _Refundedtds5 =0;
    string _Refundconfrem5 = string.Empty;
    string _Refundconfby5 = string.Empty;
    string _Refundconftime5 = string.Empty;
    string _Bankcode5 = string.Empty;
    string _Eftcheckno5 = string.Empty;
    string _Eftchecktime5 = string.Empty;
    string _Refundcancelrem5 = string.Empty;
    string _Refundcancelfby5 = string.Empty;
    string _Refundcanceltime5 = string.Empty;
    string _Refundtstatus5 = string.Empty;
    #endregion

    #region PROPERTIES
    public string Refno { get { return _Refno; } set { _Refno = value; } }
    public string Providercode { get { return _Providercode; } set { _Providercode = value; } }
    public double Hid { get { return _Hid; } set { _Hid = value; } }
    public double Paidamt { get { return _Paidamt; } set { _Paidamt = value; } }
    public double Refundreqamt { get { return _Refundreqamt; } set { _Refundreqamt = value; } }
    public string Reqremarks { get { return _Reqremarks; } set { _Reqremarks = value; } }
    public string Reqby { get { return _Reqby; } set { _Reqby = value; } }
    public string Reqtime { get { return _Reqtime; } set { _Reqtime = value; } }
    public double Refundedamt { get { return _Refundedamt; } set { _Refundedamt = value; } }
    public double Refundedst { get { return _Refundedst; } set { _Refundedst = value; } }
    public double Refundedtds { get { return _Refundedtds; } set { _Refundedtds = value; } }
    public string Refundconfrem { get { return _Refundconfrem; } set { _Refundconfrem = value; } }
    public string Refundconfby { get { return _Refundconfby; } set { _Refundconfby = value; } }
    public string Refundconftime { get { return _Refundconftime; } set { _Refundconftime = value; } }
    public string Bankcode { get { return _Bankcode; } set { _Bankcode = value; } }
    public string Eftcheckno { get { return _Eftcheckno; } set { _Eftcheckno = value; } }
    public string Eftchecktime { get { return _Eftchecktime; } set { _Eftchecktime = value; } }
    public string Refundcancelrem { get { return _Refundcancelrem; } set { _Refundcancelrem = value; } }
    public string Refundcancelfby { get { return _Refundcancelfby; } set { _Refundcancelfby = value; } }
    public string Refundcanceltime { get { return _Refundcanceltime; } set { _Refundcanceltime = value; } }
    public string Refundtstatus { get { return _Refundtstatus; } set { _Refundtstatus = value; } }
    public double Paidamt1 { get { return _Paidamt1; } set { _Paidamt1 = value; } }
    public double Refundreqamt1 { get { return _Refundreqamt1; } set { _Refundreqamt1 = value; } }
    public string Reqremarks1 { get { return _Reqremarks1; } set { _Reqremarks1 = value; } }
    public string Reqby1 { get { return _Reqby1; } set { _Reqby1 = value; } }
    public string Reqtime1 { get { return _Reqtime1; } set { _Reqtime1 = value; } }
    public double Refundedamt1 { get { return _Refundedamt1; } set { _Refundedamt1 = value; } }
    public double Refundedst1 { get { return _Refundedst1; } set { _Refundedst1 = value; } }
    public double Refundedtds1 { get { return _Refundedtds1; } set { _Refundedtds1 = value; } }
    public string Refundconfrem1 { get { return _Refundconfrem1; } set { _Refundconfrem1 = value; } }
    public string Refundconfby1 { get { return _Refundconfby1; } set { _Refundconfby1 = value; } }
    public string Refundconftime1 { get { return _Refundconftime1; } set { _Refundconftime1 = value; } }
    public string Bankcode1 { get { return _Bankcode1; } set { _Bankcode1 = value; } }
    public string Eftcheckno1 { get { return _Eftcheckno1; } set { _Eftcheckno1 = value; } }
    public string Eftchecktime1 { get { return _Eftchecktime1; } set { _Eftchecktime1 = value; } }
    public string Refundcancelrem1 { get { return _Refundcancelrem1; } set { _Refundcancelrem1 = value; } }
    public string Refundcancelfby1 { get { return _Refundcancelfby1; } set { _Refundcancelfby1 = value; } }
    public string Refundcanceltime1 { get { return _Refundcanceltime1; } set { _Refundcanceltime1 = value; } }
    public string Refundtstatus1 { get { return _Refundtstatus1; } set { _Refundtstatus1 = value; } }
    public double Paidamt2 { get { return _Paidamt2; } set { _Paidamt2 = value; } }
    public double Refundreqamt2 { get { return _Refundreqamt2; } set { _Refundreqamt2 = value; } }
    public string Reqremarks2 { get { return _Reqremarks2; } set { _Reqremarks2 = value; } }
    public string Reqby2 { get { return _Reqby2; } set { _Reqby2 = value; } }
    public string Reqtime2 { get { return _Reqtime2; } set { _Reqtime2 = value; } }
    public double Refundedamt2 { get { return _Refundedamt2; } set { _Refundedamt2 = value; } }
    public double Refundedst2 { get { return _Refundedst2; } set { _Refundedst2 = value; } }
    public double Refundedtds2 { get { return _Refundedtds2; } set { _Refundedtds2 = value; } }
    public string Refundconfrem2 { get { return _Refundconfrem2; } set { _Refundconfrem2 = value; } }
    public string Refundconfby2 { get { return _Refundconfby2; } set { _Refundconfby2 = value; } }
    public string Refundconftime2 { get { return _Refundconftime2; } set { _Refundconftime2 = value; } }
    public string Bankcode2 { get { return _Bankcode2; } set { _Bankcode2 = value; } }
    public string Eftcheckno2 { get { return _Eftcheckno2; } set { _Eftcheckno2 = value; } }
    public string Eftchecktime2 { get { return _Eftchecktime2; } set { _Eftchecktime2 = value; } }
    public string Refundcancelrem2 { get { return _Refundcancelrem2; } set { _Refundcancelrem2 = value; } }
    public string Refundcancelfby2 { get { return _Refundcancelfby2; } set { _Refundcancelfby2 = value; } }
    public string Refundcanceltime2 { get { return _Refundcanceltime2; } set { _Refundcanceltime2 = value; } }
    public string Refundtstatus2 { get { return _Refundtstatus2; } set { _Refundtstatus2 = value; } }
    public double Paidamt3 { get { return _Paidamt3; } set { _Paidamt3 = value; } }
    public double Refundreqamt3 { get { return _Refundreqamt3; } set { _Refundreqamt3 = value; } }
    public string Reqremarks3 { get { return _Reqremarks3; } set { _Reqremarks3 = value; } }
    public string Reqby3 { get { return _Reqby3; } set { _Reqby3 = value; } }
    public string Reqtime3 { get { return _Reqtime3; } set { _Reqtime3 = value; } }
    public double Refundedamt3 { get { return _Refundedamt3; } set { _Refundedamt3 = value; } }
    public double Refundedst3 { get { return _Refundedst3; } set { _Refundedst3 = value; } }
    public double Refundedtds3 { get { return _Refundedtds3; } set { _Refundedtds3 = value; } }
    public string Refundconfrem3 { get { return _Refundconfrem3; } set { _Refundconfrem3 = value; } }
    public string Refundconfby3 { get { return _Refundconfby3; } set { _Refundconfby3 = value; } }
    public string Refundconftime3 { get { return _Refundconftime3; } set { _Refundconftime3 = value; } }
    public string Bankcode3 { get { return _Bankcode3; } set { _Bankcode3 = value; } }
    public string Eftcheckno3 { get { return _Eftcheckno3; } set { _Eftcheckno3 = value; } }
    public string Eftchecktime3 { get { return _Eftchecktime3; } set { _Eftchecktime3 = value; } }
    public string Refundcancelrem3 { get { return _Refundcancelrem3; } set { _Refundcancelrem3 = value; } }
    public string Refundcancelfby3 { get { return _Refundcancelfby3; } set { _Refundcancelfby3 = value; } }
    public string Refundcanceltime3 { get { return _Refundcanceltime3; } set { _Refundcanceltime3 = value; } }
    public string Refundtstatus3 { get { return _Refundtstatus3; } set { _Refundtstatus3 = value; } }
    public double Paidamt4 { get { return _Paidamt4; } set { _Paidamt4 = value; } }
    public double Refundreqamt4 { get { return _Refundreqamt4; } set { _Refundreqamt4 = value; } }
    public string Reqremarks4 { get { return _Reqremarks4; } set { _Reqremarks4 = value; } }
    public string Reqby4 { get { return _Reqby4; } set { _Reqby4 = value; } }
    public string Reqtime4 { get { return _Reqtime4; } set { _Reqtime4 = value; } }
    public double Refundedamt4 { get { return _Refundedamt4; } set { _Refundedamt4 = value; } }
    public double Refundedst4 { get { return _Refundedst4; } set { _Refundedst4 = value; } }
    public double Refundedtds4 { get { return _Refundedtds4; } set { _Refundedtds4 = value; } }
    public string Refundconfrem4 { get { return _Refundconfrem4; } set { _Refundconfrem4 = value; } }
    public string Refundconfby4 { get { return _Refundconfby4; } set { _Refundconfby4 = value; } }
    public string Refundconftime4 { get { return _Refundconftime4; } set { _Refundconftime4 = value; } }
    public string Bankcode4 { get { return _Bankcode4; } set { _Bankcode4 = value; } }
    public string Eftcheckno4 { get { return _Eftcheckno4; } set { _Eftcheckno4 = value; } }
    public string Eftchecktime4 { get { return _Eftchecktime4; } set { _Eftchecktime4 = value; } }
    public string Refundcancelrem4 { get { return _Refundcancelrem4; } set { _Refundcancelrem4 = value; } }
    public string Refundcancelfby4 { get { return _Refundcancelfby4; } set { _Refundcancelfby4 = value; } }
    public string Refundcanceltime4 { get { return _Refundcanceltime4; } set { _Refundcanceltime4 = value; } }
    public string Refundtstatus4 { get { return _Refundtstatus4; } set { _Refundtstatus4 = value; } }
    public double Paidamt5 { get { return _Paidamt5; } set { _Paidamt5 = value; } }
    public double Refundreqamt5 { get { return _Refundreqamt5; } set { _Refundreqamt5 = value; } }
    public string Reqremarks5 { get { return _Reqremarks5; } set { _Reqremarks5 = value; } }
    public string Reqby5 { get { return _Reqby5; } set { _Reqby5 = value; } }
    public string Reqtime5 { get { return _Reqtime5; } set { _Reqtime5 = value; } }
    public double Refundedamt5 { get { return _Refundedamt5; } set { _Refundedamt5 = value; } }
    public double Refundedst5 { get { return _Refundedst5; } set { _Refundedst5 = value; } }
    public double Refundedtds5 { get { return _Refundedtds5; } set { _Refundedtds5 = value; } }
    public string Refundconfrem5 { get { return _Refundconfrem5; } set { _Refundconfrem5 = value; } }
    public string Refundconfby5 { get { return _Refundconfby5; } set { _Refundconfby5 = value; } }
    public string Refundconftime5 { get { return _Refundconftime5; } set { _Refundconftime5 = value; } }
    public string Bankcode5 { get { return _Bankcode5; } set { _Bankcode5 = value; } }
    public string Eftcheckno5 { get { return _Eftcheckno5; } set { _Eftcheckno5 = value; } }
    public string Eftchecktime5 { get { return _Eftchecktime5; } set { _Eftchecktime5 = value; } }
    public string Refundcancelrem5 { get { return _Refundcancelrem5; } set { _Refundcancelrem5 = value; } }
    public string Refundcancelfby5 { get { return _Refundcancelfby5; } set { _Refundcancelfby5 = value; } }
    public string Refundcanceltime5 { get { return _Refundcanceltime5; } set { _Refundcanceltime5 = value; } }
    public string Refundtstatus5 { get { return _Refundtstatus5; } set { _Refundtstatus5 = value; } }
      
#endregion
 
 
}
