using System;
using System.Data;
using System.Collections;
using System.Web;

/// <summary>
/// Summary description for PayerPolicyBAL
/// </summary>
public class PayerPolicyBAL
{
    #region PRIVATE FIELDS
    PayerPolicyDAL PolicyDAL = new PayerPolicyDAL();
    #endregion

    #region CONSTRUCTOR
    public PayerPolicyBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void GetPayerPolicy()
    {
        DataTable dt = null;
        try
        {
            string EntityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
            dt = new DataTable();
            dt = PolicyDAL.GetPayerPolicy();

            string cachekey = EntityCode + "_PayerPolicy";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    #endregion
}
