//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

///// <summary>
///// Summary description for HospEmpanelRehab1BO
///// </summary>
//public class HospEmpanelRehab1BO
//{
//    #region CONSTRUCTOR
//    public HospEmpanelRehab1BO()
//    {
//        //
//        // TODO: Add constructor logic here
//        //
//    }
//    #endregion

//    #region PRIVATE VARIABLE

//    #region Sensory Integration
//    private string _Sen_Intg_sensory_intr = string.Empty;
//    private string _Sen_Intg_wall_mount = string.Empty;
//    private string _Sen_Intg_smell_integr = string.Empty;
//    private string _Sen_Intg_interactive_touch = string.Empty;
//    private string _Sen_Intg_brush_touch = string.Empty;
//    private string _Sen_Intg_color_beat = string.Empty;
//    private string _Sen_Intg_dance_light = string.Empty;
//    private string _Sen_Intg_vibra_bdy = string.Empty;
//    private string _Sen_Intg_inter_lock = string.Empty;
//    private string _Sen_Intg_floorsim = string.Empty;
//    private string _Sen_Intg_material_sound = string.Empty;
//    private string _Sen_Intg_visual_sen = string.Empty;
//    private string _Sen_Intg_sen_motor = string.Empty;
//    private string _Sen_Intg_scooter_brd = string.Empty;
//    private string _Sen_Intg_adp_stool = string.Empty;
//    private string _Sen_Intg_radium = string.Empty;
//    private string _Sen_Intg_visual_toys = string.Empty;
//    #endregion

//    #region Neurological Conditioning CP
//    private string _neuro_log_treat_equip = string.Empty;
//    private string _neuro_log_bol = string.Empty;
//    private string _neuro_log_para_craw = string.Empty;
//    private string _neuro_log_par_small = string.Empty;
//    private string _neuro_log_elbow = string.Empty;
//    private string _neuro_log_adl_train_dum = string.Empty;
//    private string _neuro_log_adl_mtech = string.Empty;
//    private string _neuro_log_door = string.Empty;
//    private string _neuro_log_dum_dress = string.Empty;
//    private string _neuro_log_toy = string.Empty;
//    private string _neuro_log_swivel = string.Empty;
//    private string _neuro_log_reach = string.Empty;
//    private string _neuro_log_adaptive = string.Empty;
//    private string _neuro_log_pop = string.Empty;
//    private string _neuro_log_little = string.Empty;
//    private string _neuro_log_soft_ball = string.Empty;
//    private string _neuro_log_co_eletric = string.Empty;
//    private string _neuro_log_little_big = string.Empty;
//    private string _neuro_log_check_brd = string.Empty;
//    private string _neuro_log_sand_water = string.Empty;
//    private string _neuro_log_therband = string.Empty;
//    private string _neuro_log_dura_foam = string.Empty;
//    private string _neuro_log_edu_water = string.Empty;
//    private string _neuro_log_edu_pic = string.Empty;
//    private string _neuro_log_stamp_veg = string.Empty;
//    private string _neuro_log_stamp_wild = string.Empty;
//    private string _neuro_log_stamp_transport = string.Empty;
//    private string _neuro_log_edu_wooden = string.Empty;
//    private string _neuro_log_grown_plant = string.Empty;
//    private string _neuro_log_foot = string.Empty;
//    private string _neuro_log_lack = string.Empty;
//    private string _neuro_log_footstep = string.Empty;
//    private string _neuro_log_season = string.Empty;

//    private string _neuro_log_pro_wedg = string.Empty;
//    private string _neuro_log_stan_frame = string.Empty;
//    private string _neuro_log_recip = string.Empty;
//    private string _neuro_log_elbow_crut = string.Empty;
//    private string _neuro_log_bean_bag = string.Empty;
//    private string _neuro_log_adl_train_door = string.Empty;
//    private string _neuro_log_dress_frame = string.Empty;
//    private string _neuro_log_cloth_clip = string.Empty;
//    private string _neuro_log_gar_diff = string.Empty;
//    private string _neuro_log_rock_bottom = string.Empty;
//    private string _neuro_log_pen_hold = string.Empty;
//    private string _neuro_log_plate = string.Empty;
//    private string _neuro_log_peg = string.Empty;
//    private string _neuro_log_clay = string.Empty;
//    private string _neuro_log_coin = string.Empty;
//    private string _neuro_log_hand_exce = string.Empty;
//    private string _neuro_log_mag_peg = string.Empty;
//    private string _neuro_log_cont_pass = string.Empty;
//    private string _neuro_log_fin_ext = string.Empty;
//    private string _neuro_log_ball = string.Empty;
//    private string _neuro_log_brd_50 = string.Empty;
//    private string _neuro_log_spl_6col = string.Empty;
//    private string _neuro_log_flash = string.Empty;
//    private string _neuro_log_clk_frame = string.Empty;
//    private string _neuro_log_stamp_frt = string.Empty;
//    private string _neuro_log_stamp_dom = string.Empty;
//    private string _neuro_log_wood_num = string.Empty;
//    private string _neuro_log_day_brid = string.Empty;
//    private string _neuro_log_hadprnt = string.Empty;
//    private string _neuro_log_odd = string.Empty;
//    private string _neuro_log_daily_kit = string.Empty;
//    private string _neuro_log_fest_stry = string.Empty;

//    #endregion

//    #region Intellectual Disabilities
//    private string _IntllDis_wood_59_20 = string.Empty;
//    private string _IntllDis_spl_des_6 = string.Empty;
//    private string _IntllDis_1flash = string.Empty;
//    private string _IntllDis_clk_face = string.Empty;
//    private string _IntllDis_stamp_frt = string.Empty;
//    private string _IntllDis_stamp_dom = string.Empty;
//    private string _IntllDis_wood_num = string.Empty;
//    private string _IntllDis_daybride = string.Empty;
//    private string _IntllDis_hndprnt = string.Empty;
//    private string _IntllDis_odd_even = string.Empty;
//    private string _IntllDis_foot_20_shape = string.Empty;
//    private string _IntllDis_wear = string.Empty;
//    private string _IntllDis_25word = string.Empty;
//    private string _IntllDis_daily = string.Empty;
//    private string _IntllDis_filp_chrt = string.Empty;
//    private string _IntllDis_manul = string.Empty;
//    private string _IntllDis_grade = string.Empty;
//    private string _IntllDis_tech_learn = string.Empty;
//    private string _IntllDis_grade_level = string.Empty;
//    private string _IntllDis_fun_asse = string.Empty;
//    private string _IntllDis_develp_screen = string.Empty;
//    private string _IntllDis_ind_scale = string.Empty;

//    private string _IntllDis_edu_water = string.Empty;
//    private string _IntllDis_edu_pic = string.Empty;
//    private string _IntllDis_stamp_veg = string.Empty;
//    private string _IntllDis_stamp_wild = string.Empty;
//    private string _IntllDis_stamp_trans = string.Empty;
//    private string _IntllDis_edu_wood = string.Empty;
//    private string _IntllDis_grw_plant = string.Empty;
//    private string _IntllDis_foot_11_20 = string.Empty;
//    private string _IntllDis_lack_3 = string.Empty;
//    private string _IntllDis_fest_sqz = string.Empty;
//    private string _IntllDis_25_pic = string.Empty;
//    private string _IntllDis_25_word = string.Empty;
//    private string _IntllDis_mod_chair = string.Empty;
//    private string _IntllDis_wordbook = string.Empty;
//    private string _IntllDis_stick = string.Empty;
//    private string _IntllDis_geo_shape = string.Empty;
//    private string _IntllDis_cai = string.Empty;
//    private string _IntllDis_GLAD = string.Empty;
//    private string _IntllDis_MISIC = string.Empty;
//    private string _IntllDis_VSMS = string.Empty;
//    private string _IntllDis_CARS = string.Empty;

//    #endregion

//    #endregion

//    #region PUBLIC PROPERTIES

//    #region Sensory Integration
//    public string Sen_Intg_sensory_intr
//    {
//        get { return _Sen_Intg_sensory_intr; }
//        set { _Sen_Intg_sensory_intr = value; }
//    }
//    public string Sen_Intg_wall_mount
//    {
//        get { return _Sen_Intg_wall_mount; }
//        set { _Sen_Intg_wall_mount = value; }
//    }
//    public string Sen_Intg_smell_integr
//    {
//        get { return _Sen_Intg_smell_integr; }
//        set { _Sen_Intg_smell_integr = value; }
//    }
//    public string Sen_Intg_interactive_touch
//    {
//        get { return _Sen_Intg_interactive_touch; }
//        set { _Sen_Intg_interactive_touch = value; }
//    }
//    public string Sen_Intg_brush_touch
//    {
//        get { return _Sen_Intg_brush_touch; }
//        set { _Sen_Intg_brush_touch = value; }
//    }
//    public string Sen_Intg_color_beat
//    {
//        get { return _Sen_Intg_color_beat; }
//        set { _Sen_Intg_color_beat = value; }
//    }
//    public string Sen_Intg_dance_light
//    {
//        get { return _Sen_Intg_dance_light; }
//        set { _Sen_Intg_dance_light = value; }
//    }
//    public string Sen_Intg_vibra_bdy
//    {
//        get { return _Sen_Intg_vibra_bdy; }
//        set { _Sen_Intg_vibra_bdy = value; }
//    }
//    public string Sen_Intg_inter_lock
//    {
//        get { return _Sen_Intg_inter_lock; }
//        set { _Sen_Intg_inter_lock = value; }
//    }
//    public string Sen_Intg_floorsim
//    {
//        get { return _Sen_Intg_floorsim; }
//        set { _Sen_Intg_floorsim = value; }
//    }
//    public string Sen_Intg_material_sound
//    {
//        get { return _Sen_Intg_material_sound; }
//        set { _Sen_Intg_material_sound = value; }
//    }
//    public string Sen_Intg_visual_sen
//    {
//        get { return _Sen_Intg_visual_sen; }
//        set { _Sen_Intg_visual_sen = value; }
//    }
//    public string Sen_Intg_sen_motor
//    {
//        get { return _Sen_Intg_sen_motor; }
//        set { _Sen_Intg_sen_motor = value; }
//    }
//    public string Sen_Intg_scooter_brd
//    {
//        get { return _Sen_Intg_scooter_brd; }
//        set { _Sen_Intg_scooter_brd = value; }
//    }
//    public string Sen_Intg_adp_stool
//    {
//        get { return _Sen_Intg_adp_stool; }
//        set { _Sen_Intg_adp_stool = value; }
//    }
//    public string Sen_Intg_radium
//    {
//        get { return _Sen_Intg_radium; }
//        set { _Sen_Intg_radium = value; }
//    }
//    public string Sen_Intg_visual_toys
//    {
//        get { return _Sen_Intg_visual_toys; }
//        set { _Sen_Intg_visual_toys = value; }
//    }
//    #endregion

//    #region Neurological Conditioning CP
//    public string neuro_log_treat_equip { get { return _neuro_log_treat_equip; } set { _neuro_log_treat_equip = value; } }
//    public string neuro_log_bol { get { return _neuro_log_bol; } set { _neuro_log_bol = value; } }
//    public string neuro_log_para_craw { get { return _neuro_log_para_craw; } set { _neuro_log_para_craw = value; } }
//    public string neuro_log_par_small { get { return _neuro_log_par_small; } set { _neuro_log_par_small = value; } }
//    public string neuro_log_elbow
//    {
//        get { return _neuro_log_elbow; }
//        set { _neuro_log_elbow = value; }
//    }
//    public string neuro_log_adl_train_dum
//    {
//        get { return _neuro_log_adl_train_dum; }
//        set { _neuro_log_adl_train_dum = value; }
//    }
//    public string neuro_log_adl_mtech
//    {
//        get { return _neuro_log_adl_mtech; }
//        set { _neuro_log_adl_mtech = value; }
//    }
//    public string neuro_log_door
//    {
//        get { return _neuro_log_door; }
//        set { _neuro_log_door = value; }

//    }
//    public string neuro_log_dum_dress
//    {
//        get { return _neuro_log_dum_dress; }
//        set { _neuro_log_dum_dress = value; }
//    }

//    public string neuro_log_toy
//    {
//        get { return _neuro_log_toy; }
//        set { _neuro_log_toy = value; }
//    }
//    public string neuro_log_swivel
//    {
//        get { return _neuro_log_swivel; }
//        set { _neuro_log_swivel = value; }
//    }
//    public string neuro_log_reach
//    {
//        get { return _neuro_log_reach; }
//        set { _neuro_log_reach = value; }
//    }
//    public string neuro_log_adaptive
//    {
//        get { return _neuro_log_adaptive; }
//        set { _neuro_log_adaptive = value; }
//    }
//    public string neuro_log_pop
//    {
//        get { return _neuro_log_pop; }
//        set { _neuro_log_pop = value; }
//    }
//    public string neuro_log_little
//    { get { return _neuro_log_little; } set { _neuro_log_little = value; } }
//    public string neuro_log_soft_ball { get { return _neuro_log_soft_ball; } set { _neuro_log_soft_ball = value; } }
//    public string neuro_log_co_eletric { get { return _neuro_log_co_eletric; } set { _neuro_log_co_eletric = value; } }
//    public string neuro_log_little_big { get { return _neuro_log_little_big; } set { _neuro_log_little_big = value; } }
//    public string neuro_log_check_brd { get { return _neuro_log_check_brd; } set { _neuro_log_check_brd = value; } }
//    public string neuro_log_sand_water { get { return _neuro_log_sand_water; } set { _neuro_log_sand_water = value; } }
//    public string neuro_log_therband { get { return _neuro_log_therband; } set { _neuro_log_therband = value; } }
//    public string neuro_log_dura_foam { get { return _neuro_log_dura_foam; } set { _neuro_log_dura_foam = value; } }
//    public string neuro_log_edu_water { get { return _neuro_log_edu_water; } set { _neuro_log_edu_water = value; } }
//    public string neuro_log_edu_pic { get { return _neuro_log_edu_pic; } set { _neuro_log_edu_pic = value; } }
//    public string neuro_log_stamp_veg { get { return _neuro_log_stamp_veg; } set { _neuro_log_stamp_veg = value; } }
//    public string neuro_log_stamp_wild { get { return _neuro_log_stamp_wild; } set { _neuro_log_stamp_wild = value; } }
//    public string neuro_log_stamp_transport { get { return _neuro_log_stamp_transport; } set { _neuro_log_stamp_transport = value; } }
//    public string neuro_log_edu_wooden { get { return _neuro_log_edu_wooden; } set { _neuro_log_edu_wooden = value; } }
//    public string neuro_log_grown_plant { get { return _neuro_log_grown_plant; } set { _neuro_log_grown_plant = value; } }
//    public string neuro_log_foot { get { return _neuro_log_foot; } set { _neuro_log_foot = value; } }
//    public string neuro_log_lack { get { return _neuro_log_lack; } set { _neuro_log_lack = value; } }
//    public string neuro_log_footstep { get { return _neuro_log_footstep; } set { _neuro_log_footstep = value; } }
//    public string neuro_log_season { get { return _neuro_log_season; } set { _neuro_log_season = value; } }

//    public string neuro_log_pro_wedg { get { return _neuro_log_pro_wedg; } set { _neuro_log_pro_wedg = value; } }
//    public string neuro_log_stan_frame { get { return _neuro_log_stan_frame; } set { _neuro_log_stan_frame = value; } }
//    public string neuro_log_recip { get { return _neuro_log_recip; } set { _neuro_log_recip = value; } }
//    public string neuro_log_elbow_crut { get { return _neuro_log_elbow_crut; } set { _neuro_log_elbow_crut = value; } }
//    public string neuro_log_bean_bag { get { return _neuro_log_bean_bag; } set { _neuro_log_bean_bag = value; } }
//    public string neuro_log_adl_train_door { get { return _neuro_log_adl_train_door; } set { _neuro_log_adl_train_door = value; } }
//    public string neuro_log_dress_frame { get { return _neuro_log_dress_frame; } set { _neuro_log_dress_frame = value; } }
//    public string neuro_log_cloth_clip { get { return _neuro_log_cloth_clip; } set { _neuro_log_cloth_clip = value; } }
//    public string neuro_log_gar_diff { get { return _neuro_log_gar_diff; } set { _neuro_log_gar_diff = value; } }
//    public string neuro_log_rock_bottom { get { return _neuro_log_rock_bottom; } set { _neuro_log_rock_bottom = value; } }
//    public string neuro_log_pen_hold { get { return _neuro_log_pen_hold; } set { _neuro_log_pen_hold = value; } }
//    public string neuro_log_plate { get { return _neuro_log_plate; } set { _neuro_log_plate = value; } }
//    public string neuro_log_peg { get { return _neuro_log_peg; } set { _neuro_log_peg = value; } }
//    public string neuro_log_clay { get { return _neuro_log_clay; } set { _neuro_log_clay = value; } }
//    public string neuro_log_coin { get { return _neuro_log_coin; } set { _neuro_log_coin = value; } }
//    public string neuro_log_hand_exce { get { return _neuro_log_hand_exce; } set { _neuro_log_hand_exce = value; } }
//    public string neuro_log_mag_peg { get { return _neuro_log_mag_peg; } set { _neuro_log_mag_peg = value; } }
//    public string neuro_log_cont_pass { get { return _neuro_log_cont_pass; } set { _neuro_log_cont_pass = value; } }
//    public string neuro_log_fin_ext { get { return _neuro_log_fin_ext; } set { _neuro_log_fin_ext = value; } }
//    public string neuro_log_ball { get { return _neuro_log_ball; } set { _neuro_log_ball = value; } }
//    public string neuro_log_brd_50 { get { return _neuro_log_brd_50; } set { _neuro_log_brd_50 = value; } }
//    public string neuro_log_spl_6col { get { return _neuro_log_spl_6col; } set { _neuro_log_spl_6col = value; } }
//    public string neuro_log_flash { get { return _neuro_log_flash; } set { _neuro_log_flash = value; } }
//    public string neuro_log_clk_frame { get { return _neuro_log_clk_frame; } set { _neuro_log_clk_frame = value; } }
//    public string neuro_log_stamp_frt { get { return _neuro_log_stamp_frt; } set { _neuro_log_stamp_frt = value; } }
//    public string neuro_log_stamp_dom { get { return _neuro_log_stamp_dom; } set { _neuro_log_stamp_dom = value; } }
//    public string neuro_log_wood_num { get { return _neuro_log_wood_num; } set { _neuro_log_wood_num = value; } }
//    public string neuro_log_day_brid { get { return _neuro_log_day_brid; } set { _neuro_log_day_brid = value; } }
//    public string neuro_log_hadprnt { get { return _neuro_log_hadprnt; } set { _neuro_log_hadprnt = value; } }
//    public string neuro_log_odd { get { return _neuro_log_odd; } set { _neuro_log_odd = value; } }
//    public string neuro_log_daily_kit { get { return _neuro_log_daily_kit; } set { _neuro_log_daily_kit = value; } }
//    public string neuro_log_fest_stry { get { return _neuro_log_fest_stry; } set { _neuro_log_fest_stry = value; } }

//    #endregion

//    #region Intellectual Disabilities
//    public string IntllDis_wood_59_20 { get { return _IntllDis_wood_59_20; } set { _IntllDis_wood_59_20 = value; } }
//    public string IntllDis_spl_des_6 { get { return _IntllDis_spl_des_6; } set { _IntllDis_spl_des_6 = value; } }
//    public string IntllDis_1flash { get { return _IntllDis_1flash; } set { _IntllDis_1flash = value; } }
//    public string IntllDis_clk_face { get { return _IntllDis_clk_face; } set { _IntllDis_clk_face = value; } }
//    public string IntllDis_stamp_frt { get { return _IntllDis_stamp_frt; } set { _IntllDis_stamp_frt = value; } }
//    public string IntllDis_stamp_dom { get { return _IntllDis_stamp_dom; } set { _IntllDis_stamp_dom = value; } }
//    public string IntllDis_wood_num { get { return _IntllDis_wood_num; } set { _IntllDis_wood_num = value; } }
//    public string IntllDis_daybride { get { return _IntllDis_daybride; } set { _IntllDis_daybride = value; } }
//    public string IntllDis_hndprnt { get { return _IntllDis_hndprnt; } set { _IntllDis_hndprnt = value; } }
//    public string IntllDis_odd_even { get { return _IntllDis_odd_even; } set { _IntllDis_odd_even = value; } }
//    public string IntllDis_foot_20_shape { get { return _IntllDis_foot_20_shape; } set { _IntllDis_foot_20_shape = value; } }
//    public string IntllDis_wear { get { return _IntllDis_wear; } set { _IntllDis_wear = value; } }
//    public string IntllDis_25word { get { return _IntllDis_25word; } set { _IntllDis_25word = value; } }
//    public string IntllDis_daily { get { return _IntllDis_daily; } set { _IntllDis_daily = value; } }
//    public string IntllDis_filp_chrt { get { return _IntllDis_filp_chrt; } set { _IntllDis_filp_chrt = value; } }
//    public string IntllDis_manul { get { return _IntllDis_manul; } set { _IntllDis_manul = value; } }
//    public string IntllDis_grade { get { return _IntllDis_grade; } set { _IntllDis_grade = value; } }
//    public string IntllDis_tech_learn { get { return _IntllDis_tech_learn; } set { _IntllDis_tech_learn = value; } }
//    public string IntllDis_grade_level { get { return _IntllDis_grade_level; } set { _IntllDis_grade_level = value; } }
//    public string IntllDis_fun_asse { get { return _IntllDis_fun_asse; } set { _IntllDis_fun_asse = value; } }
//    public string IntllDis_develp_screen { get { return _IntllDis_develp_screen; } set { _IntllDis_develp_screen = value; } }
//    public string IntllDis_ind_scale { get { return _IntllDis_ind_scale; } set { _IntllDis_ind_scale = value; } }

//    public string IntllDis_edu_water { get { return _IntllDis_edu_water; } set { _IntllDis_edu_water = value; } }
//    public string IntllDis_edu_pic { get { return _IntllDis_edu_pic; } set { _IntllDis_edu_pic = value; } }
//    public string IntllDis_stamp_veg { get { return _IntllDis_stamp_veg; } set { _IntllDis_stamp_veg = value; } }
//    public string IntllDis_stamp_wild { get { return _IntllDis_stamp_wild; } set { _IntllDis_stamp_wild = value; } }
//    public string IntllDis_stamp_trans { get { return _IntllDis_stamp_trans; } set { _IntllDis_stamp_trans = value; } }
//    public string IntllDis_edu_wood { get { return _IntllDis_edu_wood; } set { _IntllDis_edu_wood = value; } }
//    public string IntllDis_grw_plant { get { return _IntllDis_grw_plant; } set { _IntllDis_grw_plant = value; } }
//    public string IntllDis_foot_11_20 { get { return _IntllDis_foot_11_20; } set { _IntllDis_foot_11_20 = value; } }
//    public string IntllDis_lack_3 { get { return _IntllDis_lack_3; } set { _IntllDis_lack_3 = value; } }
//    public string IntllDis_fest_sqz { get { return _IntllDis_fest_sqz; } set { _IntllDis_fest_sqz = value; } }
//    public string IntllDis_25_pic { get { return _IntllDis_25_pic; } set { _IntllDis_25_pic = value; } }
//    public string IntllDis_25_word { get { return _IntllDis_25_word; } set { _IntllDis_25_word = value; } }
//    public string IntllDis_mod_chair { get { return _IntllDis_mod_chair; } set { _IntllDis_mod_chair = value; } }
//    public string IntllDis_wordbook { get { return _IntllDis_wordbook; } set { _IntllDis_wordbook = value; } }
//    public string IntllDis_stick { get { return _IntllDis_stick; } set { _IntllDis_stick = value; } }
//    public string IntllDis_geo_shape { get { return _IntllDis_geo_shape; } set { _IntllDis_geo_shape = value; } }
//    public string IntllDis_cai { get { return _IntllDis_cai; } set { _IntllDis_cai = value; } }
//    public string IntllDis_GLAD { get { return _IntllDis_GLAD; } set { _IntllDis_GLAD = value; } }
//    public string IntllDis_MISIC { get { return _IntllDis_MISIC; } set { _IntllDis_MISIC = value; } }
//    public string IntllDis_VSMS { get { return _IntllDis_VSMS; } set { _IntllDis_VSMS = value; } }
//    public string IntllDis_CARS { get { return _IntllDis_CARS; } set { _IntllDis_CARS = value; } }

//    #endregion

//    #endregion
//}