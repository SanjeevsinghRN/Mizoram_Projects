/*'**************************************************************************************************************************************************************

'   File Name                 : MasterTypeAff.cs
'   Author Name             :  
'   Date of creation    :
'   Summary                   : MasterTypeAff.cs
'   Revision History
'   Date                Changed By              Summary
'-------------------------------------------------------------------------------------------------------------------------------------------------------------
'   [date changed]      [name]                  [summary of change made. You can place the
'                                               Issue number if change is made against any
'                                               Issue else place a summary of change made.]
'   *28/09/2012         Santhosh                Created for Master Type Affiliation Grid
* * *************************************************************************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.ComponentModel;

[DataObject(true)]
public class MasterTypeAff
{
    private DataTable dt;
    public MasterTypeAff()
    {
        string cachekey = "MasterTypeAff_" + Convert.ToString(HttpContext.Current.Session["entitycode"]);
        this.dt = (DataTable)HttpRuntime.Cache[cachekey];
    }
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        if (this.dt != null)
        {
            this.dt.DefaultView.Sort = "";
            return this.dt.DefaultView;
        }
        else
        {
            return null;
        }
    }
}
