using System;
using System.Data;
using System.Collections;
using System.Web;

/// <summary>
/// Summary description for RoomTypeMasterBAL
/// </summary>
public class RoomTypeMasterBAL
{ 
   #region PRIVATE FIELDS
    RoomTypeMasterDAL ObjRoomDal = new RoomTypeMasterDAL();
   #endregion

    #region CONSTRUCTOR
    public RoomTypeMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC MOTHODS
    public void SaveRoomType(RoomTypeMaster room)
    {

        try
        {
            ObjRoomDal.SaveRoomType(room);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void DeleteRoom(RoomTypeMaster room)
    {

        try
        {
            ObjRoomDal.DeleteRoom(room);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void CreateRoomTypeMasterCache(string EntityCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
           dt=ObjRoomDal.CreateRoomTypeMasterCache(EntityCode);
           string Cachekey = EntityCode + "Enable_RoomtypeMaster";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(Cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = EntityCode + "_RoomtypeMaster";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(Cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if(dt!=null)
            {
            dt.Dispose();
            }
        }
    }
    #endregion
}
