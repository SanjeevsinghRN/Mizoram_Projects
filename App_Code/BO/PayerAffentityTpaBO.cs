using System;

/// <summary>
/// Summary description for Payer_Affentity_Tpa
/// </summary>
public class PayerAffentityTpaBO
{
    public PayerAffentityTpaBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    long vaffCnt;
    string vEntityCode = string.Empty;
    string[] vUpdateAff = new string[5000];
    string[] vDeleteAff = new string[5000];
    int vUpdateTPACnt;
    int vDeleteTPACnt;

    #region PROPERTIES
    public long AffCnt
    {
        get { return vaffCnt; }
        set { vaffCnt = value; }
    }

    public string EntityCode
    {
        get { return vEntityCode; }
        set { vEntityCode = value; }
    }

    public string[] UpdateAff
    {
        get { return vUpdateAff; }
        set { vUpdateAff = value; }
    }

    public string[] DeleteAff
    {
        get { return vDeleteAff; }
        set { vDeleteAff = value; }
    }

    public int UpdateTPACnt
    {
        get { return vUpdateTPACnt; }
        set { vUpdateTPACnt = value; }
    }

    public int DeleteTPACnt
    {
        get { return vDeleteTPACnt; }
        set { vDeleteTPACnt = value; }
    }
    #endregion
}
