// (c) Copyright Microsoft Corporation.
// This source is subject to the Microsoft Permissive License.
// See http://www.microsoft.com/resources/sharedsource/licensingbasics/sharedsourcelicenses.mspx.
// All other rights reserved.

using System;
using System.Web;
using System.Data;
using AjaxControlToolkit;
using System.Collections;
using System.Web.Services;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Web.Services.Protocols;
using System.Collections.Specialized;
using System.Text.RegularExpressions;

using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.Caching;



/// <summary>
/// Helper web service for CascadingDropDown sample
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService]
public class DataAccessService : WebService
{

    string ConnectionString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
   
    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public AjaxControlToolkit.CascadingDropDownNameValue[] GetGroupEntities()
    {
        

        DataTable groupDT = null;
        if (HttpRuntime.Cache["GroupNames"] == null)
        {
            groupDT = Helper.GetGroupNames();
            HttpRuntime.Cache.Insert("GroupNames", groupDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));

        }

        else
        {
            groupDT = (DataTable)HttpRuntime.Cache["GroupNames"];
        }

        List<CascadingDropDownNameValue> list1 = new List<CascadingDropDownNameValue>();
        foreach (DataRow rows in groupDT.Rows)
        {
            list1.Add(new CascadingDropDownNameValue((string)rows["groupname"], rows["groupname"].ToString()));
        }
        return list1.ToArray();
        

        

    }

    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public AjaxControlToolkit.CascadingDropDownNameValue[] GetLocations(string knownCategoryValues, string category)
    {
        ListItem[] list2 = Helper.GetMetroCity();
        List<CascadingDropDownNameValue> list1 = new List<CascadingDropDownNameValue>();
        foreach (ListItem lst in list2)
        {
            list1.Add(new CascadingDropDownNameValue((string)lst.Text, lst.Value.ToString()));
        }
        return list1.ToArray();

    }

   
    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public AjaxControlToolkit.CascadingDropDownNameValue[] GetHospitalsInGroup(string knownCategoryValues, string category)
    {

        string[] categoryValues = knownCategoryValues.Split(':', ';');
        string groupname = Convert.ToString(categoryValues[1]);
        string location = Convert.ToString(categoryValues[3]);
        location = location.ToLower();
        
        string SqlQuery="select a.hospname, b.hospcode from masterhospital a, group_affiliation b where a.hospcode=b.hospcode and b.groupname='"+groupname+"' and lower(a.loc)='"+location+"'";
        OracleConnection conn = new OracleConnection(ConnectionString);
        OracleCommand cmd = new OracleCommand(SqlQuery, conn);
        OracleDataAdapter sda = new OracleDataAdapter(cmd);
        DataSet ds = new DataSet();
        sda.Fill(ds);
        List<CascadingDropDownNameValue> list1 = new List<CascadingDropDownNameValue>();
        foreach (DataRow rows in ds.Tables[0].Rows)
        {
            list1.Add(new CascadingDropDownNameValue((string)rows["hospname"], rows["hospcode"].ToString()));
            //4-5
        }
        return list1.ToArray();

    }



    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public AjaxControlToolkit.CascadingDropDownNameValue[] GetAppointmentType(string knownCategoryValues, string category)
    {
        ListItem[] list2 = Helper.GetAppointmentType();
        List<CascadingDropDownNameValue> list1 = new List<CascadingDropDownNameValue>();
        foreach (ListItem lst in list2)
        {
            list1.Add(new CascadingDropDownNameValue((string)lst.Text, lst.Value.ToString()));
            //6-7
        }
        return list1.ToArray();

    }


    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public AjaxControlToolkit.CascadingDropDownNameValue[] GetSpeciality(string knownCategoryValues, string category)
    {
         
        ListItem[] MedicalSpeciality = Helper.GetMedicalSpeciality();
        
        List<CascadingDropDownNameValue> list1 = new List<CascadingDropDownNameValue>();
        foreach (ListItem lst in MedicalSpeciality)
        {
            list1.Add(new CascadingDropDownNameValue((string)lst.Text, lst.Value.ToString()));
            
            //6-7
        }
        return list1.ToArray();

    }

    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public AjaxControlToolkit.CascadingDropDownNameValue[] GetSubSpeciality(string knownCategoryValues, string category)
    {
        string[] categoryValues = knownCategoryValues.Split(':', ';');       
        string specialityid=Convert.ToString(categoryValues[9]);
        specialityid = specialityid.Trim();
             
        DataTable subSpDT = null;
        if (HttpRuntime.Cache["Sub_Speciality"] == null)
        {
            subSpDT = Helper.GetMedicalSubSpeciality();
            HttpRuntime.Cache.Insert("Sub_Speciality", subSpDT, null, DateTime.MaxValue, TimeSpan.FromDays(30));

        }

        else
        {
            subSpDT = (DataTable)HttpRuntime.Cache["Sub_Speciality"];
        }

        List<CascadingDropDownNameValue> list1 = new List<CascadingDropDownNameValue>();
        foreach (DataRow rs in subSpDT.Rows)
        {
            if ((rs["specialityid"].ToString().Trim() == specialityid) && (rs["sub_specialityid"].ToString().Trim() != "0"))
            {
                list1.Add(new CascadingDropDownNameValue((string)rs["sub_specialityname"], rs["sub_specialityid"].ToString()));
                // 10-11
            }
        }
        return list1.ToArray();

    }

    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public AjaxControlToolkit.CascadingDropDownNameValue[] GetConsultants(string knownCategoryValues, string category)
    {

        string SqlQuery = "";
        string sql = "";
        if (category != "newSchedule")
        {
            SqlQuery = "SELECT a.firstname||' '||a.secondname consultant, a.consultantid FROM MASTERCONSULTANT a,AFF_CONSULTANT_HOSP b WHERE  a.consultantid=b.consultantid and b.hospcode='"+category+"'";
        }
        else
        {
            string[] categoryValues = knownCategoryValues.Split(':', ';');
            string sub_specialityid = Convert.ToString(categoryValues[9]);
            sub_specialityid = sub_specialityid.Trim();
            int sp = Convert.ToInt32(sub_specialityid);
            string specialityid = Convert.ToString(categoryValues[11]);
            specialityid = specialityid.Trim();
            int sub_sp = Convert.ToInt32(specialityid);
            string hospCode = Convert.ToString(categoryValues[5]).Trim();                        
            SqlQuery = "SELECT a.firstname||' '||a.secondname consultant, a.consultantid FROM MASTERCONSULTANT a,AFF_CONSULTANT_HOSP b WHERE  a.specialityid=" + sp + " AND a.SUBSPECIALITYID=" + sub_sp + " AND a.CONSULTANTID=b.CONSULTANTID and b.HOSPCODE='" + hospCode + "'";

           // string speciality = knownCategoryValues;
           // string subspeciality = Convert.ToString(categoryValues[4]).Trim();
            //SqlQuery = "SELECT a.firstname||' '||a.secondname consultant, a.consultantid FROM MASTERCONSULTANT a,AFF_CONSULTANT_HOSP b WHERE  a.speciality='" + speciality + "' AND a.SUBSPECIALITY='" + subspeciality + "' AND a.CONSULTANTID=b.CONSULTANTID and b.HOSPCODE='" + hospCode + "'";

           
        }



        OracleConnection conn = new OracleConnection(ConnectionString);
        OracleCommand cmd = new OracleCommand(SqlQuery, conn);
        OracleDataAdapter sda = new OracleDataAdapter(cmd);
        DataSet ds = new DataSet();
        sda.Fill(ds);
      
        List<CascadingDropDownNameValue> list1 = new List<CascadingDropDownNameValue>();
        foreach (DataRow rows in ds.Tables[0].Rows)
        {
            list1.Add(new CascadingDropDownNameValue((string)rows["consultant"], rows["consultantid"].ToString()));
            //12-13
        }
        return list1.ToArray();


    }


    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public AjaxControlToolkit.CascadingDropDownNameValue[] GetHealthPackageName(string knownCategoryValues, string category)
    {

        string SqlQuery = "SELECT packagename FROM  HEALTH_CHECK_PACKAGE where hospcode='" + category + "'";
        OracleConnection conn = new OracleConnection(ConnectionString);
        OracleCommand cmd = new OracleCommand(SqlQuery, conn);
        OracleDataAdapter sda = new OracleDataAdapter(cmd);
        DataSet ds = new DataSet();
        sda.Fill(ds);
        List<CascadingDropDownNameValue> list1 = new List<CascadingDropDownNameValue>();
        foreach (DataRow rows in ds.Tables[0].Rows)
        {
            list1.Add(new CascadingDropDownNameValue((string)rows["packagename"], rows["packagename"].ToString()));
            //12-13
        }
        return list1.ToArray();


    }

    public AjaxControlToolkit.CascadingDropDownNameValue[] DefaultMethod(string knownCategoryValues, string category)
    {

        string SqlQuery = "SELECT packagename FROM  HEALTH_CHECK_PACKAGE where hospcode='dffsdfsdfs'";
        OracleConnection conn = new OracleConnection(ConnectionString);
        OracleCommand cmd = new OracleCommand(SqlQuery, conn);
        OracleDataAdapter sda = new OracleDataAdapter(cmd);
        DataSet ds = new DataSet();
        sda.Fill(ds);
        List<CascadingDropDownNameValue> list1 = new List<CascadingDropDownNameValue>();
        foreach (DataRow rows in ds.Tables[0].Rows)
        {
            list1.Add(new CascadingDropDownNameValue((string)rows["packagename"], rows["packagename"].ToString()));
            //12-13
        }
        return list1.ToArray();
          


    }
    
    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public AjaxControlToolkit.CascadingDropDownNameValue[] GetAssocSubSpeciality(string knownCategoryValues, string category)
    {
        StringDictionary knownCategoryValuesDictionary = AjaxControlToolkit.CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        string[] categoryValues = knownCategoryValues.Split(':', ';');
        int specialityid = Convert.ToInt32(categoryValues[1].Trim());
        
        string SqlQuery = "select sub_specialityid,sub_specialityname from MEDICAL_SUB_SPECIALITY where specialityid='" + specialityid + "' AND sub_specialityid<>0";
        OracleConnection conn = new OracleConnection(ConnectionString);
        OracleCommand cmd = new OracleCommand(SqlQuery, conn);
        OracleDataAdapter sda = new OracleDataAdapter(cmd);
        DataSet ds = new DataSet();
        sda.Fill(ds);
        List<CascadingDropDownNameValue> list1 = new List<CascadingDropDownNameValue>();
        
            foreach (DataRow rows in ds.Tables[0].Rows)
            {
                list1.Add(new CascadingDropDownNameValue((string)rows["sub_specialityname"], rows["sub_specialityid"].ToString()));
            }
        
        return list1.ToArray();


    }

    
}
