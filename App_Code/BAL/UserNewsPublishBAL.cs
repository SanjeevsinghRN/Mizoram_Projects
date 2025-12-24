using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for UserNewsPublishBAL
/// </summary>
public class UserNewsPublishBAL
{
    #region PRIVATE FIELDS
    UserNewsPublishBO objUserNewsPublishBO = null;
    UserNewsPublishDAL objUserNewsPublishDAL = null;
    #endregion

    #region CONSTRUCTOR
    public UserNewsPublishBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
   
    public void SaveNews(UserNewsPublishBO objUserNewsPublishBO,string btnType)  
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        try
        {
            objUserNewsPublishDAL.SaveNews(objUserNewsPublishBO, btnType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
    }

    public DataTable FillNewsGrid(string entitycode)  
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishDAL.FillNewsGrid(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return dt;
    }

    public DataTable UpdateNews(string newsid) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishDAL.UpdateNews(newsid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return dt;
    }

    public DataTable GetStatus(string news_id)  
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishDAL.GetStatus(news_id);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return dt;
    }

    public void UpdateActiveStatus(string status, string news_id, string PUBLISHED_BY)  
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        try
        {
            objUserNewsPublishDAL.UpdateActiveStatus(status, news_id, PUBLISHED_BY);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
    }

    public DataTable GetTPARoles(string ENTITYTYPE) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishDAL.GetTPARoles(ENTITYTYPE);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return dt;
    }

    public DataTable GetHospitalRoles(string ENTITYTYPE) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishDAL.GetHospitalRoles(ENTITYTYPE);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return dt;
    }

    public void SaveUserRoles(string NewsId, string publishing_type, DataTable dtRole) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        try
        {
            objUserNewsPublishDAL.SaveUserRoles(NewsId, publishing_type, dtRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
    }

    public string GetPublishingTo(string newsid)  
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        string publishingto = "";
        try
        {
            publishingto = objUserNewsPublishDAL.GetPublishingTo(newsid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return publishingto;
    }

    public string GetAffiliationRoles(string news_id,string published_type) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        string tpaaff = "";
        try
        {
            tpaaff = objUserNewsPublishDAL.GetAffiliationRoles(news_id, published_type);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return tpaaff;
    }

    public string ShowNewsDetails(string newsid) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        string newsdetails = "";
        try
        {
            newsdetails = objUserNewsPublishDAL.ShowNewsDetails(newsid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return newsdetails;
    }

    public void SaveUserNewsAcknowledgement(string newsid, string entitytype, string userid, string AcknowledgeDate, bool isread) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        try
        {
            objUserNewsPublishDAL.SaveUserNewsAcknowledgement(newsid, entitytype, userid, AcknowledgeDate, isread);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
    }

    public DataTable GetNewsToDisplay(string role, string entity_type, string userid,string ENTITYCODE) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishDAL.GetNewsToDisplay(role, entity_type, userid, ENTITYCODE);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return dt;
    }

    public DataTable GetIndividualNewsToDisplay(string role, string entity_type, string userid, string ENTITYCODE,string newsid) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishDAL.GetIndividualNewsToDisplay(role, entity_type, userid, ENTITYCODE, newsid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return dt;
    }

    public DataTable GetPublishingToAndStartDate(string newsid) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishDAL.GetPublishingToAndStartDate(newsid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return dt;
    }

    public DataTable GetImportantNews(string entity_type, string userrole, string entitycode)  
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishDAL.GetImportantNews(entity_type, userrole, entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return dt;
    }

    public DataTable GetRegularNews(string entity_type, string userrole, string entitycode) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishDAL.GetRegularNews(entity_type, userrole, entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return dt;
    }

    public int GetNumberOfImportantNews(string entity_type, string role, string userid, string entitycode)
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        int importantnews = 0;
        try
        {
            importantnews = objUserNewsPublishDAL.GetNumberOfImportantNews(entity_type, role, userid, entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return importantnews;
    }

    public int GetNumberOfRegularNews(string entity_type, string role, string userid, string entitycode)
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        int numberofregularnews = 0;
        try
        {
            numberofregularnews = objUserNewsPublishDAL.GetNumberOfRegularNews(entity_type, role, userid, entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return numberofregularnews;
    }

    public bool IsNewsAcknowledged(string newsid, string userid) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        bool isread = false;
        try
        {
            isread = objUserNewsPublishDAL.IsNewsAcknowledged(newsid, userid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return isread;
    }

    public bool GetAcknowledgement(string news_id) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        bool isAcknowledgement = false;
        try
        {
            isAcknowledgement = objUserNewsPublishDAL.GetAcknowledgement(news_id);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return isAcknowledgement;
    }

    public bool IsNewsRead(string news_id, string userid) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        bool isnewsread = false;
        try
        {
            isnewsread = objUserNewsPublishDAL.IsNewsRead(news_id, userid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
        return isnewsread;
    }

    public void SaveREadNews(string newsid, string userid, string entitytype, bool isread) 
    {
        objUserNewsPublishDAL = new UserNewsPublishDAL();
        try
        {
            objUserNewsPublishDAL.SaveREadNews(newsid, userid, entitytype, isread);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserNewsPublishDAL = null;
        }
    }

    #endregion
}
