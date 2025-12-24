using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Data.OleDb;
[DataObject(true)]

public class EmailSMSConfig
{
    private DataTable CD1;
    public EmailSMSConfig()
    {
        string CacheKey = HttpContext.Current.Session["entitycode"] + "_EmailSMSConfig";
        this.CD1 = (DataTable)HttpRuntime.Cache[CacheKey];
    }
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