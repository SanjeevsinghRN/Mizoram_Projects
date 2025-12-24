using System;
using System.Data;
using System.Configuration;


/// <summary>
/// Summary description for courierNewBO
/// </summary>
public class courier_company
{
    #region CONSTRUCTOR
    public courier_company()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    string courierid = string.Empty;
    string couriername = string.Empty;
    string manager = string.Empty;
    string manager_mob = string.Empty;
    string couriertype = string.Empty;
    string address = string.Empty;
    string region = string.Empty;
    string city = string.Empty;
    string pincode = string.Empty;
    string state = string.Empty;
    string country = string.Empty;
    string email = string.Empty;
    string phon = string.Empty;
    string mobile = string.Empty;
    string alt_email = string.Empty;
    string alt_mobile = string.Empty;
    string alt_phon = string.Empty;
    string panno = string.Empty;
    string tenno = string.Empty;
    string texregno = string.Empty;
    string courierprofile = string.Empty;
    string status = string.Empty;
    string entryby = string.Empty;
    string entryno = string.Empty;
    string en_dis_rem = string.Empty;
    string en_dis_by = string.Empty;
    string en_dis_date = string.Empty;
    string entitycode = string.Empty;
    #endregion

    #region PROPERTY
    public string COURIERID
    {
        get { return courierid; }
        set { courierid = value; }
    }
    public string COURIERNAME
    {
        get { return couriername; }
        set { couriername = value; }
    }
    public string MANAGER
    {
        get { return manager; }
        set { manager = value; }
    }
    public string MANAGER_MOB
    {
        get { return manager_mob; }
        set { manager_mob = value; }
    }
    public string COURIERTYPE
    {
        get { return couriertype; }
        set { couriertype = value; }
    }
    public string ADDRESS
    {
        get { return address; }
        set { address = value; }
    }
    public string REGNO
    {
        get { return region; }
        set { region = value; }
    }
    public string CITY
    {
        get { return city; }
        set { city = value; }
    }
    public string PINCODE
    {
        get { return pincode; }
        set { pincode = value; }
    }
    public string STATE
    {
        get { return state; }
        set { state = value; }
    }
    public string COUNTRY
    {
        get { return country; }
        set { country = value; }
    }
    public string EMAIL
    {
        get { return email; }
        set { email = value; }
    }
    public string PHONE
    {
        get { return phon; }
        set { phon = value; }
    }
    public string MOBILE
    {
        get { return mobile; }
        set { mobile = value; }
    }
    public string ALT_EMAIL
    {
        get { return alt_email; }
        set { alt_email = value; }
    }
    public string ALT_PHONE
    {
        get { return alt_phon; }
        set { alt_phon = value; }
    }
    public string ALT_MOBILE
    {
        get { return alt_mobile; }
        set { alt_mobile = value; }
    }
    public string PANNO
    {
        get { return panno; }
        set { panno = value; }
    }
    public string TANNO
    {
        get { return tenno; }
        set { tenno = value; }
    }
    public string TAXREGNO
    {
        get { return texregno; }
        set { texregno = value; }
    }
    public string COURIERPROFILE
    {
        get { return courierprofile; }
        set { courierprofile = value; }
    }
    public string STATUS
    {
        get { return status; }
        set { status = value; }
    }
    public string ENTRYBY
    {
        get { return entryby; }
        set { entryby = value; }
    }
    public string ENTRYON
    {
        get { return entryno; }
        set { entryno = value; }
    }
    public string EN_DIS_REM
    {
        get { return en_dis_rem; }
        set { en_dis_rem = value; }
    }
    public string EN_DIS_DATE
    {
        get { return en_dis_date; }
        set { en_dis_date = value; }
    }
    public string EN_DIS_BY
    {
        get { return en_dis_by; }
        set { en_dis_by = value; }
    }
    public string ENTITYCODE
    {
        get { return entitycode; }
        set { entitycode = value; }
    }

    #endregion
}
