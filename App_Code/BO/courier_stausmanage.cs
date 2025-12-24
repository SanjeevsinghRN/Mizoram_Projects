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
/// Summary description for courier_stausmanage
/// </summary>
public class courier_stausmanage
{
    #region CONSTRUCTOR
    public courier_stausmanage()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    # endregion

    #region PRIVATE VARIABLE
    string Courierid = string.Empty;
    string Status = string.Empty;
    string Courierdate = string.Empty;
    string Serv_station = string.Empty;
    string Entryon = string.Empty;
    string Entitycode = string.Empty;
    string Entryby = string.Empty;
    string Consignmentno = string.Empty;
    #endregion

    #region Propertiers
    public string COURIERID
    {
        get { return Courierid; }
        set { Courierid = value; }
    }

    public string CONSIGNMENTNO
    {
        get { return Consignmentno; }
        set { Consignmentno = value; }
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
    public string COURIERDATE
    {
        get { return Courierdate; }
        set { Courierdate = value; }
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
    #endregion
}
