/*'**************************************************************************************************
'   File Name			: RoomTypeMaster.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: RoomTypeMaster Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 11/03/2011           Shilpa.V                Code quality and to n-tier architectures
 * 21/06/2011           Amit Dixit              Convert Oracal To Oledb 
' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_RoomTypeMaster : System.Web.UI.Page
{
    #region PRIVATE FIELD
    RoomTypeMasterBAL ObjRoomBAL = new RoomTypeMasterBAL();
    RoomTypeMaster ObjRoomBo = new RoomTypeMaster();
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtRoomType.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    //TxtRoomType.Attributes.Add("OnPaste", "javascript:return false;");

                    RoomTypeDetails();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        bool emailSend = false;
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            string rType = TxtRoomType.Text.Trim().ToUpper();
            if (rType.Length >= 2)
            {
                bool isValid = CheckData(rType);
                if (isValid)
                {
                    Lblmsg.Text = "Room Type Already Exists !!";
                }
                else
                {
                    ObjRoomBo.EntityCode = entitycode;
                    ObjRoomBo.RoomType = rType;
                    ObjRoomBo.EntryBy = Convert.ToString(Session["userid"]);

                    ObjRoomBAL.SaveRoomType(ObjRoomBo);
                    emailSend = true;
                }
            }
            else
            {
                Lblmsg.Text = "Please Enter Valid Room Type !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (emailSend)
            {
                Lblmsg.Text = "Room Type has been Created !!";
                ObjRoomBAL.CreateRoomTypeMasterCache(entitycode);
                RoomTypeDetails();
                TxtRoomType.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setfocus();", true);
            }
        }
    }

    protected void GVRoomType_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[2].Controls[0];
                string roomType = e.Row.Cells[2].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure to delete the Room Type " + roomType + " ?');");
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GVRoomType_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool emailSend = false;
        GridViewRow row = grdRoomType.SelectedRow;
        string rType = Convert.ToString(row.Cells[1].Text);
        string entitycode = Convert.ToString(Session["entitycode"]);
        ObjRoomBo.RoomType = rType;
        ObjRoomBo.EntityCode = entitycode;
        try
        {
            ObjRoomBAL.DeleteRoom(ObjRoomBo);
            emailSend = true;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (emailSend)
            {
                Lblmsg.Text = "Room Type has been Deleted !!";
                ObjRoomBAL.CreateRoomTypeMasterCache(entitycode);
                RoomTypeDetails();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setfocus();", true);
            }
        }
    }

    protected void GVRoomType_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GVRoomType_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_RoomtypeMaster";
            if (Cache[cachkey] == null)
            {
                ObjRoomBAL.CreateRoomTypeMasterCache(entitycode);
            }
            
            if (Cache[cachkey] != null)
            {
                DataTable dt = (DataTable)Cache[cachkey];
                grdRoomType.PageIndex = e.NewPageIndex;
                grdRoomType.DataSource = dt;
                grdRoomType.DataBind();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }

    }
    #endregion

    #region PRIVATE METHODS
    private void RoomTypeDetails()
    {
        DataTable dt = null;
        try
        {
            string entityCode = Convert.ToString(Session["entitycode"]);
            string Cachekey = entityCode + "Enable_RoomtypeMaster";

            if (Cache[Cachekey] == null)
            {
                ObjRoomBAL.CreateRoomTypeMasterCache(entityCode);
            }

            string enableroomtype = (string)Cache[Cachekey];
            if (enableroomtype.Equals("Y"))
            {
                Cachekey = entityCode + "_RoomtypeMaster";
                if (Cache[Cachekey] == null)
                {
                    ObjRoomBAL.CreateRoomTypeMasterCache(entityCode);
                }
                dt = (DataTable)Cache[Cachekey];

                grdRoomType.DataSource = dt;
                grdRoomType.DataBind();

                if (grdRoomType.Rows.Count < 1)
                {
                    Lblmsg.Text = "There is no Item to Show !!";
                }
            }
            else
            {
                grdRoomType.DataSource = dt;
                grdRoomType.DataBind();
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    private bool CheckData(string txtValue)
    {
        bool isValid = false;
        for (int i = 0; i < grdRoomType.Rows.Count; i++)
        {
            if (grdRoomType.Rows[i].Cells[1].Text == txtValue)
            {
                isValid = true;
            }
        }
        return isValid;
    }

    private SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;
            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
    }

    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null; ;
        DataView dv = null; ;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_RoomtypeMaster";
            if (Cache[cachkey] == null)
            {
                ObjRoomBAL.CreateRoomTypeMasterCache(entitycode);
            }
            dt = (DataTable)Cache[cachkey];
            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            grdRoomType.DataSource = dv;
            grdRoomType.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dv != null)
            {
                dv.Dispose();
            }
        }
    }
    #endregion
}