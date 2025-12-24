//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

///// <summary>
///// Summary description for HospEmpanelRehab3BO
///// </summary>
//public class HospEmpanelRehab3BO
//{
//    #region CONSTRUCTOR
//    public HospEmpanelRehab3BO()
//	{
//		//
//		// TODO: Add constructor logic here
//		//
//    }
//    #endregion

//    #region PRIVATE VARIABLE

//    #region Play Area
//    private string _ply_area_out = string.Empty;
//    private string _ply_area_slid = string.Empty;
//    private string _ply_area_tunn = string.Empty;
//    private string _ply_area_othr_toy = string.Empty;
//    private string _ply_area_wall_mount = string.Empty;
//    private string _ply_area_wall_test = string.Empty;
//    private string _ply_area_diff_sund = string.Empty;
//    private string _ply_area_crawl = string.Empty;
//    private string _ply_area_floor = string.Empty;
//    private string _ply_area_magic = string.Empty;
//    private string _ply_area_skit = string.Empty;
//    private string _ply_area_swig = string.Empty;
//    private string _ply_area_see = string.Empty;
//    private string _ply_area_tric = string.Empty;
//    private string _ply_area_ply_indoor = string.Empty;
//    private string _ply_area_wall_color = string.Empty;
//    private string _ply_area_abacus = string.Empty;
//    private string _ply_area_ball_pool = string.Empty;
//    private string _ply_area_stand_frame = string.Empty;
//    private string _ply_area_kid_tricy = string.Empty;
//    private string _ply_area_inter_lock = string.Empty;
//    private string _ply_area_facemask = string.Empty;

//    #endregion

//    #region CMCHIS EMPANELLED CENTRE SPECIFIC REQUIREMENTS
//    private string _cmchis_empan_desk = string.Empty;
//    private string _cmchis_empan_scan = string.Empty;
//    private string _cmchis_empan_station = string.Empty;
//    private string _cmchis_empan_poll_cer = string.Empty;
//    private string _cmchis_empan_othr_stat = string.Empty;
//    private string _cmchis_empan_comp_int = string.Empty;
//    private string _cmchis_empan_bio_device = string.Empty;
//    private string _cmchis_empan_bulid_plan = string.Empty;
//    private string _cmchis_empan_lift = string.Empty;

//    #endregion

//    #endregion

//    #region PUBLIC PROPERTIES

//    #region Play Area
//    public string ply_area_out
//    {
//        get { return _ply_area_out; }
//        set { _ply_area_out = value; }
//    }
//    public string ply_area_slid
//    {
//        get { return _ply_area_slid; }
//        set { _ply_area_slid = value; }
//    }
//    public string ply_area_tunn
//    {
//        get { return _ply_area_tunn; }
//        set { _ply_area_tunn = value; }
//    }
//    public string ply_area_othr_toy
//    {
//        get { return _ply_area_othr_toy; }
//        set { _ply_area_othr_toy = value; }
//    }
//    public string ply_area_wall_mount
//    {
//        get { return _ply_area_wall_mount; }
//        set { _ply_area_wall_mount = value; }
//    }
//    public string ply_area_wall_test
//    {
//        get { return _ply_area_wall_test; }
//        set { _ply_area_wall_test = value; }
//    }
//    public string ply_area_diff_sund
//    {
//        get { return _ply_area_diff_sund; }
//        set { _ply_area_diff_sund = value; }
//    }
//    public string ply_area_crawl
//    {
//        get { return _ply_area_crawl; }
//        set { _ply_area_crawl = value; }
//    }
//    public string ply_area_floor
//    {
//        get { return _ply_area_floor; }
//        set { _ply_area_floor = value; }
//    }
//    public string ply_area_magic
//    {
//        get { return _ply_area_magic; }
//        set { _ply_area_magic = value; }
//    }
//    public string ply_area_skit
//    {
//        get { return _ply_area_skit; }
//        set { _ply_area_skit = value; }
//    }
//    public string ply_area_swig
//    {
//        get { return _ply_area_swig; }
//        set { _ply_area_swig = value; }
//    }
//    public string ply_area_see
//    {
//        get { return _ply_area_see; }
//        set { _ply_area_see = value; }
//    }
//    public string ply_area_tric
//    {
//        get { return _ply_area_tric; }
//        set { _ply_area_tric = value; }
//    }
//    public string ply_area_ply_indoor
//    {
//        get { return _ply_area_ply_indoor; }
//        set { _ply_area_ply_indoor = value; }
//    }
//    public string ply_area_wall_color
//    {
//        get { return _ply_area_wall_color; }
//        set { _ply_area_wall_color = value; }
//    }
//    public string ply_area_abacus
//    {
//        get { return _ply_area_abacus; }
//        set { _ply_area_abacus = value; }
//    }
//    public string ply_area_ball_pool
//    {
//        get { return _ply_area_ball_pool; }
//        set { _ply_area_ball_pool = value; }
//    }
//    public string ply_area_stand_frame
//    {
//        get { return _ply_area_stand_frame; }
//        set { _ply_area_stand_frame = value; }
//    }
//    public string ply_area_kid_tricy
//    {
//        get { return _ply_area_kid_tricy; }
//        set { _ply_area_kid_tricy = value; }
//    }
//    public string ply_area_inter_lock
//    {
//        get { return _ply_area_inter_lock; }
//        set { _ply_area_inter_lock = value; }
//    }
//    public string ply_area_facemask
//    {
//        get { return _ply_area_facemask; }
//        set { _ply_area_facemask = value; }
//    }
//    #endregion

//    #region CMCHIS EMPANELLED CENTRE SPECIFIC REQUIREMENTS
//    public string cmchis_empan_desk
//    {
//        get { return _cmchis_empan_desk; }
//        set { _cmchis_empan_desk = value; }
//    }
//    public string cmchis_empan_scan
//    {
//        get { return _cmchis_empan_scan; }
//        set { _cmchis_empan_scan = value; }
//    }
//    public string cmchis_empan_station
//    {
//        get { return _cmchis_empan_station; }
//        set { _cmchis_empan_station = value; }
//    }
//    public string cmchis_empan_poll_cer
//    {
//        get { return _cmchis_empan_poll_cer; }
//        set { _cmchis_empan_poll_cer = value; }
//    }
//    public string cmchis_empan_othr_stat
//    {
//        get { return _cmchis_empan_othr_stat; }
//        set { _cmchis_empan_othr_stat = value; }
//    }
//    public string cmchis_empan_comp_int
//    {
//        get { return _cmchis_empan_comp_int; }
//        set { _cmchis_empan_comp_int = value; }
//    }
//    public string cmchis_empan_bio_device
//    {
//        get { return _cmchis_empan_bio_device; }
//        set { _cmchis_empan_bio_device = value; }
//    }
//    public string cmchis_empan_bulid_plan
//    {
//        get { return _cmchis_empan_bulid_plan; }
//        set { _cmchis_empan_bulid_plan = value; }
//    }
//    public string cmchis_empan_lift
//    {
//        get { return _cmchis_empan_lift; }
//        set { _cmchis_empan_lift = value; }
//    }

//    #endregion

//    #endregion
//}