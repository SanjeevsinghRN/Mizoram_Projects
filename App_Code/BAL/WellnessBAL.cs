using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
/// <summary>
/// Summary description for WellnessBAL
/// </summary>
public class WellnessBAL
{
    WellnessDAL objWellnessDAL = new WellnessDAL();
	public WellnessBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public void GetAATAffZone()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objWellnessDAL.GetAATAffZone();
            string cachekey = "AATAffZone";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }
    public void getAffEntities(string entitycode, string entitytype)
    {
        try
        {
            objWellnessDAL.getAffEntities(entitycode, entitytype);            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        
    }

    public void GetAATAffVillage(string dist_code)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objWellnessDAL.GetAATAffVillage(dist_code);
            string cachekey = "AATAffVillage";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }
    public void GetAATAffTown(string dist_code)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objWellnessDAL.GetAATAffTown(dist_code);
            string cachekey = "AATAffTown";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }
    public void GetAATAffCity(string dist_code)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objWellnessDAL.GetAATAffCity(dist_code);
            string cachekey = "AATAffCity";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }
    public DataTable GetAATAffBlock(string dist_code)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objWellnessDAL.GetAATAffBlock(dist_code);            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
        return dt;
    }
    public DataTable GetPHCName(string dist_code, string block_code)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objWellnessDAL.GetPHCName(dist_code, block_code);            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
        return dt;
    }

    public DataTable GetHSCName(string dist_code, string block_code)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objWellnessDAL.GetHSCName(dist_code, block_code);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
        return dt;
    }

    public string Wellness_Insert(WellnessBO objWelnessBO, string refnoprefix)
    {
        string refid = string.Empty;
        try
        {
            refid = objWellnessDAL.Wellness_Insert(objWelnessBO, refnoprefix);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return refid;
    }

    public DataTable GetWellness_Checkup( string refno, string aadhaarNo, string rationcardno, string patientName, string mobileNo, string urnno, string district, string localitytype, string villagetowncity, string taluk, string pincode, string gender, string hmisipno, string tpacode, string hospcode)
    {
        DataTable dt = null;
        try
        {
            dt = objWellnessDAL.GetWellness_Checkup(refno, aadhaarNo, rationcardno, patientName, mobileNo, urnno, district, localitytype, villagetowncity, taluk, pincode, gender, hmisipno, tpacode, hospcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public string Wellness_ReportInsert(WellnessReportBO FitnessReportBO, string refnoprefix)
    {
        string refid = string.Empty;
        try
        {
            refid = objWellnessDAL.Wellness_ReportInsert(FitnessReportBO, refnoprefix);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return refid;
    }

    public DataSet GetWellnessrDisplay(string Refno, string ReportRefno, string usergroup)
    {
        DataSet ds = null;
        try
        {
            ds = objWellnessDAL.GetWellnessrDisplay(Refno, ReportRefno, usergroup);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
             
        }
        return ds;
    }

    public DataTable GetWellness_CheckupReport(Int16 noofdays, string refno, string aadhaarno, string patientname, string mobileno, string reportrefno,string hospcode,string tpacode)
    {
        DataTable dt = null;
        try
        {
            dt = objWellnessDAL.GetWellness_CheckupReport(noofdays, refno, aadhaarno, patientname, mobileno, reportrefno, hospcode,tpacode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable getUserGroupAAtHospDetails( string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = objWellnessDAL.getUserGroupAAtHospDetails(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
         
        return dt;
    }

    public DataTable GetReportInbox(string entitycode, string district, string hospcode, string status, string FromDate, string ToDate, string refno, string mobileNo, string patientName, string reportrefno)
    {
        DataTable dt = null; 
        try
        {
            dt = objWellnessDAL.GetReportInbox(entitycode, district, hospcode, status, FromDate, ToDate, refno, mobileNo, patientName, reportrefno);
        }
        catch (Exception ex)
        {
            throw ex;
        }       
        return dt;
    }

    public ListItem[] GetAllLocalityType()
    {
        ListItem[] Values = new ListItem[4];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("Village", "1");
        Values[2] = new ListItem("Town", "2");
        Values[3] = new ListItem("City", "3");
        return Values;
    }
     
    public ListItem[] GetAllCancerCervix()
    {
        ListItem[] Values = new ListItem[4];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("Positive", "1");
        Values[2] = new ListItem("Negative", "2");
        Values[3] = new ListItem("Not Done", "3");
        return Values;
    }

    public ListItem[] GetAllCancerBreast()
    {
        ListItem[] Values = new ListItem[4];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("Normal", "1");
        Values[2] = new ListItem("Abnormal", "2");
        Values[3] = new ListItem("Not Done", "3");
        return Values;
    }

    public ListItem[] GetAllCancerOral()
    {
        ListItem[] Values = new ListItem[4];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("Normal", "1");
        Values[2] = new ListItem("Abnormal", "2");
        Values[3] = new ListItem("Not Done", "3");
        return Values;
    }

    public ListItem[] GetAllBloodGroupingTyping()
    {
        ListItem[] Values = new ListItem[17];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("A+", "1");
        Values[2] = new ListItem("A-", "2");
        Values[3] = new ListItem("A1+", "3");
        Values[4] = new ListItem("A1-", "4");
        Values[5] = new ListItem("A2+", "5");
        Values[6] = new ListItem("A2-", "6");
        Values[7] = new ListItem("AB+", "7");
        Values[8] = new ListItem("AB-", "8");
        Values[9] = new ListItem("A1B+", "9");
        Values[10] = new ListItem("A1B-", "10");
        Values[11] = new ListItem("A2B+", "11");
        Values[12] = new ListItem("A2B-", "12");
        Values[13] = new ListItem("B+", "13");
        Values[14] = new ListItem("B-", "14");
        Values[15] = new ListItem("O+", "15");
        Values[16] = new ListItem("O-", "16");
        return Values;
    }

    public ListItem[] GetAllUrineAlbumin()
    {
        ListItem[] Values = new ListItem[7];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("NIL", "1");
        Values[2] = new ListItem("TRACE", "2");
        Values[3] = new ListItem("+", "3");
        Values[4] = new ListItem("++", "4");
        Values[5] = new ListItem("+++", "5");
        Values[6] = new ListItem("++++", "6");    
        return Values;
    }

    public ListItem[] GetAllUrineSugar()
    {
        ListItem[] Values = new ListItem[7];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("NIL", "1");
        Values[2] = new ListItem("TRACE", "2");
        Values[3] = new ListItem("+", "3");
        Values[4] = new ListItem("++", "4");
        Values[5] = new ListItem("+++", "5");
        Values[6] = new ListItem("++++", "6");
        return Values;
    }

    public ListItem[] GetAllEyeScreening()
    {
        ListItem[] Values = new ListItem[3];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("Positive", "1");
        Values[2] = new ListItem("Negative", "2"); 
        return Values;
    }

    public ListItem[] GetAllSkinScreening()
    {
        ListItem[] Values = new ListItem[4];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("Normal", "1");
        Values[2] = new ListItem("Suspected", "2");
        Values[3] = new ListItem("Abnormal", "3");
        return Values;
    }

    public ListItem[] GetAllUSG()
    {
        ListItem[] Values = new ListItem[4];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("Normal", "1");
        Values[2] = new ListItem("Suspected", "2");
        Values[3] = new ListItem("Abnormal", "3");
        return Values;
    }

    public ListItem[] GetAllECG()
    {
        ListItem[] Values = new ListItem[4];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("Normal", "1");
        Values[2] = new ListItem("Suspected", "2");
        Values[3] = new ListItem("Abnormal", "3");
        return Values;
    }

    public ListItem[] GetAllXRAY()
    {
        ListItem[] Values = new ListItem[4];
        Values[0] = new ListItem("--- Select ---", "0");
        Values[1] = new ListItem("Normal", "1");
        Values[2] = new ListItem("Suspected", "2");
        Values[3] = new ListItem("Abnormal", "3");
        return Values;
    }

    
}