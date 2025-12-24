using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.ComponentModel;
/// <summary>
/// Summary description for ClinicalMIS
/// </summary>
public class ClinicalMIS
{
   
    private DataTable CD1;
    public ClinicalMIS()
    {
        string Cachekey = "ClinicalMIS_" + HttpContext.Current.Session.SessionID;
        this.CD1 = (DataTable)HttpRuntime.Cache[Cachekey];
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