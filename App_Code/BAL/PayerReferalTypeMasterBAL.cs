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
/// Summary description for PayerReferalTypeMasterBAL
/// </summary>
public class PayerReferalTypeMasterBAL
{
    PayerReferalTypeMasterDAL objPayerReferalTypeMasterDAL = null;
	public PayerReferalTypeMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public void InsertReferalType(string entitycode, string referaltype, string userid)
    {
        try
        {
            objPayerReferalTypeMasterDAL.InsertReferalType(entitycode, referaltype, userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
}
