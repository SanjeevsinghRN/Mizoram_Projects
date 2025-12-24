using System;
using System.Collections.Generic;
using System.Web;

/// <summary>
/// Summary description for ForumBAL
using System.Data;
/// </summary>
public class ForumBAL
{
    ForumDAL ObjForumDAL = new ForumDAL();
	public ForumBAL()
	{
		//
		// TODO: Add constructor logic here
		//       
	}
    public DataTable FillForumSubject(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjForumDAL.FillForumSubject(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillMyThreads(string hospcode, string userid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjForumDAL.FillMyThreads(hospcode,userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillTpaThreads(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjForumDAL.FillTpaThreads(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void InsertForumDetails(string entityCode, string userId, string message, int subjectCode, string hospCode, string userRole, string ownerType)
    {
        try
        {
            ObjForumDAL.InsertForumDetails(entityCode, userId, message, subjectCode, hospCode, userRole, ownerType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjForumDAL != null)
            {
                ObjForumDAL = null;
            }
        }
    }

    public DataTable FillReplies(int threadId)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjForumDAL.FillReplies(threadId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillForumMis(string entityCode, int subjectCode,string hospCode, string threadId, string userId, string fromDate,string toDate)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjForumDAL.FillForumMis(entityCode, subjectCode, hospCode, threadId, userId, fromDate,toDate);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void InsertForumReply(string entityCode, string userId, string message, int threadId, string hospCode, string userRole, string ownerType)
    {
        try
        {
            ObjForumDAL.InsertForumReply(entityCode, userId, message, threadId, hospCode, userRole, ownerType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObjForumDAL != null)
            {
                ObjForumDAL = null;
            }
        }
    }
}