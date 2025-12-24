using System;
using System.Collections.Generic;
using System.Web;
using System.Data;

/// <summary>
/// Summary description for GraphBAl
/// </summary>
public class GraphBAL
{
    GraphDAL objGraphDAL = new GraphDAL();
	public GraphBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable FillPieChartPreauth()
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objGraphDAL.FillPieChartPreauth();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
    
    public DataTable FillChart_CMCHISTNPopulation()
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objGraphDAL.FillChart_CMCHISTNPopulation();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
    public DataTable FillChart_ZonewiseHospital_Submitted()
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objGraphDAL.FillChart_ZonewiseHospital_Submitted();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
    public DataTable FillChart_ZonewiseHospital_Approved()
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objGraphDAL.FillChart_ZonewiseHospital_Approved();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
    public DataTable FillChart_ZonewiseHospital_SubmittedApproved()
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objGraphDAL.FillChart_ZonewiseHospital_SubmittedApproved();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
    public DataTable FillChart_ProcedureApproved(string Zonewise, string Gender, string agefrom, string ageto)
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objGraphDAL.FillChart_ProcedureApproved(Zonewise, Gender, agefrom, ageto);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
    public DataTable FillChart_PreauthStatuswise(string Zonewise, string Gender, string agefrom, string ageto)
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objGraphDAL.FillChart_PreauthStatuswise(Zonewise, Gender, agefrom, ageto);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }

    public DataTable FillChart_Hospitalwise_Approved(string Zone, string Ownertype, string Hospcode)
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objGraphDAL.FillChart_Hospitalwise_Approved(Zone, Ownertype, Hospcode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
    public DataTable PieChartPopulation()
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objGraphDAL.PieChartPopulation();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }


    public DataTable getAffEntities(string entitycode, string entitytype, string ownertype, string hospDistrict)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objGraphDAL.getAffEntities(entitycode, entitytype, ownertype, hospDistrict);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dtTable;
    }

    public DataTable FillChart_CallCentreComplaint(string status, string callRegarding, string sourceComplaint)
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objGraphDAL.FillChart_CallCentreComplaint(status, callRegarding, sourceComplaint);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
}