using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for IntegratedSchDurationManageBAL
/// </summary>
public class IntegratedSchDurationManageBAL
{
    #region PRIVATE FIELDS
    IntegratedSchDurationManageDAL ObjSchDAL = new IntegratedSchDurationManageDAL();
    #endregion

    #region CONSTRUCTOR
    public IntegratedSchDurationManageBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveScheduleDuration(string BtnText,string txtCon,string txtAR,string entityCode)
    {
        try
        {
            ObjSchDAL.SaveScheduleDuration(BtnText,txtCon,txtAR,entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void CreateIntegratedSchDurationCache(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string duration = "|";
            string CacheKey = entitycode + "_IntegratedSchDuration";
            dt= ObjSchDAL.CreateIntegratedSchDurationCache(entitycode);
            if (dt.Rows.Count > 0)
            {
                duration = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
            }
            HttpRuntime.Cache.Insert(CacheKey,duration,null,DateTime.Now.AddDays(1), TimeSpan.Zero);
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

    public DataTable FillGrid()
    {
        DataTable dt = new DataTable();
        try 
        {
            dt=ObjSchDAL.FillGrid();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion
}
