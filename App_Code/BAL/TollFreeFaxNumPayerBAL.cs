
/*'**************************************************************************************************
'   File Name			: TollFreeFaxNumPayerBAL.cs
'   Author Name		    : Rekha singh
'   Date of creation	: 20/5/2011
'   Summary				: TollFreeFaxNumPayerBALBAL Details Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 12/5/2011          RekhaSingh           Created
' **************************************************************************************************/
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
/// Summary description for TollFreeFaxNumPayerBAL
/// </summary>
public class TollFreeFaxNumPayerBAL
{
    TollFreeFaxNumPayerDAL objDAL =null;
    //TollFreeFaxNumPayerBO objBO = new TollFreeFaxNumPayerBO();
   	public TollFreeFaxNumPayerBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}


#region methods
    public void InsertUpdatePayerFaxInfo(TollFreeFaxNumPayerBO objBO, bool IsInserts)
    {
        
        try
        {
           
            objDAL = new TollFreeFaxNumPayerDAL();
            objDAL.InsertUpdatePayerFaxInfo(objBO,IsInserts);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }
    }
    public bool CheckPayerZone(string payercode,string zone1)
    {
        try
        {
           objDAL = new TollFreeFaxNumPayerDAL();
           return objDAL.CheckPayerZone(payercode,zone1); 
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
        }
    }
    public void GetPayerZoneTable()
    {
        objDAL = new TollFreeFaxNumPayerDAL();
        DataTable dt = null;
        try
        {
            dt=objDAL.GetPayerZoneTable();
            string cachekey = "TollFreeFaxNumPayer";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDAL = null;
            dt.Dispose();
        }
    }
    
#endregion
}
