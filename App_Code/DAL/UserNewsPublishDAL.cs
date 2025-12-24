using System;
using System.Data;
using System.Web;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for UserNewsPublishDAL
/// </summary>
public class UserNewsPublishDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public UserNewsPublishDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    public void SaveNews(UserNewsPublishBO objUserNewsPublishBO,string btnType)  
    {
        OleDbCommand cmd = null;
        string Query = "";
        try
        {
            if (btnType == "Submit")
            {
                Query = "INSERT INTO USER_NEWS_PUBLICATION(ENTITYCODE ,NEWS_TYPE ,IS_ACKNOWLEDGE ,STARTDATE ,NEWS_DURATION ,ENTITY_TYPE ,NEWS_HEADING ,NEWS_DETAILS ,PUBLISHEDDATE ,PUBLISHED_BY ,ISACTIVE,PUBLISHEDTO,ENDDATE ) values (?,?,?,?,?,?,?,?,?,?,?,?,?)";
            }
            else if (btnType == "Update")
            {
                Query = "UPDATE USER_NEWS_PUBLICATION SET ENTITYCODE =?,NEWS_TYPE=? ,IS_ACKNOWLEDGE=? ,STARTDATE=? ,NEWS_DURATION =?,ENTITY_TYPE=? ,NEWS_HEADING=? ,NEWS_DETAILS=? ,PUBLISHEDDATE=? ,PUBLISHED_BY =?,ISACTIVE=?,PUBLISHEDTO=?,ENDDATE=? WHERE NEWS_ID=?";
            }
            cmd = new OleDbCommand(Query, conn);
         
            cmd.Parameters.AddWithValue("@ENTITYCODE", objUserNewsPublishBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@NEWS_TYPE", objUserNewsPublishBO.NEWS_TYPE);
            cmd.Parameters.AddWithValue("@IS_ACKNOWLEDGE", objUserNewsPublishBO.IS_ACKNOWLEDGE);
            cmd.Parameters.AddWithValue("@STARTDATE", objUserNewsPublishBO.START_DATE);
            cmd.Parameters.AddWithValue("@NEWS_DURATION", objUserNewsPublishBO.NEWS_DURATION);
            cmd.Parameters.AddWithValue("@ENTITY_TYPE", objUserNewsPublishBO.ENTITY_TYPE);
            cmd.Parameters.AddWithValue("@NEWS_HEADING", objUserNewsPublishBO.NEWS_HEADING);
            cmd.Parameters.AddWithValue("@NEWS_DETAILS", objUserNewsPublishBO.NEWS_DETAILS);
            cmd.Parameters.AddWithValue("@PUBLISHEDDATE", objUserNewsPublishBO.PUBLISH_DATE);
            cmd.Parameters.AddWithValue("@PUBLISHED_BY", objUserNewsPublishBO.PUBLISHED_BY);
            cmd.Parameters.AddWithValue("@ISACTIVE", objUserNewsPublishBO.IS_ACTIVE);
            cmd.Parameters.AddWithValue("@PUBLISHEDTO", objUserNewsPublishBO.PUBLISHEDTO);
            cmd.Parameters.AddWithValue("@ENDDATE", objUserNewsPublishBO.ENDDATE);
            if (btnType == "Update")
            {
               cmd.Parameters.AddWithValue("@NEWS_ID", objUserNewsPublishBO.NEWS_ID);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable FillNewsGrid(string entitycode)  
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string Query = "select NEWS_ID, PUBLISHED_BY,News_Type,News_Heading,PUBLISHEDTO,(CONVERT(varchar,PUBLISHEDDATE,103)+' '+ RIGHT(convert(varchar, PUBLISHEDDATE,100),7)) Created_Date,PUBLISHEDDATE PUBLISHEDDATE1,(CONVERT(varchar,STARTDATE,103))Start_Date,STARTDATE STARTDATE1,(CONVERT(varchar,ENDDATE,103))End_Date ,ENDDATE ENDDATE1,ISACTIVE from USER_NEWS_PUBLICATION where ENTITYCODE=? ORDER BY STARTDATE DESC";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable UpdateNews(string newsid)  
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string Query = "select NEWS_ID,ENTITYCODE,NEWS_TYPE,IS_ACKNOWLEDGE,CONVERT(varchar,STARTDATE,103)STARTDATE,NEWS_DURATION,ENTITY_TYPE,NEWS_HEADING,NEWS_DETAILS,CONVERT(varchar,PUBLISHEDDATE,103)PUBLISHEDDATE,PUBLISHED_BY,PUBLISHEDTO,ISACTIVE from  USER_NEWS_PUBLICATION where NEWS_ID=?  ";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@NEWS_ID",newsid);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetStatus(string news_id)  
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string Query = "select NEWS_ID,ISACTIVE,PUBLISHED_BY from  USER_NEWS_PUBLICATION where news_id=? ";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@NEWS_ID",news_id);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdateActiveStatus(string status, string news_id, string PUBLISHED_BY)  
    {
        OleDbCommand cmd = null;
        string Query = "";
        try
        {
            Query = "UPDATE USER_NEWS_PUBLICATION SET ISACTIVE=? WHERE NEWS_ID=? and PUBLISHED_BY =? ";
            cmd = new OleDbCommand(Query, conn);

            cmd.Parameters.AddWithValue("@ISACTIVE", status);
            cmd.Parameters.AddWithValue("@NEWS_ID", news_id);
            cmd.Parameters.AddWithValue("@PUBLISHED_BY", PUBLISHED_BY);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    } 

    public DataTable GetTPARoles(string ENTITYTYPE) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        try
        {
            string Query = "select role from ENTITY_URL where ENTITYTYPE = ? AND ROLE NOT LIKE '%Power%'";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@ENTITY_TYPE", ENTITYTYPE);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetHospitalRoles(string ENTITYTYPE) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string Query = "select role from ENTITY_URL where ENTITYTYPE = ? AND ROLE NOT LIKE '%Power%'";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@ENTITY_TYPE", ENTITYTYPE);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void SaveUserRoles(string NewsId, string publishing_type, DataTable dtRole) 
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("News_Role_Publication", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@ROLE_DEATAILS", SqlDbType.Structured);
            param.Value = dtRole;
            cmd.Parameters.AddWithValue("@NEWS_ID", NewsId);
            cmd.Parameters.AddWithValue("@PUBLISHED_TYPE", publishing_type);
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public string GetPublishingTo(string newsid)  
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        string publishingto = "";
        try
        {
            string Query = "select PUBLISHEDTO from USER_NEWS_PUBLICATION where NEWS_ID=?";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@NEWS_ID", newsid);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
            if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString()!="")
            {
                publishingto = dt.Rows[0]["PUBLISHEDTO"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return publishingto;
    } 

    public string GetAffiliationRoles(string news_id, string published_type) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter oda1 = null;
        DataTable dt1 = null;
        string mergerole = "";
        string role = "";
        try
        {
            string Query = "select roles from ROLE_NEWS_PUBLICATION where NEWS_ID=?  and PUBLISHED_TYPE =? ";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@NEWS_ID", news_id);
            cmd.Parameters.AddWithValue("@PUBLISHED_TYPE", published_type);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    role = dt.Rows[i]["roles"].ToString();
                    mergerole +=  role + "|";
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (oda1 != null) oda1.Dispose();
            if (dt != null) dt.Dispose();
            if (dt1 != null) dt1.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return mergerole.Trim('|');
    }

    public string ShowNewsDetails(string newsid) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        string newsdetails = "";
        try
        {
            string Query = " select NEWS_DETAILS from USER_NEWS_PUBLICATION where NEWS_ID=?";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@NEWS_ID", newsid);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                newsdetails = dt.Rows[0]["NEWS_DETAILS"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return newsdetails;
    } 

    public void SaveUserNewsAcknowledgement(string newsid, string entitytype, string userid, string AcknowledgeDate,bool isread)  
    {
        OleDbCommand cmd = null;
        string Query = "";
        try
        {
            Query = "insert into NEWS_ACKNOWLEDGEMENT(NEWS_ID,USER_ID,ACKNOWLEDGE_DATE,ENTITY_TYPE,ISREAD)values (?,?,?,?,?)";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@NEWS_ID", newsid);
            cmd.Parameters.AddWithValue("@USERID", userid);
            cmd.Parameters.AddWithValue("@ACKNOWLEDGEMENT_DATE", AcknowledgeDate);
            cmd.Parameters.AddWithValue("@ENTITY_TYPE", entitytype);
            cmd.Parameters.AddWithValue("@ISREAD", isread);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    } 

    public DataTable GetNewsToDisplay(string role, string entity_type, string userid, string ENTITYCODE) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        DataTable dt1 = new DataTable();
        string Query = "";
        try
        {
            if (entity_type.Equals("TPA"))
            {
                Query = @"select distinct p.NEWS_ID,t.TPANAME,p.NEWS_TYPE, NEWS_HEADING,CONVERT(varchar,STARTDATE,103)STARTDATE,STARTDATE STARTDATE1,
                            CONVERT(varchar,ENDDATE,103)ENDDATE,ENDDATE ENDDATE1,IS_ACKNOWLEDGE,r.ROLES ,r.PUBLISHED_TYPE
                            from USER_NEWS_PUBLICATION p left outer join MASTERTPA t on p.ENTITYCODE=t.TPACODE 
                            left outer join ROLE_NEWS_PUBLICATION r on p.NEWS_ID=r.NEWS_ID 
                            where  ISACTIVE ='1' and r.ROLES=? and r.PUBLISHED_TYPE=? and p.ENTITYCODE=? order by STARTDATE1 desc";
            }
            else if (entity_type.Equals("HOSPITAL"))
            {
                Query = @"select distinct p.NEWS_ID,t.TPANAME,p.NEWS_TYPE, NEWS_HEADING,CONVERT(varchar,STARTDATE,103)STARTDATE,STARTDATE STARTDATE1,
                CONVERT(varchar,ENDDATE,103)ENDDATE,ENDDATE ENDDATE1,IS_ACKNOWLEDGE,r.ROLES ,r.PUBLISHED_TYPE
                from USER_NEWS_PUBLICATION p left outer join MASTERTPA t on p.ENTITYCODE=t.TPACODE 
                left outer join ROLE_NEWS_PUBLICATION r on p.NEWS_ID=r.NEWS_ID 
                where  ISACTIVE ='1' and r.ROLES=? and r.PUBLISHED_TYPE=? and 
                p.ENTITYCODE in(select tpacode from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?)) order by STARTDATE1 desc";
            }
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@ROLES", role);
            cmd.Parameters.AddWithValue("@PUBLISHED_TYPE", entity_type);
            cmd.Parameters.AddWithValue("@ENTITYCODE", ENTITYCODE);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetIndividualNewsToDisplay(string role, string entity_type, string userid, string ENTITYCODE, string newsid) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        DataTable dt1 = new DataTable();
        string Query = "";
        try
        {
            if (entity_type.Equals("TPA"))
            {
                Query = @"select distinct p.NEWS_ID,t.TPANAME,p.NEWS_TYPE, NEWS_HEADING,CONVERT(varchar,STARTDATE,103)STARTDATE,STARTDATE STARTDATE1,
                        CONVERT(varchar,ENDDATE,103)ENDDATE,ENDDATE ENDDATE1,IS_ACKNOWLEDGE,r.ROLES ,r.PUBLISHED_TYPE
                        from USER_NEWS_PUBLICATION p left outer join MASTERTPA t on p.ENTITYCODE=t.TPACODE 
                        left outer join ROLE_NEWS_PUBLICATION r on p.NEWS_ID=r.NEWS_ID 
                        where  ISACTIVE ='1' and ROLES=? and PUBLISHED_TYPE=? and p.NEWS_ID=? and ENTITYCODE=? order by STARTDATE1 desc";
            }
            else if (entity_type.Equals("HOSPITAL"))
            {
                Query = @"select distinct p.NEWS_ID,t.TPANAME,p.NEWS_TYPE, NEWS_HEADING,CONVERT(varchar,STARTDATE,103)STARTDATE,STARTDATE STARTDATE1,
                CONVERT(varchar,ENDDATE,103)ENDDATE,ENDDATE ENDDATE1,IS_ACKNOWLEDGE,r.ROLES ,r.PUBLISHED_TYPE
                from USER_NEWS_PUBLICATION p left outer join MASTERTPA t on p.ENTITYCODE=t.TPACODE 
                left outer join ROLE_NEWS_PUBLICATION r on p.NEWS_ID=r.NEWS_ID 
                where  ISACTIVE ='1' and r.ROLES=? and r.PUBLISHED_TYPE=? and p.NEWS_ID=? and
                p.ENTITYCODE in(select tpacode from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?)) order by STARTDATE1 desc";
            }
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@ROLES", role);
            cmd.Parameters.AddWithValue("@PUBLISHED_TYPE", entity_type);
            cmd.Parameters.AddWithValue("@NEWS_ID", newsid);
            cmd.Parameters.AddWithValue("@ENTITYCODE", ENTITYCODE);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetPublishingToAndStartDate(string newsid) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        try
        {
            string Query = "select PUBLISHEDTO,CONVERT(varchar,STARTDATE,103)STARTDATE from USER_NEWS_PUBLICATION where NEWS_ID=?";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@NEWS_ID", newsid);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetImportantNews(string entity_type, string userrole, string entitycode) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        string Query = "";
        try
        {
            if (entity_type.Equals("TPA"))
            {
                Query = @"select u.NEWS_ID,u.NEWS_HEADING from USER_NEWS_PUBLICATION u inner join ROLE_NEWS_PUBLICATION r on 
                        r.NEWS_ID = u.NEWS_ID where u.NEWS_TYPE='Important' and u.ISACTIVE='1'and u.PUBLISHEDTO in('Hospital|TPA',?)  and 
                        r.ROLES=? and r.PUBLISHED_TYPE=? and u.ENTITYCODE=?";
            }
            if (entity_type.Equals("HOSPITAL"))
            {
                Query = @"select u.NEWS_ID,u.NEWS_HEADING from USER_NEWS_PUBLICATION u inner join ROLE_NEWS_PUBLICATION r on 
                        r.NEWS_ID = u.NEWS_ID where u.NEWS_TYPE='Important' and u.ISACTIVE='1'and u.PUBLISHEDTO in('Hospital|TPA',?)  and 
                        r.ROLES=? and r.PUBLISHED_TYPE=? and u.ENTITYCODE in (select tpacode from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?))";
            }
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@PUBLISHEDTO", entity_type);
            cmd.Parameters.AddWithValue("@ROLES", userrole);
            cmd.Parameters.AddWithValue("@PUBLISHED_TYPE", entity_type);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetRegularNews(string entity_type, string userrole, string entitycode) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        string Query = "";
        try
        {
            if (entity_type.Equals("TPA"))
            {
                Query = @"select u.NEWS_ID,u.NEWS_HEADING from USER_NEWS_PUBLICATION u inner join ROLE_NEWS_PUBLICATION r on 
                        r.NEWS_ID = u.NEWS_ID where u.NEWS_TYPE='Regular' and u.ISACTIVE='1'and u.PUBLISHEDTO in('Hospital|TPA',?)  and 
                        r.ROLES=? and r.PUBLISHED_TYPE=? and u.ENTITYCODE=?";
            }
            else if (entity_type.Equals("HOSPITAL"))
            {
                Query = @"select u.NEWS_ID,u.NEWS_HEADING from USER_NEWS_PUBLICATION u inner join ROLE_NEWS_PUBLICATION r on 
                        r.NEWS_ID = u.NEWS_ID where u.NEWS_TYPE='Regular' and u.ISACTIVE='1'and u.PUBLISHEDTO in('Hospital|TPA',?)  and 
                        r.ROLES=? and r.PUBLISHED_TYPE=? and u.ENTITYCODE in (select tpacode from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?))";
            }

//            string Query = @"select u.NEWS_ID,u.NEWS_HEADING from USER_NEWS_PUBLICATION u inner join ROLE_NEWS_PUBLICATION r on 
//r.NEWS_ID = u.NEWS_ID where u.NEWS_TYPE='Regular' and u.ISACTIVE='1'and u.PUBLISHEDTO in('Hospital|TPA',?)  and 
//r.ROLES=? and r.PUBLISHED_TYPE=? and u.ENTITYCODE=?";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@PUBLISHEDTO", entity_type);
            cmd.Parameters.AddWithValue("@ROLES", userrole);
            cmd.Parameters.AddWithValue("@PUBLISHED_TYPE", entity_type);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            //if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public int GetNumberOfImportantNews(string entity_type, string role, string userid, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        int importantnews = 0;
        string Query = "";
        try
        {
            if (entity_type.Equals("TPA"))
            {
                Query = @"select  (select COUNT(u.NEWS_ID) from USER_NEWS_PUBLICATION u inner join ROLE_NEWS_PUBLICATION r on r.NEWS_ID=u.NEWS_ID where
 u.NEWS_TYPE='important' and u.ISACTIVE='1'and  u.PUBLISHEDTO in('Hospital|TPA',?)  and r.ROLES=? and r.PUBLISHED_TYPE=? and u.ENTITYCODE=? ) -
(select  count(p.NEWS_ID) from USER_NEWS_PUBLICATION p left outer join MASTERTPA t on p.ENTITYCODE=t.TPACODE 
left outer join ROLE_NEWS_PUBLICATION r on p.NEWS_ID=r.NEWS_ID left outer join NEWS_ACKNOWLEDGEMENT n on p.NEWS_ID=n.NEWS_ID
where  ISACTIVE ='1' and ROLES=? and PUBLISHED_TYPE=? and p.NEWS_TYPE='important' and n.USER_ID=? and p.ENTITYCODE=?) ";
            }
            else if (entity_type.Equals("HOSPITAL"))
            {
                Query = @"select  (select COUNT(u.NEWS_ID) from USER_NEWS_PUBLICATION u inner join ROLE_NEWS_PUBLICATION r on r.NEWS_ID=u.NEWS_ID where
 u.NEWS_TYPE='important' and u.ISACTIVE='1'and  u.PUBLISHEDTO in('Hospital|TPA',?)  and r.ROLES=? and r.PUBLISHED_TYPE=? and u.ENTITYCODE in
(select tpacode from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?))) -
(select  count(p.NEWS_ID)from USER_NEWS_PUBLICATION p left outer join MASTERTPA t on p.ENTITYCODE=t.TPACODE 
left outer join ROLE_NEWS_PUBLICATION r on p.NEWS_ID=r.NEWS_ID left outer join NEWS_ACKNOWLEDGEMENT n on p.NEWS_ID=n.NEWS_ID
where  ISACTIVE ='1' and ROLES=? and PUBLISHED_TYPE=? and p.NEWS_TYPE='important' and n.USER_ID=? and p.ENTITYCODE in
(select tpacode from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?)))";
            }
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@PUBLISHEDTO", entity_type);
            cmd.Parameters.AddWithValue("@ROLES", role);
            cmd.Parameters.AddWithValue("@PUBLISHED_TYPE", entity_type);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@ROLES", role);
            cmd.Parameters.AddWithValue("@PUBLISHED_TYPE", entity_type);
            cmd.Parameters.AddWithValue("@USER_ID", userid);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                importantnews = Convert.ToInt32(dt.Rows[0][0]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return importantnews;
    }

    public int GetNumberOfRegularNews(string entity_type, string role, string userid, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        int numberofregularnews = 0;
        string Query = "";
        try
        {
            if (entity_type.Equals("TPA"))
            {
                Query = @"select  (select COUNT(u.NEWS_ID) from USER_NEWS_PUBLICATION u inner join ROLE_NEWS_PUBLICATION r on r.NEWS_ID=u.NEWS_ID where
 u.NEWS_TYPE='regular' and u.ISACTIVE='1'and  u.PUBLISHEDTO in('Hospital|TPA',?)  and r.ROLES=? and r.PUBLISHED_TYPE=? and u.ENTITYCODE=?) -
(select  count(p.NEWS_ID) from USER_NEWS_PUBLICATION p left outer join MASTERTPA t on p.ENTITYCODE=t.TPACODE 
left outer join ROLE_NEWS_PUBLICATION r on p.NEWS_ID=r.NEWS_ID left outer join NEWS_ACKNOWLEDGEMENT n on p.NEWS_ID=n.NEWS_ID
where  ISACTIVE ='1' and ROLES=? and PUBLISHED_TYPE=? and p.NEWS_TYPE='regular' and n.USER_ID=? and p.ENTITYCODE=?) ";
            }
            else if (entity_type.Equals("HOSPITAL"))
            {
                Query = @"select  (select COUNT(u.NEWS_ID) from USER_NEWS_PUBLICATION u inner join ROLE_NEWS_PUBLICATION r on r.NEWS_ID=u.NEWS_ID where
 u.NEWS_TYPE='regular' and u.ISACTIVE='1'and  u.PUBLISHEDTO in('Hospital|TPA',?)  and r.ROLES=? and r.PUBLISHED_TYPE=? and u.ENTITYCODE in
(select tpacode from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?))) -
(select  count(p.NEWS_ID)from USER_NEWS_PUBLICATION p left outer join MASTERTPA t on p.ENTITYCODE=t.TPACODE 
left outer join ROLE_NEWS_PUBLICATION r on p.NEWS_ID=r.NEWS_ID left outer join NEWS_ACKNOWLEDGEMENT n on p.NEWS_ID=n.NEWS_ID
where  ISACTIVE ='1' and ROLES=? and PUBLISHED_TYPE=? and p.NEWS_TYPE='regular' and n.USER_ID=? and p.ENTITYCODE in
(select tpacode from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?)))";
            }
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@PUBLISHEDTO", entity_type);
            cmd.Parameters.AddWithValue("@ROLES", role);
            cmd.Parameters.AddWithValue("@PUBLISHED_TYPE", entity_type);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@ROLES", role);
            cmd.Parameters.AddWithValue("@PUBLISHED_TYPE", entity_type);
            cmd.Parameters.AddWithValue("@USER_ID", userid);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                numberofregularnews = Convert.ToInt32(dt.Rows[0][0]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return numberofregularnews;
    }

    public bool IsNewsAcknowledged(string newsid, string userid) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        bool isread = false;
        try
        {
            string Query = "select ISREAD from NEWS_ACKNOWLEDGEMENT where NEWS_ID=? AND USER_ID=?";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@NEWS_ID", newsid);
            cmd.Parameters.AddWithValue("@USER_ID", userid);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                isread = Convert.ToBoolean(dt.Rows[0]["ISREAD"]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return isread;
    }

    public bool GetAcknowledgement(string news_id) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        bool isacknowledge = false;
        try
        {
            string Query = "select IS_ACKNOWLEDGE from USER_NEWS_PUBLICATION where NEWS_ID=?";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@NEWS_ID", news_id);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                isacknowledge = Convert.ToBoolean(dt.Rows[0]["IS_ACKNOWLEDGE"]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return isacknowledge;
    }

    public bool IsNewsRead(string news_id, string userid) 
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        bool isnewsread = false;
        try
        {
            string Query = "select ISREAD from NEWS_ACKNOWLEDGEMENT where NEWS_ID=? and USER_ID = ?";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@NEWS_ID", news_id);
            cmd.Parameters.AddWithValue("@USER_ID", userid);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                isnewsread = Convert.ToBoolean(dt.Rows[0]["ISREAD"]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return isnewsread;
    }

    public void SaveREadNews(string newsid, string userid,string entitytype, bool isread) 
    {
        OleDbCommand cmd = null;
        string Query = "";
        try
        {
            Query = "insert into NEWS_ACKNOWLEDGEMENT(NEWS_ID,USER_ID,ENTITY_TYPE,ISREAD)values (?,?,?,?)";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@NEWS_ID", newsid);
            cmd.Parameters.AddWithValue("@USERID", userid);
            cmd.Parameters.AddWithValue("@ENTITY_TYPE", entitytype);
            cmd.Parameters.AddWithValue("@ISREAD", isread);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    #endregion
}
