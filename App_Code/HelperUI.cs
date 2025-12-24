using System;
using System.Data;
using System.Globalization;
using System.Data.OleDb;
using System.Web.UI.WebControls;
/// <summary>
/// Summary description for HelperUI
/// </summary>
public class HelperUI
{
	public HelperUI()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public DataTable GetValidatedExcelTemplate(string excelFileLocation)
    {
        OleDbDataAdapter dataAdapter = null;
        DataTable ExcelTemplateDt = null;
        DataTable odt = null;
        OleDbDataAdapter odataadapter = null;
        OleDbCommand cmd = null;

        try
        {
            odataadapter = new OleDbDataAdapter(cmd);
            //string connectionString1 = "Provider = Microsoft.Jet.OLEDB.4.0;Data Source =" + excelFileLocation + ";Extended Properties =Excel 8.0";
            string connectionString1 = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source =" + excelFileLocation + ";Extended Properties =Excel 12.0";
            string excelSheetName = "Sheet1";//The Uploaded Excel Sheet Name should be Sheet1
            //string excelSheetName = GetExcelSheetName(excelFileLocation);
            string excelCommandString = "SELECT * FROM [" + excelSheetName + "$]";
            string commandString = "SELECT * FROM [Sheet1$]";
            dataAdapter = new OleDbDataAdapter(excelCommandString, connectionString1);
            ExcelTemplateDt = new DataTable();
            dataAdapter.Fill(ExcelTemplateDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

            if (dataAdapter != null)
            {
                dataAdapter.Dispose();
            }
            if (odataadapter != null)
            {
                odataadapter.Dispose();
            }
            if (odt != null)
            {
                odt.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return ExcelTemplateDt;
    }

    public bool IsDate(string calender1, string calender2)
    {
        CultureInfo culture = new CultureInfo("ru-RU");
        DateTime dt;
        if ((DateTime.TryParse(calender1, culture, DateTimeStyles.None, out dt)) && (DateTime.TryParse(calender2, culture, DateTimeStyles.None, out dt)))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
