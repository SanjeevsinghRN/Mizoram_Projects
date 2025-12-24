using System;
using System.Collections.Generic;
using System.Web;
using System.Configuration;
using System.Globalization;
using System.Data.SqlClient;
using System.Data;

/// <summary>
/// Summary description for GraphDAL
/// </summary>
public class GraphDAL
{
    SqlConnection conexpmis = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnEXPMIS2"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
	public GraphDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable FillPieChartPreauth()
    {
        DataTable dt = null;
        SqlDataAdapter sqlDa = null;
        try
        {
            dt = new DataTable();
            //sqlDa = new SqlDataAdapter("USP_TNDASHBOARD_STATUS_PREAUTH", conexpmis);
            //sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlDa = new SqlDataAdapter("select * from Tn_population", conexpmis);
            sqlDa.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (sqlDa != null) sqlDa.Dispose();
            if (conexpmis.State != ConnectionState.Closed)
            {
                conexpmis.Close();
            }
        }
        return dt;
    }
    public DataTable FillChart_CMCHISTNPopulation()
    {
        DataTable dt = null;
        SqlDataAdapter sqlDa = null;
        try
        {
            dt = new DataTable();
            sqlDa = new SqlDataAdapter("select * from Tn_population", conexpmis);
            //sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlDa.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (sqlDa != null) sqlDa.Dispose();
            if (conexpmis.State != ConnectionState.Closed)
            {
                conexpmis.Close();
            }
        }
        return dt;
    }
    public DataTable FillChart_ZonewiseHospital_Submitted()
    {
        DataTable dt = null;
        SqlDataAdapter sqlDa = null;
        try
        {
            dt = new DataTable();
            sqlDa = new SqlDataAdapter("IF OBJECT_ID('tempdb..#AFFZONE') IS NOT NULL  "
                     + "  DROP TABLE #AFFZONE    "
                    + " CREATE TABLE #AFFZONE(ID INT IDENTITY(1,1),ZONE VARCHAR(500),)    "
                    + " CREATE CLUSTERED INDEX IDX_TEMP_AFF_ZONE ON #AFFZONE(ZONE)    "
                    + " INSERT INTO #AFFZONE    "
                    + " SELECT val    "
                    + " FROM CMCHISTN.dbo.[GENERIC_SPLIT]((SELECT ZONENAME   "
                    + "            FROM CMCHISTN.dbo.AFF_ZONE   "
                    + "             WHERE PAYERCODE = 'T_18193'),'|')  "
                    + " select x.ZONE,  isnull(A.TotalCases,0) Govt_Total, isnull(B.TotalCases,0) Private_Total "
                    + "  from #AFFZONE X  "
                    + " left outer join (  "
                    + " select [Payer Zone], COUNT(*) TotalCases from EXPMIS.dbo.Tbl_T_18193_EXPMIS_PA p  "
                    + " inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT =p.HospCode COLLATE DATABASE_DEFAULT  "
                    + " WHERE [Ref No] like '8%' and h.OWNERTYPE='government'  "
                    + " group by [Payer Zone]  "
                    + "  )A on a.[Payer Zone] COLLATE DATABASE_DEFAULT =x.ZONE COLLATE DATABASE_DEFAULT  "
                    + " left outer join (  "
                    + " select [Payer Zone], COUNT(*) TotalCases from EXPMIS.dbo.Tbl_T_18193_EXPMIS_PA p  "
                    + " inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT =p.HospCode COLLATE DATABASE_DEFAULT   "
                    + " WHERE [Ref No] like '8%' and h.OWNERTYPE='private limited'  "
                    + " group by [Payer Zone]  "
                    + " ) B on B.[Payer Zone] COLLATE DATABASE_DEFAULT =x.ZONE COLLATE DATABASE_DEFAULT  "
                    + " group by x.ZONE,A.TotalCases,B.TotalCases  "
                    + " order by x.ZONE", conexpmis);
            //sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlDa.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (sqlDa != null) sqlDa.Dispose();
            if (conexpmis.State != ConnectionState.Closed)
            {
                conexpmis.Close();
            }
        }
        return dt;
    }
    public DataTable FillChart_ZonewiseHospital_Approved()
    {
        DataTable dt = null;
        SqlDataAdapter sqlDa = null;
        try
        {
            dt = new DataTable();
            sqlDa = new SqlDataAdapter("IF OBJECT_ID('tempdb..#AFFZONE') IS NOT NULL  "
                    + " DROP TABLE #AFFZONE   "
                    + " CREATE TABLE #AFFZONE(ID INT IDENTITY(1,1),ZONE VARCHAR(500),)  " 
                    + " CREATE CLUSTERED INDEX IDX_TEMP_AFF_ZONE ON #AFFZONE(ZONE)    "
                    + " INSERT INTO #AFFZONE    "
                    + " SELECT val    "
                    + " FROM CMCHISTN.dbo.[GENERIC_SPLIT]((SELECT ZONENAME   "
                    + "            FROM CMCHISTN.dbo.AFF_ZONE   "
                    + "             WHERE PAYERCODE = 'T_18193'),'|')    "
                    + " select x.ZONE,  isnull(A.TotalCases,0) Govt_Total, isnull(B.TotalCases,0) Private_Total  "
                    + "  from #AFFZONE X "
                    + " left outer join (  "
                    + " select [Payer Zone], COUNT(*) TotalCases from EXPMIS.dbo.Tbl_T_18193_EXPMIS_PA p "
                    + " inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT =p.HospCode COLLATE DATABASE_DEFAULT  "
                    + " WHERE [Ref No] like '8%' and h.OWNERTYPE='government' and Status in ('APPROVED', 'Enhanced') "
                    + " group by [Payer Zone] "
                    + "  )A on a.[Payer Zone] COLLATE DATABASE_DEFAULT =x.ZONE COLLATE DATABASE_DEFAULT "
                    + " left outer join ( "
                    + " select [Payer Zone], COUNT(*) TotalCases from EXPMIS.dbo.Tbl_T_18193_EXPMIS_PA p "
                    + " inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT =p.HospCode COLLATE DATABASE_DEFAULT  "
                    + " WHERE [Ref No] like '8%' and h.OWNERTYPE='private limited' and Status in ('APPROVED', 'Enhanced') "
                    + " group by [Payer Zone] "
                    + " ) B on B.[Payer Zone] COLLATE DATABASE_DEFAULT =x.ZONE COLLATE DATABASE_DEFAULT  "
                    + "  group by x.ZONE,A.TotalCases,B.TotalCases "
                    + " order by x.ZONE", conexpmis);
            //sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlDa.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (sqlDa != null) sqlDa.Dispose();
            if (conexpmis.State != ConnectionState.Closed)
            {
                conexpmis.Close();
            }
        }
        return dt;
    }
    public DataTable FillChart_ProcedureApproved(string Zonewise, string Gender, string agefrom, string ageto)
    {
        DataTable dt = null;
        SqlDataAdapter sqlDa = null;
        try
        {
            dt = new DataTable();
            string combineQuery = string.Empty;
            if (Zonewise.Equals("ALL"))
            {
                combineQuery = "declare @zone varchar(100)=null ";
            }
            else{
                 combineQuery = "declare @zone varchar(100)='" + Zonewise + "' ";
            }
            if (Gender.Equals("ALL"))
            {
                combineQuery = combineQuery +  "declare @gender varchar(100)=null ";
            }
            else
            {
                combineQuery = combineQuery + "declare @gender varchar(100)='" + Gender +"' ";
            }
            combineQuery = combineQuery + " declare @ageFrom integer =" + agefrom;
            combineQuery = combineQuery + " declare @ageTo integer =" + ageto;


          
            sqlDa = new SqlDataAdapter( combineQuery + " IF OBJECT_ID('tempdb..#AFFREC') IS NOT NULL " 
                    + " DROP TABLE #AFFREC   "
                    + " select * INTO #AFFREC   from  "
                    + " (SELECT p.*,CAST( LEFT([Patient Age], CHARINDEX(' ', [Patient Age]) -1) as integer) AS Age,  "
                    + " RIGHT([Patient Age], LEN([Patient Age]) - CHARINDEX(' ', [Patient Age])) AS Yr    "
                    + " FROM EXPMIS.dbo.Tbl_T_18193_EXPMIS_PA p  "
                    + " inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT =p.HospCode COLLATE DATABASE_DEFAULT  "
                    + " where [Ref No] like '8%' "
                    + " AND (@zone Is Null OR @zone = [Payer Zone])  "
                    + " AND (@gender Is Null OR @gender = Gender)   "
                    + " ) s "
                    + "  where (yr ='Years' and Age between @ageFrom and @ageTo) "
                    + " or (Yr<>'Years')   "
                    + " select top 25 x.[Package/Procedure Name] PackageName,  isnull(A.TotalCases,0) Govt_Total, isnull(B.TotalCases,0) Private_Total,  "
                    + " cast(isnull(A.TotalCases,0) as integer) +  CAST( isnull(B.TotalCases,0) as integer) TotalCases "
                    + "  from  #AFFREC  X "
                    + " left outer join (  "
                    + " select [Package/Procedure Name], COUNT(*) TotalCases from  #AFFREC  p "
                    + " inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT =p.HospCode COLLATE DATABASE_DEFAULT  "
                    + " WHERE [Ref No] like '8%' and h.OWNERTYPE='government' and len(isnull(p.[Package/Procedure Name],''))>0 "
                    + " and Status in ('APPROVED','Enhanced')  "
                    + " group by [Package/Procedure Name] "
                    + "  )A on a.[Package/Procedure Name] COLLATE DATABASE_DEFAULT =x.[Package/Procedure Name] COLLATE DATABASE_DEFAULT  "
                    + " left outer join ( "
                    + " select [Package/Procedure Name], COUNT(*) TotalCases from  #AFFREC  p "
                    + " inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT =p.HospCode COLLATE DATABASE_DEFAULT  "
                    + " WHERE [Ref No] like '8%' and h.OWNERTYPE='private limited' and len(isnull(p.[Package/Procedure Name],''))>0 "
                    + " and Status in ('APPROVED','Enhanced')  "
                    + " group by [Package/Procedure Name] "
                    + " ) B on B.[Package/Procedure Name]COLLATE DATABASE_DEFAULT =x.[Package/Procedure Name] COLLATE DATABASE_DEFAULT  "
                    + "  group by x.[Package/Procedure Name],A.TotalCases,B.TotalCases "
                    + " order by  cast(isnull(A.TotalCases,0) as integer) +  CAST( isnull(B.TotalCases,0) as integer) desc", conexpmis);
            //sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlDa.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (sqlDa != null) sqlDa.Dispose();
            if (conexpmis.State != ConnectionState.Closed)
            {
                conexpmis.Close();
            }
        }
        return dt;
    }

    public DataTable FillChart_PreauthStatuswise(string Zonewise, string Gender, string agefrom, string ageto)
    {
        DataTable dt = null;
        SqlDataAdapter sqlDa = null;
        try
        {
            dt = new DataTable();
            string combineQuery = string.Empty;
            if (Zonewise.Equals("ALL"))
            {
                combineQuery = "declare @zone varchar(100)=null ";
            }
            else
            {
                combineQuery = "declare @zone varchar(100)='" + Zonewise + "' ";
            }
            if (Gender.Equals("ALL"))
            {
                combineQuery = combineQuery + "declare @gender varchar(100)=null ";
            }
            else
            {
                combineQuery = combineQuery + "declare @gender varchar(100)='" + Gender + "' ";
            }
            combineQuery = combineQuery + " declare @ageFrom integer =" + agefrom;
            combineQuery = combineQuery + " declare @ageTo integer =" + ageto;



            sqlDa = new SqlDataAdapter(combineQuery + " IF OBJECT_ID('tempdb..#AFFREC') IS NOT NULL   "
                    + " DROP TABLE #AFFREC "
                    + " select * INTO #AFFREC   from "
                    + " (SELECT p.*,CAST( LEFT([Patient Age], CHARINDEX(' ', [Patient Age]) -1) as integer) AS Age,  "
                    + " RIGHT([Patient Age], LEN([Patient Age]) - CHARINDEX(' ', [Patient Age])) AS Yr    "
                    + " FROM EXPMIS.dbo.Tbl_T_18193_EXPMIS_PA p "
                    + " inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT =p.HospCode COLLATE DATABASE_DEFAULT  "
                    + " where [Ref No] like '8%' "
                    + " AND (@zone Is Null OR @zone = [Payer Zone])  "
                    + " AND (@gender Is Null OR @gender = Gender)   "
                    + " ) s "
                    + "  where (yr ='Years' and Age between @ageFrom and @ageTo) "
                    + " or (Yr<>'Years' and @ageFrom>0)    "
                    + " select x.Status,  isnull(A.TotalCases,0) Govt_Total, isnull(B.TotalCases,0) Private_Total, "
                    + " cast(isnull(A.TotalCases,0) as integer) +  CAST( isnull(B.TotalCases,0) as integer) TotalCases "
                    + " from  #AFFREC  X "
                    + " left outer join (  "
                    + " select Status, COUNT(*) TotalCases from  #AFFREC  p "
                    + " inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT =p.HospCode COLLATE DATABASE_DEFAULT  "
                    + " WHERE [Ref No] like '8%' and h.OWNERTYPE='government' "
                    + " group by Status "
                    + "  )A on a.Status COLLATE DATABASE_DEFAULT =x.Status COLLATE DATABASE_DEFAULT  "
                    + " left outer join ( "
                    + " select Status, COUNT(*) TotalCases from  #AFFREC  p "
                    + " inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT =p.HospCode COLLATE DATABASE_DEFAULT " 
                    + " WHERE [Ref No] like '8%' and h.OWNERTYPE='private limited' "
                    + " group by Status "
                    + " ) B on B.Status COLLATE DATABASE_DEFAULT =x.Status COLLATE DATABASE_DEFAULT  "
                    + "  group by x.Status,A.TotalCases,B.TotalCases "
                    + " order by  cast(isnull(A.TotalCases,0) as integer) +  CAST( isnull(B.TotalCases,0) as integer) desc", conexpmis);
            //sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlDa.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (sqlDa != null) sqlDa.Dispose();
            if (conexpmis.State != ConnectionState.Closed)
            {
                conexpmis.Close();
            }
        }
        return dt;
    }


    public DataTable FillChart_Hospitalwise_Approved(string Zone, string Ownertype, string Hospcode)
    {
        DataTable dt = null;
        SqlDataAdapter sqlDa = null;
        try
        {
            dt = new DataTable();
            string combineQuery = string.Empty;
            if (Zone.Equals("ALL"))
            {
                combineQuery = "declare @zone varchar(100)=null ";
            }
            else
            {
                combineQuery = "declare @zone varchar(100)='" + Zone + "' ";
            }
            if (Ownertype.Equals("ALL"))
            {
                combineQuery = combineQuery + "declare @OWNERTYPE varchar(150)=null ";
            }
            else
            {
                combineQuery = combineQuery + "declare @OWNERTYPE varchar(150)='" + Ownertype + "' ";
            }
            if (Hospcode.Equals("ALL"))
            {
                combineQuery = combineQuery + "declare @HOSPCODE varchar(15)=null ";
            }
            else
            {
                combineQuery = combineQuery + "declare @HOSPCODE varchar(15)='" + Hospcode + "' ";
            }

            
            sqlDa = new SqlDataAdapter(combineQuery + "select top 20 HOSPNAME, COUNT(*) TotalCases from EXPMIS.dbo.Tbl_T_18193_EXPMIS_PA p "
                    + "  inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT  "
                    + " =p.HospCode COLLATE DATABASE_DEFAULT "
                    + "  WHERE [Ref No] like '8%' "
                    + " AND (@zone Is Null OR @zone = [Payer Zone])  "
                    + " AND (@OWNERTYPE Is Null OR @OWNERTYPE = h.OWNERTYPE)   "
                    + " AND (@HOSPCODE Is Null OR @HOSPCODE = h.HOSPCODE)   " 
                    + "AND  Status in ('APPROVED', 'Enhanced') "
                    + " group by HOSPNAME order by TotalCases desc ", conexpmis);

            //sqlDa = new SqlDataAdapter(combineQuery + "IF OBJECT_ID('tempdb..#HOSPNAME') IS NOT NULL "
            //         + " DROP TABLE #HOSPNAME "  
            //         + " CREATE TABLE #HOSPNAME(ID INT IDENTITY(1,1),HOSPNAME VARCHAR(500),)  "
            //         + " CREATE CLUSTERED INDEX IDX_TEMP_AFF_ZONE ON #HOSPNAME(HOSPNAME)   "
            //         + " INSERT INTO #HOSPNAME   "
            //         + " SELECT top 10 HOSPNAME FROM CMCHISTN.dbo.MASTERHOSPITAL  where OWNERTYPE='private limited' "
            //         + " select x.HOSPNAME,  isnull(A.TotalCases,0) App_Count  from #HOSPNAME X "
            //         + " left outer join (  "
            //         + " select top 10  HOSPNAME, COUNT(*) TotalCases from EXPMIS.dbo.Tbl_T_18193_EXPMIS_PA p "
            //         + " inner join CMCHISTN.dbo.MASTERHOSPITAL h on h.HOSPCODE COLLATE DATABASE_DEFAULT  "
            //         + " =p.HospCode COLLATE DATABASE_DEFAULT "
            //         + " WHERE [Ref No] like '8%' "
            //         + " AND (@zone Is Null OR @zone = [Payer Zone])  "
            //         + " AND (@OWNERTYPE Is Null OR @OWNERTYPE = h.OWNERTYPE) and  "
            //         + " Status in ('APPROVED', 'Enhanced') "
            //         + " group by HOSPNAME "
            //         + "  )A on a.HOSPNAME COLLATE DATABASE_DEFAULT =x.HOSPNAME COLLATE DATABASE_DEFAULT    "   
            //         + "  group by x.HOSPNAME,A.TotalCases  "
            //         + " order by A.TotalCases desc", conexpmis);
            //sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlDa.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (sqlDa != null) sqlDa.Dispose();
            if (conexpmis.State != ConnectionState.Closed)
            {
                conexpmis.Close();
            }
        }
        return dt;
    }




    public DataTable FillChart_ZonewiseHospital_SubmittedApproved()
    {
        DataTable dt = null;
        SqlDataAdapter sqlDa = null;
        try
        {
            dt = new DataTable();
            sqlDa = new SqlDataAdapter("IF OBJECT_ID('tempdb..#AFFZONE') IS NOT NULL   "
                    + " DROP TABLE #AFFZONE    "
                    + " CREATE TABLE #AFFZONE(ID INT IDENTITY(1,1),ZONE VARCHAR(500),)   "
                    + " CREATE CLUSTERED INDEX IDX_TEMP_AFF_ZONE ON #AFFZONE(ZONE)  "
                    + " INSERT INTO #AFFZONE    "
                    + " SELECT val    "
                    + " FROM CMCHISTN.dbo.[GENERIC_SPLIT]((SELECT ZONENAME   "
                    + "            FROM CMCHISTN.dbo.AFF_ZONE   "
                    + "             WHERE PAYERCODE = 'T_18193'),'|')  "
                    + " select x.ZONE,  isnull(A.TotalSubmitted,0) TotalSubmitted, isnull(B.TotalApproved,0) TotalApproved  "
                    + "  from #AFFZONE X  "
                    + " left outer join (   "
                    + " select [Payer Zone], COUNT(*) TotalSubmitted   "
                    + " from EXPMIS.dbo.Tbl_T_18193_EXPMIS_PA WHERE [Ref No] like '8%'  "
                    + " group by [Payer Zone]  "
                    + " )A on a.[Payer Zone] COLLATE DATABASE_DEFAULT =x.ZONE COLLATE DATABASE_DEFAULT   "
                    + " left outer join ( "
                    + " select [Payer Zone], COUNT(*) TotalApproved "
                    + " from EXPMIS.dbo.Tbl_T_18193_EXPMIS_PA WHERE [Ref No] like '8%' "
                    + " and Status in ('APPROVED','Enhanced')  "
                    + " group by [Payer Zone] "
                    + " ) B on B.[Payer Zone] COLLATE DATABASE_DEFAULT =x.ZONE COLLATE DATABASE_DEFAULT  "
                    + "  group by x.ZONE,A.TotalSubmitted,B.TotalApproved "
                    + "  order by x.ZONE", conexpmis);
            //sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlDa.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (sqlDa != null) sqlDa.Dispose();
            if (conexpmis.State != ConnectionState.Closed)
            {
                conexpmis.Close();
            }
        }
        return dt;
    }

    public DataTable PieChartPopulation()
    {
        DataTable dt = null;
        SqlDataAdapter sqlDa = null;
        try
        {
            dt = new DataTable();
            sqlDa = new SqlDataAdapter("select * from Tn_population", conexpmis);
            //sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlDa.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (sqlDa != null) sqlDa.Dispose();
            if (conexpmis.State != ConnectionState.Closed)
            {
                conexpmis.Close();
            }
        }
        return dt;
    }


    public DataTable getAffEntities(string entitycode, string entitytype, string ownertype,string hospDistrict)
    {
        SqlCommand cmd = null;
        SqlDataAdapter oda = null;
        DataTable dt = null;
        string combineQuery = string.Empty;
        if(!(ownertype.Equals("ALL")))
        {
            combineQuery = "and OWNERTYPE ='" + ownertype + "' ";
        }
        if (!(hospDistrict.Equals("ALL")))
        {
            combineQuery = combineQuery + "and LOC ='" + hospDistrict + "' ";
        } 

        try
        {
            //string keyEntityCodeCahe = entitycode + "_GraphAFF";
            string selectQuery = "";

            switch (entitytype)
            {
                case "H":
                    selectQuery = " select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode=@ventitycode) " + combineQuery + " and hospname not like '%dc.' order by LOWER(tpaname) asc";
                    break;

                case "T":
                    selectQuery = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode=@ventitycode)  " + combineQuery + " and hospname not like '%dc.' order by LOWER(hospname) asc ";
                    break;
            }

            if (selectQuery.Length > 5)
            {
                cmd = new SqlCommand(selectQuery, conn1);
                cmd.Parameters.Add("ventitycode", entitycode);
                oda = new SqlDataAdapter(cmd);
                dt = new DataTable();
                oda.Fill(dt);
                //HttpRuntime.Cache.Insert(keyEntityCodeCahe, dt, null, DateTime.MaxValue, TimeSpan.FromHours(1));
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
            //if (dt != null) dt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }


    public DataTable FillChart_CallCentreComplaint(string status, string callRegarding, string sourceComplaint)
    {
        DataTable dt = null;
        SqlDataAdapter sqlDa = null;
        string combineQuery = string.Empty;
        if (status.Equals("ALL"))
        {
            combineQuery = "declare @COMPLAIN_STATUS varchar(100)=null ";
        }
        else
        {
            combineQuery = "declare @COMPLAIN_STATUS varchar(100)='" + status + "' ";
        }
        if (callRegarding.Equals("ALL"))
        {
            combineQuery = combineQuery + "declare @CALL_REGARDING varchar(150)=null ";
        }
        else
        {
            combineQuery = combineQuery + "declare @CALL_REGARDING varchar(150)='" + callRegarding + "' ";
        }
        if (sourceComplaint.Equals("ALL"))
        {
            combineQuery = combineQuery + "declare @SOURCECOMPLAINT varchar(150)=null ";
        }
        else
        {
            combineQuery = combineQuery + "declare @SOURCECOMPLAINT varchar(150)='" + sourceComplaint + "' ";
        }
        try
        {
            dt = new DataTable();
            sqlDa = new SqlDataAdapter(combineQuery + "select COMPLAINT_TYPE,COUNT(*) as TotalCnt from TBL_CALLCENTER_ENTRY where "
                                    + "  (@COMPLAIN_STATUS Is Null OR @COMPLAIN_STATUS = COMPLAIN_STATUS)  "
                                    + " AND (@CALL_REGARDING Is Null OR @CALL_REGARDING = CALL_REGARDING)   "
                                    + " AND (@SOURCECOMPLAINT Is Null OR @SOURCECOMPLAINT = SOURCECOMPLAINT)   "
                                    + " and  COMPLAINT_DATE <cast(convert(varchar(10), getdate(),121) as datetime ) "
                                    + " group by COMPLAINT_TYPE", conn1);
            //sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;
            sqlDa.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (sqlDa != null) sqlDa.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

}