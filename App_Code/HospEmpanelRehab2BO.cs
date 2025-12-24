//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

///// <summary>
///// Summary description for HospEmpanelRehab2BO
///// </summary>
//public class HospEmpanelRehab2BO
//{
//    #region CONSTRUCTOR
//    public HospEmpanelRehab2BO()
//	{
//		//
//		// TODO: Add constructor logic here
//		//
//	}
//    #endregion

//    #region PRIVATE VARIABLE

//    #region Occupational Therapy
//    private string _Occ_Ther_Thr_Ball = string.Empty;
//    private string _Occ_Ther_Bol_2f = string.Empty;
//    private string _Occ_Ther_prone = string.Empty;
//    private string _Occ_Ther_kaye = string.Empty;
//    private string _Occ_Ther_bol_swg = string.Empty;
//    private string _Occ_Ther_splint = string.Empty;
//    private string _Occ_Ther_cut_out = string.Empty;
//    private string _Occ_Ther_squ_toy = string.Empty;
//    private string _Occ_Ther_sft_toy = string.Empty;
//    private string _Occ_Ther_peg_brd = string.Empty;
//    private string _Occ_Ther_gait = string.Empty;
//    private string _Occ_Ther_plast_sp = string.Empty;
//    private string _Occ_Ther_stain_steel = string.Empty;
//    private string _Occ_Ther_led_lght = string.Empty;
//    private string _Occ_Ther_row_mach = string.Empty;
//    private string _Occ_Ther_shld_wheel = string.Empty;
//    private string _Occ_Ther_cer_pal = string.Empty;
//    private string _Occ_Ther_multi_act = string.Empty;
//    private string _Occ_Ther_adl_brd_lock = string.Empty;
//    private string _Occ_Ther_grip_ex = string.Empty;
//    private string _Occ_Ther_pronat = string.Empty;
//    private string _Occ_Ther_ank_exce = string.Empty;
//    private string _Occ_Ther_post_trn = string.Empty;
//    private string _Occ_Ther_wrt_roll = string.Empty;
//    private string _Occ_Ther_ther_6f = string.Empty;
//    private string _Occ_Ther_small_roll = string.Empty;
//    private string _Occ_Ther_bal_brd = string.Empty;
//    private string _Occ_Ther_tramp = string.Empty;
//    private string _Occ_Ther_wood_ben = string.Empty;
//    private string _Occ_Ther_spl_chair = string.Empty;
//    private string _Occ_Ther_small_rat = string.Empty;
//    private string _Occ_Ther_puj_bell = string.Empty;
//    private string _Occ_Ther_thera_put = string.Empty;
//    private string _Occ_Ther_ball_pool = string.Empty;
//    private string _Occ_Ther_thick_hand = string.Empty;
//    private string _Occ_Ther_plst_glss = string.Empty;
//    private string _Occ_Ther_spot_cup = string.Empty;
//    private string _Occ_Ther_bal_beam = string.Empty;
//    private string _Occ_Ther_dex_ther = string.Empty;
//    private string _Occ_Ther_sand_unt = string.Empty;
//    private string _Occ_Ther_corner_chr = string.Empty;
//    private string _Occ_Ther_adl_brd_button = string.Empty;
//    private string _Occ_Ther_gym = string.Empty;
//    private string _Occ_Ther_pyrd = string.Empty;
//    private string _Occ_Ther_rpe_pull = string.Empty;
//    private string _Occ_Ther_med_ball = string.Empty;
//    private string _Occ_Ther_foot_rck = string.Empty;
//    #endregion

//    #region Physiotherapy
//    private string _phy_phy_mat = string.Empty;
//    private string _phy_wgt_jack = string.Empty;
//    private string _phy_act_fun = string.Empty;
//    private string _phy_squ_tble = string.Empty;
//    private string _phy_trpd_dex = string.Empty;
//    private string _phy_prll_ball = string.Empty;
//    private string _phy_stand_frm = string.Empty;
//    private string _phy_para_wax = string.Empty;
//    private string _phy_wegt_buff = string.Empty;
//    private string _phy_ladd_over = string.Empty;
//    private string _phy_stat_cy = string.Empty;
//    private string _phy_mar_wheel = string.Empty;
//    private string _phy_bas_exc = string.Empty;
//    private string _phy_wrt_hand = string.Empty;
//    private string _phy_ank_exc = string.Empty;
//    private string _phy_quad_exc = string.Empty;
//    private string _phy_hot_cold = string.Empty;
//    private string _phy_chir_dev = string.Empty;
//    private string _phy_moto_int = string.Empty;
//    private string _phy_int_lcd = string.Empty;
//    private string _phy_ult_lcd = string.Empty;
//    private string _phy_weg_blnk_2kg = string.Empty;
//    private string _phy_small_roll_13_3 = string.Empty;
//    private string _phy_vest_swg = string.Empty;
//    private string _phy_stand_table = string.Empty;
//    private string _phy_walk = string.Empty;
//    private string _phy_cere = string.Empty;
//    private string _phy_floor_sit = string.Empty;
//    private string _phy_IR_UVR = string.Empty;
//    private string _phy_mobi_stab = string.Empty;
//    private string _phy_reci_pall = string.Empty;
//    private string _phy_cont_pass = string.Empty;
//    private string _phy_bas_equip = string.Empty;
//    private string _phy_shld_exce = string.Empty;
//    private string _phy_sup_exc = string.Empty;
//    private string _phy_electr_mus = string.Empty;
//    private string _phy_sand_bag = string.Empty;
//    private string _phy_stan_sit = string.Empty;
//    private string _phy_shrt_dial = string.Empty;
//    private string _phy_moist_heat = string.Empty;
//    private string _phy_laser_ther = string.Empty;
//    private string _phy_contrat = string.Empty;
//    #endregion

//    #region Speech Therapy
//    private string _Sph_Thry_sph_laug = string.Empty;
//    private string _Sph_Thry_sph_thry_room = string.Empty;
//    private string _Sph_Thry_room_shuld = string.Empty;
//    private string _Sph_Thry_vaghmi = string.Empty;
//    private string _Sph_Thry_spir = string.Empty;
//    private string _Sph_Thry_electro = string.Empty;
//    private string _Sph_Thry_dual_mir = string.Empty;
//    private string _Sph_Thry_aud_mir = string.Empty;
//    private string _Sph_Thry_toys_ess = string.Empty;
//    private string _Sph_Thry_mirror = string.Empty;
//    private string _Sph_Thry_flash_crd = string.Empty;
//    private string _Sph_Thry_common = string.Empty;
//    private string _Sph_Thry_toy_mat = string.Empty;
//    private string _Sph_Thry_fing_pup = string.Empty;
//    private string _Sph_Thry_pret_ply_kit = string.Empty;
//    private string _Sph_Thry_prg_mont = string.Empty;
//    private string _Sph_Thry_room_adq = string.Empty;
//    private string _Sph_Thry_sund_proof = string.Empty;
//    private string _Sph_Thry_syst_anly = string.Empty;
//    private string _Sph_Thry_nasmo = string.Empty;
//    private string _Sph_Thry_pit_pip = string.Empty;
//    private string _Sph_Thry_lar_ther = string.Empty;
//    private string _Sph_Thry_vide_rcrd = string.Empty;
//    private string _Sph_Thry_ton_press = string.Empty;
//    private string _Sph_Thry_torche = string.Empty;
//    private string _Sph_Thry_pic_charts = string.Empty;
//    private string _Sph_Thry_sound_make = string.Empty;
//    private string _Sph_Thry_draw_sund = string.Empty;
//    #endregion

//    #region Special Education
//    private string _spl_edu_pin_mirr = string.Empty;
//    private string _spl_edu_led = string.Empty;
//    private string _spl_edu_sund_act = string.Empty;
//    private string _spl_edu_opt_fib = string.Empty;
//    private string _spl_edu_blue_led_150 = string.Empty;
//    private string _spl_edu_rotat_drum = string.Empty;
//    private string _spl_edu_chime_frame = string.Empty;
//    private string _spl_edu_bol_swg = string.Empty;
//    private string _spl_edu_tyre_swing = string.Empty;
//    private string _spl_edu_rhy_rock = string.Empty;
//    private string _spl_edu_ball_pool = string.Empty;
//    private string _spl_edu_bean_bag = string.Empty;
//    private string _spl_edu_sim_puzzle = string.Empty;
//    private string _spl_edu_chrt_fizzle = string.Empty;
//    private string _spl_edu_ear_memory = string.Empty;
//    private string _spl_edu_fire_ball = string.Empty;
//    private string _spl_edu_led_bubb = string.Empty;
//    private string _spl_edu_blue_led = string.Empty;
//    private string _spl_edu_bubble_tub = string.Empty;
//    private string _spl_edu_led_bubble = string.Empty;
//    private string _spl_edu_mirror_chime = string.Empty;
//    private string _spl_edu_plat_swing = string.Empty;
//    private string _spl_edu_rope_lad = string.Empty;
//    private string _spl_edu_bal_brds = string.Empty;
//    private string _spl_edu_tune = string.Empty;
//    private string _spl_edu_real_size = string.Empty;
//    private string _spl_edu_build_blck = string.Empty;
//    private string _spl_edu_good_habit = string.Empty;
//    private string _spl_edu_stry_tell = string.Empty;
//    #endregion

//    #endregion

//    #region PUBLIC PROPERTIES

//    #region Occupational Therapy
//    public string Occ_Ther_Thr_Ball
//    {
//        get { return _Occ_Ther_Thr_Ball; }
//        set { _Occ_Ther_Thr_Ball = value; }
//    }
//    public string Occ_Ther_Bol_2f
//    {
//        get { return _Occ_Ther_Bol_2f; }
//        set { _Occ_Ther_Bol_2f = value; }
//    }
//    public string Occ_Ther_prone
//    {
//        get { return _Occ_Ther_prone; }
//        set { _Occ_Ther_prone = value; }
//    }
//    public string Occ_Ther_kaye
//    {
//        get { return _Occ_Ther_kaye; }
//        set { _Occ_Ther_kaye = value; }
//    }
//    public string Occ_Ther_bol_swg
//    {
//        get { return _Occ_Ther_bol_swg; }
//        set { _Occ_Ther_bol_swg = value; }
//    }
//    public string Occ_Ther_splint
//    {
//        get { return _Occ_Ther_splint; }
//        set { _Occ_Ther_splint = value; }
//    }
//    public string Occ_Ther_cut_out
//    {
//        get { return _Occ_Ther_cut_out; }
//        set { _Occ_Ther_cut_out = value; }
//    }
//    public string Occ_Ther_squ_toy
//    {
//        get { return _Occ_Ther_squ_toy; }
//        set { _Occ_Ther_squ_toy = value; }
//    }
//    public string Occ_Ther_sft_toy
//    {
//        get { return _Occ_Ther_sft_toy; }
//        set { _Occ_Ther_sft_toy = value; }
//    }
//    public string Occ_Ther_peg_brd
//    {
//        get { return _Occ_Ther_peg_brd; }
//        set { _Occ_Ther_peg_brd = value; }
//    }
//    public string Occ_Ther_gait
//    {
//        get { return _Occ_Ther_gait; }
//        set { _Occ_Ther_gait = value; }
//    }
//    public string Occ_Ther_plast_sp
//    {
//        get { return _Occ_Ther_plast_sp; }
//        set { _Occ_Ther_plast_sp = value; }
//    }
//    public string Occ_Ther_stain_steel
//    {
//        get { return _Occ_Ther_stain_steel; }
//        set { _Occ_Ther_stain_steel = value; }
//    }
//    public string Occ_Ther_led_lght
//    {
//        get { return _Occ_Ther_led_lght; }
//        set { _Occ_Ther_led_lght = value; }
//    }
//    public string Occ_Ther_row_mach
//    {
//        get { return _Occ_Ther_row_mach; }
//        set { _Occ_Ther_row_mach = value; }
//    }
//    public string Occ_Ther_shld_wheel
//    {
//        get { return _Occ_Ther_shld_wheel; }
//        set { _Occ_Ther_shld_wheel = value; }
//    }
//    public string Occ_Ther_cer_pal
//    {
//        get { return _Occ_Ther_cer_pal; }
//        set { _Occ_Ther_cer_pal = value; }
//    }
//    public string Occ_Ther_multi_act
//    {
//        get { return _Occ_Ther_multi_act; }
//        set { _Occ_Ther_multi_act = value; }
//    }
//    public string Occ_Ther_adl_brd_lock
//    {
//        get { return _Occ_Ther_adl_brd_lock; }
//        set { _Occ_Ther_adl_brd_lock = value; }
//    }
//    public string Occ_Ther_grip_ex
//    {
//        get { return _Occ_Ther_grip_ex; }
//        set { _Occ_Ther_grip_ex = value; }
//    }
//    public string Occ_Ther_pronat
//    {
//        get { return _Occ_Ther_pronat; }
//        set { _Occ_Ther_pronat = value; }
//    }
//    public string Occ_Ther_ank_exce
//    {
//        get { return _Occ_Ther_ank_exce; }
//        set { _Occ_Ther_ank_exce = value; }
//    }
//    public string Occ_Ther_post_trn
//    {
//        get { return _Occ_Ther_post_trn; }
//        set { _Occ_Ther_post_trn = value; }
//    }
//    public string Occ_Ther_wrt_roll
//    {
//        get { return _Occ_Ther_wrt_roll; }
//        set { _Occ_Ther_wrt_roll = value; }
//    }
//    public string Occ_Ther_ther_6f
//    {
//        get { return _Occ_Ther_ther_6f; }
//        set { _Occ_Ther_ther_6f = value; }
//    }
//    public string Occ_Ther_small_roll
//    {
//        get { return _Occ_Ther_small_roll; }
//        set { _Occ_Ther_small_roll = value; }
//    }
//    public string Occ_Ther_bal_brd
//    {
//        get { return _Occ_Ther_bal_brd; }
//        set { _Occ_Ther_bal_brd = value; }
//    }
//    public string Occ_Ther_tramp
//    {
//        get { return _Occ_Ther_tramp; }
//        set { _Occ_Ther_tramp = value; }
//    }
//    public string Occ_Ther_wood_ben
//    {
//        get { return _Occ_Ther_wood_ben; }
//        set { _Occ_Ther_wood_ben = value; }
//    }
//    public string Occ_Ther_spl_chair
//    {
//        get { return _Occ_Ther_spl_chair; }
//        set { _Occ_Ther_spl_chair = value; }
//    }
//    public string Occ_Ther_small_rat
//    {
//        get { return _Occ_Ther_small_rat; }
//        set { _Occ_Ther_small_rat = value; }
//    }
//    public string Occ_Ther_puj_bell
//    {
//        get { return _Occ_Ther_puj_bell; }
//        set { _Occ_Ther_puj_bell = value; }
//    }
//    public string Occ_Ther_thera_put
//    {
//        get { return _Occ_Ther_thera_put; }
//        set { _Occ_Ther_thera_put = value; }
//    }
//    public string Occ_Ther_ball_pool
//    {
//        get { return _Occ_Ther_ball_pool; }
//        set { _Occ_Ther_ball_pool = value; }
//    }
//    public string Occ_Ther_thick_hand
//    {
//        get { return _Occ_Ther_thick_hand; }
//        set { _Occ_Ther_thick_hand = value; }
//    }
//    public string Occ_Ther_plst_glss
//    {
//        get { return _Occ_Ther_plst_glss; }
//        set { _Occ_Ther_plst_glss = value; }
//    }
//    public string Occ_Ther_spot_cup
//    {
//        get { return _Occ_Ther_spot_cup; }
//        set { _Occ_Ther_spot_cup = value; }
//    }
//    public string Occ_Ther_bal_beam
//    {
//        get { return _Occ_Ther_bal_beam; }
//        set { _Occ_Ther_bal_beam = value; }
//    }
//    public string Occ_Ther_dex_ther
//    {
//        get { return _Occ_Ther_dex_ther; }
//        set { _Occ_Ther_dex_ther = value; }
//    }
//    public string Occ_Ther_sand_unt
//    {
//        get { return _Occ_Ther_sand_unt; }
//        set { _Occ_Ther_sand_unt = value; }
//    }
//    public string Occ_Ther_corner_chr
//    {
//        get { return _Occ_Ther_corner_chr; }
//        set { _Occ_Ther_corner_chr = value; }
//    }
//    public string Occ_Ther_adl_brd_button
//    {
//        get { return _Occ_Ther_adl_brd_button; }
//        set { _Occ_Ther_adl_brd_button = value; }
//    }
//    public string Occ_Ther_gym
//    {
//        get { return _Occ_Ther_gym; }
//        set { _Occ_Ther_gym = value; }
//    }
//    public string Occ_Ther_pyrd
//    {
//        get { return _Occ_Ther_pyrd; }
//        set { _Occ_Ther_pyrd = value; }
//    }
//    public string Occ_Ther_rpe_pull
//    {
//        get { return _Occ_Ther_rpe_pull; }
//        set { _Occ_Ther_rpe_pull = value; }
//    }
//    public string Occ_Ther_med_ball
//    {
//        get { return _Occ_Ther_med_ball; }
//        set { _Occ_Ther_med_ball = value; }
//    }
//    public string Occ_Ther_foot_rck
//    {
//        get { return _Occ_Ther_foot_rck; }
//        set { _Occ_Ther_foot_rck = value; }
//    }
//    #endregion

//    #region Physiotherapy
//    public string phy_phy_mat
//    {
//        get { return _phy_phy_mat; }
//        set { _phy_phy_mat = value; }
//    }
//    public string phy_wgt_jack
//    {
//        get { return _phy_wgt_jack; }
//        set { _phy_wgt_jack = value; }
//    }
//    public string phy_act_fun
//    {
//        get { return _phy_act_fun; }
//        set { _phy_act_fun = value; }
//    }
//    public string phy_squ_tble
//    {
//        get { return _phy_squ_tble; }
//        set { _phy_squ_tble = value; }
//    }
//    public string phy_trpd_dex
//    {
//        get { return _phy_trpd_dex; }
//        set { _phy_trpd_dex = value; }
//    }
//    public string phy_prll_ball
//    {
//        get { return _phy_prll_ball; }
//        set { _phy_prll_ball = value; }
//    }
//    public string phy_stand_frm
//    {
//        get { return _phy_stand_frm; }
//        set { _phy_stand_frm = value; }
//    }
//    public string phy_para_wax
//    {
//        get { return _phy_para_wax; }
//        set { _phy_para_wax = value; }
//    }
//    public string phy_wegt_buff
//    {
//        get { return _phy_wegt_buff; }
//        set { _phy_wegt_buff = value; }
//    }
//    public string phy_ladd_over
//    {
//        get { return _phy_ladd_over; }
//        set { _phy_ladd_over = value; }
//    }
//    public string phy_stat_cy
//    {
//        get { return _phy_stat_cy; }
//        set { _phy_stat_cy = value; }
//    }
//    public string phy_mar_wheel
//    {
//        get { return _phy_mar_wheel; }
//        set { _phy_mar_wheel = value; }
//    }
//    public string phy_bas_exc
//    {
//        get { return _phy_bas_exc; }
//        set { _phy_bas_exc = value; }
//    }
//    public string phy_wrt_hand
//    {
//        get { return _phy_wrt_hand; }
//        set { _phy_wrt_hand = value; }
//    }
//    public string phy_ank_exc
//    {
//        get { return _phy_ank_exc; }
//        set { _phy_ank_exc = value; }
//    }
//    public string phy_quad_exc
//    {
//        get { return _phy_quad_exc; }
//        set { _phy_quad_exc = value; }
//    }
//    public string phy_hot_cold
//    {
//        get { return _phy_hot_cold; }
//        set { _phy_hot_cold = value; }
//    }
//    public string phy_chir_dev
//    {
//        get { return _phy_chir_dev; }
//        set { _phy_chir_dev = value; }
//    }
//    public string phy_moto_int
//    {
//        get { return _phy_moto_int; }
//        set { _phy_moto_int = value; }
//    }
//    public string phy_int_lcd
//    {
//        get { return _phy_int_lcd; }
//        set { _phy_int_lcd = value; }
//    }
//    public string phy_ult_lcd
//    {
//        get { return _phy_ult_lcd; }
//        set { _phy_ult_lcd = value; }
//    }
//    public string phy_weg_blnk_2kg
//    {
//        get { return _phy_weg_blnk_2kg; }
//        set { _phy_weg_blnk_2kg = value; }
//    }
//    public string phy_small_roll_13_3
//    {
//        get { return _phy_small_roll_13_3; }
//        set { _phy_small_roll_13_3 = value; }
//    }
//    public string phy_vest_swg
//    {
//        get { return _phy_vest_swg; }
//        set { _phy_vest_swg = value; }
//    }
//    public string phy_stand_table
//    {
//        get { return _phy_stand_table; }
//        set { _phy_stand_table = value; }
//    }
//    public string phy_walk
//    {
//        get { return _phy_walk; }
//        set { _phy_walk = value; }
//    }
//    public string phy_cere
//    {
//        get { return _phy_cere; }
//        set { _phy_cere = value; }
//    }
//    public string phy_floor_sit
//    {
//        get { return _phy_floor_sit; }
//        set { _phy_floor_sit = value; }
//    }
//    public string phy_IR_UVR
//    {
//        get { return _phy_IR_UVR; }
//        set { _phy_IR_UVR = value; }
//    }
//    public string phy_mobi_stab
//    {
//        get { return _phy_mobi_stab; }
//        set { _phy_mobi_stab = value; }
//    }
//    public string phy_reci_pall
//    {
//        get { return _phy_reci_pall; }
//        set { _phy_reci_pall = value; }
//    }
//    public string phy_cont_pass
//    {
//        get { return _phy_cont_pass; }
//        set { _phy_cont_pass = value; }
//    }
//    public string phy_bas_equip
//    {
//        get { return _phy_bas_equip; }
//        set { _phy_bas_equip = value; }
//    }
//    public string phy_shld_exce
//    {
//        get { return _phy_shld_exce; }
//        set { _phy_shld_exce = value; }
//    }
//    public string phy_sup_exc
//    {
//        get { return _phy_sup_exc; }
//        set { _phy_sup_exc = value; }
//    }
//    public string phy_electr_mus
//    {
//        get { return _phy_electr_mus; }
//        set { _phy_electr_mus = value; }
//    }
//    public string phy_sand_bag
//    {
//        get { return _phy_sand_bag; }
//        set { _phy_sand_bag = value; }
//    }
//    public string phy_stan_sit
//    {
//        get { return _phy_stan_sit; }
//        set { _phy_stan_sit = value; }
//    }
//    public string phy_shrt_dial
//    {
//        get { return _phy_shrt_dial; }
//        set { _phy_shrt_dial = value; }
//    }
//    public string phy_moist_heat
//    {
//        get { return _phy_moist_heat; }
//        set { _phy_moist_heat = value; }
//    }
//    public string phy_laser_ther
//    {
//        get { return _phy_laser_ther; }
//        set { _phy_laser_ther = value; }
//    }
//    public string phy_contrat
//    {
//        get { return _phy_contrat; }
//        set { _phy_contrat = value; }
//    }
//    #endregion

//    #region Speech Therapy
//    public string Sph_Thry_sph_laug
//    {
//        get { return _Sph_Thry_sph_laug; }
//        set { _Sph_Thry_sph_laug = value; }
//    }
//    public string Sph_Thry_sph_thry_room
//    {
//        get { return _Sph_Thry_sph_thry_room; }
//        set { _Sph_Thry_sph_thry_room = value; }
//    }
//    public string Sph_Thry_room_shuld
//    {
//        get { return _Sph_Thry_room_shuld; }
//        set { _Sph_Thry_room_shuld = value; }
//    }
//    public string Sph_Thry_vaghmi
//    {
//        get { return _Sph_Thry_vaghmi; }
//        set { _Sph_Thry_vaghmi = value; }
//    }
//    public string Sph_Thry_spir
//    {
//        get { return _Sph_Thry_spir; }
//        set { _Sph_Thry_spir = value; }
//    }
//    public string Sph_Thry_electro
//    {
//        get { return _Sph_Thry_electro; }
//        set { _Sph_Thry_electro = value; }
//    }
//    public string Sph_Thry_dual_mir
//    {
//        get { return _Sph_Thry_dual_mir; }
//        set { _Sph_Thry_dual_mir = value; }
//    }
//    public string Sph_Thry_aud_mir
//    {
//        get { return _Sph_Thry_aud_mir; }
//        set { _Sph_Thry_aud_mir = value; }
//    }
//    public string Sph_Thry_toys_ess
//    {
//        get { return _Sph_Thry_toys_ess; }
//        set { _Sph_Thry_toys_ess = value; }
//    }
//    public string Sph_Thry_mirror
//    {
//        get { return _Sph_Thry_mirror; }
//        set { _Sph_Thry_mirror = value; }
//    }
//    public string Sph_Thry_flash_crd
//    {
//        get { return _Sph_Thry_flash_crd; }
//        set { _Sph_Thry_flash_crd = value; }
//    }
//    public string Sph_Thry_common
//    {
//        get { return _Sph_Thry_common; }
//        set { _Sph_Thry_common = value; }
//    }
//    public string Sph_Thry_toy_mat
//    {
//        get { return _Sph_Thry_toy_mat; }
//        set { _Sph_Thry_toy_mat = value; }
//    }
//    public string Sph_Thry_fing_pup
//    {
//        get { return _Sph_Thry_fing_pup; }
//        set { _Sph_Thry_fing_pup = value; }
//    }
//    public string Sph_Thry_pret_ply_kit
//    {
//        get { return _Sph_Thry_pret_ply_kit; }
//        set { _Sph_Thry_pret_ply_kit = value; }
//    }
//    public string Sph_Thry_prg_mont
//    {
//        get { return _Sph_Thry_prg_mont; }
//        set { _Sph_Thry_prg_mont = value; }
//    }
//    public string Sph_Thry_room_adq
//    {
//        get { return _Sph_Thry_room_adq; }
//        set { _Sph_Thry_room_adq = value; }
//    }
//    public string Sph_Thry_sund_proof
//    {
//        get { return _Sph_Thry_sund_proof; }
//        set { _Sph_Thry_sund_proof = value; }
//    }
//    public string Sph_Thry_syst_anly
//    {
//        get { return _Sph_Thry_syst_anly; }
//        set { _Sph_Thry_syst_anly = value; }
//    }
//    public string Sph_Thry_nasmo
//    {
//        get { return _Sph_Thry_nasmo; }
//        set { _Sph_Thry_nasmo = value; }
//    }
//    public string Sph_Thry_pit_pip
//    {
//        get { return _Sph_Thry_pit_pip; }
//        set { _Sph_Thry_pit_pip = value; }
//    }
//    public string Sph_Thry_lar_ther
//    {
//        get { return _Sph_Thry_lar_ther; }
//        set { _Sph_Thry_lar_ther = value; }
//    }
//    public string Sph_Thry_vide_rcrd
//    {
//        get { return _Sph_Thry_vide_rcrd; }
//        set { _Sph_Thry_vide_rcrd = value; }
//    }
//    public string Sph_Thry_ton_press
//    {
//        get { return _Sph_Thry_ton_press; }
//        set { _Sph_Thry_ton_press = value; }
//    }
//    public string Sph_Thry_torche
//    {
//        get { return _Sph_Thry_torche; }
//        set { _Sph_Thry_torche = value; }
//    }
//    public string Sph_Thry_pic_charts
//    {
//        get { return _Sph_Thry_pic_charts; }
//        set { _Sph_Thry_pic_charts = value; }
//    }
//    public string Sph_Thry_sound_make
//    {
//        get { return _Sph_Thry_sound_make; }
//        set { _Sph_Thry_sound_make = value; }
//    }
//    public string Sph_Thry_draw_sund
//    {
//        get { return _Sph_Thry_draw_sund; }
//        set { _Sph_Thry_draw_sund = value; }
//    }
//    #endregion

//    #region Special Education
//    public string spl_edu_pin_mirr
//    {
//        get { return _spl_edu_pin_mirr; }
//        set { _spl_edu_pin_mirr = value; }
//    }
//    public string spl_edu_led
//    {
//        get { return _spl_edu_led; }
//        set { _spl_edu_led = value; }
//    }
//    public string spl_edu_sund_act
//    {
//        get { return _spl_edu_sund_act; }
//        set { _spl_edu_sund_act = value; }
//    }
//    public string spl_edu_opt_fib
//    {
//        get { return _spl_edu_opt_fib; }
//        set { _spl_edu_opt_fib = value; }
//    }
//    public string spl_edu_blue_led_150
//    {
//        get { return _spl_edu_blue_led_150; }
//        set { _spl_edu_blue_led_150 = value; }
//    }
//    public string spl_edu_rotat_drum
//    {
//        get { return _spl_edu_rotat_drum; }
//        set { _spl_edu_rotat_drum = value; }
//    }
//    public string spl_edu_chime_frame
//    {
//        get { return _spl_edu_chime_frame; }
//        set { _spl_edu_chime_frame = value; }
//    }
//    public string spl_edu_bol_swg
//    {
//        get { return _spl_edu_bol_swg; }
//        set { _spl_edu_bol_swg = value; }
//    }
//    public string spl_edu_tyre_swing
//    {
//        get { return _spl_edu_tyre_swing; }
//        set { _spl_edu_tyre_swing = value; }
//    }
//    public string spl_edu_rhy_rock
//    {
//        get { return _spl_edu_rhy_rock; }
//        set { _spl_edu_rhy_rock = value; }
//    }
//    public string spl_edu_ball_pool
//    {
//        get { return _spl_edu_ball_pool; }
//        set { _spl_edu_ball_pool = value; }
//    }
//    public string spl_edu_bean_bag
//    {
//        get { return _spl_edu_bean_bag; }
//        set { _spl_edu_bean_bag = value; }
//    }
//    public string spl_edu_sim_puzzle
//    {
//        get { return _spl_edu_sim_puzzle; }
//        set { _spl_edu_sim_puzzle = value; }
//    }
//    public string spl_edu_chrt_fizzle
//    {
//        get { return _spl_edu_chrt_fizzle; }
//        set { _spl_edu_chrt_fizzle = value; }
//    }
//    public string spl_edu_ear_memory
//    {
//        get { return _spl_edu_ear_memory; }
//        set { _spl_edu_ear_memory = value; }
//    }
//    public string spl_edu_fire_ball
//    {
//        get { return _spl_edu_fire_ball; }
//        set { _spl_edu_fire_ball = value; }
//    }
//    public string spl_edu_led_bubb
//    {
//        get { return _spl_edu_led_bubb; }
//        set { _spl_edu_led_bubb = value; }
//    }
//    public string spl_edu_blue_led
//    {
//        get { return _spl_edu_blue_led; }
//        set { _spl_edu_blue_led = value; }
//    }
//    public string spl_edu_bubble_tub
//    {
//        get { return _spl_edu_bubble_tub; }
//        set { _spl_edu_bubble_tub = value; }
//    }
//    public string spl_edu_led_bubble
//    {
//        get { return _spl_edu_led_bubble; }
//        set { _spl_edu_led_bubble = value; }
//    }
//    public string spl_edu_mirror_chime
//    {
//        get { return _spl_edu_mirror_chime; }
//        set { _spl_edu_mirror_chime = value; }
//    }
//    public string spl_edu_plat_swing
//    {
//        get { return _spl_edu_plat_swing; }
//        set { _spl_edu_plat_swing = value; }
//    }
//    public string spl_edu_rope_lad
//    {
//        get { return _spl_edu_rope_lad; }
//        set { _spl_edu_rope_lad = value; }
//    }
//    public string spl_edu_bal_brds
//    {
//        get { return _spl_edu_bal_brds; }
//        set { _spl_edu_bal_brds = value; }
//    }
//    public string spl_edu_tune
//    {
//        get { return _spl_edu_tune; }
//        set { _spl_edu_tune = value; }
//    }
//    public string spl_edu_real_size
//    {
//        get { return _spl_edu_real_size; }
//        set { _spl_edu_real_size = value; }
//    }
//    public string spl_edu_build_blck
//    {
//        get { return _spl_edu_build_blck; }
//        set { _spl_edu_build_blck = value; }
//    }
//    public string spl_edu_good_habit
//    {
//        get { return _spl_edu_good_habit; }
//        set { _spl_edu_good_habit = value; }
//    }
//    public string spl_edu_stry_tell
//    {
//        get { return _spl_edu_stry_tell; }
//        set { _spl_edu_stry_tell = value; }
//    }
//    #endregion

//    #endregion
//}