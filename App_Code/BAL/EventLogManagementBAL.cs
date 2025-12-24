using System;
using System.Data;
using System.Web;

public class EventLogManagementBAL
{
    #region PRIVATE FIELDS
    EventLogManagementDAL objDAL = new EventLogManagementDAL();
    EventLogManagementBO objBO = new EventLogManagementBO();
    #endregion

    #region PUBLIC METHODS
    public EventLogManagementBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public void InsertEventLogInfo(EventLogManagementBO objBO)
    {        
        try
        {
            objDAL = new EventLogManagementDAL();
            objDAL.InsertEventLogInfo(objBO);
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

    public DataTable GetEventLogInfo()
    {
       
        try
        {
            DataTable dt = new DataTable();
            objDAL = new EventLogManagementDAL();
            dt = objDAL.GetEventLogInfo();
            return dt;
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

    public string GetMAXEventTime()
    {
        string MaxEventTime = string.Empty;
        try
        {
            objDAL = new EventLogManagementDAL();
            MaxEventTime=objDAL.GetMAXEventTime();
            return MaxEventTime;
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

    public DataTable SearchEventLog(string Searchkey)
    {
        try
        {
            DataTable dt = new DataTable();
            objDAL = new EventLogManagementDAL();
            dt = objDAL.SearchEventLog(Searchkey);
            return dt;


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
    #endregion



}
