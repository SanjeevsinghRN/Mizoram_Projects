using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for CallCenterBal
/// </summary>
public class CallCenterBAL         
{
    CallCenterDAL objCallcenterDAL = new CallCenterDAL();
	public CallCenterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public void getAffEntities(string entitycode, string entitytype)
    {       
        try
        {
            objCallcenterDAL.getAffEntities(entitycode, entitytype);
        }
        catch (Exception ex)
        {
            throw (ex);
        }        
    }

    public string GetAutoGenerate_Cno()
    {
        string Complainno = "";
        try
        {
            Complainno = objCallcenterDAL.GetAutoGenerate_Cno();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return Complainno;
    }

    public string CallCenter_Insert(CallCenterInsertBO objcCenterBO)
    {
        string refid = string.Empty;
        try
        {
            refid = objCallcenterDAL.CallCenter_Insert(objcCenterBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return refid;
    }

    public void SaveCallCenterFiles(CallCenterInsertBO objcCenterBO, string refno, string hidfile)
    {
        try
        {
            objCallcenterDAL.SaveCallCenterFiles(objcCenterBO, refno, hidfile);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        //finally
        //{
        //    objCallcenterDAL = null;
        //}
    }

    //public void CallCenter_Update(string CompNo,string Status,string Action,string Comments,string Updatedby)
    //{
    //    try
    //    {
    //        objCallcenterDAL.CallCenter_Update(CompNo, Status, Action, Comments, Updatedby);
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //}

    public DataTable GetCallcenterInbox(Int16 noofdays, string refno, string comName, string mobileNo, string patName, string entitycode, string status, string EsclatedTo, string SourceComplaint, string complaintType, string userrole, string hospcode, string moneycollect, string FromDate, string ToDate,string searchCC)
    {
        DataTable dt = null;
        try
        {
            dt = objCallcenterDAL.GetCallcenterInbox(noofdays, refno, comName, mobileNo, patName, entitycode, status, EsclatedTo, SourceComplaint, complaintType, userrole, hospcode, moneycollect, FromDate, ToDate, searchCC);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetCallcenterHospitalInbox(string hospcode, string entitycode, string userrole, string FromDate, string ToDate)
    {
        DataTable dt = null;
        try
        {
            dt = objCallcenterDAL.GetCallcenterHospitalInbox( hospcode, entitycode, userrole, FromDate, ToDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataSet GetCallcenterDisplay(string CompNo, string hid)
    {
        DataSet ds = null;
        try
        {
            ds = objCallcenterDAL.GetCallcenterDisplay(CompNo, hid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        //finally
        //{
        //    objCallcenterDAL = null;
        //}
        return ds;
    }
    public DataTable SearchMISReport(string entitycode, string status, string escalateto, string hosptype, string hospzone, string patzone, string ownertype, string callregarding,string sourcecomplaint,string complaintType,string FromDate,string ToDate)
    {
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = objCallcenterDAL.SearchMISReport(entitycode, status, escalateto, hosptype, hospzone, patzone, ownertype, callregarding, sourcecomplaint, complaintType,FromDate, ToDate);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return globalDataTable;

    }


    public ListItem[] GetSourceComplaint(string complaintType)
    {
        ListItem[] SourceComplaint = null;
        if (complaintType.Equals("Enquiry"))
        {
            SourceComplaint = new ListItem[6];
            SourceComplaint[0] = new ListItem("Select Source Complaint", "");
            SourceComplaint[1] = new ListItem("Amma Call Centre", "Amma Call Centre");
            SourceComplaint[2] = new ListItem("CM Cell", "CM Cell");
            SourceComplaint[3] = new ListItem("RTI", "RTI");
            SourceComplaint[4] = new ListItem("Public", "Public");
            SourceComplaint[5] = new ListItem("Others", "Others");
        }
        else
        {
            SourceComplaint = new ListItem[7];
            SourceComplaint[0] = new ListItem("Select Source Complaint", "");
            SourceComplaint[1] = new ListItem("Amma Call Centre", "Amma Call Centre");
            SourceComplaint[2] = new ListItem("CM Cell", "CM Cell");
            SourceComplaint[3] = new ListItem("RTI", "RTI");
            SourceComplaint[4] = new ListItem("Public", "Public");
            SourceComplaint[5] = new ListItem("Others", "Others");
            SourceComplaint[6] = new ListItem("Pmjay", "Pmjay");
        }
        return SourceComplaint;
    }


}