using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;

public partial class LabSync_PreAuthClaimsFileUpdate : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ClaimsBAL objClaimsBAL = null;
    OPClaimsBAL objOPCLAIMSBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"];
    HelperBAL objHelperBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    Textsearch.Attributes.Add("OnKeyPress", "javascript:return RefNoValidate(event);");
                    string userRole = Convert.ToString(Session["userrole"]).Trim();
                    ViewState["DP_DC"] = Request.QueryString["DC"] != null ? QueryStringModule.DecryptParam("DC", Request.QueryString["DC"].ToString()) :string.Empty;
                    string DP_DC = ViewState["DP_DC"] != null ? ViewState["DP_DC"].ToString() : string.Empty;

                    if (!string.IsNullOrEmpty(DP_DC))
                    {
                        lblheader.Text = "DC Preauth/Claims File Management";
                    }
                    else
                    {
                        lblheader.Text = "Preauth/Claims File Management";
                    }

                    if (userRole.Contains("HS Power User") || userRole.Contains("Super") || userRole.Contains("Head"))
                    {

                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                }

            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }

    }
   
    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            objHelperBAL = new HelperBAL();
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

            string refno = Textsearch.Text.Trim();
            if (refno.Length < 3)
            {
                Lblmsg.Text = "Please Enter a Valid Ref No.";
                return;
            }
            else if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
            {
                Lblmsg.Text = specialCharError + " in RefNo.";
                return;
            }
            else
            {
                FillFileInfo();
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void GridUser_SelectedIndexChanged(object sender, EventArgs e)
    {
            
        //string sql = "";
        //if (filetype.Equals("Claims"))
        //{
        //    sql = "UPDATE CLAIMSBROWSER set " + filefield + "=null," + remfield + "=null where refno=?";
        //}
        //else if (filetype.Equals("Preauth"))
        //{
        //    sql = "UPDATE BROWSER set " + filefield + "=null," + remfield + "=null where refno=?";
        //}
        //if (sql.Length > 5)
        //{
        //OracleCommand cmd = new OracleCommand(sql, conn);
        //cmd.Parameters.AddWithValue("@vREFNO", refno);
        try
        {
            string filename = Convert.ToString(GridUser.SelectedRow.Cells[1].Text).Trim();
            string remarks = Convert.ToString(GridUser.SelectedRow.Cells[2].Text).Trim();
            string filetype = Convert.ToString(GridUser.SelectedRow.Cells[3].Text).Trim();
            string slno = Convert.ToString(GridUser.SelectedRow.Cells[0].Text).Trim();
            string refno = Convert.ToString(GridUser.SelectedDataKey.Value);//Textsearch.Text.Trim(); 
            string filefield = "FILE" + slno;
            string remfield = "REMARKS" + slno;
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userid = Convert.ToString(Session["userid"]);
            string DP_DC = ViewState["DP_DC"] != null ? ViewState["DP_DC"].ToString() : string.Empty;
            if (!string.IsNullOrEmpty(DP_DC))
            {
                objOPCLAIMSBAL = new OPClaimsBAL();
                objOPCLAIMSBAL.UpdateBrowser(refno, filetype, filefield, remfield, filename, remarks,entitycode,userid);
                FillFileInfo();
                Lblmsg.Text = filetype + " File " + filename + " at Position File" + slno + " for Refno: " + refno + " has been Deleted !!";

            }
            else
            {
                objClaimsBAL = new ClaimsBAL();
                objClaimsBAL.UpdateBrowser(refno, filetype, filefield, remfield, filename, remarks,entitycode,userid);
                FillFileInfo();
                Lblmsg.Text = filetype + " File " + filename + " at Position File" + slno + " for Refno: " + refno + " has been Deleted !!";

            }
            
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridUser_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridUser_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        //}
    }

    protected void GridUser_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[4].Controls[0];
                string filename = e.Row.Cells[1].Text.Trim();
                string filetype = e.Row.Cells[3].Text.Trim();
                string slno = e.Row.Cells[0].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure to delete the " + filetype + " File " + filename + " at Position: " + slno + " ?');");
            }
            
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridUser_OnRowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridUser_OnRowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void FillFileInfo()
    {
        string refno = Textsearch.Text.Trim();
        if (refno.Length > 2)
        {
            //string sql = " SELECT REFNO,'Claims' FILETYPE, FILE1,FILE2,FILE3,FILE4,FILE5,FILE6,FILE7,FILE8,FILE9,FILE10,FILE11,FILE12,FILE13,FILE14,FILE15,FILE16,FILE17,FILE18,FILE19,FILE20,REMARKS1,REMARKS2,REMARKS3,REMARKS4,REMARKS5,REMARKS6,REMARKS7,REMARKS8,REMARKS9,REMARKS10,REMARKS11,REMARKS12,REMARKS13,REMARKS14,REMARKS15,REMARKS16,REMARKS17,REMARKS18,REMARKS19,REMARKS20 FROM CLAIMSBROWSER WHERE REFNO=? UNION ALL SELECT REFNO,'Preauth' FILETYPE,FILE1,FILE2,FILE3,FILE4,FILE5,FILE6,FILE7,FILE8,FILE9,FILE10,FILE11,FILE12,FILE13,FILE14,FILE15,FILE16,FILE17,FILE18,FILE19,FILE20,REMARKS1,REMARKS2,REMARKS3,REMARKS4,REMARKS5,REMARKS6,REMARKS7,REMARKS8,REMARKS9,REMARKS10,REMARKS11,REMARKS12,REMARKS13,REMARKS14,REMARKS15,REMARKS16,REMARKS17,REMARKS18,REMARKS19,REMARKS20 FROM BROWSER WHERE REFNO=? ";
            //OracleCommand cmd = new OracleCommand(sql, conn);
            //cmd.Parameters.AddWithValue("@vREFNO", refno);
            //cmd.Parameters.AddWithValue("@vREFNO", refno);

            DataTable gridDt = new DataTable();
            gridDt.Columns.Add("SLNO");
            gridDt.Columns.Add("FILENAME");
            gridDt.Columns.Add("REMARKS");
            gridDt.Columns.Add("FILETYPE");
            gridDt.Columns.Add("REFNO");

            DataTable Filedt = new DataTable();
            //OracleDataAdapter adpt = new OracleDataAdapter(cmd);

            try
            {
                string DP_DC = ViewState["DP_DC"] != null ? ViewState["DP_DC"].ToString() : string.Empty;
                if (!string.IsNullOrEmpty(DP_DC))
                {
                    // For DC 
                    objOPCLAIMSBAL = new OPClaimsBAL();
                    Filedt = objOPCLAIMSBAL.SelectUploadedFiles(refno);
                    if (Filedt.Rows.Count > 0)
                    {
                        int counter = 0;
                        foreach (DataRow FileRow in Filedt.Rows)
                        {
                            string[] SLNO = new string[20];
                            string[] FileUpload = new string[20];
                            string[] remarksArr = new string[20];
                            string[] FileType = new string[20];

                            for (int i = 2; i < 12; i++)
                            {
                                FileUpload[i - 2] = FileRow[i].ToString();
                                FileType[i - 2] = FileRow[1].ToString();
                            }
                            for (int i = 12; i < 22; i++)
                            {
                                remarksArr[i - 12] = FileRow[i].ToString();
                            }
                            for (int i = 0; i < 20; i++)
                            {
                                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                                {
                                    string[] tempArr =  { Convert.ToString(i + 1), FileUpload[i], remarksArr[i], FileType[i], FileRow[0].ToString() };
                                    gridDt.LoadDataRow(tempArr, true);
                                }
                            }

                        }


                        if ( Filedt.Rows[0]["CLAIMSTATUS"].Equals("APPROVED-CLAIMS HEAD"))
                        {
                            GridUser.Columns[4].Visible = false;
                        }
                        GridUser.DataSource = gridDt;
                        GridUser.DataBind();
                        if (gridDt.Rows.Count > 0)
                        {
                            Lblmsg.Text = "DC Preauth/Claims Files Information for the Refno: " + refno + " !!";
                        }
                        else
                        {
                            Lblmsg.Text = "There is no Files to Display for the Refno: " + refno + " !!";
                        }
                    }
                    else
                    {
                        Lblmsg.Text = "Invalid Refno !!";
                        GridUser.DataSource = null;
                        GridUser.DataBind();
                    }
                   
                }
                else
                {
                    // For IP
                    //adpt.Fill(Filedt);
                    objClaimsBAL = new ClaimsBAL();

                    Filedt = objClaimsBAL.SelectUploadedFiles(refno);
                    if (Filedt.Rows.Count > 0)
                    {
                        int counter = 0;
                        foreach (DataRow FileRow in Filedt.Rows)
                        {
                            string[] SLNO = new string[40];
                            string[] FileUpload = new string[40];
                            string[] remarksArr = new string[40];
                            string[] FileType = new string[40];

                            for (int i = 2; i < 22; i++)
                            {
                                FileUpload[i - 2] = FileRow[i].ToString();
                                FileType[i - 2] = FileRow[1].ToString();
                            }
                            for (int i = 22; i < 42; i++)
                            {
                                remarksArr[i - 22] = FileRow[i].ToString();
                            }
                            for (int i = 0; i < 40; i++)
                            {
                                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                                {
                                    string[] tempArr =  { Convert.ToString(i + 1), FileUpload[i], remarksArr[i], FileType[i], FileRow[0].ToString() };
                                    gridDt.LoadDataRow(tempArr, true);
                                }
                            }

                        }

                        GridUser.DataSource = gridDt;
                        GridUser.DataBind();
                        if (gridDt.Rows.Count > 0)
                        {
                            Lblmsg.Text = "Preauth/Claims Files Information for the Refno: " + refno + " !!";
                        }
                        else
                        {
                            Lblmsg.Text = "There is no Files to Display for the Refno: " + refno + " !!";
                        }
                    }
                    else
                    {
                        Lblmsg.Text = "Invalid Refno !!";
                        GridUser.DataSource = null;
                        GridUser.DataBind();
                    } 

                }
            }
            catch (Exception ex)
            {
                //Added by Karthick Hiding error log from user on 16/03/2016
                Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("FillFileInfo ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
            }
            finally
            {
                //cmd.Dispose();
                //adpt.Dispose();
                Filedt.Dispose();
                gridDt.Dispose();
            }
        }
        else
        {
            Lblmsg.Text = "Please Enter a valid Refno !!";
        }
    }
    #endregion
}
