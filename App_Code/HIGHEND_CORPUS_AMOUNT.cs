using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.ComponentModel;

[DataObject(true)]

/// <summary>
/// Summary description for HIGHEND_CORPUS_AMOUNT
/// </summary>
public class HIGHEND_CORPUS_AMOUNT
{
    private DataTable CD1;

    public HIGHEND_CORPUS_AMOUNT()
    {
        //
        // TODO: Add constructor logic here
        //
        string Cachekey = "HIGHEND_CORPUS_AMOUNT" + HttpContext.Current.Session.SessionID;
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