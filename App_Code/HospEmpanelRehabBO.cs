//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

///// <summary>
///// Summary description for HospEmpanelRehabBO
///// </summary>
//public class HospEmpanelRehabBO
//{
//    #region CONSTRUCTOR
//    public HospEmpanelRehabBO()
//    {
//        //
//        // TODO: Add constructor logic here
//        //
//    }
//    #endregion

//    #region PRIVATE VARIABLE
//    private string _REFNO = string.Empty;
//    private long _HID = 0;

//    //#region fileupload
//    //private string _PDF1 = string.Empty;
//    //private string _PDF2 = string.Empty;
//    //private string _PDF3 = string.Empty;
//    //private string _PDF4 = string.Empty;
//    //private string _PDF5 = string.Empty;
//    //private string _PDF6 = string.Empty;
//    //private string _PDF7 = string.Empty;
//    //private string _PDF8 = string.Empty;
//    //#endregion

//    #region Rehabilitation Therapy Eligibility
//    private string _Elig_Society_NGO = string.Empty;
//    private string _Elig_Dept_Rehab = string.Empty;
//    private string _Elig_expe_specf_domain = string.Empty;
//    #endregion

//    #region Doc For Eligibility
//    private string _DocElig_Society_8A = string.Empty;
//    private string _DocElig_list_benf = string.Empty;
//    private string _DocElig_anna_report = string.Empty;
//    private string _DocElig_Det_Infra = string.Empty;
//    private string _DocElig_Det_Staff = string.Empty;
//    #endregion

//    #region Infra Requirement
//    private string _InfraReq_En_Wait = string.Empty;
//    private string _InfraReq_Psy_Assess = string.Empty;
//    private string _InfraReq_Child_Frd = string.Empty;
//    private string _InfraReq_Dis_Brd = string.Empty;
//    private string _InfraReq_Gender_Specf = string.Empty;
//    private string _InfraReq_Ply_Area = string.Empty;
//    private string _InfraReq_Ramp = string.Empty;
//    private string _InfraReq_speak_sys = string.Empty;
//    private string _InfraReq_Fir_Safe = string.Empty;
//    private string _InfraReq_Sep_Therapy = string.Empty;
//    private string _InfraReq_Age_Chair = string.Empty;
//    private string _InfraReq_Cupboards = string.Empty;
//    private string _InfraReq_Flooring = string.Empty;
//    private string _InfraReq_Height = string.Empty;
//    private string _InfraReq_Racks = string.Empty;
//    private string _InfraReq_Signages = string.Empty;
//    private string _InfraReq_Water = string.Empty;
//    private string _InfraReq_Recent_Fire = string.Empty;
//    #endregion

//    #region Rehabilitation Staff
//    private string _Reh_Staf_MD_PMR = string.Empty;
//    private string _Reh_Staf_Occup = string.Empty;
//    private string _Reh_Staf_spl_edu = string.Empty;
//    private string _Reh_Staf_Med_Doc = string.Empty;
//    private string _Reh_Staf_Neuro = string.Empty;
//    private string _Reh_Staf_physio = string.Empty;
//    private string _Reh_Staf_speech_lang = string.Empty;
//    private string _Reh_Staf_vocat = string.Empty;
//    private string _Reh_Staf_Paedi = string.Empty;
//    #endregion

//    #region Other staff
//    private string _Othe_Staf_un_Head = string.Empty;
//    private string _Othe_Staf_clr_Staf = string.Empty;
//    private string _Othe_Staf_securt = string.Empty;
//    private string _Othe_Staf_Soc_Wrk = string.Empty;
//    private string _Othe_Staf_HusKeep = string.Empty;
//    #endregion   

//    #endregion

//    #region PUBLIC PROPERTIES
//    public string REFNO
//    {
//        get { return _REFNO; }
//        set { _REFNO = value; }
//    }
//    public long HID
//    {
//        get { return _HID; }
//        set { _HID = value; }
//    }

//    //#region fileupload

//    //public string PDF1
//    //{
//    //    get { return _PDF1; }
//    //    set { _PDF1 = value; }
//    //}

//    //public string PDF2
//    //{
//    //    get { return _PDF2; }
//    //    set { _PDF2 = value; }
//    //}

//    //public string PDF3
//    //{
//    //    get { return _PDF3; }
//    //    set { _PDF3 = value; }
//    //}

//    //public string PDF4
//    //{
//    //    get { return _PDF4; }
//    //    set { _PDF4 = value; }
//    //}

//    //public string PDF5
//    //{
//    //    get { return _PDF5; }
//    //    set { _PDF5 = value; }
//    //}

//    //public string PDF6
//    //{
//    //    get { return _PDF6; }
//    //    set { _PDF6 = value; }
//    //}

//    //public string PDF7
//    //{
//    //    get { return _PDF7; }
//    //    set { _PDF7 = value; }
//    //}

//    //public string PDF8
//    //{
//    //    get { return _PDF8; }
//    //    set { _PDF8 = value; }
//    //}
//    //#endregion

//    #region Rehabilitation Therapy Eligibility
//    public string Elig_Society_NGO
//    {
//        get { return _Elig_Society_NGO; }
//        set { _Elig_Society_NGO = value; }
//    }

//    public string Elig_Dept_Rehab
//    {
//        get { return _Elig_Dept_Rehab; }
//        set { _Elig_Dept_Rehab = value; }
//    }

//    public string Elig_expe_specf_domain
//    {
//        get { return _Elig_expe_specf_domain; }
//        set { _Elig_expe_specf_domain = value; }
//    }
//    #endregion

//    #region Doc For Eligibility
//    public string DocElig_Society_8A
//    {
//        get { return _DocElig_Society_8A; }
//        set { _DocElig_Society_8A = value; }
//    }

//    public string DocElig_list_benf
//    {
//        get { return _DocElig_list_benf; }
//        set { _DocElig_list_benf = value; }
//    }

//    public string DocElig_anna_report
//    {
//        get { return _DocElig_anna_report; }
//        set { _DocElig_anna_report = value; }
//    }

//    public string DocElig_Det_Infra
//    {
//        get { return _DocElig_Det_Infra; }
//        set { _DocElig_Det_Infra = value; }
//    }

//    public string DocElig_Det_Staff
//    {
//        get { return _DocElig_Det_Staff; }
//        set { _DocElig_Det_Staff = value; }
//    }

//    #endregion

//    #region Infra Requirement
//    public string InfraReq_En_Wait
//    {
//        get { return _InfraReq_En_Wait; }
//        set { _InfraReq_En_Wait = value; }
//    }
//    public string InfraReq_Psy_Assess
//    {
//        get { return _InfraReq_Psy_Assess; }
//        set { _InfraReq_Psy_Assess = value; }
//    }
//    public string InfraReq_Child_Frd
//    {
//        get { return _InfraReq_Child_Frd; }
//        set { _InfraReq_Child_Frd = value; }
//    }
//    public string InfraReq_Dis_Brd
//    {
//        get { return _InfraReq_Dis_Brd; }
//        set { _InfraReq_Dis_Brd = value; }
//    }
//    public string InfraReq_Gender_Specf
//    {
//        get { return _InfraReq_Gender_Specf; }
//        set { _InfraReq_Gender_Specf = value; }
//    }
//    public string InfraReq_Ply_Area
//    {
//        get { return _InfraReq_Ply_Area; }
//        set { _InfraReq_Ply_Area = value; }
//    }
//    public string InfraReq_Ramp
//    {
//        get { return _InfraReq_Ramp; }
//        set { _InfraReq_Ramp = value; }
//    }
//    public string InfraReq_speak_sys
//    {
//        get { return _InfraReq_speak_sys; }
//        set { _InfraReq_speak_sys = value; }
//    }
//    public string InfraReq_Fir_Safe
//    {
//        get { return _InfraReq_Fir_Safe; }
//        set { _InfraReq_Fir_Safe = value; }
//    }
//    public string InfraReq_Sep_Therapy
//    {
//        get { return _InfraReq_Sep_Therapy; }
//        set { _InfraReq_Sep_Therapy = value; }
//    }
//    public string InfraReq_Age_Chair
//    {
//        get { return _InfraReq_Age_Chair; }
//        set { _InfraReq_Age_Chair = value; }
//    }
//    public string InfraReq_Cupboards
//    {
//        get { return _InfraReq_Cupboards; }
//        set { _InfraReq_Cupboards = value; }
//    }
//    public string InfraReq_Flooring
//    {
//        get { return _InfraReq_Flooring; }
//        set { _InfraReq_Flooring = value; }
//    }
//    public string InfraReq_Height
//    {
//        get { return _InfraReq_Height; }
//        set { _InfraReq_Height = value; }
//    }
//    public string InfraReq_Racks
//    {
//        get { return _InfraReq_Racks; }
//        set { _InfraReq_Racks = value; }
//    }
//    public string InfraReq_Signages
//    {
//        get { return _InfraReq_Signages; }
//        set { _InfraReq_Signages = value; }
//    }
//    public string InfraReq_Water
//    {
//        get { return _InfraReq_Water; }
//        set { _InfraReq_Water = value; }
//    }
//    public string InfraReq_Recent_Fire
//    {
//        get { return _InfraReq_Recent_Fire; }
//        set { _InfraReq_Recent_Fire = value; }
//    }
//    #endregion

//    #region Rehabilitation Staff
//    public string Reh_Staf_MD_PMR
//    {
//        get { return _Reh_Staf_MD_PMR; }
//        set { _Reh_Staf_MD_PMR = value; }
//    }
//    public string Reh_Staf_Occup
//    {
//        get { return _Reh_Staf_Occup; }
//        set { _Reh_Staf_Occup = value; }
//    }
//    public string Reh_Staf_spl_edu
//    {
//        get { return _Reh_Staf_spl_edu; }
//        set { _Reh_Staf_spl_edu = value; }
//    }
//    public string Reh_Staf_Med_Doc
//    {
//        get { return _Reh_Staf_Med_Doc; }
//        set { _Reh_Staf_Med_Doc = value; }
//    }
//    public string Reh_Staf_Neuro
//    {
//        get { return _Reh_Staf_Neuro; }
//        set { _Reh_Staf_Neuro = value; }
//    }
//    public string Reh_Staf_physio
//    {
//        get { return _Reh_Staf_physio; }
//        set { _Reh_Staf_physio = value; }
//    }
//    public string Reh_Staf_speech_lang
//    {
//        get { return _Reh_Staf_speech_lang; }
//        set { _Reh_Staf_speech_lang = value; }
//    }
//    public string Reh_Staf_vocat
//    {
//        get { return _Reh_Staf_vocat; }
//        set { _Reh_Staf_vocat = value; }
//    }
//    public string Reh_Staf_Paedi
//    {
//        get { return _Reh_Staf_Paedi; }
//        set { _Reh_Staf_Paedi = value; }
//    }
//    #endregion

//    #region Other staff
//    public string Othe_Staf_un_Head
//    {
//        get { return _Othe_Staf_un_Head; }
//        set { _Othe_Staf_un_Head = value; }
//    }
//    public string Othe_Staf_clr_Staf
//    {
//        get { return _Othe_Staf_clr_Staf; }
//        set { _Othe_Staf_clr_Staf = value; }
//    }
//    public string Othe_Staf_securt
//    {
//        get { return _Othe_Staf_securt; }
//        set { _Othe_Staf_securt = value; }
//    }
//    public string Othe_Staf_Soc_Wrk
//    {
//        get { return _Othe_Staf_Soc_Wrk; }
//        set { _Othe_Staf_Soc_Wrk = value; }
//    }
//    public string Othe_Staf_HusKeep
//    {
//        get { return _Othe_Staf_HusKeep; }
//        set { _Othe_Staf_HusKeep = value; }
//    }
//    #endregion



//    #endregion
//}