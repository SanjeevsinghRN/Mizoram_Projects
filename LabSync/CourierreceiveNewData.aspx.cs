using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.IO;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Data.OleDb;

public partial class LabSync_CourierreceiveNewData : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    string SaveLocation = ConfigurationManager.AppSettings["CourierFileLocation"] + "\\";
    #endregion

    #region EVENT METHORD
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
                    TxtSendername.Attributes.Add("OnKeyPress", "javascript:return SenderValidate(event);");
                    Txtreceive.Attributes.Add("OnKeyPress", "javascript:return SenderValidate(event);");
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    Txtgetdate.Attributes.Add("OnChange", "javascript:return CompareDates(" + Txtgetdate.ClientID + " ," + txtFromDate.ClientID + ");");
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
                            FillCourierReceiveDetail();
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
        CourierReceive courier = new CourierReceive();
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
                courier.ENTITYCODE = entitycode;
                string userid = Convert.ToString(Session["userid"]);
                if (txtFromDate.Value=="")
                {
                    txtFromDate.Value = "01/01/0001";
                }
                courier.SENDDATE = txtFromDate.Value.Trim().ToString() + " " + ddlhour.Text.ToString().Trim() + ":" + TxtMin.Text.ToString().Trim() + ":00 " + ddlampm.Text.Trim();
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
                string status = "Received By " + Txtreceive.Text.Trim();
                if (btntype.Equals("UPDATE"))
                {

                    cid = Convert.ToString(Request.QueryString["CONSIGNMENTID"]);

                    if (FileUpload1.HasFile)
                    {
                        filename = courier.ENTITYCODE + "_" + cid + "_" + System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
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
                courier.COURIERID = DdlCourier.SelectedValue;
                courier.CONSIGNMENTNO = TxtConsignNo.Text.Trim();
                courier.SENDER = TxtSendername.Text.Trim();
                courier.MOBILE = Txtmobile.Text.Trim();
                courier.EMAIL = Txtemail.Text.Trim();
                courier.ADDRESS = TxtLoc.Text.Trim();
                courier.CITY = TxtCity.Text.Trim();
                courier.PINCODE = TxtPincode.Text.Trim();
                courier.RECEIVER = Txtreceive.Text.Trim();
                courier.RECEIVEDATE = Txtgetdate.Value.Trim().ToString() + " " + ddlhour1.Text.ToString().Trim() + ":" + TxtMin1.Text.ToString().Trim() + ":00 " + ddlampm1.Text.Trim();
                courier.REMARKS = remark;
                courier.COURIERCONTENT = content;
                courier.STATUS = status.ToString();

                courier.CONSIGNMENTID = cid;
                courier.CONSIGNMENTNO1 = Convert.ToString(ViewState["ConsignNo"]);

                if (btntype.Equals("UPDATE"))
                {
                    if (filename.Equals(""))
                    {
                        filename = LBDownload.Text.Trim();
                    }
                }

                courier.UPLOADFILE = filename.ToString();
                courier.ENTRYBY = userid.ToString();
                courier.SERV_STATION = DdlCourier.SelectedItem.Text;
                try
                {
                  CourierBal.InsertCorierReceiveData(courier, btntype);
                    emailSend = true;
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = ex.ToString();
                }
                finally
                {
                    txtFromDate.Value = "";
                    if (conn.State != ConnectionState.Closed)
                    {
                        conn.Close();
                    }
                }

                if (btntype.Equals("SAVE"))
                {
                    Session["msg"] = "Courier with Consignment No  " + courier.CONSIGNMENTNO.ToString() + "  has been Saved !!";
                }
                else
                {
                    Session["msg"] = "Courier with Consignment No  " + courier.CONSIGNMENTNO.ToString() + "  has been Updated !!";
                }
                if (btntype.Equals("SAVE"))
                {
                    cid = courier.CONID.ToString();

                    if (FileUpload1.HasFile)
                    {
                        filename = courier.ENTITYCODE + "_" + cid + "_" + courier.RECEIVER + "_" + System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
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
                            sql = "UPDATE COURIER_RECIEVSENTITEMS SET uploadfile=? WHERE consignmentid=?";
                            cmd = new OleDbCommand(sql, conn);
                            cmd.Parameters.Add("uploadfile", filename);
                            cmd.Parameters.Add("consignmentid", cid);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            cmd.Dispose();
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
                Lblmsg.Text = ex.ToString()+"There Seems to be an Exception ... Please Inform the IT Team !!";
            }
            finally
            {
                if (emailSend)
                {
                    Response.Redirect("CourierReceived.aspx");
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
            Lblmsg.Text = ex.ToString()+"There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an Exception. Please inform the IT Team!!";
        }

    }
    #endregion

    #region PRIVATE METHODS

    private void FillCourierReceiveDetail()
    {
        string courierid = "";
        string CONSIGNMENTID = "";

        try
        {
            CourierSaveUpdateBAL FechCourierBal = new CourierSaveUpdateBAL(); 
            CourierReceive courier = new CourierReceive();
            BtnSave.Text = "UPDATE";
            courierid = Convert.ToString(Request.QueryString["courierid"]);
            CONSIGNMENTID = Convert.ToString(Request.QueryString["CONSIGNMENTID"]);
            courier.COURIERID = courierid;
            courier.CONSIGNMENTID = CONSIGNMENTID;
            int count = FechCourierBal.FechReceiveCourierDataBal(courier);
            if (count > 0)
            {
                if (DdlCourier.SelectedItem.Text != null)
                {
                    DdlCourier.ClearSelection();
                    DdlCourier.Items.FindByValue(Convert.ToString(courier.COURIERID)).Selected = true;
                }
                TxtConsignNo.Text = courier.CONSIGNMENTNO;
                ViewState["ConsignNo"] = courier.CONSIGNMENTNO;
                TxtSendername.Text = courier.SENDER;
                Txtmobile.Text = courier.MOBILE;
                Txtemail.Text = courier.EMAIL;
                TxtLoc.Text = courier.ADDRESS;
                TxtCity.Text = courier.CITY;
                TxtPincode.Text = courier.PINCODE;
                Txtreceive.Text = courier.RECEIVER;
                string getdate = courier.RECEIVEDATE;
                string[] date = getdate.Split(',');
                Txtgetdate.Value = date[0].ToString();
                if (ddlhour1.SelectedItem.Text != null)
                {
                    ddlhour1.ClearSelection();
                    ddlhour1.SelectedItem.Text = date[1].ToString();
                }
                TxtMin1.Text = date[2].ToString();
                if (ddlampm1.SelectedItem.Text != null)
                {
                    ddlampm1.ClearSelection();
                    ddlampm1.SelectedItem.Text = date[3];
                }

                string sdate = courier.SENDDATE;
                string[] senddate = sdate.Split(',');
                if (senddate[0] == "01/01/0001")
                {
                    senddate[0] = " ";
                }
                txtFromDate.Value = senddate[0].ToString();
                if (ddlhour.SelectedItem.Text != null)
                {
                    ddlhour.ClearSelection();
                    ddlhour.SelectedItem.Text = senddate[1].ToString();
                }
                TxtMin.Text = senddate[2].ToString();
                if (ddlampm.SelectedItem.Text != null)
                {
                    ddlampm.ClearSelection();
                    ddlampm.SelectedItem.Text = senddate[3];
                }
                LBDownload.Text = courier.UPLOADFILE;
                TxtRemark.Text = courier.REMARKS;
                TxtCourierContent.Text = courier.COURIERCONTENT;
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
        string recvDate = Txtgetdate.Value.Trim();
        string couriercontent = TxtCourierContent.Text.Trim();
        string consignmentno = TxtConsignNo.Text.Trim();
        CultureInfo cul = new CultureInfo("ru-RU");
        DateTime dt;
        ////string query = "SELECT * FROM COURIER_RECEIVSTATUSMANAGE WHERE CONSIGNMENTNO =?";
        ////OleDbCommand cmd = new OleDbCommand(query, conn);
        ////cmd.Parameters.AddWithValue("CONSIGNMENTNO", consignmentno);
        ////OleDbDataAdapter ada = new OleDbDataAdapter(cmd);
        ////DataTable dt1 = new DataTable();
        ////ada.Fill(dt1);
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
        else if (TxtSendername.Text.Trim().Length < 3)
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
            Lblmsg.Text = "Please Enter Valid Send Date [DD/MM/YYYY] !!";
            return false;
        }
        else if (recvDate.Length < 8)
        {
            Lblmsg.Text = "Please Enter Valid Recieve Date [DD/MM/YYYY] !!";
            return false;
        }
        else if (!DateTime.TryParse(recvDate, cul, DateTimeStyles.None, out dt))
        {
            Lblmsg.Text = "Please Enter Valid Recieve Date [DD/MM/YYYY] !!";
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
        ////else if (Convert.ToString(ViewState["ConsignNo"]) != consignmentno)
        ////{
        ////    if (dt1.Rows.Count < 1)
        ////    {
        ////        return true;
        ////    }
        ////    else
        ////    {
        ////        Lblmsg.Text = "Consignment Number is Already Exist!!";
        ////        return false;
        ////    }
        ////}
        return true;
    }
    #endregion
}
