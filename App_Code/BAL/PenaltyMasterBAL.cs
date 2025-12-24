using System;
using System.Data;
using System.Collections;
using System.Web;

/// <summary>
/// Summary description for MasterPenalityBal
/// </summary>
public class PenaltyMasterBAL
{
    #region PRIVATE FIELDS
    PenaltyMasterDAL ObjPenDal = new PenaltyMasterDAL();
    #endregion

    #region CONSTRUCTOR
    public PenaltyMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public int SaveUpdatePenaltyDal(MasterPenalityBO objpenBO, string opType)
    {
        int nid = 0;
        try
        {
            nid = ObjPenDal.SaveUpdatePenaltyDal(objpenBO, opType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return nid;
    }

    public void DeletePenaltyRecort(MasterPenalityBO objpanBO)
    {
        try
        {
            ObjPenDal.DeletePenaltyRecord(objpanBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public bool Existrow(MasterPenalityBO objpenBo)
    {
        bool isenable = false;
        try
        {
            isenable = ObjPenDal.Existrow(objpenBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isenable;
    }

    public void GetPenaltyMaster(string EntityCode)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjPenDal.GetPenaltyMaster(EntityCode);
            string cachekey = EntityCode + "EnablePenaltyMaster";

            string cachekey1 = EntityCode + "_PenaltyMaster";
            HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
   
    }

    #endregion
}
