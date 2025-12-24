using System;
using System.Web;
using System.Globalization;

/// <summary>
/// Summary description for HelperDateUI
/// </summary>
public class HelperDateUI
{
	public HelperDateUI()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DateTime IndiaToUS(string strDate)
    {
        DateTime dt = new DateTime();
        try
        {
            CultureInfo cultEnUs = new CultureInfo("ru-RU");
            dt = Convert.ToDateTime(strDate, cultEnUs.DateTimeFormat);
        }
        catch{}

        return dt ;
    }

    public DateTime TimeToUS(int hours, int minute, string ampm)
    {
        int year = DateTime.Now.Year;
        int month = DateTime.Now.Month;
        int day = DateTime.Now.Day;
        if (ampm.ToUpper() == "PM") hours = (hours % 12) + 12;

        return new DateTime(year, month, day, hours, minute, 0);         
    }

    public string USToindia(DateTime dt)
    {
        string strDate = dt.ToString("dd/MM/yyyy");
        return strDate;
    }



    //public string UsToIndia(DateTime dt)
    //{ 
    //    try
    //    {

    //    }
    //    catch { }
    //}

   
}
