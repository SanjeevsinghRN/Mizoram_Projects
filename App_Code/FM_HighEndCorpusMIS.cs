using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
[DataObject(true)]

/// <summary>
/// Summary description for FM_HighEndCorpusMIS
/// </summary>
//public class FM_HighEndCorpusMIS
//{
//	public FM_HighEndCorpusMIS()
//	{
//		//
//		// TODO: Add constructor logic here
//		//
//	}
//}

public class FM_HighEndCorpusMIS
{
    private DataTable CD1;
    public FM_HighEndCorpusMIS()
    {

        string Cachkey = "FM_HighEndCorpusMIS" + HttpContext.Current.Session.SessionID;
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