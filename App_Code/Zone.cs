using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Collections.Generic;


/// <summary>
/// Summary description for Zone
/// </summary>
[System.Web.Script.Services.ScriptService]
public class Zone
{
    Aff_ZoneBO objZoneBo = new Aff_ZoneBO();
    ZoneBAL ObjZoneBal = new ZoneBAL();    
    DataTable globalDataTable = new DataTable();
    string[] zonename = null;
    public Zone ()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public  string[] GetZone(string prefixText, int count, string contextKey)   
    {
        objZoneBo.PayerCode = contextKey.ToString();
        globalDataTable = ObjZoneBal.Fillzonedetails(objZoneBo);
        DataTable ZoneDt = new DataTable();
        ZoneDt.Columns.Add("ZONENAME", typeof(string));
        DataRow grow = null;
        foreach (DataRow Grow in globalDataTable.Rows)
        {
            zonename = Grow[2].ToString().Split('|');
            Array.Sort((Array)zonename);
            for (int i = 0; i < zonename.Length; i++)
            {
                grow = ZoneDt.NewRow();               
                grow["ZONENAME"] = zonename[i].ToString();
                ZoneDt.Rows.Add(grow);
            }
        }       
        List<string> items = new List<string>(count); ;
        string na_msg = "Zone Not Available !!";
        try
        {
            if (ZoneDt.Rows.Count > 0)
            {
                int i = 0;
                DataTable newdt = new DataTable();
                newdt = ZoneDt.Clone();
                string strSearchkey = "ZONENAME like '%" + prefixText.Trim() + "%'";
                string strSort = "ZONENAME ASC";
                DataRow[] dr1 = ZoneDt.Select(strSearchkey, strSort);

                foreach (DataRow row in dr1)
                {
                    newdt.ImportRow(row);
                }
                if (newdt.Rows.Count > 0)
                {
                    foreach (DataRow dr in newdt.Rows)
                    {
                        //dr["Rate_GeneralWard"].ToString() + "|" + dr["Rate_SemiPvt"].ToString() + "|" + dr["Rate_Pvt"].ToString();
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["ZONENAME"].ToString(), dr["ZONENAME"].ToString() + "," + dr["ZONENAME"].ToString()));
                        i++;
                    }
                }
                else
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(na_msg, ""));
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(na_msg, ""));
            }

        }
        catch (Exception Ex)
        {
            Ex.ToString();
        }
        return items.ToArray();
    }
    
}

