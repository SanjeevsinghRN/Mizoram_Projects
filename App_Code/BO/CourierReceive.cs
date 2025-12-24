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
/// Summary description for CourierReceive
/// </summary>
public class CourierReceive
{

    #region CONSTRUCTOR
    public CourierReceive()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    string conid = string.Empty;
    string Courierid = string.Empty;
    string Consignmentid = string.Empty;
    string Consignmentno = string.Empty;
    string Sender = string.Empty;
    string Mobile = string.Empty;
    string Senddate = string.Empty;
    string Receivedate = string.Empty;
    string Email = string.Empty;
    string Address = string.Empty;
    string City = string.Empty;
    string Pincode = string.Empty;
    string Receiver = string.Empty;
    string Remarks = string.Empty;
    string Couriercontent = string.Empty;
    string Uploadfile = string.Empty;
    string Entryby = string.Empty;
    string Status = string.Empty;
    string Entitycode = string.Empty;
    string Statusdt = string.Empty;
    string Entryon = string.Empty;
 // string Courierdate = string.Empty;
    string Serv_station = string.Empty;
    string consignmentn01 = string.Empty;
    #endregion

    #region Propertiers
    public string CONID
    {
        get { return conid; }
        set { conid = value; }
    }
    public string COURIERID
    {
        get { return Courierid; }
        set { Courierid = value; }
    }
    public string CONSIGNMENTID
    {
        get { return Consignmentid; }
        set { Consignmentid = value; }
    }
    public string CONSIGNMENTNO
    {
        get { return Consignmentno; }
        set { Consignmentno = value; }
    }
    public string SENDER
    {
        get { return Sender; }
        set { Sender = value; }
    }
    public string MOBILE
    {
        get { return Mobile; }
        set { Mobile = value; }
    }
    public string SENDDATE
    {
        get { return Senddate; }
        set { Senddate = value; }
    }
    public string RECEIVEDATE
    {
        get { return Receivedate; }
        set { Receivedate = value; }
    }

    public string EMAIL
    {
        get { return Email; }
        set { Email = value; }
    }
    public string ADDRESS
    {
        get { return Address; }
        set { Address = value; }
    }
    public string CITY
    {
        get { return City; }
        set { City = value; }
    }
    public string PINCODE
    {
        get { return Pincode; }
        set { Pincode = value; }
    }
    // public string COURIERCOST 
    //    {
    //        get { return Couriercost ; }
    //        set { Couriercost = value; }
    //}
    public string REMARKS
    {
        get { return Remarks; }
        set { Remarks = value; }
    }
    public string COURIERCONTENT
    {
        get { return Couriercontent; }
        set { Couriercontent = value; }
    }
    public string UPLOADFILE
    {
        get { return Uploadfile; }
        set { Uploadfile = value; }
    }
    public string ENTRYBY
    {
        get { return Entryby; }
        set { Entryby = value; }
    }
    public string STATUS
    {
        get { return Status; }
        set { Status = value; }
    }
    public string ENTITYCODE
    {
        get { return Entitycode; }
        set { Entitycode = value; }
    }
    public string RECEIVER
    {
        get { return Receiver; }
        set { Receiver = value; }
    }
    public string STATUSDT
    {
        get { return Statusdt; }
        set { Statusdt = value; }
    }
    public string ENTRYON
    {
        get { return Entryon; }
        set { Entryon = value; }
    }
    public string SERV_STATION
    {
        get { return Serv_station; }
        set { Serv_station = value; }
    }
    public string CONSIGNMENTNO1
    {
        get { return consignmentn01; }
        set { consignmentn01 = value; }
    }
    #endregion
}
