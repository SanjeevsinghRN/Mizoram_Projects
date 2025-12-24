using System;
using System.Data;
using System.Collections;
using System.Web;

public class GroupDivisionMasterBAL
{
    #region PRIVATE FIELDS
    GroupDivisionMasterDAL GroupDAL = new GroupDivisionMasterDAL();
    #endregion

    #region CONSTRUCTOR
    public GroupDivisionMasterBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC MOTHODS
    public void SaveGroup(GroupMaster GroupBo)
    {
        try
        {
            GroupDAL.SaveGroup(GroupBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void GetGroupMaster(string EntityCode)
    {
        DataTable dt = new DataTable();
        try
        { 
            dt = GroupDAL.GetGroupMaster(EntityCode);

            string cachekey = EntityCode + "EnablePayerGroupMaster";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = EntityCode + "_PayerGroupMaster";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            dt.Dispose();
        }
    }

    public void GetGroupCode(string entitycode, string entitytype)
    {
        string[] groupcode = new string[2];
        try
        {
            groupcode = GroupDAL.GetGroupCode(entitycode, entitytype);
            if (groupcode!=null)
            {
                HttpContext.Current.Session.Add("GroupCode", groupcode[0].ToString());
                HttpContext.Current.Session.Add("Location", groupcode[1].ToString());
            }
        }
        catch(Exception ex)
        {
            HttpContext.Current.Session["GroupCode"]="";
            HttpContext.Current.Session["Location"]=""; 
            throw ex;
        }

    }
    #endregion
}
