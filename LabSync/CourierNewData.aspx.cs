using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using System.Data.OleDb;

public partial class LabSync_CourierNewData : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    string SaveLocation = ConfigurationManager.AppSettings["CourierFileLocation"] + "\\";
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
                if (!IsPostBack)
                {
                    TxtPincode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtPincode.Attributes.Add("onpaste", "JavaScript:return false;");
                    Txtmobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtmobile.Attributes.Add("onpaste", "JavaScript:return false;");
                    TxtConsignNo.Attributes.Add("OnKeyPress", "javascript:return LoginIdValidate1(event);");
                    TxtCourierContent.Attributes.Add("OnKeyPress", "javascript:return LoginIdValidate1(event);");
                    Txtrecipientname.Attributes.Add("OnKeyPress", "javascript:return recipientValidate(event);");
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    FillCourierCompany();
                    if ((Request.QueryString["CONSIGNMENTID"]) != null)
                    {
                        string consignmetid = Convert.ToString(Request.QueryString["CONSIGNMENTID"]);
                        if (Helper.CheckBlackList(consignmetid))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid CourierID !!');window.close();", true);
                        }
                        else
                        {
                            FillCourierDetail();
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        courier_sentitems couriersent = new courier_sentitems();
        courier_stausmanage courierstatus = new courier_stausmanage();
        CourierSaveUpdateBAL CourierBal = new CourierSaveUpdateBAL();
        if (validate())
        {
            string msg = "";
            string sql = null;
            bool emailSend = false;
            OleDbCommand cmd = null;
            string filename = "";
            string cid = "";

            try
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                couriersent.ENTITYCODE = entitycode;
                string userid = Convert.ToString(Session["userid"]);
                couriersent.DISPATCHDATE = txtFromDate.Value.Trim().ToString() + " " + ddlhour.Text.ToString().Trim() + ":" + TxtMin.Text.ToString().Trim() + ":00 " + ddlampm.Text.Trim();
                string btntype = BtnSave.Text.Trim();
                string remark = TxtRemark.Text.Trim();
                string content = TxtCourierContent.Text.Trim();
                if (remark.Length > 4000)
                {
                    remark = remark.Substring(0, 4000);
                }
                if (content.Length > 4000)
                {
                    content = content.Substring(0, 4000);
                }
                string status = "Received By " + DdlCourier.SelectedItem.Text;
                if (btntype.Equals("UPDATE"))
                {

                    cid = Convert.ToString(Request.QueryString["CONSIGNMENTID"]);

                    if (FileUpload1.HasFile)
                    {
                        filename = couriersent.ENTITYCODE + "_" + cid + "_" + System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                        string fileExt = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                        if (!(fileExt.ToLower().Equals(".doc") || fileExt.ToLower().Equals(".jpg") || fileExt.ToLower().Equals(".pdf")))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf,doc and jpg File Format is Allowed !!');", true);
                            return;
                        }
                        if (filename.Contains("'"))
                        {
                            filename = filename.Replace("'", "_");
                        }
                        if (filename.Contains("&"))
                        {
                            filename = filename.Replace("&", "_");
                        }
                        if (filename.Contains(";"))
                        {
                            filename = filename.Replace(";", "_");
                        }
                        if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            SaveLocation = SaveLocation + filename;
                            FileUpload1.PostedFile.SaveAs(SaveLocation);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File Size is Too Big !!');", true);
                        }
                    }
                }
                couriersent.COURIERID = DdlCourier.SelectedValue;
                couriersent.CONSIGNMENTNO = TxtConsignNo.Text.Trim();
                couriersent.RECIPIENT = Txtrecipientname.Text.Trim();
                couriersent.MOBILE = Txtmobile.Text.Trim();
                couriersent.EMAIL = Txtemail.Text.Trim();
                couriersent.ADDRESS = TxtLoc.Text.Trim();
                couriersent.CITY = TxtCity.Text.Trim();
                couriersent.PINCODE = TxtPincode.Text.Trim();

                couriersent.REMARKS = remark;
                couriersent.COURIERCONTENT = content;
                couriersent.STATUS = status.ToString();
                couriersent.COURIERCOST = TxtCourierCost.Text.Trim();
                couriersent.CONSIGNMENTID = cid;
                couriersent.CONSIGNMENTNO1 = Convert.ToString(ViewState["ConsignNo"]);

                if (btntype.Equals("UPDATE"))
                {
                    if (filename.Equals(""))
                    {
                        filename = LBDownload.Text.Trim();
                    }
                }

                couriersent.UPLOADFILE = filename.ToString();
                couriersent.ENTRYBY = userid.ToString();
                courierstatus.SERV_STATION = DdlCourier.SelectedItem.Text;
                try
                {
                    CourierBal.InsertCourierData(couriersent, courierstatus, btntype);  
                    emailSend = true;
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = ex.ToString();

                }
                finally
                {
                    if (conn.State != ConnectionState.Closed)
                    {
                        conn.Close();
                    }

                }

                if (btntype.Equals("SAVE"))
                {
                    Session["msg"] = "Courier with Consignment No  " + couriersent.CONSIGNMENTNO.ToString() + "  has been Saved !!";
                }
                else
                {
                    Session["msg"] = "Courier with Consignment No  " + couriersent.CONSIGNMENTNO.ToString() + "  has been Updated !!";
                }
                if (btntype.Equals("SAVE"))
                {
                    cid = couriersent.CONID.ToString();

                    if (FileUpload1.HasFile)
                    {
                        filename = couriersent.ENTITYCODE + "_" + cid + "_" + System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                        string fileExt = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                        if (!(fileExt.ToLower().Equals(".doc") || fileExt.ToLower().Equals(".jpg") || fileExt.ToLower().Equals(".pdf")))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf,doc and jpg File Format is Allowed !!');", true);
                            return;
                        }
                        if (filename.Contains("'"))
                        {
                            filename = filename.Replace("'", "_");
                        }
                        if (filename.Contains("&"))
                        {
                            filename = filename.Replace("&", "_");
                        }
                        if (filename.Contains(";"))
                        {
                            filename = filename.Replace(";", "_");
                        }
                        if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            SaveLocation = SaveLocation + filename;
                            FileUpload1.PostedFile.SaveAs(SaveLocation);
                            sql = "UPDATE COURIER_SENTITEMS SET uploadfile=? WHERE consignmentid=?";
                            cmd = new OleDbCommand(sql, conn);
                            cmd.Parameters.Add("uploadfile", filename);
                            cmd.Parameters.Add("consignmentid", cid);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            cmd.Dispose();
                            conn.Close();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File Size is Too Big !!');", true);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Lblmsg.Text =ex.ToString()+ "There Seems to be an Exception ... Please Inform the IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
                if (emailSend)
                {
                    Response.Redirect("CourierDetails.aspx");
                }

            }
        }
    }
    protected void LBDownload_OnClick(object sender, EventArgs e)
    {
        try
        {
            string SaveLocation = ConfigurationManager.AppSettings["CourierFileLocation"] + "\\";
            string FileName = LBDownload.Text.Trim();
            FileName = SaveLocation + FileName;
            FileInfo FRFile = new FileInfo(FileName);
            if (FRFile.Exists)
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; FileName=" + FRFile.Name);
                Response.AddHeader("Content-Length", FRFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.TransmitFile(FRFile.FullName);
                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The Report File " + FRFile.Name + " does not Exists !!');", true);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillCourierDetail()
    {
        string courierid = "";
        string CONSIGNMENTID = "";

        try
        {
            CourierSaveUpdateBAL FechCourierBal = new CourierSaveUpdateBAL();
            courier_sentitems couirersent = new courier_sentitems();
            courier_stausmanage couirerstatus = new courier_stausmanage();
            BtnSave.Text = "UPDATE";
            courierid = Convert.ToString(Request.QueryString["courierid"]);
            CONSIGNMENTID = Convert.ToString(Request.QueryString["CONSIGNMENTID"]);
            couirersent.COURIERID = courierid;
            couirersent.CONSIGNMENTID = CONSIGNMENTID;
            int count = FechCourierBal.FechCourierDataBal(couirersent);  
            if (count > 0)
            {
                if (DdlCourier.SelectedItem.Text != null)
                {
                    DdlCourier.ClearSelection();
                    DdlCourier.Items.FindByValue(Convert.ToString(couirersent.COURIERID)).Selected = true;
                }
                TxtConsignNo.Text = couirersent.CONSIGNMENTNO;
                ViewState["ConsignNo"] = couirersent.CONSIGNMENTNO;
                Txtrecipientname.Text = couirersent.RECIPIENT;
                Txtmobile.Text = couirersent.MOBILE;
                Txtemail.Text = couirersent.EMAIL;
                TxtLoc.Text = couirersent.ADDRESS;
                TxtCity.Text = couirersent.CITY;
                TxtPincode.Text = couirersent.PINCODE;
                TxtCourierCost.Text = couirersent.COURIERCOST;
                string Dispatch = couirersent.DISPATCHDATE;
                string[] Ddate = Dispatch.Split(',');
                txtFromDate.Value = Ddate[0].ToString();
                if (ddlhour.SelectedItem.Text != null)
                {
                    ddlhour.ClearSelection();
                    ddlhour.SelectedItem.Text = Ddate[1].ToString();
                }
                TxtMin.Text = Ddate[2].ToString();
                if (ddlampm.SelectedItem.Text != null)
                {
                    ddlampm.ClearSelection();
                    ddlampm.SelectedItem.Text = Ddate[3];
                }
                LBDownload.Text = couirersent.UPLOADFILE;
                TxtRemark.Text = couirersent.REMARKS;
                TxtCourierContent.Text = couirersent.COURIERCONTENT;
            }

        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"There Seems to be an Exception ... Please Inform the IT Team !!";
        }
    }

    private void FillCourierCompany()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string cachekey = "CourierCompany_" + entitycode;
        if (Cache[cachekey] == null)
        {
            Pharmacy.CreateCourierCompanyCache();
        }
        DataTable dt = (DataTable)Cache[cachekey];
        DdlCourier.DataSource = dt;
        DdlCourier.DataValueField = Convert.ToString(dt.Columns[0]);
        DdlCourier.DataTextField = Convert.ToString(dt.Columns[1]);
        DdlCourier.DataBind();
        DdlCourier.Items.Insert(0, "Select");
    }
    private bool validate()
    {
        long result;
        string schDate = txtFromDate.Value.Trim();
        string couriercontent = TxtCourierContent.Text.Trim();
        string consignmentno = TxtConsignNo.Text.Trim();
        CultureInfo cul = new CultureInfo("ru-RU");
        DateTime dt;
        string query = "SELECT * FROM COURIER_SENTITEMS WHERE CONSIGNMENTNO =?";
        OleDbCommand cmd = new OleDbCommand(query, conn);
        cmd.Parameters.AddWithValue("CONSIGNMENTNO", consignmentno);
        OleDbDataAdapter ada = new OleDbDataAdapter(cmd);
        DataTable dt1 = new DataTable();
        ada.Fill(dt1);
        if (DdlCourier.SelectedIndex < 1)
        {
            Lblmsg.Text = "Pleas Select Courier Company !!";
            return false;
        }
        else if (consignmentno.Length < 1)
        {
            Lblmsg.Text = "Please Enter Consignment Number !!";
            return false;
        }
        else if (Txtrecipientname.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Recipient Name !!";
            return false;
        }
        else if (Txtmobile.Text.Trim().Length < 10)
        {
            Lblmsg.Text = "Please Enter Valid Mobile/Phone No !!";
            return false;
        }
        else if (!Int64.TryParse(Txtmobile.Text, out result))
        {
            Lblmsg.Text = "Please Enter Valid Mobile/Phone No [ in Numbers ] !!";
            return false;
        }
        else if (TxtLoc.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Address !!";
            return false;
        }
        else if (TxtCity.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter City Name !!";
            return false;
        }
        else if (TxtPincode.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Pincode !!";
            return false;
        }
        else if (!Int64.TryParse(TxtPincode.Text, out result))
        {
            Lblmsg.Text = "Please Enter Valid Pincode [ in Numbers ] !!";
            return false;
        }
        else if (schDate.Length < 8)
        {
            Lblmsg.Text = "Please Enter Valid Dispatch Date [DD/MM/YYYY] !!";
            return false;
        }
        else if (!DateTime.TryParse(schDate, cul, DateTimeStyles.None, out dt))
        {
            Lblmsg.Text = "Please Enter Valid Dispatch Date [DD/MM/YYYY] !!";
            return false;
        }
        else if (TxtRemark.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Remark !!";
            return false;
        }
        else if (couriercontent.Length < 3)
        {
            Lblmsg.Text = "Please Enter Courier Content !!";
            return false;
        }
        else if (Convert.ToString(ViewState["ConsignNo"]) != consignmentno)
        {
            if (dt1.Rows.Count < 1)
            {
                return true;
            }
            else
            {
                Lblmsg.Text = "Consignment Number is Already Exist!!";
                return false;
            }
        }
        return true;
    }
    #endregion
}
