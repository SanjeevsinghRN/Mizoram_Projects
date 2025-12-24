using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;

[DataObject(true)]
public class UploadLogoStyle
{
    private DataTable CD1;
	public UploadLogoStyle()
	{
        string cacheKey = "adword_logo";
        this.CD1 = (DataTable)HttpRuntime.Cache[cacheKey];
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
