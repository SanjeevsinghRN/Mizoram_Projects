#region Using Directives


using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
//using com.healthsprint.hsint;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;

    
# endregion

public partial class PPN_Hospital_MultiViewCheck : System.Web.UI.Page
{
    public  int activeTabIndex = -1;
    
    public string Userid;
    public string local = "";
    public string connectionString;
    Dictionary<int, string> recordUploadedFiles;
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    int Uploadinmb = 0;
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);

    private void InitializeDictionary()
    {
        for (int i = 1; i < 21; i++)
        {
            recordUploadedFiles.Add(i, "");
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        BTNFileUpload.Attributes.Add("onclick", "return ValidateFileExt();");
        btnSend.Attributes.Add("onclick", "return FinalValidation();");
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        btnNext.Attributes.Add("onclick", "return ValidateAllFields();");

        if (Session["userid"] == null)
        {
            //Response.Redirect("../../../home.aspx");
           // Response.Write("<script>window.open('../../../home.aspx','_parent','fullscreen=1,menubar=1,scrollbars=1,resizable=1');</script>");
            Server.Transfer("SessionExpired.aspx");
        }
  
        Userid = Session["userid"].ToString();        

        connectionString= ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        // Horizontal Navigation Menu
        menuTabs1.MenuItemClick += new MenuEventHandler(menuTabs1_MenuItemClick);
        if (activeTabIndex >= 0)
        {
            menuTabs1.Items[activeTabIndex].Selected = true;          
            MultiView1.ActiveViewIndex = int.Parse(menuTabs1.SelectedValue);
        }
        //*END* code for multiView Navigation Tabs
        if (!IsPostBack)
        {
            string refNo = GetNextRefNo();
            ViewState.Add("refno", refNo);
            GetAffiliatedTPA();
            recordUploadedFiles = new Dictionary<int, string>();
            InitializeDictionary();
            ViewState.Add("recordUploadedFiles", recordUploadedFiles);                       
           //DDLPackageRate.Enabled = false; 
        }
        else 
        {
            FillStatus();
            recordUploadedFiles = (Dictionary<int, string>)ViewState["recordUploadedFiles"];            
        }
    }
    
    public void FillStatus()
    {
        string ConnectionString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString; 
        string dropDownQuery = " select status,value from hospitalstatus where value in(1,2)";
        OracleConnection con = new OracleConnection(ConnectionString);
        DataTable orclDt = new DataTable();
        OracleDataAdapter dataAdapter = new OracleDataAdapter(dropDownQuery, con);
        dataAdapter.Fill(orclDt);
        ddlreqtype.DataSource = orclDt;
        ddlreqtype.DataTextField = Convert.ToString(orclDt.Columns["status"]);
        ddlreqtype.DataValueField = Convert.ToString(orclDt.Columns["value"]);
        ddlreqtype.DataBind();
    }

    private void GetAffiliatedTPA()
    {
        string entitycode = Session["entitycode"].ToString(); 
        string keyEntityCodeCahe = entitycode + "_AFF";
        DataTable getAffTPAdT;
        if (Cache[keyEntityCodeCahe] == null)
        {
            string selectQuery = "select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode='" + entitycode + "')";
            getAffTPAdT = Helper.GetDataTableGiveSql(selectQuery);
            Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));

        }
        getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];        
        ddltpa.DataSource = getAffTPAdT;
        ddltpa.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
        ddltpa.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
        ddltpa.DataBind();
        ddltpa.Items.Insert(0, "Select TPA");


        if (Application["TPAZONE"] == null)
        {
            Application["TPAZONE"] = Helper.GetTPAZone();
        }
        DataTable zonedt = (DataTable)Application["TPAZONE"];
        DDLtpaZone.DataSource = zonedt;
        DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
        DDLtpaZone.DataBind();
        DDLtpaZone.Items.Insert(0, "Select TPA Zone");
                
        if (Application["AllInsuranceCompany"] == null)
        {
            Application["AllInsuranceCompany"] = Helper.GetALLInsuranceCompany();
        }
        zonedt = (DataTable)Application["AllInsuranceCompany"];
        DdlInsComp.DataSource = zonedt;
        DdlInsComp.DataTextField = zonedt.Columns[1].ToString();
        DdlInsComp.DataValueField = zonedt.Columns[0].ToString();
        DdlInsComp.DataBind();
        DdlInsComp.Items.Insert(0, "Select Insurance Comp.");        
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        MultiView1.ActiveViewIndex--;
        activeTabIndex = MultiView1.ActiveViewIndex;
        menuTabs1.Items[activeTabIndex].Selected = true;
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        MultiView1.ActiveViewIndex++;
        activeTabIndex = MultiView1.ActiveViewIndex;
        menuTabs1.Items[activeTabIndex].Selected = true;
        if (MultiView1.ActiveViewIndex == 1)
        {
            ValidateTpaNameAndZone();
            if (ddlsex.SelectedValue.ToLower() == "male")
            {
                MaternityDetailsTable.Visible = false;
                ConfirmMaternityTable.Visible = false;
            }
            else
            {
                MaternityDetailsTable.Visible = true;
                ConfirmMaternityTable.Visible = true;
            }
            
        }
        if (MultiView1.ActiveViewIndex == 2)
        {
            if (ddltpa.SelectedIndex > 0)
            {
                FillProceedureDescriptionDDL();
            }
            else
            {
                DDLProcedure.Enabled = false;
                DDLPackageRate.Enabled = false;
            }
        } 
    }

    protected void btnSend_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            UpdateToDataBase();
        }
        else
        {
            Response.Write("<script>window.alert('"+Session["msg"].ToString()+"')</script>");
        }

     
    }

    private string GetNextRefNo()
    {
        string getRefNo = "";
        string hospCode = "";       
        connectionString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connectionString);

        hospCode = Session["entitycode"].ToString();
        string refNoLatest = "Select '" + hospCode + "'||SEQREF_No.NextVal Num from dual";
        OracleCommand getRefNoCmd = new OracleCommand(refNoLatest, conn);
        OracleDataReader getRefNoRdr = null;
        try
        {
            conn.Open();
            getRefNoRdr = getRefNoCmd.ExecuteReader();
            getRefNoRdr.Read();
            getRefNo = getRefNoRdr["Num"].ToString();            
        }
        catch (Exception ex)
        {
            Response.Write("Get Ref No : " + ex.Message);            
        }
        finally
        {
            if (getRefNoRdr != null)
                getRefNoRdr.Close();

            if (conn != null)
                conn.Close();
        }
        return getRefNo; 
    }

    //working Code without storedprocedure   for "Insert_preauth_request"
  //private void UpdateToDataBase()
  //  {
  //     OracleTransaction txn=null;
  //     string  TPACode = ddltpa.SelectedValue;       
  //     string requestDT = DateTime.Now.ToString();
  //     OracleConnection conn = new OracleConnection(connectionString);
  //     bool execute = false;
  //     string hospName = Session["entityName"].ToString();
  //     string hospCode = Session["entitycode"].ToString(); 
  //     string nextRefNo = ViewState["refno"].ToString();

  //     string infoInsertQuery = "INSERT INTO PATIENTINFODETAILS(REFNO,PR_NAME,PR_SEX,PR_CORP,PR_CORPID,PR_TPA,PR_TPAID,PR_MOBILE,PR_POLTYPE,PR_POLNO,USERID,DATETIME,PR_ADD,PR_MAILID,EMPLOYEENAME,RELATION,TPACODE,PR_AGE, CITY, COUNTRY, POSTCODE,TPAZONE) VALUES(:REFNO,:PR_NAME,:PR_SEX,:PR_CORP,:PR_CORPID,:PR_TPA,:PR_TPAID,:PR_MOBILE,:PR_POLTYPE,:PR_POLNO,:USERID,:DATETIME,:PR_ADD,:PR_MAILID,:EMPLOYEENAME,:RELATION,:TPACODE,:PR_AGE, :CITY, :COUNTRY, :POSTCODE,:TPAZONE)";
  //     string mediInsertQuery = "INSERT INTO PATIENTMEDIDETAIL(IP_OPNO,REFNO,ADAILMENT,DURADALIMENT,EARHISOFAILMENT,RELAVENTCLINFIND,ANYPREDIS,PDIAGNOSIS1,ICD1,PDIAGNOSIS2,ICD2,PDIAGNOSIS3,ICD3,PDIAGNOSIS4,ICD4,PDIAGNOSIS5,ICD5,INVESTIGATION,CPTCODE1,INTENSIVECARE,CPTCODE2,MEDICALMANGEMENT,CPTCODE3,SURGICALMANAGEMENT,CPTCODE4,PROPOSEDOTHERS,CPTCODE5,BP,CSV,PA,RS,HYPERTENSION,DIABETICS,HEARTDISEASE,COPD,ASTHMA,STD,PREOTHERS,CAUSEOFINJURY,DATEOFINJURY,FIR,ALCOHOL_DRUGS,G,P,L,A,LMP,EDD,EXPECTED) VALUES(:IP_OPNO,:REFNO,:ADAILMENT,:DURADALIMENT,:EARHISOFAILMENT,:RELAVENTCLINFIND,:ANYPREDIS,:PDIAGNOSIS1,:ICD1,:PDIAGNOSIS2,:ICD2,:PDIAGNOSIS3,:ICD3,:PDIAGNOSIS4,:ICD4,:PDIAGNOSIS5,:ICD5,:INVESTIGATION,:CPTCODE1,:INTENSIVECARE,:CPTCODE2,:MEDICALMANGEMENT,:CPTCODE3,:SURGICALMANAGEMENT,:CPTCODE4,:PROPOSEDOTHERS,:CPTCODE5,:BP,:CSV,:PA,:RS,:HYPERTENSION,:DIABETICS,:HEARTDISEASE,:COPD,:ASTHMA,:STD,:PREOTHERS,:CAUSEOFINJURY,:DATEOFINJURY,:FIR,:ALCOHOL_DRUGS,:G,:P,:L,:A,:LMP,:EDD,:EXPECTED)";
  //     string hospInsertQuery = "INSERT INTO HOSPDETAILS( ADATE, DDATE, DURSTAY, ROOMTYPE, ROOMRENT, MEDICINE, SEREXPENCIES, TREATDOCTOR, DOCPHNNO, HOSPREQUEST, DOCFEES, INVCHARGES, OTHERS, TREATMENTCOST, TCINWORDS, HOSPNAME, CASESHEET, REFNO,PATIENTID,HOSPCLAIMREQ,HIST_TABLE_SIZE) VALUES(:ADATE,:DDATE,:DURSTAY,:ROOMTYPE,:ROOMRENT,:MEDICINE,:SEREXPENCIES,:TREATDOCTOR,:DOCPHNNO,:HOSPREQUEST,:DOCFEES,:INVCHARGES,:OTHERS,:TREATMENTCOST,:TCINWORDS,:HOSPNAME,:CASESHEET,:REFNO,:PATIENTID,:HOSPCLAIMREQ,:HIST_TAB_SIZE)";
  //     string browseInsertQuery ="INSERT INTO BROWSER(REFNO, FILE1, FILE2, FILE3, FILE4, FILE5, FILE6, FILE7, FILE8, FILE9, FILE10, FILE11, FILE12, FILE13, FILE14, FILE15, FILE16, FILE17, FILE18, FILE19, FILE20, REMARKS1, REMARKS2, REMARKS3, REMARKS4, REMARKS5, REMARKS6, REMARKS7, REMARKS8, REMARKS9, REMARKS10, REMARKS11, REMARKS12, REMARKS13, REMARKS14, REMARKS15, REMARKS16, REMARKS17, REMARKS18, REMARKS19, REMARKS20) VALUES(:REFNO,:FILE1,:FILE2,:FILE3,:FILE4,:FILE5,:FILE6,:FILE7,:FILE8,:FILE9,:FILE10,:FILE11,:FILE12,:FILE13,:FILE14,:FILE15,:FILE16,:FILE17,:FILE18,:FILE19,:FILE20,:REMARKS1,:REMARKS2,:REMARKS3,:REMARKS4,:REMARKS5,:REMARKS6,:REMARKS7,:REMARKS8,:REMARKS9,:REMARKS10,:REMARKS11,:REMARKS12,:REMARKS13,:REMARKS14,:REMARKS15,:REMARKS16,:REMARKS17,:REMARKS18,:REMARKS19,:REMARKS20)";
  //     string tpaInsertQuery = "INSERT INTO TPADETAILS(refno,preauthstatus,tparesponse,HOSPCODE,CLAIMSTATUS,APPAMOUNT,TIMEDIFF,TOTALAPPAMOUNT) VALUES(:refno,:preauthstatus,:tparesponse,:HOSPCODE,:CLAIMSTATUS,:APPAMOUNT,:TIMEDIFF,:TOTALAPPAMOUNT)";

  //              OracleCommand infoInsert = new OracleCommand(infoInsertQuery, conn);
  //              OracleCommand mediInsert = new OracleCommand(mediInsertQuery, conn);
  //              OracleCommand hospInsert = new OracleCommand(hospInsertQuery, conn);
  //              OracleCommand browseInsert=new OracleCommand(browseInsertQuery, conn);
  //              OracleCommand tpaInsert = new OracleCommand(tpaInsertQuery, conn);

  //              # region infoInsert Parameters

  //              infoInsert.Parameters.Add("REFNO", nextRefNo);
  //              infoInsert.Parameters.Add("PR_NAME", lblConfirmPName.Text);
  //              infoInsert.Parameters.Add("PR_SEX", lblConfirmSex.Text);
  //              infoInsert.Parameters.Add("PR_CORP", lblConfirmCorporate.Text);
  //              infoInsert.Parameters.Add("PR_CORPID", lblConfirmCID.Text);
  //              infoInsert.Parameters.Add("PR_TPA", lblConfirmTPA.Text);
  //              infoInsert.Parameters.Add("PR_TPAID", lblConfirmTPAID.Text);
  //              infoInsert.Parameters.Add("PR_MOBILE", lblConfirmMobile.Text);
  //              infoInsert.Parameters.Add("PR_POLTYPE", lblConfirmPolType.Text);
  //              infoInsert.Parameters.Add("PR_POLNO", lblConfirmPolNo.Text);
  //              infoInsert.Parameters.Add("USERID", Userid);
  //              infoInsert.Parameters.Add("DATETIME", requestDT);
  //              infoInsert.Parameters.Add("PR_ADD", lblConfirmAddr.Text);
  //              infoInsert.Parameters.Add("PR_MAILID", lblConfirmMail.Text);
  //              infoInsert.Parameters.Add("EMPLOYEENAME", lblConfirmEmpName.Text);
  //              infoInsert.Parameters.Add("RELATION", lblConfirmRelation.Text);
  //              infoInsert.Parameters.Add("TPACODE", TPACode);
  //              infoInsert.Parameters.Add("PR_AGE", lblConfirmAge.Text);
  //              infoInsert.Parameters.Add("CITY", CityTB.Text);
  //              infoInsert.Parameters.Add("COUNTRY", CountryTB.Text);
  //              infoInsert.Parameters.Add("POSTCODE", PostalCodeTB.Text);
  //              infoInsert.Parameters.Add("TPAZONE", LBLconfirmTPAZone.Text);


               
                
  //              # endregion

  //              for (int i = 1; i < (recordUploadedFiles.Count + 1); i++)
  //              {
  //                  string buff = recordUploadedFiles[i];
  //              }

  //              # region mediInsert Parameters


  //              mediInsert.Parameters.Add("IP_OPNO", TXTIPNum.Value);
  //              mediInsert.Parameters.Add("REFNO", nextRefNo);              
  //              mediInsert.Parameters.Add("ADAILMENT", lblConfirmAail.Text);
  //              mediInsert.Parameters.Add("DURADALIMENT", lblConfirmDurPAil.Text);
  //              mediInsert.Parameters.Add("EARHISOFAILMENT", lblConfirmEHPail.Text);
  //              mediInsert.Parameters.Add("RELAVENTCLINFIND", lblConfirmRCF.Text);
  //              mediInsert.Parameters.Add("ANYPREDIS", lblConfirmCompPreDisease.Text);
  //              mediInsert.Parameters.Add("PDIAGNOSIS1", lblConfirmProDiag1.Text);
  //              mediInsert.Parameters.Add("ICD1", lblConfirmICD1.Text);
  //              mediInsert.Parameters.Add("PDIAGNOSIS2", lblConfirmProDiag2.Text);
  //              mediInsert.Parameters.Add("ICD2", lblConfirmICD2.Text);
  //              mediInsert.Parameters.Add("PDIAGNOSIS3", lblConfirmProDiag3.Text);
  //              mediInsert.Parameters.Add("ICD3", lblConfirmICD3.Text);
  //              mediInsert.Parameters.Add("PDIAGNOSIS4", lblConfirmProDiag4.Text);
  //              mediInsert.Parameters.Add("ICD4", lblConfirmICD4.Text);
  //              mediInsert.Parameters.Add("PDIAGNOSIS5", lblConfirmProDiag5.Text);
  //              mediInsert.Parameters.Add("ICD5", lblConfirmICD5.Text);
  //              mediInsert.Parameters.Add("INVESTIGATION", lblConfirmInvestigation.Text);
  //              mediInsert.Parameters.Add("CPTCODE1", lblConfirmCPT1.Text);
  //              mediInsert.Parameters.Add("INTENSIVECARE", lblConfirmIntensive.Text);
  //              mediInsert.Parameters.Add("CPTCODE2", lblConfirmCPT2.Text);
  //              mediInsert.Parameters.Add("MEDICALMANGEMENT", lblConfirmMedical.Text);
  //              mediInsert.Parameters.Add("CPTCODE3", lblConfirmCPT3.Text);
  //              mediInsert.Parameters.Add("SURGICALMANAGEMENT", lblConfirmSurgical.Text);
  //              mediInsert.Parameters.Add("CPTCODE4", lblConfirmCPT4.Text);
  //              mediInsert.Parameters.Add("PROPOSEDOTHERS", lblConfirmOthers1.Text);
  //              mediInsert.Parameters.Add("CPTCODE5", lblConfirmCPT5.Text);
  //              mediInsert.Parameters.Add("BP", lblConfirmBP.Text);
  //              mediInsert.Parameters.Add("CSV", lblConfirmCSV.Text);
  //              mediInsert.Parameters.Add("PA", lblConfirmPA.Text);
  //              mediInsert.Parameters.Add("RS", lblConfirmRS.Text);
  //              mediInsert.Parameters.Add("HYPERTENSION", lblConfirmHyper.Text);
  //              mediInsert.Parameters.Add("DIABETICS", lblConfirmDiabetes.Text);
  //              mediInsert.Parameters.Add("HEARTDISEASE", lblConfirmHeartDisease.Text);
  //              mediInsert.Parameters.Add("COPD", lblConfirmCOPD.Text);
  //              mediInsert.Parameters.Add("ASTHMA", lblConfirmAsthma.Text);
  //              mediInsert.Parameters.Add("STD", lblConfirmSTD.Text);
  //              mediInsert.Parameters.Add("PREOTHERS", lblConfirmOthers.Text);
  //              mediInsert.Parameters.Add("CAUSEOFINJURY", LBLConfirmCauseOfInjury.Text);
  //              mediInsert.Parameters.Add("DATEOFINJURY", LBLConfirmDateOfAccident.Text);
  //              mediInsert.Parameters.Add("FIR", LBLConfirmFIR.Text);
  //              mediInsert.Parameters.Add("ALCOHOL_DRUGS", LBLConfirmAlcoholDrug.Text);
  //              mediInsert.Parameters.Add("G", LBLMaternityG.Text);
  //              mediInsert.Parameters.Add("P", LBLMaternityP.Text);
  //              mediInsert.Parameters.Add("L", LBLMaternityL.Text);
  //              mediInsert.Parameters.Add("A", LBLMaternityA.Text);
  //              mediInsert.Parameters.Add("LMP", LBLMaternityLMP.Text);
  //              mediInsert.Parameters.Add("EDD", LBLMaternityEDD.Text);
  //              mediInsert.Parameters.Add("EXPECTED", LBLMaternityExpected.Text);

  //              # endregion

  //              # region hospInsert Parameters

  //              int hist = 0;
              
  //              hospInsert.Parameters.Add("ADATE", lblConfirmADate.Text);
  //              hospInsert.Parameters.Add("DDATE", lblConfirmDDate.Text);
  //              hospInsert.Parameters.Add("DURSTAY", lblConfirmDurStay.Text);
  //              hospInsert.Parameters.Add("ROOMTYPE", TxtRoomType.Value);
  //              hospInsert.Parameters.Add("ROOMRENT", lblConfirmRRent.Text);
  //              hospInsert.Parameters.Add("MEDICINE", lblConfirmMedicine.Text);               
  //              hospInsert.Parameters.Add("SEREXPENCIES", lblConfirmSurgicalExpen.Text);
  //              hospInsert.Parameters.Add("TREATDOCTOR", lblConfirmDoctor.Text);
  //              hospInsert.Parameters.Add("DOCPHNNO", lblConfirmDPhone.Text);              
  //              hospInsert.Parameters.Add("HOSPREQUEST", lblConfirmRequestType.Text);
  //              hospInsert.Parameters.Add("DOCFEES", lblConfirmDFee.Text);
  //              hospInsert.Parameters.Add("INVCHARGES", lblConfirmICharge.Text);
  //              hospInsert.Parameters.Add("OTHERS", lblConfirmOthersExpense.Text);
  //              hospInsert.Parameters.Add("TREATMENTCOST", lblConfirmTCost.Text);
  //              hospInsert.Parameters.Add("TCINWORDS", lblConfirmCInWords.Text);               
  //              hospInsert.Parameters.Add("HOSPNAME", hospName);
  //              hospInsert.Parameters.Add("CASESHEET", lblConfirmCaseSheet.Text);
  //              hospInsert.Parameters.Add("REFNO", nextRefNo);
  //              //PatientId is mapped to doctor's registrationNo By mistake Need to be corrected..
  //              hospInsert.Parameters.Add("PATIENTID", lblConfirmRegistrationNo.Text);
  //              hospInsert.Parameters.Add("HOSPCLAIMREQ", "UNSUBMITTED");               
  //              hospInsert.Parameters.Add("HIST_TAB_SIZE", hist);




  //              # endregion

  //              for (int i = 1; i < (recordUploadedFiles.Count + 1); i++)
  //              {
  //                  string buff = recordUploadedFiles[i];
  //              }
  //              # region browseInsert
  //              browseInsert.Parameters.Add("REFNO", nextRefNo);
  //              browseInsert.Parameters.Add("FILE1", recordUploadedFiles[1]);
  //              browseInsert.Parameters.Add("FILE2", recordUploadedFiles[2]);
  //              browseInsert.Parameters.Add("FILE3", recordUploadedFiles[3]);
  //              browseInsert.Parameters.Add("FILE4", recordUploadedFiles[4]);
  //              browseInsert.Parameters.Add("FILE5", recordUploadedFiles[5]);
  //              browseInsert.Parameters.Add("FILE6", recordUploadedFiles[6]);
  //              browseInsert.Parameters.Add("FILE7", recordUploadedFiles[7]);
  //              browseInsert.Parameters.Add("FILE8", recordUploadedFiles[8]);
  //              browseInsert.Parameters.Add("FILE9", recordUploadedFiles[9]);
  //              browseInsert.Parameters.Add("FILE10", recordUploadedFiles[10]);
  //              browseInsert.Parameters.Add("FILE11", recordUploadedFiles[11]);
  //              browseInsert.Parameters.Add("FILE12", recordUploadedFiles[12]);
  //              browseInsert.Parameters.Add("FILE13", recordUploadedFiles[13]);
  //              browseInsert.Parameters.Add("FILE14", recordUploadedFiles[14]);
  //              browseInsert.Parameters.Add("FILE15", recordUploadedFiles[15]);
  //              browseInsert.Parameters.Add("FILE16", recordUploadedFiles[16]);
  //              browseInsert.Parameters.Add("FILE17", recordUploadedFiles[17]);
  //              browseInsert.Parameters.Add("FILE18", recordUploadedFiles[18]);
  //              browseInsert.Parameters.Add("FILE19", recordUploadedFiles[19]);
  //              browseInsert.Parameters.Add("FILE20", recordUploadedFiles[20]);
  //              browseInsert.Parameters.Add("REMARKS1", txtremark1.Value);
  //              browseInsert.Parameters.Add("REMARKS2", txtremark2.Value);
  //              browseInsert.Parameters.Add("REMARKS3", txtremark3.Value);
  //              browseInsert.Parameters.Add("REMARKS4", txtremark4.Value);
  //              browseInsert.Parameters.Add("REMARKS5", txtremark5.Value);
  //              browseInsert.Parameters.Add("REMARKS6", txtremark6.Value);
  //              browseInsert.Parameters.Add("REMARKS7", txtremark7.Value);
  //              browseInsert.Parameters.Add("REMARKS8", txtremark8.Value);
  //              browseInsert.Parameters.Add("REMARKS9", txtremark9.Value);
  //              browseInsert.Parameters.Add("REMARKS10", txtremark10.Value);
  //              browseInsert.Parameters.Add("REMARKS11", txtremark11.Value);
  //              browseInsert.Parameters.Add("REMARKS12", txtremark12.Value);
  //              browseInsert.Parameters.Add("REMARKS13", txtremark13.Value);
  //              browseInsert.Parameters.Add("REMARKS14", txtremark14.Value);
  //              browseInsert.Parameters.Add("REMARKS15", txtremark15.Value);
  //              browseInsert.Parameters.Add("REMARKS16", txtremark16.Value);
  //              browseInsert.Parameters.Add("REMARKS17", txtremark17.Value);
  //              browseInsert.Parameters.Add("REMARKS18", txtremark18.Value);
  //              browseInsert.Parameters.Add("REMARKS19", txtremark19.Value);
  //              browseInsert.Parameters.Add("REMARKS20", txtremark20.Value);


  //              #endregion


  //              # region tpaInsert Parameters
  //              Decimal ap = 0;
  //              string timediff = "";

  //              tpaInsert.Parameters.Add("refno", nextRefNo);
  //              tpaInsert.Parameters.Add("preauthstatus", lblConfirmRequestType.Text);
  //              tpaInsert.Parameters.Add("tparesponse", null);
  //              tpaInsert.Parameters.Add("HOSPCODE", hospCode);
  //              tpaInsert.Parameters.Add("CLAIMSTATUS", "UNSUBMITTED");
  //              tpaInsert.Parameters.Add("APPAMOUNT", ap);
  //              tpaInsert.Parameters.Add("TIMEDIFF", timediff);
  //              tpaInsert.Parameters.Add("TOTALAPPAMOUNT", ap);

                

  //              #endregion

  //                  OracleCommand histCmd = new OracleCommand("HISTORYATHOSPITAL", conn);
  //                  histCmd.CommandType = CommandType.StoredProcedure;
  //                  histCmd.Parameters.AddWithValue("@getrefno ", nextRefNo);

  //                  try
  //                  {
  //                      conn.Open();
  //                      txn = conn.BeginTransaction();
  //                      infoInsert.ExecuteNonQuery();
  //                      browseInsert.ExecuteNonQuery();
  //                      mediInsert.ExecuteNonQuery();
  //                      tpaInsert.ExecuteNonQuery();
  //                      hospInsert.ExecuteNonQuery();                       
  //                      histCmd.ExecuteNonQuery();
                                                                      
                      
  //                      execute = true;
  //                      txn.Commit();

  //                      string msg = "Request For  " + lblConfirmPName.Text + " Is Submitted To " + lblConfirmTPA.Text + "";
  //                      Session.Add("msg", msg);
  //                      if (conn != null)
  //                          conn.Close();

  //                      postPreAuth(nextRefNo, TPACode, hospName, Userid, requestDT, hospCode, ap, timediff);

  //                      Server.Transfer("../UI/HospitalPreauthInbox.aspx", false);

                       
  //                  }
  //                  catch (System.Exception ex)
  //                  {
  //                      txn.Rollback();
  //                      Response.Write(ex.Message);
  //                      Response.Write("<script>window.alert('Request cannot be submitted. Please check the Information Data !!')</script>");
  //                  }
       
  //                  finally
  //                  {
  //                      if (conn != null)
  //                          conn.Close();
  //                  }

  //  }

    private void UpdateToDataBase()
    {        

        OracleTransaction txn = null;
        string TPACode = ddltpa.SelectedValue;
        string requestDT = DateTime.Now.ToString();
        OracleConnection conn = new OracleConnection(connectionString);
        bool execute = false;
        string hospName = Session["entityName"].ToString();
        string hospCode = Session["entitycode"].ToString();
        string nextRefNo = ViewState["refno"].ToString();


        //OracleCommand InsCmd = new OracleCommand("INSERT_PREAUTH_REQUEST", conn);
        OracleCommand InsCmd = new OracleCommand("Preauth_Request_At_Hospital", conn);
        InsCmd.CommandType = CommandType.StoredProcedure;

        # region infoInsert Parameters

        InsCmd.Parameters.Add("REFNO", nextRefNo);
        InsCmd.Parameters.Add("PR_NAME", lblConfirmPName.Text);
        InsCmd.Parameters.Add("PR_SEX", lblConfirmSex.Text);
        InsCmd.Parameters.Add("PR_CORP", lblConfirmCorporate.Text);
        InsCmd.Parameters.Add("PR_CORPID", lblConfirmCID.Text);
        InsCmd.Parameters.Add("PR_TPA", lblConfirmTPA.Text);
        InsCmd.Parameters.Add("PR_TPAID", lblConfirmTPAID.Text);
        InsCmd.Parameters.Add("PR_MOBILE", lblConfirmMobile.Text);
        InsCmd.Parameters.Add("PR_POLTYPE", lblConfirmPolType.Text);
        InsCmd.Parameters.Add("PR_POLNO", lblConfirmPolNo.Text);
        InsCmd.Parameters.Add("USERID", Userid);
        InsCmd.Parameters.Add("DATETIME", requestDT);
        InsCmd.Parameters.Add("PR_ADD", lblConfirmAddr.Text);
        InsCmd.Parameters.Add("PR_MAILID", lblConfirmMail.Text);
        InsCmd.Parameters.Add("EMPLOYEENAME", lblConfirmEmpName.Text);
        InsCmd.Parameters.Add("RELATION", lblConfirmRelation.Text);
        InsCmd.Parameters.Add("TPACODE", TPACode);
        InsCmd.Parameters.Add("PR_AGE", lblConfirmAge.Text);
        InsCmd.Parameters.Add("CITY", CityTB.Text);
        InsCmd.Parameters.Add("COUNTRY", CountryTB.Text);
        InsCmd.Parameters.Add("POSTCODE", PostalCodeTB.Text);
        InsCmd.Parameters.Add("TPAZONE", LBLconfirmTPAZone.Text);

        string inscompcode = "";
        if (DdlInsComp.SelectedIndex > 0)
        {
            inscompcode = DdlInsComp.SelectedValue;
        }
        InsCmd.Parameters.Add("vINSCOMP", inscompcode);
                


        # endregion

        for (int i = 1; i < (recordUploadedFiles.Count + 1); i++)
        {
            string buff = recordUploadedFiles[i];
        }

        # region mediInsert Parameters


        InsCmd.Parameters.Add("IP_OPNO", TXTIPNum.Value);
        //InsCmd.Parameters.Add("REFNO", nextRefNo);
        InsCmd.Parameters.Add("ADAILMENT", lblConfirmAail.Text);
        InsCmd.Parameters.Add("DURADALIMENT", lblConfirmDurPAil.Text);
        InsCmd.Parameters.Add("EARHISOFAILMENT", lblConfirmEHPail.Text);
        InsCmd.Parameters.Add("RELAVENTCLINFIND", lblConfirmRCF.Text);
        InsCmd.Parameters.Add("ANYPREDIS", lblConfirmCompPreDisease.Text);
        InsCmd.Parameters.Add("PDIAGNOSIS1", lblConfirmProDiag1.Text);
        InsCmd.Parameters.Add("ICD1", lblConfirmICD1.Text);
        InsCmd.Parameters.Add("PDIAGNOSIS2", lblConfirmProDiag2.Text);
        InsCmd.Parameters.Add("ICD2", lblConfirmICD2.Text);
        InsCmd.Parameters.Add("PDIAGNOSIS3", lblConfirmProDiag3.Text);
        InsCmd.Parameters.Add("ICD3", lblConfirmICD3.Text);
        InsCmd.Parameters.Add("PDIAGNOSIS4", lblConfirmProDiag4.Text);
        InsCmd.Parameters.Add("ICD4", lblConfirmICD4.Text);
        InsCmd.Parameters.Add("PDIAGNOSIS5", lblConfirmProDiag5.Text);
        InsCmd.Parameters.Add("ICD5", lblConfirmICD5.Text);
        InsCmd.Parameters.Add("INVESTIGATION", lblConfirmInvestigation.Text);
        InsCmd.Parameters.Add("CPTCODE1", lblConfirmCPT1.Text);
        InsCmd.Parameters.Add("INTENSIVECARE", lblConfirmIntensive.Text);
        InsCmd.Parameters.Add("CPTCODE2", lblConfirmCPT2.Text);
        InsCmd.Parameters.Add("MEDICALMANGEMENT", lblConfirmMedical.Text);
        InsCmd.Parameters.Add("CPTCODE3", lblConfirmCPT3.Text);
        InsCmd.Parameters.Add("SURGICALMANAGEMENT", lblConfirmSurgical.Text);
        InsCmd.Parameters.Add("CPTCODE4", lblConfirmCPT4.Text);
        InsCmd.Parameters.Add("PROPOSEDOTHERS", lblConfirmOthers1.Text);
        InsCmd.Parameters.Add("CPTCODE5", lblConfirmCPT5.Text);
        InsCmd.Parameters.Add("BP", lblConfirmBP.Text);
        InsCmd.Parameters.Add("CSV", lblConfirmCSV.Text);
        InsCmd.Parameters.Add("PA", lblConfirmPA.Text);
        InsCmd.Parameters.Add("RS", lblConfirmRS.Text);
        InsCmd.Parameters.Add("HYPERTENSION", lblConfirmHyper.Text);
        InsCmd.Parameters.Add("DIABETICS", lblConfirmDiabetes.Text);
        InsCmd.Parameters.Add("HEARTDISEASE", lblConfirmHeartDisease.Text);
        InsCmd.Parameters.Add("COPD", lblConfirmCOPD.Text);
        InsCmd.Parameters.Add("ASTHMA", lblConfirmAsthma.Text);
        InsCmd.Parameters.Add("STD", lblConfirmSTD.Text);
        InsCmd.Parameters.Add("PREOTHERS", lblConfirmOthers.Text);
        InsCmd.Parameters.Add("CAUSEOFINJURY", LBLConfirmCauseOfInjury.Text);
        InsCmd.Parameters.Add("DATEOFINJURY", LBLConfirmDateOfAccident.Text);
        InsCmd.Parameters.Add("FIR", LBLConfirmFIR.Text);
        InsCmd.Parameters.Add("ALCOHOL_DRUGS", LBLConfirmAlcoholDrug.Text);
        InsCmd.Parameters.Add("G", LBLMaternityG.Text);
        InsCmd.Parameters.Add("P", LBLMaternityP.Text);
        InsCmd.Parameters.Add("L", LBLMaternityL.Text);
        InsCmd.Parameters.Add("A", LBLMaternityA.Text);
        InsCmd.Parameters.Add("LMP", LBLMaternityLMP.Text);
        InsCmd.Parameters.Add("EDD", LBLMaternityEDD.Text);
        InsCmd.Parameters.Add("EXPECTED", LBLMaternityExpected.Text);

        # endregion

        # region hospInsert Parameters

        int hist = 0;

        InsCmd.Parameters.Add("ADATE", lblConfirmADate.Text);
        InsCmd.Parameters.Add("DDATE", lblConfirmDDate.Text);
        InsCmd.Parameters.Add("DURSTAY", lblConfirmDurStay.Text);
        InsCmd.Parameters.Add("ROOMTYPE", TxtRoomType.Value);
        InsCmd.Parameters.Add("ROOMRENT", lblConfirmRRent.Text);
        InsCmd.Parameters.Add("MEDICINE", lblConfirmMedicine.Text);
        InsCmd.Parameters.Add("SEREXPENCIES", lblConfirmSurgicalExpen.Text);
        InsCmd.Parameters.Add("TREATDOCTOR", lblConfirmDoctor.Text);
        InsCmd.Parameters.Add("DOCPHNNO", lblConfirmDPhone.Text);
        InsCmd.Parameters.Add("HOSPREQUEST", lblConfirmRequestType.Text);
        InsCmd.Parameters.Add("DOCFEES", lblConfirmDFee.Text);
        InsCmd.Parameters.Add("INVCHARGES", lblConfirmICharge.Text);
        InsCmd.Parameters.Add("OTHERS", lblConfirmOthersExpense.Text);
        InsCmd.Parameters.Add("TREATMENTCOST", lblConfirmTCost.Text);
        InsCmd.Parameters.Add("TCINWORDS", lblConfirmCInWords.Text);
        InsCmd.Parameters.Add("HOSPNAME", hospName);
        InsCmd.Parameters.Add("CASESHEET", lblConfirmCaseSheet.Text);
        //InsCmd.Parameters.Add("REFNO", nextRefNo);
        //PatientId is mapped to doctor's registrationNo By mistake Need to be corrected..
        InsCmd.Parameters.Add("PATIENTID", lblConfirmRegistrationNo.Text);
        InsCmd.Parameters.Add("HOSPCLAIMREQ", "UNSUBMITTED");
        InsCmd.Parameters.Add("HIST_TAB_SIZE", hist);

        string packageproc = "";
        string packagerate = "";
        if (DDLProcedure.SelectedIndex > 0)
        {
            packageproc = DDLProcedure.SelectedItem.Text;
            packagerate = DDLPackageRate.SelectedItem.Text;
        }

        InsCmd.Parameters.Add("vPACKAGE_PROC", packageproc);
        InsCmd.Parameters.Add("vPACKAGE_RATE", packagerate);
        InsCmd.Parameters.Add("vIMPLANTNAME", lblImplantName.Text);

        //packagproc and rate  and implant name


        # endregion

        for (int i = 1; i < (recordUploadedFiles.Count + 1); i++)
        {
            string buff = recordUploadedFiles[i];
        }
        # region browseInsert
        //InsCmd.Parameters.Add("REFNO", nextRefNo);
        InsCmd.Parameters.Add("FILE1", recordUploadedFiles[1]);
        InsCmd.Parameters.Add("FILE2", recordUploadedFiles[2]);
        InsCmd.Parameters.Add("FILE3", recordUploadedFiles[3]);
        InsCmd.Parameters.Add("FILE4", recordUploadedFiles[4]);
        InsCmd.Parameters.Add("FILE5", recordUploadedFiles[5]);
        InsCmd.Parameters.Add("FILE6", recordUploadedFiles[6]);
        InsCmd.Parameters.Add("FILE7", recordUploadedFiles[7]);
        InsCmd.Parameters.Add("FILE8", recordUploadedFiles[8]);
        InsCmd.Parameters.Add("FILE9", recordUploadedFiles[9]);
        InsCmd.Parameters.Add("FILE10", recordUploadedFiles[10]);
        InsCmd.Parameters.Add("FILE11", recordUploadedFiles[11]);
        InsCmd.Parameters.Add("FILE12", recordUploadedFiles[12]);
        InsCmd.Parameters.Add("FILE13", recordUploadedFiles[13]);
        InsCmd.Parameters.Add("FILE14", recordUploadedFiles[14]);
        InsCmd.Parameters.Add("FILE15", recordUploadedFiles[15]);
        InsCmd.Parameters.Add("FILE16", recordUploadedFiles[16]);
        InsCmd.Parameters.Add("FILE17", recordUploadedFiles[17]);
        InsCmd.Parameters.Add("FILE18", recordUploadedFiles[18]);
        InsCmd.Parameters.Add("FILE19", recordUploadedFiles[19]);
        InsCmd.Parameters.Add("FILE20", recordUploadedFiles[20]);
        InsCmd.Parameters.Add("REMARKS1", txtremark1.Value);
        InsCmd.Parameters.Add("REMARKS2", txtremark2.Value);
        InsCmd.Parameters.Add("REMARKS3", txtremark3.Value);
        InsCmd.Parameters.Add("REMARKS4", txtremark4.Value);
        InsCmd.Parameters.Add("REMARKS5", txtremark5.Value);
        InsCmd.Parameters.Add("REMARKS6", txtremark6.Value);
        InsCmd.Parameters.Add("REMARKS7", txtremark7.Value);
        InsCmd.Parameters.Add("REMARKS8", txtremark8.Value);
        InsCmd.Parameters.Add("REMARKS9", txtremark9.Value);
        InsCmd.Parameters.Add("REMARKS10", txtremark10.Value);
        InsCmd.Parameters.Add("REMARKS11", txtremark11.Value);
        InsCmd.Parameters.Add("REMARKS12", txtremark12.Value);
        InsCmd.Parameters.Add("REMARKS13", txtremark13.Value);
        InsCmd.Parameters.Add("REMARKS14", txtremark14.Value);
        InsCmd.Parameters.Add("REMARKS15", txtremark15.Value);
        InsCmd.Parameters.Add("REMARKS16", txtremark16.Value);
        InsCmd.Parameters.Add("REMARKS17", txtremark17.Value);
        InsCmd.Parameters.Add("REMARKS18", txtremark18.Value);
        InsCmd.Parameters.Add("REMARKS19", txtremark19.Value);
        InsCmd.Parameters.Add("REMARKS20", txtremark20.Value);


        #endregion


        # region tpaInsert Parameters
        Decimal ap = 0;
        string timediff = "";

     
        InsCmd.Parameters.Add("preauthstatus", lblConfirmRequestType.Text);
        InsCmd.Parameters.Add("tparesponse", null);
        InsCmd.Parameters.Add("HOSPCODE", hospCode);
        InsCmd.Parameters.Add("CLAIMSTATUS", "UNSUBMITTED");
        InsCmd.Parameters.Add("APPAMOUNT", ap);
        InsCmd.Parameters.Add("TIMEDIFF", timediff);
        InsCmd.Parameters.Add("TOTALAPPAMOUNT", ap);



        #endregion

       
        try
        {
            conn.Open();
            txn = conn.BeginTransaction();
            InsCmd.ExecuteNonQuery();          

            execute = true;
            txn.Commit();

            string msg = "Request For  " + lblConfirmPName.Text + " Is Submitted To " + lblConfirmTPA.Text + "";
            Session.Add("msg", msg);
            if (conn != null )
                conn.Close();

            //postPreAuth(nextRefNo, TPACode, hospName, Userid, requestDT, hospCode, ap, timediff);

           // Server.Transfer("../UI/HospitalPreauthInbox.aspx", false);
            Response.Write("<script>window.open('HospitalPreauthInbox.aspx','_parent','fullscreen=1,menubar=1,scrollbars=1,resizable=1');</script>");

        }
        catch (System.Exception ex)
        {          

            txn.Rollback();
            Response.Write(ex.Message);
            Response.Write("<script>window.alert('Request cannot be submitted. Please check the Information Data !!')</script>");
        }

        finally
        {
            if (conn != null)
                conn.Close();
        }

    }
   
   
    protected override void OnPreRender(EventArgs e)
    {
        if (MultiView1.ActiveViewIndex == MultiView1.Views.Count - 1)
        {
            FillSummary();
        }

        btnBack.Visible = MultiView1.ActiveViewIndex > 0;
        btnNext.Visible = MultiView1.ActiveViewIndex < MultiView1.Views.Count - 1;
        btnSend.Visible = MultiView1.ActiveViewIndex == MultiView1.Views.Count - 1;
        base.OnPreRender(e);
    }

    private void FillSummary()
    {
        string age = txtage.Value +" "+ DDlage.SelectedItem.Text;
         
        lblConfirmPName.Text = txtpname.Value.Trim();
        lblConfirmAge.Text = age.Trim();
        lblConfirmCorporate.Text = txtcorporate.Value.Trim();
        lblConfirmSex.Text = ddlsex.SelectedValue;
        lblConfirmCID.Text = txtEmpID.Value.Trim();
        lblConfirmEmpName.Text = txtEmpName.Value.Trim();
        lblConfirmTPA.Text = ddltpa.SelectedItem.Text.Trim();
        lblConfirmTPAID.Text = txttpaid.Value.Trim();
        lblConfirmRelation.Text = txtrelation.Value.Trim();
        lblConfirmPolNo.Text = txtpolno.Value.Trim();
        LBLconfirmTPAZone.Text = DDLtpaZone.SelectedItem.Text.Trim();
        if (ddlpoltype.SelectedIndex == 0)
        {
            lblConfirmPolType.Text = "---";
        }
        else
        {
            lblConfirmPolType.Text = ddlpoltype.SelectedValue;
        }

        if (DdlInsComp.SelectedIndex > 0)
        {
            LblInscompname.Text = DdlInsComp.SelectedItem.Text;
        }
       
        lblConfirmMail.Text = txtmail.Value;
        lblConfirmMobile.Text = txtmobile.Value;
        lblconfIpopno.Text = TXTIPNum.Value;
        lblConfirmAddr.Text = txtaddr.Value;
        lblConfirmAail.Text = txtailment.Value.Trim();
        lblConfirmBP.Text = txtbp.Value;
        lblConfirmDurPAil.Text = txtdofpail.Value;
        lblConfirmCSV.Text = txtcvs.Value;
        lblConfirmEHPail.Text = txtehistory.Value;
        lblConfirmPA.Text = txtpa.Value;
        lblConfirmRCF.Text = txtcfinding.Value;
        lblConfirmRS.Text = txtrs.Value;
        lblConfirmCompPreDisease.Text = "";
        lblConfirmProDiag1.Text = txtpdiagnosis1.Value.Trim();
        //nitin added 

        lblConfirmProDiag2.Text = txtpdiagnosis2.Value;
        lblConfirmProDiag3.Text = txtpdiagnosis3.Value;
        lblConfirmProDiag4.Text = txtpdiagnosis4.Value;
        lblConfirmProDiag5.Text = txtpdiagnosis5.Value;
        

        lblConfirmICD1.Text = TxtICD1.Text.Trim();
        lblConfirmICD2.Text = TxtICD2.Text.Trim(); 
        lblConfirmICD3.Text = TxtICD3.Text.Trim();
        lblConfirmICD4.Text = TxtICD4.Text.Trim(); ;
        lblConfirmICD5.Text = TxtICD5.Text.Trim(); ;

        lblConfirmInvestigation.Text = txtinvest.Value.Trim();
        lblConfirmIntensive.Text = txtintensive.Value.Trim();
        lblConfirmMedical.Text = txtmedical.Value.Trim();
        lblConfirmSurgical.Text = txtsmanage.Value.Trim();
        lblConfirmOthers1.Text = txtprothers.Value.Trim();
        //=============================

        lblConfirmCPT1.Text = TxtCPT1.Text.Trim();
        lblConfirmCPT2.Text = TxtCPT2.Text.Trim();
        lblConfirmCPT3.Text = TxtCPT3.Text.Trim();
        lblConfirmCPT4.Text = TxtCPT4.Text.Trim();
        lblConfirmCPT5.Text = TxtCPT5.Text.Trim();
        string tempval = rbHT.SelectedValue + "-" + texthyper.Text;
        char[] ch = new char[] { '-' };
        lblConfirmHyper.Text = tempval.Trim(ch);
        tempval = rbDiabetic.SelectedValue + "-" + txtdiabet.Value;
        lblConfirmDiabetes.Text = tempval.Trim(ch);
        tempval = rbHeart.SelectedValue + "-" + txtheart.Value;
        lblConfirmHeartDisease.Text = tempval.Trim(ch);
        tempval = rbCOPD.SelectedValue + "-" + txtcopd.Value;
        lblConfirmCOPD.Text = tempval.Trim(ch);
        tempval = rbAsthama.SelectedValue + "-" + txtasthma.Value;
        lblConfirmAsthma.Text = tempval.Trim(ch);
        tempval = rbSTD.SelectedValue + "-" + txtstd.Value;
        lblConfirmSTD.Text = tempval.Trim(ch);
        tempval = rbDiseases.SelectedValue + "-" + txtothers.Value;
        lblConfirmOthers.Text = tempval.Trim(ch);

      
      
        lblConfirmDoctor.Text = txtdoctor.Text.Trim();
        lblConfirmRegistrationNo.Text = Reg_No.Text;
        lblConfirmDPhone.Text = txtdphone.Text;
        lblConfirmRequestType.Text = ddlreqtype.SelectedItem.Text;
     
        lblConfirmRType.Text = TxtRoomType.Value.Trim();
        lblConfirmRRent.Text = txtrent.Value.Trim();
        lblConfirmDFee.Text = txtdfee.Text.Trim();
        lblConfirmICharge.Text = txticharge.Text;
        lblConfirmMedicine.Text = txtmedicine.Text;
        lblConfirmSurgicalExpen.Text = txtexpen.Text.Trim();
        lblConfirmOthersExpense.Text = OthersExpenseTB.Text;
        lblConfirmTCost.Text = numver.Value.Trim();
        lblConfirmCaseSheet.Text = txtcasesheet.Value;
        lblConfirmCInWords.Text = rupeesinwordsTB.Text;
        LBLMaternityA.Text = txta.Value;
        LBLMaternityG.Text = txtg.Value;
        LBLMaternityP.Text = txtp.Value;
        LBLMaternityL.Text = txtl.Value;
        LBLMaternityLMP.Text = txtlmp.Value;
        LBLMaternityEDD.Text = txtedd.Value;
        LBLMaternityExpected.Text = ddlexpected.SelectedItem.Text;
        LBLConfirmCauseOfInjury.Text = txtinjuri.Value;
        LBLConfirmDateOfAccident.Text = txtinjurydate.Value;
        LBLConfirmFIR.Text = "";
        LBLConfirmAlcoholDrug.Text = "";
        lblConfirmADate.Text = txtFromDate.Value.Trim();
        lblConfirmDDate.Text = txtToDate.Value.Trim();

        tempval = rdoComplication.SelectedValue + "-" + TxtComplication.Text;
        lblConfirmCompPreDisease.Text = tempval.Trim(ch);        
      
        tempval = RbDrug.SelectedValue + "-" + txtAlcoholDrug.Text.Trim();
        LBLConfirmAlcoholDrug.Text = tempval.Trim(ch);
        
        
        LBLConfirmFIR.Text = (radfiry.Checked) ? "YES" : "NO";
        //lblConfirmDurStay.Text = DateDiffMod().ToString() + " Days";
        lblConfirmDurStay.Text = txtdurstay.Value;
        if (DDLProcedure.SelectedIndex > 0)
        {
            lblPackageRate.Text = DDLProcedure.SelectedItem.Text + " :" + DDLPackageRate.SelectedItem.Text;
        }
        lblImplantName.Text = TxtImplant.Text.Trim();

        FillFileUploadedGridView();
        

    }
    
    private void FillFileUploadedGridView()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("uploadedfiles");
        dt.Columns.Add("remarks");

        string[] uploadFileArr = { LBLFile1.Text, LBLFile2.Text, LBLFile3.Text, LBLFile4.Text, LBLFile5.Text, LBLFile6.Text, LBLFile7.Text, LBLFile8.Text, LBLFile9.Text, LBLFile10.Text, LBLFile11.Text, LBLFile12.Text, LBLFile13.Text, LBLFile14.Text, LBLFile15.Text, LBLFile16.Text, LBLFile17.Text, LBLFile18.Text, LBLFile19.Text, LBLFile20.Text };
        string[] remarksArr = { txtremark1.Value, txtremark2.Value, txtremark3.Value, txtremark4.Value, txtremark5.Value, txtremark6.Value, txtremark7.Value, txtremark8.Value, txtremark9.Value, txtremark10.Value, txtremark11.Value, txtremark12.Value, txtremark13.Value, txtremark14.Value, txtremark15.Value, txtremark16.Value, txtremark17.Value, txtremark18.Value, txtremark19.Value, txtremark20.Value };
        for (int i = 0; i < uploadFileArr.Length; i++)
        {
            if (!((uploadFileArr[i] == null) || (uploadFileArr[i] == "")))
            {
                string[] tempArr =  { uploadFileArr[i], remarksArr[i] };
                dt.LoadDataRow(tempArr, true);
            }
        }
        GridViewShowUploadedFiles.DataSource = dt;
        GridViewShowUploadedFiles.DataBind();

    }    

    protected void BTNFileUpload_Click(object sender, EventArgs e)
    {
        
        FillFileUploadLabel();
    }

    private bool CheckExistingRefNo(string refNo)
    {
        OracleConnection conn = new OracleConnection(connectionString);
        string selectQuery = "SELECT REFNO FROM BROWSER WHERE REFNO = '" + refNo + "'";
        OracleCommand cmd = new OracleCommand(selectQuery, conn);
        OracleDataReader rdr = null;

        try
        {
            conn.Open();
            rdr = cmd.ExecuteReader();
            rdr.Read();

            if (rdr.HasRows)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        catch (Exception ex)
        {
            Response.Write("CheckExistingRefNo" + ex.Message);
            return false;
        }
        finally
        {
            if (rdr != null)
                rdr.Close();

            if (conn != null)
                conn.Close();
        }
    }

    private void FillFileUploadLabel()
    {

        string file_1 = LBLFile1.Text;
        string file_2 = LBLFile2.Text;
        string file_3 = LBLFile3.Text;
        string file_4 = LBLFile4.Text;
        string file_5 = LBLFile5.Text;
        string file_6 = LBLFile6.Text;
        string file_7 = LBLFile7.Text;
        string file_8 = LBLFile8.Text;
        string file_9 = LBLFile9.Text;
        string file_10 = LBLFile10.Text;
        string file_11 = LBLFile11.Text;
        string file_12 = LBLFile12.Text;
        string file_13 = LBLFile13.Text;
        string file_14 = LBLFile14.Text;
        string file_15 = LBLFile15.Text;
        string file_16 = LBLFile16.Text;
        string file_17 = LBLFile17.Text;
        string file_18 = LBLFile18.Text;
        string file_19 = LBLFile19.Text;
        string file_20 = LBLFile20.Text;

        string report1 = txtremark1.Value;
        string report2 = txtremark2.Value;
        string report3 = txtremark3.Value;
        string report4 = txtremark4.Value;
        string report5 = txtremark5.Value;
        string report6 = txtremark6.Value;
        string report7 = txtremark7.Value;
        string report8 = txtremark8.Value;
        string report9 = txtremark8.Value;
        string report10 = txtremark10.Value;
        string report11 = txtremark11.Value;
        string report12 = txtremark12.Value;
        string report13 = txtremark13.Value;
        string report14 = txtremark14.Value;
        string report15 = txtremark15.Value;
        string report16 = txtremark16.Value;
        string report17 = txtremark17.Value;
        string report18 = txtremark18.Value;
        string report19 = txtremark19.Value;
        string report20 = txtremark20.Value;

        string refNo = ViewState["refno"].ToString();
        DateTime currentDT = DateTime.Now;

        //string currentDTString = currentDT.Month.ToString() + currentDT.Day.ToString() + currentDT.Year.ToString() + currentDT.Hour.ToString() + currentDT.Minute.ToString() + currentDT.Second.ToString() + currentDT.Millisecond.ToString();
        //string currentDTString = currentDT.Month.ToString() + currentDT.Day.ToString();
       
        string SaveLocationDir = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download  
        LBLFileUPErr.Text = "";
        HtmlInputFile[] FileCtrl = new HtmlInputFile[20] { File1, File2, File3, File4, File5, File6, File7, File8, File9, File10, File11, File12, File13, File14, File15, File16, File17, File18, File19, File20 };
        Label[] FilelLbl = new Label[20] { LBLFile1, LBLFile2, LBLFile3, LBLFile4, LBLFile5, LBLFile6, LBLFile7, LBLFile8, LBLFile9, LBLFile10, LBLFile11, LBLFile12, LBLFile13, LBLFile14, LBLFile15, LBLFile16, LBLFile17, LBLFile18, LBLFile19, LBLFile20 };

        string message = "";
        int last = 0;
        int length = 0;
        string localPath = "";
        string SaveLocation = "";

        int noOfFiles = 0;
        for (int i = 0; i < 20; i++)
        {
            if (FileCtrl[i].PostedFile.FileName.Length > 0)
            {
                message = System.IO.Path.GetFileName(FileCtrl[i].PostedFile.FileName);
                //if (message.Contains("&"))
                //{
                //    message = message.Replace("&", "_");
                //}
                message = objUnZipFile.ReplaceSpecialCharacters(message);

                if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < UploadFileMaxSize))
                {
                    last = message.LastIndexOf(@"\");
                    length = message.Length;
                    localPath = message.Substring(last + 1, (length - last) - 1);
                    FilelLbl[i].Text = localPath;
                    SaveLocation = SaveLocationDir + refNo + "_" + localPath;
                    FileCtrl[i].PostedFile.SaveAs(SaveLocation);
                    recordUploadedFiles[i + 1] = refNo + "_" + localPath;
                    noOfFiles++;
                    
                }
                else
                {
                    LBLFileUPErr.Text = "File " + message + " At S.NO:" + (i + 1) + " Cannot be Upload...Size Should be Less Than " + Uploadinmb + " MB !";                  
                }
            }
        }

        if (noOfFiles > 0)
        {
            LblFileUpMsg.Text =noOfFiles+ "Files has been Uploaded !!";
        }

        //# region File Upload

        //string errormsg = "File Size Should be Less Than 4MB !";
        //LBLFileUPErr.Text = "";
        //if (File1.PostedFile.FileName.Length > 0)
        //{
        //    if ((File1.PostedFile.ContentLength > 0) && (File1.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile1.Text = File1.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File1.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;
        //        File1.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file1,report1,";
        //        recordUploadedFiles[1] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File2.PostedFile.FileName.Length > 0)
        //{
        //    if ((File2.PostedFile.ContentLength > 0) && (File2.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile2.Text = File2.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File2.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File2.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file2,report2,";
        //        recordUploadedFiles[2] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File3.PostedFile.FileName.Length > 0)
        //{
        //    if ((File3.PostedFile.ContentLength > 0) && (File3.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile3.Text = File3.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File3.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File3.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file3,report3,";
        //        recordUploadedFiles[3] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}

        //if (File4.PostedFile.FileName.Length > 0)
        //{
        //    if ((File4.PostedFile.ContentLength > 0) && (File4.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile4.Text = File4.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File4.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File4.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file4,report4,";
        //        recordUploadedFiles[4] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File5.PostedFile.FileName.Length > 0)
        //{
        //    if ((File5.PostedFile.ContentLength > 0) && (File5.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile5.Text = File5.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File5.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File5.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file5,report5,";
        //        recordUploadedFiles[5] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File6.PostedFile.FileName.Length > 0)
        //{
        //    if ((File6.PostedFile.ContentLength > 0) && (File6.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile6.Text = File6.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File6.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File6.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file6,report6,";
        //        recordUploadedFiles[6] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File7.PostedFile.FileName.Length > 0)
        //{
        //    if ((File7.PostedFile.ContentLength > 0) && (File7.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile7.Text = File7.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File7.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File7.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file7,report7,";
        //        recordUploadedFiles[7] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File8.PostedFile.FileName.Length > 0)
        //{
        //    if ((File8.PostedFile.ContentLength > 0) && (File8.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile8.Text = File8.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File8.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File8.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file8,report8,";
        //        recordUploadedFiles[8] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File9.PostedFile.FileName.Length > 0)
        //{
        //    if ((File9.PostedFile.ContentLength > 0) && (File9.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile9.Text = File9.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File9.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File9.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file9,report9,";
        //        recordUploadedFiles[9] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File10.PostedFile.FileName.Length > 0)
        //{
        //    if ((File10.PostedFile.ContentLength > 0) && (File10.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile10.Text = File10.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File10.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File10.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file10,report10,";
        //        recordUploadedFiles[10] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File11.PostedFile.FileName.Length > 0)
        //{
        //    if (File11.PostedFile.ContentLength > 0 && (File11.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile11.Text = File11.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File11.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File11.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file11,report11,";
        //        recordUploadedFiles[11] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File12.PostedFile.FileName.Length > 0)
        //{
        //    if ((File12.PostedFile.ContentLength > 0) && (File12.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile12.Text = File12.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File12.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File12.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file12,report12,";
        //        recordUploadedFiles[12] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File13.PostedFile.FileName.Length > 0)
        //{
        //    if ((File13.PostedFile.ContentLength > 0) && (File13.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile13.Text = File13.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File13.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File13.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file13,report13,";
        //        recordUploadedFiles[13] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File14.PostedFile.FileName.Length > 0)
        //{
        //    if ((File14.PostedFile.ContentLength > 0) && (File14.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile14.Text = File14.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File14.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File14.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file14,report14,";
        //        recordUploadedFiles[14] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File15.PostedFile.FileName.Length > 0)
        //{
        //    if ((File15.PostedFile.ContentLength > 0) && (File15.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile15.Text = File15.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File15.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File15.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file15,report15,";
        //        recordUploadedFiles[15] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File16.PostedFile.FileName.Length > 0)
        //{
        //    if ((File16.PostedFile.ContentLength > 0) && (File16.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile16.Text = File16.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File16.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File16.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file16,report16,";
        //        recordUploadedFiles[16] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File17.PostedFile.FileName.Length > 0)
        //{
        //    if ((File17.PostedFile.ContentLength > 0) && (File17.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile17.Text = File17.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File17.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File17.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file17,report17,";
        //        recordUploadedFiles[17] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File18.PostedFile.FileName.Length > 0)
        //{
        //    if ((File18.PostedFile.ContentLength > 0) && (File18.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile18.Text = File18.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File18.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File18.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file18,report18,";
        //        recordUploadedFiles[18] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File19.PostedFile.FileName.Length > 0)
        //{
        //    if ((File19.PostedFile.ContentLength > 0) && (File19.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile19.Text = File19.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File19.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File19.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "f
        //        recordUploadedFiles[19] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //if (File20.PostedFile.FileName.Length > 0)
        //{
        //    if ((File20.PostedFile.ContentLength > 0) && (File20.PostedFile.ContentLength < UploadFileMaxSize))
        //    {
        //        LBLFile20.Text = File20.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File20.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        string SaveLocation = SaveLocationDir + refNo + "_" + localPath;

        //        File20.PostedFile.SaveAs(SaveLocation);
        //        //parameterList += "file20,report20";
        //        recordUploadedFiles[20] = refNo + "_" + localPath;
        //    }
        //    else
        //    {
        //        LBLFileUPErr.Text = errormsg;
        //    }
        //}
        //#endregion

        ViewState["recordUploadedFiles"] = recordUploadedFiles;
        //ViewState["recordUploadedFilesIndex"] = recordUploadedFilesIndex;


    }

    public string SetActiveTab
    {
        set
        {
            activeTabIndex = (int)(Convert.ChangeType(value, typeof(int)));

        }
    }

    void button1_Click(object sender, EventArgs e)
    {

    }

    void menuTabs1_MenuItemClick(object sender, MenuEventArgs e)
    {        
            if (ddlsex.SelectedValue.ToLower() == "male")
            {
                MaternityDetailsTable.Visible = false;
                ConfirmMaternityTable.Visible = false;
            }
            else
            {
                MaternityDetailsTable.Visible = true ;
                ConfirmMaternityTable.Visible = true;
            }
      
    }

    protected void menuTabs_MenuItemClick(object sender, MenuEventArgs e)
    {
        MultiView1.ActiveViewIndex = Int32.Parse(menuTabs1.SelectedValue);
        //activeTabIndex++;
        activeTabIndex = Int32.Parse(menuTabs1.SelectedValue);

        if (MultiView1.ActiveViewIndex == 2)
        {
            if (ddltpa.SelectedIndex > 0)
            {                
                FillProceedureDescriptionDDL();
            }
            else
            {
                DDLProcedure.Enabled = false;
                DDLPackageRate.Enabled = false;
            }
        } 
    }

    protected void ValidateTpaNameAndZone()
    {
        if (ddltpa.SelectedIndex == 0)
        {
            Response.Write("<script>window.alert('Please select a TPA')</script>");
            MultiView1.ActiveViewIndex--;
            activeTabIndex = MultiView1.ActiveViewIndex;
            menuTabs1.Items[activeTabIndex].Selected = true;
        }
        else if (DDLtpaZone.SelectedIndex==0)
        {
            Response.Write("<script>window.alert('Please select a TPA Zone')</script>");
            MultiView1.ActiveViewIndex--;
            activeTabIndex = MultiView1.ActiveViewIndex;
            menuTabs1.Items[activeTabIndex].Selected = true;
        }
    }

    //private void postPreAuth(string nextRefNo, string TPACode, string hospName, string Userid, string requestDT, string hospCode, decimal ap, string timediff)
    //{
    //    String progID;
     
    //    com.healthsprint.hsint.WebCOM iweb;
        
    //    StringWriter writer;
    //    XmlSerializer ser;
    //    PreAuth pAuth = new PreAuth();

    //    try
    //    {

    //        pAuth.InstrumentType = "preauth";
    //        pAuth.REFNO_Var = nextRefNo;
    //        pAuth.PR_NAME_Var = lblConfirmPName.Text;
    //        pAuth.PR_SEX_Var = lblConfirmSex.Text;
    //        pAuth.PR_CORP_Var = lblConfirmCorporate.Text;
    //        pAuth.PR_CORPID_Var = lblConfirmCID.Text;
    //        pAuth.PR_TPA_Var = lblConfirmTPA.Text;
    //        pAuth.PR_TPAID_Var = lblConfirmTPAID.Text;
    //        pAuth.PR_MOBILE_Var = lblConfirmMobile.Text;
    //        pAuth.PR_POLTYPE_Var = lblConfirmPolType.Text;
    //        pAuth.PR_POLNO_Var = lblConfirmPolNo.Text;
    //        pAuth.USERID_Var = Userid;
    //        pAuth.DATETIME_Var = requestDT;
    //        pAuth.PR_ADD_Var = lblConfirmAddr.Text;
    //        pAuth.PR_MAILID_Var = lblConfirmMail.Text;
    //        pAuth.EMPLOYEENAME_Var = lblConfirmEmpName.Text;
    //        pAuth.RELATION_Var = lblConfirmRelation.Text;
    //        pAuth.TPACODE_Var = TPACode;
    //        pAuth.PR_AGE_Var = lblConfirmAge.Text;
    //        pAuth.CITY_Var = CityTB.Text;
    //        pAuth.COUNTRY_Var = CountryTB.Text;
    //        pAuth.POSTCODE_Var = PostalCodeTB.Text;
    //        pAuth.TPAZONE_Var = LBLconfirmTPAZone.Text;




    //        pAuth.IP_OPNO_Var = TXTIPNum.Value;
    //        pAuth.ADAILMENT_Var = lblConfirmAail.Text;
    //        pAuth.DURADALIMENT_Var = lblConfirmDurPAil.Text;
    //        pAuth.EARHISOFAILMENT_Var = lblConfirmEHPail.Text;
    //        pAuth.RELAVENTCLINFIND_Var = lblConfirmRCF.Text;
    //        pAuth.ANYPREDIS_Var = lblConfirmCompPreDisease.Text;
    //        pAuth.PDIAGNOSIS1_Var = lblConfirmProDiag1.Text;
    //        pAuth.ICD1_Var = lblConfirmICD1.Text;
    //        pAuth.PDIAGNOSIS2_Var = lblConfirmProDiag2.Text;
    //        pAuth.ICD2_Var = lblConfirmICD2.Text;
    //        pAuth.PDIAGNOSIS3_Var = lblConfirmProDiag3.Text;
    //        pAuth.ICD3_Var = lblConfirmICD3.Text;
    //        pAuth.PDIAGNOSIS4_Var = lblConfirmProDiag4.Text;
    //        pAuth.ICD4_Var = lblConfirmICD4.Text;
    //        pAuth.PDIAGNOSIS5_Var = lblConfirmProDiag5.Text;
    //        pAuth.ICD5_Var = lblConfirmICD5.Text;
    //        pAuth.INVESTIGATION_Var = lblConfirmInvestigation.Text;
    //        pAuth.CPTCODE1_Var = lblConfirmCPT1.Text;
    //        pAuth.INTENSIVECARE_Var = lblConfirmIntensive.Text;
    //        pAuth.CPTCODE2_Var = lblConfirmCPT2.Text;
    //        pAuth.MEDICALMANGEMENT_Var = lblConfirmMedical.Text;
    //        pAuth.CPTCODE3_Var = lblConfirmCPT3.Text;
    //        pAuth.SURGICALMANAGEMENT_Var = lblConfirmSurgical.Text;
    //        pAuth.CPTCODE4_Var = lblConfirmCPT4.Text;
    //        pAuth.PROPOSEDOTHERS_Var = lblConfirmOthers1.Text;
    //        pAuth.CPTCODE5_Var = lblConfirmCPT5.Text;
    //        pAuth.BP_Var = lblConfirmBP.Text;
    //        pAuth.CSV_Var = lblConfirmCSV.Text;
    //        pAuth.PA_Var = lblConfirmPA.Text;
    //        pAuth.RS_Var = lblConfirmRS.Text;
    //        pAuth.HYPERTENSION_Var = lblConfirmHyper.Text;
    //        pAuth.DIABETICS_Var = lblConfirmDiabetes.Text;
    //        pAuth.HEARTDISEASE_Var = lblConfirmHeartDisease.Text;
    //        pAuth.COPD_Var = lblConfirmCOPD.Text;
    //        pAuth.ASTHMA_Var = lblConfirmAsthma.Text;
    //        pAuth.STD_Var = lblConfirmSTD.Text;
    //        pAuth.PREOTHERS_Var = lblConfirmOthers.Text;
    //        pAuth.CAUSEOFINJURY_Var = LBLConfirmCauseOfInjury.Text;
    //        pAuth.DATEOFINJURY_Var = LBLConfirmDateOfAccident.Text;
    //        pAuth.FIR_Var = LBLConfirmFIR.Text;
    //        pAuth.ALCOHOL_DRUGS_Var = LBLConfirmAlcoholDrug.Text;
    //        pAuth.G_Var = LBLMaternityG.Text;
    //        pAuth.P_Var = LBLMaternityP.Text;
    //        pAuth.L_Var = LBLMaternityL.Text;
    //        pAuth.A_Var = LBLMaternityA.Text;
    //        pAuth.LMP_Var = LBLMaternityLMP.Text;
    //        pAuth.EDD_Var = LBLMaternityEDD.Text;
    //        pAuth.EXPECTED_Var = LBLMaternityExpected.Text;
            

    //        pAuth.ADATE_Var = lblConfirmADate.Text;
    //        pAuth.DDATE_Var = lblConfirmDDate.Text;
    //        pAuth.DURSTAY_Var = lblConfirmDurStay.Text;
    //        pAuth.ROOMTYPE_Var = TxtRoomType.Value;
    //        pAuth.ROOMRENT_Var = lblConfirmRRent.Text;
    //        pAuth.MEDICINE_Var = lblConfirmMedicine.Text;
    //        pAuth.SEREXPENCIES_Var = lblConfirmSurgicalExpen.Text;
    //        pAuth.TREATDOCTOR_Var = lblConfirmDoctor.Text;
    //        pAuth.DOCPHNNO_Var = lblConfirmDPhone.Text;
    //        pAuth.HOSPREQUEST_Var = lblConfirmRequestType.Text;
    //        pAuth.DOCFEES_Var = lblConfirmDFee.Text;
    //        pAuth.INVCHARGES_Var = lblConfirmICharge.Text;
    //        pAuth.OTHERS_Var = lblConfirmOthersExpense.Text;
    //        pAuth.TREATMENTCOST_Var = lblConfirmTCost.Text;
    //        pAuth.TCINWORDS_Var = lblConfirmCInWords.Text;
    //        pAuth.HOSPNAME_Var = hospName;
    //        pAuth.CASESHEET_Var = lblConfirmCaseSheet.Text;
    //        pAuth.PATIENTID_Var = lblConfirmRegistrationNo.Text;
    //        pAuth.HOSPCLAIMREQ_Var = "UNSUBMITTED";
    //        pAuth.HIST_TABLE_SIZE_Var = "1";



    //        pAuth.FILE1_Var = recordUploadedFiles[1];
    //        pAuth.FILE2_Var = recordUploadedFiles[2];
    //        pAuth.FILE3_Var = recordUploadedFiles[3];
    //        pAuth.FILE4_Var = recordUploadedFiles[4];
    //        pAuth.FILE5_Var = recordUploadedFiles[5];
    //        pAuth.FILE6_Var = recordUploadedFiles[6];
    //        pAuth.FILE7_Var = recordUploadedFiles[7];
    //        pAuth.FILE8_Var = recordUploadedFiles[8];
    //        pAuth.FILE9_Var = recordUploadedFiles[9];
    //        pAuth.FILE10_Var = recordUploadedFiles[10];
    //        pAuth.FILE11_Var = recordUploadedFiles[11];
    //        pAuth.FILE12_Var = recordUploadedFiles[12];
    //        pAuth.FILE13_Var = recordUploadedFiles[13];
    //        pAuth.FILE14_Var = recordUploadedFiles[14];
    //        pAuth.FILE15_Var = recordUploadedFiles[15];
    //        pAuth.FILE16_Var = recordUploadedFiles[16];
    //        pAuth.FILE17_Var = recordUploadedFiles[17];
    //        pAuth.FILE18_Var = recordUploadedFiles[18];
    //        pAuth.FILE19_Var = recordUploadedFiles[19];
    //        pAuth.FILE20_Var = recordUploadedFiles[20];
    //        pAuth.REMARKS1_Var = txtremark1.Value;
    //        pAuth.REMARKS2_Var = txtremark2.Value;
    //        pAuth.REMARKS3_Var = txtremark3.Value;
    //        pAuth.REMARKS4_Var = txtremark4.Value;
    //        pAuth.REMARKS5_Var = txtremark5.Value;
    //        pAuth.REMARKS6_Var = txtremark6.Value;
    //        pAuth.REMARKS7_Var = txtremark7.Value;
    //        pAuth.REMARKS8_Var = txtremark8.Value;
    //        pAuth.REMARKS9_Var = txtremark9.Value;
    //        pAuth.REMARKS10_Var = txtremark10.Value;
    //        pAuth.REMARKS11_Var = txtremark11.Value;
    //        pAuth.REMARKS12_Var = txtremark12.Value;
    //        pAuth.REMARKS13_Var = txtremark13.Value;
    //        pAuth.REMARKS14_Var = txtremark14.Value;
    //        pAuth.REMARKS15_Var = txtremark15.Value;
    //        pAuth.REMARKS16_Var = txtremark16.Value;
    //        pAuth.REMARKS17_Var = txtremark17.Value;
    //        pAuth.REMARKS18_Var = txtremark18.Value;
    //        pAuth.REMARKS19_Var = txtremark19.Value;
    //        pAuth.REMARKS20_Var = txtremark20.Value;

    //        pAuth.PREAUTHSTATUS_Var = lblConfirmRequestType.Text;  //at hospital       
    //        pAuth.TPARESPONSE_Var = null;                          //at hospital
    //        pAuth.APPAMOUNT_Var = 0.00;                            //at hospital
    //        pAuth.APPAMOUNTWORDS_Var = "";                         //at hospital      
    //        pAuth.TOTALAPPAMOUNT_Var = 0.00;                        //at hospital
    //        pAuth.HOSPCODE_Var = hospCode;
    //        pAuth.TIMEDIFF_Var = timediff;



    //        writer = new StringWriter();
    //        ser = new XmlSerializer(pAuth.GetType());
    //        ser.Serialize(writer, pAuth);


    //        progID = "com.healthsprint.hsint.WebCOM";

    //        // iweb = (IWebCOM)Marshal.BindToMoniker("queue:FormatName=DIRECT=OS:health\\PRIVATE$\\WebCOM/new:" + progID);
    //        //iweb = (com.healthsprint.hsint.IWebCOM)Marshal.BindToMoniker("queue:formatName=DIRECT=TCP:192.168.1.16\\PRIVATE$\\WebCOM/new:" + progID);
    //        iweb = new com.healthsprint.hsint.WebCOM();
    //        iweb.postPreAuth(TPACode, writer.ToString());
    //        //Response.Write(writer.ToString());
    //        //Marshal.ReleaseComObject(iweb);

    //    }
    //    catch (System.Exception ex)
    //    {
    //        throw (ex);

    //        Response.Write(ex.ToString());
    //    }

    //}

    protected bool FinalValidation()
    {
        if (txtpname.Value.Trim().Length < 1)
        {
            Session["msg"] = "Please Enter Patient Name !";
            return false;
        }
        else if(txtage.Value.Trim().Length < 1)
        {
            Session["msg"] = "Please Enter Age !";
            return false;
        }
        else if (ddltpa.SelectedIndex == 0)
        {
            Session["msg"] = "Please Select a TPA !";
            return false;
        }
        else if (DDLtpaZone.SelectedIndex == 0)
        {
            Session["msg"] = "Please Select a TPA Zone !";
            return false;
        }
        else if (txtailment.Value.Trim().Length < 1)
        {
            Session["msg"] = "Please Enter Admission Ailment !";
            return false;
        }
        else if (txtFromDate.Value.Trim().Length < 1)
        {
            Session["msg"] = "Please Enter From Date !";
            return false;
        }
        else if(txtToDate.Value.Trim().Length < 1)
        {
            Session["msg"] = "Please Enter To Date !";
            return false;
        }
        else if(TxtRoomType.Value.Trim().Length < 1)
        {
            Session["msg"] = "Please Enter Room Type !";
            return false;
        }
        else if (txtdoctor.Text.Trim().Length < 1)
        {
            Session["msg"] = "Please Enter Treating Doctor !";
            return false;
        }
        else if(numver.Value.Trim().Length < 1)
        {
            Session["msg"] = "Please Enter Treatment Cost !";
            return false;
        }
        else
        {
            return true;
        }
        
    }

    private void FillProceedureDescriptionDDL()
    {
        DDLProcedure.Items.Clear();
        DDLPackageRate.Items.Clear();
        string payercode = ddltpa.SelectedValue.ToString();
        string providercode = Session["entitycode"].ToString();
        if (ddltpa.SelectedIndex > 0)
        {
            string ConnectionString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
            OracleConnection oCon = new OracleConnection(connectionString);
            string selectQuery = "";
            selectQuery = "select rateorder from PACKAGERATE_DATA1 WHERE PAYER='" + payercode + "' and PROVIDER='" + providercode + "'";
            OracleCommand cmd = new OracleCommand(selectQuery, oCon);
            oCon.Open();
            OracleDataReader odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                DDLProcedure.Enabled = true;
                selectQuery = "SELECT procedurecode,procedure_description FROM PACKAGEDESCRIPTION WHERE PAYERCODE='" + payercode + "' ORDER BY procedurecode asc";

                OracleDataAdapter oAdpt = new OracleDataAdapter(selectQuery, oCon);
                DataTable oDt = new DataTable();
                oAdpt.Fill(oDt);
                if (oDt.Rows.Count < 1)
                {
                    selectQuery = "SELECT procedurecode,procedure_description FROM PACKAGEDESCRIPTION WHERE PAYERCODE='All' ORDER BY procedurecode asc";
                    oAdpt = new OracleDataAdapter(selectQuery, oCon);
                    oAdpt.Fill(oDt);
                }

                DDLProcedure.DataSource = oDt;

                DDLProcedure.DataTextField = Convert.ToString(oDt.Columns["procedure_description"]);
                DDLProcedure.DataValueField = Convert.ToString(oDt.Columns["procedurecode"]);
                DDLProcedure.DataBind();
                DDLProcedure.Items.Insert(0, "Select");
                
            }
            else
            {
                DDLProcedure.Enabled = false;
                DDLPackageRate.Enabled = false;
            }
            
        }
        
    }

    protected void DDLProcedure_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (DDLProcedure.SelectedIndex > 0)
        {
            DDLPackageRate.Enabled = true;
            string payercode = ddltpa.SelectedValue.ToString();
            string providercode = Session["entitycode"].ToString();
            string proceedurecode = DDLProcedure.SelectedValue.ToString();
            int codeno = Convert.ToInt32(proceedurecode.Substring(1, proceedurecode.Length - 1));
            string ConnectionString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
            OracleConnection oCon = new OracleConnection(connectionString);
            string selectQuery = "";
            if (codeno < 1700)
            {
                selectQuery = "SELECT " + proceedurecode + " FROM PACKAGERATE_DATA1 WHERE PAYER='" + payercode + "' AND PROVIDER='" + providercode + "' ORDER BY RATEORDER ASC";
            }
            else
            {
                selectQuery = "SELECT " + proceedurecode + " FROM PACKAGERATE_DATA2 WHERE PAYER='" + payercode + "' AND PROVIDER='" + providercode + "' ORDER BY RATEORDER ASC";
            }

            OracleDataAdapter oAdpt = new OracleDataAdapter(selectQuery, oCon);
            DataTable oDt = new DataTable();
            oAdpt.Fill(oDt);
            DDLPackageRate.DataSource = oDt;
            DDLPackageRate.DataTextField = Convert.ToString(oDt.Columns[0]);
            DDLPackageRate.DataValueField = Convert.ToString(oDt.Columns[0]);
            DDLPackageRate.DataBind();
        }
        else
        {
            DDLPackageRate.Items.Clear();
            DDLPackageRate.Enabled = false;
        }
    }



    protected void btnsearch_ServerClick(object sender, ImageClickEventArgs e)
    {
        string btnid = ((ImageButton)sender).ID.ToString().Trim();
        string id = "";
        string searchstr = "";
        switch (btnid)
        {
            case "ImageButton1":
                searchstr = TxtICD1.Text;
                id = "1";
                TxtICD1.Text = "  ";
                break;
            case "ImageButton2":
                searchstr = TxtICD2.Text;
                id = "2";
                TxtICD2.Text = "  ";
                break;
            case "ImageButton3":
                searchstr = TxtICD3.Text;
                id = "3";
                TxtICD3.Text = "  ";
                break;
            case "ImageButton4":
                searchstr = TxtICD4.Text;
                id = "4";
                TxtICD4.Text = "  ";
                break;
            case "ImageButton5":
                searchstr = TxtICD5.Text;
                id = "5";
                TxtICD5.Text = "  ";
                break;

        }

        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../../../hComm/HISGetICDCode.aspx?icd1=" + searchstr + "&id=" + id + "&parentid=2','popup_window','menubar=0,scrollbars=1,resizable=0,height=600,width=900');popup_window.focus();", true);

    }   

    protected void btnsearch_ServerClick1(object sender, ImageClickEventArgs e)
    {

        string btnid = ((ImageButton)sender).ID.ToString().Trim();
        string id = "";
        string searchstr = "";
        switch (btnid)
        {
            case "ImageButton6":
                searchstr = TxtCPT1.Text;
                id = "1";
                TxtCPT1.Text = "  ";
                break;
            case "ImageButton7":
                searchstr = TxtCPT2.Text;
                id = "2";
                TxtCPT2.Text = "  ";
                break;
            case "ImageButton8":
                searchstr = TxtCPT3.Text;
                id = "3";
                TxtCPT3.Text = "  ";
                break;
            case "ImageButton9":
                searchstr = TxtCPT4.Text;
                id = "4";
                TxtCPT4.Text = "  ";
                break;
            case "ImageButton10":
                searchstr = TxtCPT5.Text;
                id = "5";
                TxtCPT5.Text = "  ";
                break;

        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../../../hComm/HISCPTCode.aspx?cpt=" + searchstr + "&id=" + id + "&parentid=2','popup_window','menubar=0,scrollbars=1,resizable=0,height=600,width=900');popup_window.focus();", true);

    }

    
}
