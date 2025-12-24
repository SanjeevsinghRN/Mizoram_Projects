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
/// Summary description for ClaimsBrowserBO
/// </summary>
public class ClaimsBrowserBO
{

	public ClaimsBrowserBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    private string _REFNO = string.Empty;
    private string _FILE1= string.Empty;
    private string _FILE2= string.Empty;
    private string _FILE3= string.Empty;

    private string _FILE4= string.Empty;
    private string _FILE5= string.Empty;
    private string _FILE6= string.Empty;
    private string _FILE7= string.Empty;

    private string _FILE8= string.Empty;
    private string _FILE9= string.Empty;
    private string _FILE10= string.Empty;
    private string _FILE11= string.Empty;

    private string _FILE12= string.Empty;
    private string _FILE13= string.Empty;
    private string _FILE14= string.Empty;
    private string _FILE15= string.Empty;

    private string _FILE16= string.Empty;
    private string _FILE17= string.Empty;
    private string _FILE18= string.Empty;
    private string _FILE19= string.Empty;

    private string _FILE20= string.Empty;
    private string _FILE21 = string.Empty;
    private string _FILE22 = string.Empty;
    private string _FILE23 = string.Empty;
    private string _FILE24 = string.Empty;

    private string _FILE25 = string.Empty;

    private string _REMARKS1 = string.Empty;
    private string _REMARKS2 = string.Empty;
    private string _REMARKS3 = string.Empty;

    private string _REMARKS4 = string.Empty;
    private string _REMARKS5 = string.Empty;
    private string _REMARKS6 = string.Empty;
    private string _REMARKS7 = string.Empty;

    private string _REMARKS8 = string.Empty;
    private string _REMARKS9 = string.Empty;
    private string _REMARKS10 = string.Empty;
    private string _REMARKS11 = string.Empty;

    private string _REMARKS12 = string.Empty;
    private string _REMARKS13 = string.Empty;
    private string _REMARKS14 = string.Empty;
    private string _REMARKS15 = string.Empty;

    private string _REMARKS16 = string.Empty;
    private string _REMARKS17 = string.Empty;
    private string _REMARKS18 = string.Empty;
    private string _REMARKS19 = string.Empty;

    private string _REMARKS20 = string.Empty;
    private string _REMARKS21 = string.Empty;
    private string _REMARKS22 = string.Empty;
    private string _REMARKS23 = string.Empty;
    private string _REMARKS24 = string.Empty;

    private string _REMARKS25 = string.Empty;

    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string FILE1
    {
        get { return _FILE1; }
        set { _FILE1 = value; }
    }
    public string FILE2
    {
        get { return _FILE2; }
        set { _FILE2 = value; }
    }
    public string FILE3
    {
        get { return _FILE3; }
        set { _FILE3 = value; }
    }

    public string FILE4
    {
        get { return _FILE4; }
        set { _FILE4 = value; }
    }
    public string FILE5
    {
        get { return _FILE5; }
        set { _FILE5 = value; }
    }
    public string FILE6
    {
        get { return _FILE6; }
        set { _FILE6 = value; }
    }
    public string FILE7
    {
        get { return _FILE7; }
        set { _FILE7 = value; }
    }

    public string FILE8
    {
        get { return _FILE8; }
        set { _FILE8 = value; }
    }
    public string FILE9
    {
        get { return _FILE9; }
        set { _FILE9 = value; }
    }
    public string FILE10
    {
        get { return _FILE10; }
        set { _FILE10 = value; }
    }
    public string FILE11
    {
        get { return _FILE11; }
        set { _FILE11 = value; }
    }

    public string FILE12
    {
        get { return _FILE12; }
        set { _FILE12 = value; }
    }
    public string FILE13
    {
        get { return _FILE13; }
        set { _FILE13 = value; }
    }
    public string FILE14
    {
        get { return _FILE14; }
        set { _FILE14 = value; }
    }
    public string FILE15
    {
        get { return _FILE15; }
        set { _FILE15 = value; }
    }

    public string FILE16
    {
        get { return _FILE16; }
        set { _FILE16 = value; }
    }
    public string FILE17
    {
        get { return _FILE17; }
        set { _FILE17 = value; }
    }
    public string FILE18
    {
        get { return _FILE18; }
        set { _FILE18 = value; }
    }
    public string FILE19
    {
        get { return _FILE19; }
        set { _FILE19 = value; }
    }

    public string FILE20
    {
        get { return _FILE20; }
        set { _FILE20 = value; }
    }

    public string FILE21
    {
        get { return _FILE21; }
        set { _FILE21 = value; }
    }
    public string FILE22
    {
        get { return _FILE22; }
        set { _FILE22 = value; }
    }
    public string FILE23
    {
        get { return _FILE23; }
        set { _FILE23 = value; }
    }
    public string FILE24
    {
        get { return _FILE24; }
        set { _FILE24 = value; }
    }
    public string FILE25
    {
        get { return _FILE25; }
        set { _FILE25 = value; }
    }


    public string REMARKS1
    {
        get { return _REMARKS1; }
        set { _REMARKS1 = value; }
    }
    public string REMARKS2
    {
        get { return _REMARKS2; }
        set { _REMARKS2 = value; }
    }
    public string REMARKS3
    {
        get { return _REMARKS3; }
        set { _REMARKS3 = value; }
    }

    public string REMARKS4
    {
        get { return _REMARKS4; }
        set { _REMARKS4 = value; }
    }
    public string REMARKS5
    {
        get { return _REMARKS5; }
        set { _REMARKS5 = value; }
    }
    public string REMARKS6
    {
        get { return _REMARKS6; }
        set { _REMARKS6 = value; }
    }
    public string REMARKS7
    {
        get { return _REMARKS7; }
        set { _REMARKS7 = value; }
    }

    public string REMARKS8
    {
        get { return _REMARKS8; }
        set { _REMARKS8 = value; }
    }
    public string REMARKS9
    {
        get { return _REMARKS9; }
        set { _REMARKS9 = value; }
    }
    public string REMARKS10
    {
        get { return _REMARKS10; }
        set { _REMARKS10 = value; }
    }
    public string REMARKS11
    {
        get { return _REMARKS11; }
        set { _REMARKS11 = value; }
    }

    public string REMARKS12
    {
        get { return _REMARKS12; }
        set { _REMARKS12 = value; }
    }
    public string REMARKS13
    {
        get { return _REMARKS13; }
        set { _REMARKS13 = value; }
    }
    public string REMARKS14
    {
        get { return _REMARKS14; }
        set { _REMARKS14 = value; }
    }
    public string REMARKS15
    {
        get { return _REMARKS15; }
        set { _REMARKS15 = value; }
    }

    public string REMARKS16
    {
        get { return _REMARKS16; }
        set { _REMARKS16 = value; }
    }
    public string REMARKS17
    {
        get { return _REMARKS17; }
        set { _REMARKS17 = value; }
    }
    public string REMARKS18
    {
        get { return _REMARKS18; }
        set { _REMARKS18 = value; }
    }
    public string REMARKS19
    {
        get { return _REMARKS19; }
        set { _REMARKS19 = value; }
    }

    public string REMARKS20
    {
        get { return _REMARKS20; }
        set { _REMARKS20 = value; }
    }

    public string REMARKS21
    {
        get { return _REMARKS21; }
        set { _REMARKS21 = value; }
    }
    public string REMARKS22
    {
        get { return _REMARKS22; }
        set { _REMARKS22 = value; }
    }
    public string REMARKS23
    {
        get { return _REMARKS23; }
        set { _REMARKS23 = value; }
    }
    public string REMARKS24
    {
        get { return _REMARKS24; }
        set { _REMARKS24 = value; }
    }
    public string REMARKS25
    {
        get { return _REMARKS25; }
        set { _REMARKS25 = value; }
    }
}
