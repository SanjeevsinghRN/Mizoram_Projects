using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for PatientDetailsMISAll
/// </summary>
public class PatientDetailsMISAll
{
    private DataTable CD1;
    public PatientDetailsMISAll()
    {
        string Cachekey = "PatientDetailsMISAll_" + HttpContext.Current.Session.SessionID;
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