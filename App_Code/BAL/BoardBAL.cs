using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for BoardBAL
/// </summary>
public class BoardBAL
{
    BoardDAL objBoardDAL = new BoardDAL();
	public BoardBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable GetAllBoard()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objBoardDAL.GetAllBoard();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
}
