using System;
using System.ComponentModel;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for HospitalEmpanelmentInbox
/// </summary>
public class HospitalEmpanelmentInbox
{
    private DataTable CD1;
    public HospitalEmpanelmentInbox()
    {
        string Cachkey = HttpContext.Current.Session.SessionID + "_HospitalEmpanelmentInbox";
        this.CD1 = (DataTable)HttpRuntime.Cache[Cachkey];
    }
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        if (this.CD1 != null)
        {
            this.CD1.DefaultView.Sort = "";
            return this.CD1.DefaultView;
        }
        else
        {
            return null;
        }
    }
}

