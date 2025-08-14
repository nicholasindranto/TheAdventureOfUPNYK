using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ClickChangeImage : MonoBehaviour{
    private string[,] campusMap = new string[,] {
        // visual novel background
        { "GUI_backgroundVN", "Eksternal_ToGedungPattimura_Gerbang", "none", "none", "none", "none", "none", "none", "none", "none" },

        // lantai ground
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTI", "none", "Eksternal_ToFTI_Way_WayToFTI9", "none", "none", "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "none", "Eksternal_ToFTI_TUFTI_TUFTI", "none", "none" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "none", "none", "none", "none", "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTI", "none", "none", "none", "none" },
        { "Eksternal_ToFTI_TUFTI_TUFTI", "Eksternal_ToFTI_Way_WayToFTI9", "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTI", "none", "none", "none", "none", "none", "none", "none" },
        { "Eksternal_ToFTI_Way_WayToFTI1", "Eksternal_ToFTI_Way_WayToFTI2", "none", "none", "none", "Eksternal_ToKantinLapanganFTI_WayToKantinAndFTI4", "none", "none", "none", "none" },
        { "Eksternal_ToFTI_Way_WayToFTI2", "none", "none", "Eksternal_ToFTI_Way_WayToFTI1", "none", "none", "none", "Eksternal_ToFTI_Way_WayToFTI3", "none", "none" },
        { "Eksternal_ToFTI_Way_WayToFTI3", "none", "none", "Eksternal_ToFTI_Way_WayToFTI4", "none", "none", "none", "Eksternal_ToFTI_Way_WayToFTI2", "none", "none" },
        { "Eksternal_ToFTI_Way_WayToFTI4", "Eksternal_ToFTI_Way_WayToFTI3", "none", "none", "none", "none", "Eksternal_ToFTI_Way_WayToFTI5POV1", "none", "none", "none" },
        { "Eksternal_ToFTI_Way_WayToFTI5POV1", "none", "none", "none", "none", "Eksternal_ToFTI_Way_WayToFTI5POV2", "none", "none", "Eksternal_ToFTI_Way_WayToFTI4", "none" },
        { "Eksternal_ToFTI_Way_WayToFTI5POV2", "none", "none", "none", "none", "Eksternal_ToFTI_Way_WayToFTI5POV1", "none", "none", "Eksternal_ToFTI_Way_WayToFTI6", "none" },
        { "Eksternal_ToFTI_Way_WayToFTI6", "none", "none", "none", "Eksternal_ToFTI_Way_WayToFTI5POV2", "none", "none", "Eksternal_ToFTI_Way_WayToFTI7", "none", "none" },
        { "Eksternal_ToFTI_Way_WayToFTI7", "none", "none", "none", "none", "none", "Eksternal_ToFTI_Way_WayToFTI6", "Eksternal_ToFTI_Way_WayToFTI8", "none", "none" },
        { "Eksternal_ToFTI_Way_WayToFTI8", "none", "none", "Eksternal_ToFTI_Way_WayToFTI7", "none", "Eksternal_ToFTI_Way_WayToFTI9", "none", "none", "none", "none" },
        { "Eksternal_ToFTI_Way_WayToFTI9", "none", "none", "Eksternal_ToFTI_Way_WayToFTI8", "none", "none", "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTI", "Eksternal_ToFTI_TUFTI_TUFTI", "none", "none" },
        { "Eksternal_ToGedungPattimura_Gerbang", "none", "none", "none", "none", "none", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV1", "none", "none" },
        { "Eksternal_ToGedungPattimura_ParkirMobil", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV2", "none", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV1", "SpecialRoom_LG_Gazebo1", "none", "Lorong_LG_LL_LorongLGLLPOV3", "none" },
        { "Eksternal_ToGedungPattimura_ParkirMotorPOV1", "none", "Eksternal_ToGedungPattimura_Gerbang", "none", "none", "Eksternal_ToGedungPattimura_ParkirMobil", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV2", "SpecialRoom_LG_RMahasiswa_RKemahasiswaanPOV1", "none" },
        { "Eksternal_ToGedungPattimura_ParkirMotorPOV2", "none", "none", "none", "none", "none", "SpecialRoom_LG_RMahasiswa_RKemahasiswaanPOV1", "Eksternal_ToGedungPattimura_ParkirMobil", "Eksternal_ToGedungPattimura_GedungToLobby", "none" },
        { "Eksternal_ToGedungPattimura_ParkirMotorPOV3", "none", "none", "none", "none", "none", "Eksternal_ToGedungPattimura_GedungToLobby", "Eksternal_ToGedungPattimura_ParkirMotorPOV4", "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV2", "none" },
        { "Eksternal_ToGedungPattimura_ParkirMotorPOV4", "Lorong_LG_RL_LorongLGRLPOV3", "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV3", "none", "Lorong_LG_RR_LorongLGRRPOV3", "none", "none", "none" },
        { "Eksternal_ToGedungPattimura_GedungToLobby", "Eksternal_ToGedungPattimura_ParkirMotorPOV2", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV1", "none", "Lobby_LG_LobbyLG", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV3", "none", "none" },
        { "Eksternal_ToKantin_Kantin_Kantin", "none", "none", "Eksternal_ToKantin_Way_WayToKantin5", "none", "none", "none", "none", "none", "none" },
        { "Eksternal_ToKantin_Kantin_HalamanMakanKantin", "none", "none", "Eksternal_ToKantin_Way_WayToKantin6", "none", "none", "Eksternal_ToKantin_Way_WayToKantin5", "none", "none", "none" },
        { "Eksternal_ToKantin_Way_WayToKantin5", "Eksternal_ToKantinLapanganFTI_WayToKantinAndFTI4", "none", "Eksternal_ToKantin_Kantin_Kantin", "none", "Eksternal_ToKantin_Way_WayToKantin6", "none", "none", "none", "none" },
        { "Eksternal_ToKantin_Way_WayToKantin6", "none", "none", "none", "none", "Eksternal_ToKantin_Way_WayToKantin5", "none", "Eksternal_ToKantin_Kantin_HalamanMakanKantin", "none", "none" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "Lorong_LG_RL_LorongLGRLPOV3", "none", "Eksternal_ToLapangan_Way2_LuarLapanganPOV2", "Eksternal_ToLapangan_Way2_LuarLapanganPOV3", "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV2", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV4", "none", "none" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV2", "Eksternal_ToKantinLapanganFTI_WayToKantinAndFTI2", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV3", "none", "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "Eksternal_ToLapangan_Way2_LuarLapanganPOV2", "Eksternal_ToLapangan_Way2_LuarLapanganPOV3", "none", "none" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinAndFTI2", "none", "none", "none", "none", "Eksternal_ToKantinLapanganFTI_WayToKantinAndFTI3", "none", "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV2", "none", "none" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinAndFTI3", "none", "none", "Eksternal_ToKantinLapanganFTI_WayToKantinAndFTI2", "none", "Eksternal_ToKantinLapanganFTI_WayToKantinAndFTI4", "none", "none", "none", "none" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinAndFTI4", "none", "Eksternal_ToFTI_Way_WayToFTI1", "none", "none", "none", "Eksternal_ToKantinLapanganFTI_WayToKantinAndFTI3", "Eksternal_ToKantin_Kantin_Kantin", "Eksternal_ToKantin_Way_WayToKantin5", "none" },
        { "Eksternal_ToLapangan_LapanganDalam_LapanganPOVPintuWay2", "none", "none", "Eksternal_ToLapangan_Way2_PintuLapanganWay2", "none", "none", "Eksternal_ToLapangan_LapanganDalam_LapanganPOVPintuDekatWay1", "none", "Eksternal_ToLapangan_LapanganDalam_LapanganPOVDalam", "none" },
        { "Eksternal_ToLapangan_LapanganDalam_LapanganPOVDalam", "none", "none", "none", "none", "none", "Eksternal_ToLapangan_LapanganDalam_LapanganPOVPintuWay2", "none", "Eksternal_ToLapangan_LapanganDalam_LapanganPOVPintuJauhWay1", "none" },
        { "Eksternal_ToLapangan_LapanganDalam_LapanganPOVPintuDekatWay1", "none", "none", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan3POV2", "none", "Eksternal_ToLapangan_LapanganDalam_LapanganPOVDalam", "none", "Eksternal_ToLapangan_LapanganDalam_LapanganPOVPintuWay2", "none" },
        { "Eksternal_ToLapangan_LapanganDalam_LapanganPOVPintuJauhWay1", "Eksternal_ToLapangan_Way1_Way1ToLapangan4POV2", "none", "none", "none", "none", "Eksternal_ToLapangan_LapanganDalam_LapanganPOVDalam", "none", "Eksternal_ToLapangan_LapanganDalam_LapanganPOVPintuDekatWay1", "none" },
        { "Eksternal_ToLapangan_Way1_Way1ToLapangan1", "Lobby_LG_LobbyLGPOV3", "none", "RUKM_LG_RUKMAlkhawarizmi2", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan2POV1", "none", "Lorong_LG_RL_LorongLGRLPOV2", "none", "none" },
        { "Eksternal_ToLapangan_Way1_Way1ToLapangan2POV1", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan1", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan2POV2", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan4POV1", "Eksternal_ToLapangan_Way1_Way1ToLapangan3POV1", "none", "none" },
        { "Eksternal_ToLapangan_Way1_Way1ToLapangan2POV2", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan2POV1", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan1", "none", "none", "none", "none", "none" },
        { "Eksternal_ToLapangan_Way1_Way1ToLapangan3POV1", "none", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan2POV1", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan4POV1", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan3POV2", "none", "none" },
        { "Eksternal_ToLapangan_Way1_Way1ToLapangan3POV2", "Eksternal_ToLapangan_Way1_Way1ToLapangan3POV1", "none", "none", "none", "Eksternal_ToLapangan_LapanganDalam_LapanganPOVPintuDekatWay1", "none", "none", "none", "none" },
        { "Eksternal_ToLapangan_Way1_Way1ToLapangan4POV1", "none", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan4POV2", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan3POV1", "none", "none", "none", "none" },
        { "Eksternal_ToLapangan_Way1_Way1ToLapangan4POV2", "Eksternal_ToLapangan_Way1_Way1ToLapangan4POV1", "none", "none", "none", "Eksternal_ToLapangan_LapanganDalam_LapanganPOVPintuJauhWay1", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan3POV1", "none", "none" },
        { "Eksternal_ToLapangan_Way2_LuarLapanganPOV2", "none", "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "none", "Lorong_LG_RL_LorongLGRLPOV3", "none", "none", "Eksternal_ToLapangan_Way2_PintuLapanganWay2", "Eksternal_ToLapangan_Way2_LuarLapanganPOV3", "none" },
        { "Eksternal_ToLapangan_Way2_LuarLapanganPOV3", "none", "none", "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV2", "none", "none", "Eksternal_ToLapangan_Way2_LuarLapanganPOV2", "none", "Eksternal_ToLapangan_Way2_PintuLapanganWay2", "none" },
        { "Eksternal_ToLapangan_Way2_PintuLapanganWay2", "Eksternal_ToLapangan_Way2_LuarLapanganPOV3", "none", "none", "none", "Eksternal_ToLapangan_LapanganDalam_LapanganPOVPintuWay2", "none", "none", "none", "none" },

        { "KamarMandi_LG_KamarMandiLGDosen", "none", "none", "Lobby_LG_LobbyLGPOV1", "none", "none", "none", "none", "Lobby_LG_LobbyLGPOV2", "none" },
        { "KamarMandi_LG_KamarMandiLGPOV1", "none", "Lobby_LG_LobbyLGPOV3", "none", "none", "KamarMandi_LG_KamarMandiLGPOV2", "none", "none", "Lobby_LG_LobbyLGPOV4", "none" },
        { "KamarMandi_LG_KamarMandiLGPOV2", "KamarMandi_LG_KamarMandiLGPOV1", "none", "none", "none", "none", "none", "none", "none", "none" },

        { "Lab_LG_LR_LabPertambangan1", "Lorong_LG_LR_LorongLGLRPOV1", "none", "Lab_LG_LR_LabPertambangan2", "none", "none", "none", "Lorong_LG_LR_LorongLGLRPOV2", "none", "none" },
        { "Lab_LG_LR_LabPertambangan2", "Lorong_LG_LR_LorongLGLRPOV1", "none", "Lab_LG_LR_LabPertambangan3", "none", "none", "none", "Lab_LG_LR_LabPertambangan1", "none", "none" },
        { "Lab_LG_LR_LabPertambangan3", "Lorong_LG_LR_LorongLGLRPOV1", "none", "Lab_LG_LR_LabPertambangan4", "none", "none", "none", "Lab_LG_LR_LabPertambangan2", "none", "none" },
        { "Lab_LG_LR_LabPertambangan4", "Lorong_LG_LR_LorongLGLRPOV1", "none", "Lorong_LG_LR_LorongLGLRPOV3", "none", "none", "none", "Lab_LG_LR_LabPertambangan3", "none", "none" },
        { "Lab_LG_RL_LabTambangBatuBara1", "Lorong_LG_RL_LorongLGRLPOV1", "none", "Lab_LG_RL_LabTambangBatuBara2", "none", "none", "none", "Lorong_LG_RL_LorongLGRLPOV3", "none", "none" },
        { "Lab_LG_RL_LabTambangBatuBara2", "Lorong_LG_RL_LorongLGRLPOV1", "none", "Lab_LG_RL_LabTambangBatuBara3", "none", "none", "none", "Lab_LG_RL_LabTambangBatuBara1", "none", "none" },
        { "Lab_LG_RL_LabTambangBatuBara3", "Lorong_LG_RL_LorongLGRLPOV1", "none", "Lab_LG_RL_LabTambangBatuBara4", "none", "none", "none", "Lab_LG_RL_LabTambangBatuBara2", "none", "none" },
        { "Lab_LG_RL_LabTambangBatuBara4", "Lorong_LG_RL_LorongLGRLPOV1", "none", "Lorong_LG_RL_LorongLGRLPOV2", "none", "none", "none", "Lab_LG_RL_LabTambangBatuBara3", "none", "none" },
        { "Lab_LG_RR_LabPertanian1", "Lorong_LG_RR_LorongLGRRPOV1", "none", "Lorong_LG_RR_LorongLGRRPOV3", "none", "none", "none", "Lab_LG_RR_LabPertanian2", "none", "none" },
        { "Lab_LG_RR_LabPertanian2", "Lorong_LG_RR_LorongLGRRPOV1", "none", "Lab_LG_RR_LabPertanian1", "none", "none", "none", "Lab_LG_RR_LabPertanian3", "none", "none" },
        { "Lab_LG_RR_LabPertanian3", "Lorong_LG_RR_LorongLGRRPOV1", "none", "Lab_LG_RR_LabPertanian2", "none", "none", "none", "Lab_LG_RR_LabPertanian4", "none", "none" },
        { "Lab_LG_RR_LabPertanian4", "Lorong_LG_RR_LorongLGRRPOV1", "none", "Lab_LG_RR_LabPertanian3", "none", "none", "none", "Lorong_LG_RR_LorongLGRRPOV2", "none", "none" },
        { "Lab_LG_RR_LabPertanian5", "Lorong_LG_RR_LorongLGRRPOV3", "none", "none", "none", "none", "none", "none", "none", "none" },

        { "Lobby_LG_LobbyLG", "Lobby_LG_LobbyLGPOV4", "none", "Eksternal_ToGedungPattimura_GedungToLobby", "none", "Lobby_LG_LobbyLGPOV1", "none", "none", "none", "none" },
        { "Lobby_LG_LobbyLGPOV1", "Lobby_LG_LobbyLG", "none", "none", "Lorong_LG_LL_LorongLGLLPOV2", "KamarMandi_LG_KamarMandiLGDosen", "Lobby_LG_LobbyLGPOV2", "none", "none", "none" },
        { "Lobby_LG_LobbyLGPOV2", "KamarMandi_LG_KamarMandiLGDosen", "Lorong_LG_LR_LorongLGLRPOV2", "none", "none", "RUKM_LG_RUKMITClub", "Lobby_LG_LobbyLGPOV3", "none", "Lobby_LG_LobbyLGPOV1", "none" },
        { "Lobby_LG_LobbyLGPOV3", "RUKM_LG_RUKMAlkhawarizmi2", "Eksternal_ToLapangan_Way1_Way1ToLapangan1", "none", "Lorong_LG_RL_LorongLGRLPOV2", "KamarMandi_LG_KamarMandiLGPOV1", "Lobby_LG_LobbyLGPOV4", "none", "Lobby_LG_LobbyLGPOV2", "none" },
        { "Lobby_LG_LobbyLGPOV4", "KamarMandi_LG_KamarMandiLGPOV1", "Lorong_LG_RR_LorongLGRRPOV2", "none", "none", "Lobby_LG_LobbyLG", "none", "none", "Lobby_LG_LobbyLGPOV3", "none" },

        { "Lorong_LG_LL_LorongLGLLPOV1", "none", "none", "Lorong_LG_LL_LorongLGLLPOV2", "none", "SpecialRoom_LG_LL_WayToRDosen", "none", "Lorong_LG_LL_LorongLGLLPOV3", "none", "none" },
        { "Lorong_LG_LL_LorongLGLLPOV2", "Lobby_LG_LobbyLGPOV1", "none", "none", "SpecialRoom_LG_LL_WayToRDosen", "Lorong_LG_LL_LorongLGLLPOV3", "Lorong_LG_LL_LorongLGLLPOV1", "SpecialRoom_LG_StudentLoungePOV2", "none", "none" },
        { "Lorong_LG_LL_LorongLGLLPOV3", "none", "none", "SpecialRoom_LG_StudentLoungePOV1", "Lorong_LG_LL_LorongLGLLPOV1", "Lorong_LG_LL_LorongLGLLPOV2", "SpecialRoom_LG_LL_WayToRDosen", "SpecialRoom_LG_LL_GudangLG", "Eksternal_ToGedungPattimura_ParkirMobil", "none" },
        { "Lorong_LG_LR_LorongLGLRPOV1", "none", "none", "none", "none", "none", "Lorong_LG_LR_LorongLGLRPOV3", "none", "Lorong_LG_LR_LorongLGLRPOV2", "none" },
        { "Lorong_LG_LR_LorongLGLRPOV2", "Lobby_LG_LobbyLGPOV2", "none", "SpecialRoom_LG_StudentLoungePOV2", "Lorong_LG_LR_LorongLGLRPOV1", "Lorong_LG_LR_LorongLGLRPOV3", "Lab_LG_LR_LabPertambangan1", "none", "none", "none" },
        { "Lorong_LG_LR_LorongLGLRPOV3", "none", "Tangga_LG_Small_TanggaSmallPOV1V1", "none", "Lab_LG_LR_LabPertambangan4", "Lorong_LG_LR_LorongLGLRPOV2", "Lorong_LG_LR_LorongLGLRPOV1", "SpecialRoom_LG_StudentLoungePOV1", "none", "none" },
        { "Lorong_LG_RL_LorongLGRLPOV1", "none", "none", "none", "none", "none", "Lorong_LG_RL_LorongLGRLPOV2", "none", "Lorong_LG_RL_LorongLGRLPOV3", "none" },
        { "Lorong_LG_RL_LorongLGRLPOV2", "Lobby_LG_LobbyLGPOV3", "Eksternal_ToLapangan_Way1_Way1ToLapangan1", "none", "Lab_LG_RL_LabTambangBatuBara4", "Lorong_LG_RL_LorongLGRLPOV3", "Lorong_LG_RL_LorongLGRLPOV1", "none", "none", "none" },
        { "Lorong_LG_RL_LorongLGRLPOV3", "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "Eksternal_ToGedungPattimura_ParkirMotorPOV4", "Eksternal_ToGedungPattimura_ParkirMotorPOV4", "Lorong_LG_RL_LorongLGRLPOV1", "Lorong_LG_RL_LorongLGRLPOV2", "Lab_LG_RL_LabTambangBatuBara1", "none", "none", "none" },
        { "Lorong_LG_RR_LorongLGRRPOV1", "none", "none", "none", "none", "none", "Lorong_LG_RR_LorongLGRRPOV3", "none", "Lorong_LG_RR_LorongLGRRPOV2", "none" },
        { "Lorong_LG_RR_LorongLGRRPOV2", "Lobby_LG_LobbyLGPOV4", "none", "none", "Lorong_LG_RR_LorongLGRRPOV1", "Lorong_LG_RR_LorongLGRRPOV3", "none", "Lab_LG_RR_LabPertanian4", "none", "none" },
        { "Lorong_LG_RR_LorongLGRRPOV3", "none", "Lab_LG_RR_LabPertanian5", "none", "Lab_LG_RR_LabPertanian1", "Lorong_LG_RR_LorongLGRRPOV2", "Lorong_LG_RR_LorongLGRRPOV1", "Eksternal_ToGedungPattimura_ParkirMotorPOV4", "none", "none" },

        { "RUKM_LG_RUKMAlkhawarizmi2", "none", "none", "Tangga_LG_Large_TanggaLargePOV1V1", "none", "none", "none", "Eksternal_ToLapangan_Way1_Way1ToLapangan1", "Lobby_LG_LobbyLGPOV3", "none" },
        { "RUKM_LG_RUKMITClub", "none", "Lobby_LG_LobbyLGPOV2", "Lorong_LG_LR_LorongLGLRPOV2", "none", "none", "none", "Tangga_LG_Large_TanggaLargePOV1V1", "none", "none" },

        { "SpecialRoom_LG_LL_RSekreIF", "SpecialRoom_LG_LL_RPengelolaJurusan", "none", "SpecialRoom_LG_LL_RKajurIF", "none", "none", "none", "none", "none", "none" },
        { "SpecialRoom_LG_LL_RKajurIF", "SpecialRoom_LG_LL_RKoorProdiIF", "none", "none", "none", "none", "none", "SpecialRoom_LG_LL_RSekreIF", "none", "none" },
        { "SpecialRoom_LG_LL_RKoorProdiIF", "SpecialRoom_LG_LL_RKajurIF", "none", "SpecialRoom_LG_LL_RKoorProdiSI", "none", "none", "none", "none", "none", "none" },
        { "SpecialRoom_LG_LL_RKoorProdiSI", "none", "none", "SpecialRoom_LG_LL_RAkreditasiProdiSI", "none", "none", "none", "SpecialRoom_LG_LL_RKoorProdiIF", "none", "none" },
        { "SpecialRoom_LG_LL_RAkreditasiProdiSI", "none", "none", "SpecialRoom_LG_LL_RPengelolaJurusan", "none", "none", "none", "SpecialRoom_LG_LL_RKoorProdiSI", "none", "none" },
        { "SpecialRoom_LG_LL_RDosenPOV2", "none", "none", "none", "none", "none", "none", "SpecialRoom_LG_LL_RDosenPOV1", "none", "none" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "SpecialRoom_LG_LL_RDosenDanPengelolaJurusan", "none", "none", "none", "none", "SpecialRoom_LG_LL_RAkreditasiProdiSI", "none", "SpecialRoom_LG_LL_RSekreIF", "none" },
        { "SpecialRoom_LG_LL_RDosenPOV1", "none", "none", "SpecialRoom_LG_LL_RDosenDanPengelolaJurusan", "none", "none", "none", "SpecialRoom_LG_LL_RDosenPOV2", "none", "none" },
        { "SpecialRoom_LG_LL_RDosenDanPengelolaJurusan", "SpecialRoom_LG_LL_TU", "none", "SpecialRoom_LG_LL_RDosenPOV1", "none", "none", "none", "SpecialRoom_LG_LL_RPengelolaJurusan", "none", "none" },
        { "SpecialRoom_LG_LL_TU", "SpecialRoom_LG_LL_WayToRDosen", "none", "none", "SpecialRoom_LG_LL_RDosenDanPengelolaJurusan", "none", "none", "none", "none", "none" },
        { "SpecialRoom_LG_LL_WayToRDosen", "Lorong_LG_LL_LorongLGLLPOV1", "none", "Lorong_LG_LL_LorongLGLLPOV2", "none", "SpecialRoom_LG_LL_TU", "none", "Lorong_LG_LL_LorongLGLLPOV3", "none", "none" },
        { "SpecialRoom_LG_LL_GudangLG", "Lorong_LG_LL_LorongLGLLPOV3", "none", "none", "none", "none", "Eksternal_ToGedungPattimura_ParkirMobil", "none", "none", "none" },
        { "SpecialRoom_LG_LR_Pantry", "Lorong_LG_LR_LorongLGLRPOV3", "none", "Tangga_LG_Small_TanggaSmallPOV1V1", "none", "none", "none", "none", "none", "none" },
        { "SpecialRoom_LG_RMahasiswa_RKemahasiswaanPOV1", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV1", "none", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV2", "SpecialRoom_LG_RMahasiswa_HIMATIF", "none", "SpecialRoom_LG_RMahasiswa_BEMFTI", "none" },
        { "SpecialRoom_LG_RMahasiswa_HIMATIF", "none", "SpecialRoom_LG_RMahasiswa_RKemahasiswaanPOV1", "none", "none", "Eksternal_ToGedungPattimura_ParkirMotorPOV2", "none", "none", "none", "none" },
        { "SpecialRoom_LG_RMahasiswa_BEMFTI", "none", "SpecialRoom_LG_RMahasiswa_RKemahasiswaanPOV1", "none", "none", "none", "none", "Eksternal_ToGedungPattimura_Gerbang", "Eksternal_ToGedungPattimura_ParkirMotorPOV1", "none" },
        { "SpecialRoom_LG_Gazebo1", "none", "SpecialRoom_LG_Gazebo2", "none", "Eksternal_ToGedungPattimura_ParkirMobil", "none", "none", "none", "none", "none" },
        { "SpecialRoom_LG_Gazebo2", "none", "SpecialRoom_LG_Gazebo1", "none", "none", "none", "none", "none", "none", "none" },
        { "SpecialRoom_LG_StudentLoungePOV1", "Lorong_LG_LL_LorongLGLLPOV3", "none", "none", "none", "Lorong_LG_LR_LorongLGLRPOV3", "Lorong_LG_LR_LorongLGLRPOV1", "SpecialRoom_LG_StudentLoungePOV2", "Lorong_LG_LL_LorongLGLLPOV1", "none" },
        { "SpecialRoom_LG_StudentLoungePOV2", "none", "Lorong_LG_LR_LorongLGLRPOV2", "none", "none", "Lorong_LG_LL_LorongLGLLPOV2", "Lorong_LG_LL_LorongLGLLPOV1", "SpecialRoom_LG_StudentLoungePOV1", "Lorong_LG_LR_LorongLGLRPOV1", "none" },
    
        { "Tangga_LG_Small_TanggaSmallPOV1V1", "Lorong_LG_LR_LorongLGLRPOV3", "none", "none", "none", "Tangga_L1_Small_RR_TanggaSmallPOV2V1", "none", "SpecialRoom_LG_LR_Pantry", "none", "none" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "none", "RUKM_LG_RUKMITClub", "none", "none", "Tangga_L1_Large_TanggaLargePOV2V1", "none", "none", "RUKM_LG_RUKMAlkhawarizmi2", "none" },

        // lantai 1
        { "KamarMandi_L1_KamarMandiFemale", "none", "Lobby_L1_LobbyL1POV3", "none", "none", "KamarMandi_L1_POV1KamarMandiFemale", "none", "none", "Lobby_L1_LobbyL1POV4", "none" },
        { "KamarMandi_L1_POV1KamarMandiFemale", "KamarMandi_L1_KamarMandiFemale", "none", "none", "none", "none", "none", "KamarMandi_L1_POV2KamarMandiFemale", "none", "none" },
        { "KamarMandi_L1_POV2KamarMandiFemale", "none", "none", "none", "none", "none", "KamarMandi_L1_POV1KamarMandiFemale", "none", "none", "none" },
        { "KamarMandi_L1_KamarMandiMale", "none", "Lobby_L1_LobbyL1POV1", "none", "none", "KamarMandi_L1_POV1KamarMandiMale", "none", "none", "Lobby_L1_LobbyL1POV2", "none" },
        { "KamarMandi_L1_POV1KamarMandiMale", "none", "none", "none", "none", "KamarMandi_L1_KamarMandiMale", "none", "KamarMandi_L1_POV2KamarMandiMale", "none", "none" },
        { "KamarMandi_L1_POV2KamarMandiMale", "none", "none", "none", "none", "none", "none", "KamarMandi_L1_POV1KamarMandiMale", "none", "none" },
        
        { "Kelas_L1_LL_KelasL1LLPattI1B", "Lorong_L1_LL_LorongL1LLPOV1", "none", "SpecialRoom_L1_LL_RPengajaran", "none", "Kelas_L1_LL_KelasL1LLPattI1BPOV1", "none", "Kelas_L1_LL_KelasL1LLPattI1C", "none", "none" },
        { "Kelas_L1_LL_KelasL1LLPattI1BPOV1", "none", "none", "Kelas_L1_LL_KelasL1LLPattI1B", "none", "none", "none", "Kelas_L1_LL_KelasL1LLPattI1BPOV2", "none", "none" },
        { "Kelas_L1_LL_KelasL1LLPattI1BPOV2", "none", "none", "none", "none", "none", "none", "Kelas_L1_LL_KelasL1LLPattI1BPOV1", "none", "none" },
        { "Kelas_L1_LL_KelasL1LLPattI1C", "Lorong_L1_LL_LorongL1LLPOV1", "none", "Kelas_L1_LL_KelasL1LLPattI1B", "none", "Kelas_L1_LL_KelasL1LLPattI1CPOV1", "none", "Kelas_L1_LL_KelasL1LLPattI1D", "none", "none" },
        { "Kelas_L1_LL_KelasL1LLPattI1CPOV1", "Kelas_L1_LL_KelasL1LLPattI1C", "none", "none", "none", "none", "none", "none", "none", "none" },
        { "Kelas_L1_LL_KelasL1LLPattI1D", "Lorong_L1_LL_LorongL1LLPOV1", "none", "Kelas_L1_LL_KelasL1LLPattI1C", "none", "Kelas_L1_LL_KelasL1LLPattI1DPOV1", "none", "Lorong_L1_LL_LorongL1LLPOV3", "none", "none" },
        { "Kelas_L1_LL_KelasL1LLPattI1DPOV1", "none", "none", "Kelas_L1_LL_KelasL1LLPattI1D", "none", "none", "none", "Kelas_L1_LL_KelasL1LLPattI1DPOV2", "none", "none" },
        { "Kelas_L1_LL_KelasL1LLPattI1DPOV2", "none", "none", "none", "none", "none", "none", "Kelas_L1_LL_KelasL1LLPattI1DPOV1", "none", "none" },
        { "Kelas_L1_LR_KelasL1LRIFI3A", "none", "none", "Kelas_L1_LR_KelasL1LRIFI3B", "none", "Kelas_L1_LR_KelasL1LRIFI3APOV1", "none", "Lorong_L1_LR_LorongL1LRPOV2", "none", "none" },
        { "Kelas_L1_LR_KelasL1LRIFI3APOV1", "Kelas_L1_LR_KelasL1LRIFI3A", "none", "none", "none", "none", "none", "none", "none", "none" },
        { "Kelas_L1_LR_KelasL1LRIFI3B", "Lorong_L1_LR_LorongL1LRPOV1", "none", "Kelas_L1_LR_KelasL1LRIFI3C", "none", "Kelas_L1_LR_KelasL1LRIFI3BPOV1", "none", "Kelas_L1_LR_KelasL1LRIFI3A", "none", "none" },
        { "Kelas_L1_LR_KelasL1LRIFI3BPOV1", "Kelas_L1_LR_KelasL1LRIFI3B", "none", "none", "none", "none", "none", "none", "none", "none" },
        { "Kelas_L1_LR_KelasL1LRIFI3C", "Lorong_L1_LR_LorongL1LRPOV1", "none", "Kelas_L1_LR_KelasL1LRIFI3D", "none", "Kelas_L1_LR_KelasL1LRIFI3CPOV1", "none", "Kelas_L1_LR_KelasL1LRIFI3B", "none", "none" },
        { "Kelas_L1_LR_KelasL1LRIFI3CPOV1", "none", "none", "Kelas_L1_LR_KelasL1LRIFI3C", "none", "none", "none", "Kelas_L1_LR_KelasL1LRIFI3CPOV2", "none", "none" },
        { "Kelas_L1_LR_KelasL1LRIFI3CPOV2", "none", "none", "none", "none", "none", "none", "Kelas_L1_LR_KelasL1LRIFI3CPOV1", "none", "none" },
        { "Kelas_L1_LR_KelasL1LRIFI3D", "Lorong_L1_LR_LorongL1LRPOV1", "none", "Lorong_L1_LR_LorongL1LRPOV3", "none", "Kelas_L1_LR_KelasL1LRIFI3DPOV1", "none", "Kelas_L1_LR_KelasL1LRIFI3C", "none", "none" },
        { "Kelas_L1_LR_KelasL1LRIFI3DPOV1", "none", "none", "Kelas_L1_LR_KelasL1LRIFI3D", "none", "none", "none", "Kelas_L1_LR_KelasL1LRIFI3DPOV2", "none", "none" },
        { "Kelas_L1_LR_KelasL1LRIFI3DPOV2", "none", "none", "none", "none", "none", "none", "Kelas_L1_LR_KelasL1LRIFI3DPOV1", "none", "none" },

        { "Lab_L1_RL_LabPojokL1", "Lorong_L1_RL_LorongL1RLPOV1", "none", "Lorong_L1_RL_LorongL1RLPOV2", "none", "Lab_L1_RL_LabPojokL1POV1", "none", "Lab_L1_RL_LabKomputasi", "none", "none" },
        { "Lab_L1_RL_LabPojokL1POV1", "Lab_L1_RL_LabPojokL1", "none", "none", "none", "Lab_L1_RL_LabPojokL1POV2", "none", "none", "none", "none" },
        { "Lab_L1_RL_LabPojokL1POV2", "none", "none", "none", "none", "Lab_L1_RL_LabPojokL1POV1", "none", "none", "none", "none" },
        { "Lab_L1_RL_LabKomputasi", "Lorong_L1_RL_LorongL1RLPOV1", "none", "Lab_L1_RL_LabPojokL1", "none", "Lab_L1_RL_LabKomputasiPOV1", "none", "Lab_L1_RL_LabJaringan", "none", "none" },
        { "Lab_L1_RL_LabKomputasiPOV1", "none", "none", "none", "Lab_L1_RL_LabKomputasi", "none", "Lab_L1_RL_LabKomputasiPOV2", "Lab_L1_RL_LabKomputasiPOV3", "none", "none" },
        { "Lab_L1_RL_LabKomputasiPOV2", "none", "Lab_L1_RL_LabKomputasi", "none", "none", "none", "none", "Lab_L1_RL_LabKomputasiPOV3", "Lab_L1_RL_LabKomputasiPOV1", "none" },
        { "Lab_L1_RL_LabKomputasiPOV3", "none", "none", "none", "none", "none", "Lab_L1_RL_LabKomputasiPOV1", "Lab_L1_RL_LabKomputasiPOV2", "none", "none" },
        { "Lab_L1_RL_LabJaringan", "Lorong_L1_RL_LorongL1RLPOV1", "none", "Lab_L1_RL_LabKomputasi", "none", "Lab_L1_RL_LabJaringanPOV1", "none", "Lab_L1_RL_LabIOT", "none", "none" },
        { "Lab_L1_RL_LabJaringanPOV1", "none", "none", "none", "Lab_L1_RL_LabJaringan", "none", "Lab_L1_RL_LabJaringanPOV2", "Lab_L1_RL_LabJaringanPOV3", "none", "none" },
        { "Lab_L1_RL_LabJaringanPOV2", "none", "Lab_L1_RL_LabJaringan", "none", "none", "none", "none", "Lab_L1_RL_LabJaringanPOV3", "Lab_L1_RL_LabJaringanPOV1", "none" },
        { "Lab_L1_RL_LabJaringanPOV3", "none", "none", "none", "none", "none", "Lab_L1_RL_LabJaringanPOV1", "Lab_L1_RL_LabJaringanPOV2", "none", "none" },
        { "Lab_L1_RL_LabIOT", "Lorong_L1_RL_LorongL1RLPOV1", "none", "Lab_L1_RL_LabJaringan", "none", "Lab_L1_RL_LabIOTPOV1", "none", "Lorong_L1_RL_LorongL1RLPOV3", "none", "none" },
        { "Lab_L1_RL_LabIOTPOV1", "none", "none", "none", "Lab_L1_RL_LabIOT", "none", "Lab_L1_RL_LabIOTPOV2", "Lab_L1_RL_LabIOTPOV3", "none", "none" },
        { "Lab_L1_RL_LabIOTPOV2", "none", "Lab_L1_RL_LabIOT", "none", "none", "none", "none", "Lab_L1_RL_LabIOTPOV3", "Lab_L1_RL_LabIOTPOV1", "none" },
        { "Lab_L1_RL_LabIOTPOV3", "none", "none", "none", "none", "none", "Lab_L1_RL_LabIOTPOV1", "Lab_L1_RL_LabIOTPOV2", "none", "none" },
        { "Lab_L1_RR_LabRobotik", "Lorong_L1_RR_LorongL1RRPOV1", "none", "SpecialRoom_L1_RR_RSeminar", "none", "Lab_L1_RR_LabRobotikPOV1", "none", "Lab_L1_RR_LabCloud", "none", "none" },
        { "Lab_L1_RR_LabRobotikPOV1", "none", "none", "Lab_L1_RR_LabRobotik", "none", "Lab_L1_RR_LabRobotikPOV2", "none", "none", "none", "none" },
        { "Lab_L1_RR_LabRobotikPOV2", "Lab_L1_RR_LabRobotik", "none", "none", "none", "none", "none", "Lab_L1_RR_LabRobotikPOV1", "none", "none" },
        { "Lab_L1_RR_LabCloud", "Lorong_L1_RR_LorongL1RRPOV1", "none", "Lab_L1_RR_LabRobotik", "none", "Lab_L1_RR_LabCloudPOV2", "none", "SpecialRoom_L1_RR_MessRoom", "none", "none" },
        { "Lab_L1_RR_LabCloudPOV1", "none", "Lab_L1_RR_LabCloud", "none", "none", "none", "none", "Lab_L1_RR_LabCloudPOV2", "none", "none" },
        { "Lab_L1_RR_LabCloudPOV2", "none", "none", "none", "Lab_L1_RR_LabCloud", "Lab_L1_RR_LabCloudPOV1", "none", "none", "none", "none" },

        { "Lobby_L1_LobbyL1", "RUKM_L1_RUKMRUVY", "Tangga_L1_Large_TanggaLargePOV1V2", "none", "Tangga_L1_Large_TanggaLargePOV2V1", "RUKM_L1_RUKMHimasisfo", "none", "none", "none", "none" },
        { "Lobby_L1_LobbyL1POV1", "RUKM_L1_RUKMHimasisfo", "none", "none", "Lorong_L1_LL_LorongL1LLPOV2", "KamarMandi_L1_KamarMandiMale", "Lobby_L1_LobbyL1POV2", "none", "Lobby_L1_LobbyL1POV4", "none" },
        { "Lobby_L1_LobbyL1POV2", "KamarMandi_L1_KamarMandiMale", "Lorong_L1_LR_LorongL1LRPOV2", "none", "none", "none", "Lobby_L1_LobbyL1POV3", "none", "Lobby_L1_LobbyL1POV1", "none" },
        { "Lobby_L1_LobbyL1POV3", "none", "none", "none", "Lorong_L1_RL_LorongL1RLPOV2", "KamarMandi_L1_KamarMandiFemale", "Lobby_L1_LobbyL1POV4", "none", "Lobby_L1_LobbyL1POV2", "none" },
        { "Lobby_L1_LobbyL1POV4", "KamarMandi_L1_KamarMandiFemale", "Lorong_L1_RR_LorongL1RRPOV2", "none", "none", "RUKM_L1_RUKMRUVY", "Lobby_L1_LobbyL1POV1", "none", "Lobby_L1_LobbyL1POV3", "none" },

        { "Lorong_L1_LL_LorongL1LLPOV1", "none", "none", "none", "none", "none", "Kelas_L1_LL_KelasL1LLPattI1B", "none", "Lorong_L1_LL_LorongL1LLPOV3", "none" },
        { "Lorong_L1_LL_LorongL1LLPOV2", "Lobby_L1_LobbyL1POV1", "none", "none", "SpecialRoom_L1_LL_RPengajaran", "Lorong_L1_LL_LorongL1LLPOV3", "none", "none", "none", "none" },
        { "Lorong_L1_LL_LorongL1LLPOV3", "none", "none", "none", "Lorong_L1_LL_LorongL1LLPOV1", "Lorong_L1_LL_LorongL1LLPOV2", "Kelas_L1_LL_KelasL1LLPattI1D", "none", "Tangga_L1_Small_LL_TanggaSmallPOV1V2", "none" },
        { "Lorong_L1_LR_LorongL1LRPOV1", "none", "none", "none", "none", "none", "Lorong_L1_LR_LorongL1LRPOV3", "none", "Kelas_L1_LR_KelasL1LRIFI3B", "none" },
        { "Lorong_L1_LR_LorongL1LRPOV2", "Lobby_L1_LobbyL1POV2", "none", "none", "none", "Lorong_L1_LR_LorongL1LRPOV3", "Kelas_L1_LR_KelasL1LRIFI3A", "none", "none", "none" },
        { "Lorong_L1_LR_LorongL1LRPOV3", "none", "Tangga_L1_Small_LR_TanggaSmallPOV1V2", "none", "Kelas_L1_LR_KelasL1LRIFI3D", "Lorong_L1_LR_LorongL1LRPOV2", "Lorong_L1_LR_LorongL1LRPOV1", "none", "none", "none" },
        { "Lorong_L1_RL_LorongL1RLPOV1", "none", "none", "none", "none", "none", "Lorong_L1_RL_LorongL1RLPOV2", "none", "SpecialRoom_L1_RL_GudangArsip", "none" },
        { "Lorong_L1_RL_LorongL1RLPOV2", "Lobby_L1_LobbyL1POV3", "none", "none", "Lab_L1_RL_LabPojokL1", "Lorong_L1_RL_LorongL1RLPOV3", "Lorong_L1_RL_LorongL1RLPOV1", "none", "none", "none" },
        { "Lorong_L1_RL_LorongL1RLPOV3", "none", "none", "none", "Lorong_L1_RL_LorongL1RLPOV1", "Lorong_L1_RL_LorongL1RLPOV2", "Lab_L1_RL_LabIOT", "none", "SpecialRoom_L1_RL_GudangArsip", "none" },
        { "Lorong_L1_RR_LorongL1RRPOV1", "none", "none", "none", "none", "none", "Lorong_L1_RR_LorongL1RRPOV3", "none", "Lab_L1_RR_LabCloud", "none" },
        { "Lorong_L1_RR_LorongL1RRPOV2", "Lobby_L1_LobbyL1POV4", "none", "none", "Lorong_L1_RR_LorongL1RRPOV1", "Lorong_L1_RR_LorongL1RRPOV3", "SpecialRoom_L1_RR_MessRoom", "none", "none", "none" },
        { "Lorong_L1_RR_LorongL1RRPOV3", "none", "Tangga_L1_Small_RR_TanggaSmallPOV1V2", "none", "SpecialRoom_L1_RR_RSeminar", "Lorong_L1_RR_LorongL1RRPOV2", "Lorong_L1_RR_LorongL1RRPOV1", "none", "none", "none" },

        { "RUKM_L1_RUKMRUVY", "none", "Lobby_L1_LobbyL1POV4", "Lorong_L1_RR_LorongL1RRPOV2", "none", "none", "none", "Tangga_L1_Large_TanggaLargePOV1V2", "none", "none" },
        { "RUKM_L1_RUKMHimasisfo", "none", "none", "Tangga_L1_Large_TanggaLargePOV2V1", "none", "none", "none", "Lorong_L1_LL_LorongL1LLPOV2", "Lobby_L1_LobbyL1POV1", "none" },

        { "SpecialRoom_L1_LL_RPengajaran", "none", "none", "Lorong_L1_LL_LorongL1LLPOV2", "none", "SpecialRoom_L1_LL_RPengajaranPOV1", "none", "Kelas_L1_LL_KelasL1LLPattI1B", "none", "none" },
        { "SpecialRoom_L1_LL_RPengajaranPOV1", "none", "none", "SpecialRoom_L1_LL_RPengajaran", "none", "none", "none", "none", "none", "none" },
        { "SpecialRoom_L1_RR_RSeminar", "Lab_L1_RR_LabRobotik", "none", "Lorong_L1_RR_LorongL1RRPOV1", "none", "Lorong_L1_RR_LorongL1RRPOV3", "SpecialRoom_L1_RR_RSeminarPOV2PintuDepan", "none", "SpecialRoom_L1_RR_RSeminarPOV1PintuBelakang", "none" },
        { "SpecialRoom_L1_RR_MessRoom", "none", "none", "Lab_L1_RR_LabCloud", "none", "SpecialRoom_L1_RR_MessRoomPOV1", "none", "Lorong_L1_RR_LorongL1RRPOV2", "none", "none" },
        { "SpecialRoom_L1_RR_MessRoomPOV1", "none", "none", "SpecialRoom_L1_RR_MessRoom", "none", "none", "none", "SpecialRoom_L1_RR_MessRoomPOV2", "none", "none" },
        { "SpecialRoom_L1_RR_MessRoomPOV2", "none", "none", "none", "none", "none", "none", "SpecialRoom_L1_RR_MessRoomPOV1", "none", "none" },
        { "SpecialRoom_L1_RR_RSeminarPOV1PintuBelakang", "none", "none", "none", "SpecialRoom_L1_RR_RSeminar", "none", "SpecialRoom_L1_RR_RSeminarPOV2PintuDepan", "none", "SpecialRoom_L1_RR_RSeminarPOV4", "none" },
        { "SpecialRoom_L1_RR_RSeminarPOV2PintuDepan", "none", "SpecialRoom_L1_RR_RSeminar", "none", "none", "none", "SpecialRoom_L1_RR_RSeminarPOV3", "none", "SpecialRoom_L1_RR_RSeminarPOV1PintuBelakang", "none" },
        { "SpecialRoom_L1_RR_RSeminarPOV3", "none", "none", "none", "none", "none", "SpecialRoom_L1_RR_RSeminarPOV4", "none", "SpecialRoom_L1_RR_RSeminarPOV2PintuDepan", "none" },
        { "SpecialRoom_L1_RR_RSeminarPOV4", "none", "none", "none", "none", "none", "SpecialRoom_L1_RR_RSeminarPOV1PintuBelakang", "none", "SpecialRoom_L1_RR_RSeminarPOV3", "none" },
        { "SpecialRoom_L1_RL_GudangArsip", "Lorong_L1_RL_LorongL1RLPOV1", "none", "Lorong_L1_RL_LorongL1RLPOV3", "none", "none", "none", "none", "none", "none" },
        
        { "Tangga_L1_Large_TanggaLargePOV2V1", "Lobby_L1_LobbyL1", "none", "Tangga_L1_Large_TanggaLargePOV1V2", "none", "Tangga_LG_Large_TanggaLargePOV1V1", "none", "RUKM_L1_RUKMHimasisfo", "none", "none" },
        { "Tangga_L1_Large_TanggaLargePOV1V2", "Lobby_L1_LobbyL1", "none", "RUKM_L1_RUKMRUVY", "none", "Tangga_L2_Large_TanggaLargePOV2V2", "none", "Tangga_L1_Large_TanggaLargePOV2V1", "none", "none" },
        { "Tangga_L1_Small_LL_TanggaSmallPOV1V2", "Lorong_L1_LL_LorongL1LLPOV3", "none", "none", "none", "Tangga_L2_Small_LL_TanggaSmallPOV2V2", "none", "none", "none", "none" },
        { "Tangga_L1_Small_LR_TanggaSmallPOV1V2", "Lorong_L1_LR_LorongL1LRPOV3", "none", "none", "none", "Tangga_L2_Small_LR_TanggaSmallPOV2V2", "none", "none", "none", "none" },
        { "Tangga_L1_Small_RR_TanggaSmallPOV1V2", "Lorong_L1_RR_LorongL1RRPOV3", "none", "none", "none", "Tangga_L2_Small_RR_TanggaSmallPOV2V2", "none", "Tangga_L1_Small_RR_TanggaSmallPOV2V1", "none", "none" },
        { "Tangga_L1_Small_RR_TanggaSmallPOV2V1", "Lorong_L1_RR_LorongL1RRPOV3", "none", "Tangga_L1_Small_RR_TanggaSmallPOV1V2", "none", "Tangga_LG_Small_TanggaSmallPOV1V1", "none", "none", "none", "none" },
    
        // lantai 2
        { "KamarMandi_L2_KamarMandiFemale", "none", "Lobby_L2_LobbyL2POV3", "none", "none", "KamarMandi_L2_POV1KamarMandiFemale", "none", "none", "Lobby_L2_LobbyL2POV4", "none" },
        { "KamarMandi_L2_POV1KamarMandiFemale", "KamarMandi_L2_KamarMandiFemale", "none", "none", "none", "none", "none", "KamarMandi_L2_POV2KamarMandiFemale", "none", "none" },
        { "KamarMandi_L2_POV2KamarMandiFemale", "none", "none", "none", "none", "none", "KamarMandi_L2_POV1KamarMandiFemale", "none", "none", "none" },
        { "KamarMandi_L2_KamarMandiMale", "none", "Lobby_L2_LobbyL2POV1", "none", "none", "KamarMandi_L2_POV1KamarMandiMale", "none", "none", "Lobby_L2_LobbyL2POV2", "none" },
        { "KamarMandi_L2_POV1KamarMandiMale", "none", "none", "none", "none", "KamarMandi_L2_KamarMandiMale", "none", "KamarMandi_L2_POV2KamarMandiMale", "none", "none" },
        { "KamarMandi_L2_POV2KamarMandiMale", "none", "none", "none", "none", "none", "none", "KamarMandi_L2_POV1KamarMandiMale", "none", "none" },

        { "Kelas_L2_LL_KelasL2LLPattII1A", "Lorong_L2_LL_LorongL2LLPOV1", "none", "Lorong_L2_LL_LorongL2LLPOV2", "none", "Kelas_L2_LL_KelasL2LLPattII1APOV1", "none", "Kelas_L2_LL_KelasL2LLPattII1B", "none", "none" },
        { "Kelas_L2_LL_KelasL2LLPattII1APOV1", "none", "none", "Kelas_L2_LL_KelasL2LLPattII1A", "none", "none", "none", "none", "none", "none" },
        { "Kelas_L2_LL_KelasL2LLPattII1B", "Lorong_L2_LL_LorongL2LLPOV1", "none", "Kelas_L2_LL_KelasL2LLPattII1A", "none", "Kelas_L2_LL_KelasL2LLPattII1BPOV1", "none", "Kelas_L2_LL_KelasL2LLPattII1C", "none", "none" },
        { "Kelas_L2_LL_KelasL2LLPattII1BPOV1", "none", "none", "Kelas_L2_LL_KelasL2LLPattII1B", "none", "none", "none", "none", "none", "none" },
        { "Kelas_L2_LL_KelasL2LLPattII1C", "Lorong_L2_LL_LorongL2LLPOV1", "none", "Kelas_L2_LL_KelasL2LLPattII1B", "none", "Kelas_L2_LL_KelasL2LLPattII1CPOV1", "none", "Kelas_L2_LL_KelasL2LLPattII1D", "none", "none" },
        { "Kelas_L2_LL_KelasL2LLPattII1CPOV1", "none", "none", "Kelas_L2_LL_KelasL2LLPattII1C", "none", "none", "none", "Kelas_L2_LL_KelasL2LLPattII1CPOV2", "none", "none" },
        { "Kelas_L2_LL_KelasL2LLPattII1CPOV2", "none", "none", "none", "none", "none", "none", "Kelas_L2_LL_KelasL2LLPattII1CPOV1", "none", "none" },
        { "Kelas_L2_LL_KelasL2LLPattII1D", "Lorong_L2_LL_LorongL2LLPOV1", "none", "Kelas_L2_LL_KelasL2LLPattII1C", "none", "Kelas_L2_LL_KelasL2LLPattII1DPOV1", "none", "Lorong_L2_LL_LorongL2LLPOV3", "none", "none" },
        { "Kelas_L2_LL_KelasL2LLPattII1DPOV1", "none", "none", "Kelas_L2_LL_KelasL2LLPattII1D", "none", "none", "none", "Kelas_L2_LL_KelasL2LLPattII1DPOV2", "none", "none" },
        { "Kelas_L2_LL_KelasL2LLPattII1DPOV2", "none", "none", "none", "none", "none", "none", "Kelas_L2_LL_KelasL2LLPattII1DPOV1", "none", "none" },
        { "Kelas_L2_LR_KelasL2LRIFII3A", "Lorong_L2_LR_LorongL2LRPOV1", "none", "Kelas_L2_LR_KelasL2LRIFII3B", "none", "Kelas_L2_LR_KelasL2LRIFII3APOV1", "none", "Lorong_L2_LR_LorongL2LRPOV2", "none", "none" },
        { "Kelas_L2_LR_KelasL2LRIFII3APOV1", "Kelas_L2_LR_KelasL2LRIFII3A", "none", "none", "none", "none", "none", "none", "none", "none" },
        { "Kelas_L2_LR_KelasL2LRIFII3B", "Lorong_L2_LR_LorongL2LRPOV1", "none", "Kelas_L2_LR_KelasL2LRIFII3C", "none", "Kelas_L2_LR_KelasL2LRIFII3BPOV1", "none", "Kelas_L2_LR_KelasL2LRIFII3A", "none", "none" },
        { "Kelas_L2_LR_KelasL2LRIFII3BPOV1", "Kelas_L2_LR_KelasL2LRIFII3B", "none", "none", "none", "none", "none", "none", "none", "none" },
        { "Kelas_L2_LR_KelasL2LRIFII3C", "Lorong_L2_LR_LorongL2LRPOV1", "none", "Kelas_L2_LR_KelasL2LRIFII3D", "none", "Kelas_L2_LR_KelasL2LRIFII3CPOV1", "none", "Kelas_L2_LR_KelasL2LRIFII3B", "none", "none" },
        { "Kelas_L2_LR_KelasL2LRIFII3CPOV1", "none", "none", "Kelas_L2_LR_KelasL2LRIFII3C", "none", "none", "none", "Kelas_L2_LR_KelasL2LRIFII3CPOV2", "none", "none" },
        { "Kelas_L2_LR_KelasL2LRIFII3CPOV2", "none", "none", "none", "none", "none", "none", "Kelas_L2_LR_KelasL2LRIFII3CPOV1", "none", "none" },
        { "Kelas_L2_LR_KelasL2LRIFII3D", "Lorong_L2_LR_LorongL2LRPOV1", "none", "Lorong_L2_LR_LorongL2LRPOV3", "none", "Kelas_L2_LR_KelasL2LRIFII3DPOV1", "none", "Kelas_L2_LR_KelasL2LRIFII3C", "none", "none" },
        { "Kelas_L2_LR_KelasL2LRIFII3DPOV1", "none", "none", "Kelas_L2_LR_KelasL2LRIFII3D", "none", "none", "none", "Kelas_L2_LR_KelasL2LRIFII3DPOV2", "none", "none" },
        { "Kelas_L2_LR_KelasL2LRIFII3DPOV2", "none", "none", "none", "none", "none", "none", "Kelas_L2_LR_KelasL2LRIFII3DPOV1", "none", "none" },
        { "Kelas_L2_RR_KelasL2RRPattII2A", "Lorong_L2_RR_LorongL2RRPOV1", "none", "Kelas_L2_RR_KelasL2RRPattII2B", "none", "Kelas_L2_RR_KelasL2RRPattII2APOV1", "none", "Lorong_L2_RR_LorongL2RRPOV2", "none", "none" },
        { "Kelas_L2_RR_KelasL2RRPattII2APOV1", "none", "none", "Kelas_L2_RR_KelasL2RRPattII2A", "none", "none", "none", "none", "none", "none" },
        { "Kelas_L2_RR_KelasL2RRPattII2B", "Lorong_L2_RR_LorongL2RRPOV1", "none", "Kelas_L2_RR_KelasL2RRPattII2C", "none", "Kelas_L2_RR_KelasL2RRPattII2BPOV1", "none", "Kelas_L2_RR_KelasL2RRPattII2A", "none", "none" },
        { "Kelas_L2_RR_KelasL2RRPattII2BPOV1", "none", "none", "Kelas_L2_RR_KelasL2RRPattII2B", "none", "none", "none", "none", "none", "none" },
        { "Kelas_L2_RR_KelasL2RRPattII2C", "Lorong_L2_RR_LorongL2RRPOV1", "none", "Kelas_L2_RR_KelasL2RRPattII2D", "none", "Kelas_L2_RR_KelasL2RRPattII2CPOV1", "none", "Kelas_L2_RR_KelasL2RRPattII2B", "none", "none" },
        { "Kelas_L2_RR_KelasL2RRPattII2CPOV1", "none", "none", "Kelas_L2_RR_KelasL2RRPattII2C", "none", "none", "none", "Kelas_L2_RR_KelasL2RRPattII2CPOV2", "none", "none" },
        { "Kelas_L2_RR_KelasL2RRPattII2CPOV2", "none", "none", "none", "none", "none", "none", "Kelas_L2_RR_KelasL2RRPattII2CPOV1", "none", "none" },
        { "Kelas_L2_RR_KelasL2RRPattII2D", "Lorong_L2_RR_LorongL2RRPOV1", "none", "Lorong_L2_RR_LorongL2RRPOV3", "none", "Kelas_L2_RR_KelasL2RRPattII2DPOV1", "none", "Kelas_L2_RR_KelasL2RRPattII2C", "none", "none" },
        { "Kelas_L2_RR_KelasL2RRPattII2DPOV1", "none", "none", "Kelas_L2_RR_KelasL2RRPattII2D", "none", "none", "none", "Kelas_L2_RR_KelasL2RRPattII2DPOV2", "none", "none" },
        { "Kelas_L2_RR_KelasL2RRPattII2DPOV2", "none", "none", "none", "none", "none", "none", "Kelas_L2_RR_KelasL2RRPattII2DPOV1", "none", "none" },

        { "Lab_L2_RL_LabPojokL2", "Lorong_L2_RL_LorongL2RLPOV1", "none", "Lorong_L2_RL_LorongL2RLPOV2", "none", "Lab_L2_RL_LabPojokL2POV1", "none", "Lab_L2_RL_LabBasDat", "none", "none" },
        { "Lab_L2_RL_LabPojokL2POV1", "Lab_L2_RL_LabPojokL2", "none", "none", "none", "Lab_L2_RL_LabPojokL2POV2", "none", "none", "none", "none" },
        { "Lab_L2_RL_LabPojokL2POV2", "none", "none", "none", "none", "Lab_L2_RL_LabPojokL2POV1", "none", "none", "none", "none" },
        { "Lab_L2_RL_LabBasDat", "Lorong_L2_RL_LorongL2RLPOV1", "none", "Lab_L2_RL_LabPojokL2", "none", "Lab_L2_RL_LabBasDatPOV1", "none", "Lab_L2_RL_LabMobile", "none", "none" },
        { "Lab_L2_RL_LabBasDatPOV1", "none", "none", "none", "Lab_L2_RL_LabBasDat", "none", "Lab_L2_RL_LabBasDatPOV2", "Lab_L2_RL_LabBasDatPOV3", "none", "none" },
        { "Lab_L2_RL_LabBasDatPOV2", "none", "Lab_L2_RL_LabBasDat", "none", "none", "none", "none", "Lab_L2_RL_LabBasDatPOV3", "Lab_L2_RL_LabBasDatPOV1", "none" },
        { "Lab_L2_RL_LabBasDatPOV3", "none", "none", "none", "none", "none", "Lab_L2_RL_LabBasDatPOV1", "Lab_L2_RL_LabBasDatPOV2", "none", "none" },
        { "Lab_L2_RL_LabMobile", "Lorong_L2_RL_LorongL2RLPOV1", "none", "Lab_L2_RL_LabBasDat", "none", "Lab_L2_RL_LabMobilePOV1", "none", "Lab_L2_RL_LabGeoInfor", "none", "none" },
        { "Lab_L2_RL_LabMobilePOV1", "none", "none", "none", "Lab_L2_RL_LabMobile", "none", "Lab_L2_RL_LabMobilePOV2", "Lab_L2_RL_LabMobilePOV3", "none", "none" },
        { "Lab_L2_RL_LabMobilePOV2", "none", "Lab_L2_RL_LabMobile", "none", "none", "none", "none", "Lab_L2_RL_LabMobilePOV3", "Lab_L2_RL_LabMobilePOV1", "none" },
        { "Lab_L2_RL_LabMobilePOV3", "none", "none", "none", "none", "none", "Lab_L2_RL_LabMobilePOV1", "Lab_L2_RL_LabMobilePOV2", "none", "none" },
        { "Lab_L2_RL_LabGeoInfor", "Lorong_L2_RL_LorongL2RLPOV1", "none", "Lab_L2_RL_LabMobile", "none", "Lab_L2_RL_LabGeoInforPOV1", "none", "Lorong_L2_RL_LorongL2RLPOV3", "none", "none" },
        { "Lab_L2_RL_LabGeoInforPOV1", "none", "none", "none", "Lab_L2_RL_LabGeoInfor", "none", "Lab_L2_RL_LabGeoInforPOV2", "Lab_L2_RL_LabGeoInforPOV3", "none", "none" },
        { "Lab_L2_RL_LabGeoInforPOV2", "none", "Lab_L2_RL_LabGeoInfor", "none", "none", "none", "none", "Lab_L2_RL_LabGeoInforPOV3", "Lab_L2_RL_LabGeoInforPOV1", "none" },
        { "Lab_L2_RL_LabGeoInforPOV3", "none", "none", "none", "none", "none", "Lab_L2_RL_LabGeoInforPOV1", "Lab_L2_RL_LabGeoInforPOV2", "none", "none" },

        { "Lobby_L2_LobbyL2", "RUKM_L2_RUKMKSL", "Tangga_L2_Large_TanggaLargePOV1V2", "none", "Tangga_L2_Large_TanggaLargePOV2V2", "RUKM_L2_RUKMAlkhawarizmi1", "none", "none", "none", "none" },
        { "Lobby_L2_LobbyL2POV1", "RUKM_L2_RUKMAlkhawarizmi1", "none", "none", "Lorong_L2_LL_LorongL2LLPOV2", "KamarMandi_L2_KamarMandiMale", "Lobby_L2_LobbyL2POV2", "none", "Lobby_L2_LobbyL2POV4", "none" },
        { "Lobby_L2_LobbyL2POV2", "KamarMandi_L2_KamarMandiMale", "Lorong_L2_LR_LorongL2LRPOV2", "none", "none", "none", "Lobby_L2_LobbyL2POV3", "none", "Lobby_L2_LobbyL2POV1", "none" },
        { "Lobby_L2_LobbyL2POV3", "none", "none", "none", "Lorong_L2_RL_LorongL2RLPOV2", "KamarMandi_L2_KamarMandiFemale", "Lobby_L2_LobbyL2POV4", "none", "Lobby_L2_LobbyL2POV2", "none" },
        { "Lobby_L2_LobbyL2POV4", "KamarMandi_L2_KamarMandiFemale", "Lorong_L2_RR_LorongL2RRPOV2", "none", "none", "RUKM_L2_RUKMKSL", "Lobby_L2_LobbyL2POV1", "none", "Lobby_L2_LobbyL2POV3", "none" },

        { "Lorong_L2_LL_LorongL2LLPOV1", "none", "none", "none", "none", "none", "Lorong_L2_LL_LorongL2LLPOV2", "none", "Lorong_L2_LL_LorongL2LLPOV3", "none" },
        { "Lorong_L2_LL_LorongL2LLPOV2", "Lobby_L2_LobbyL2POV1", "none", "none", "Kelas_L2_LL_KelasL2LLPattII1A", "Lorong_L2_LL_LorongL2LLPOV3", "none", "none", "none", "none" },
        { "Lorong_L2_LL_LorongL2LLPOV3", "none", "none", "none", "Lorong_L2_LL_LorongL2LLPOV1", "Lorong_L2_LL_LorongL2LLPOV2", "Kelas_L2_LL_KelasL2LLPattII1D", "none", "Tangga_L2_Small_LL_TanggaSmallPOV1V2", "none" },
        { "Lorong_L2_LR_LorongL2LRPOV1", "none", "none", "none", "none", "none", "Lorong_L2_LR_LorongL2LRPOV3", "none", "Lorong_L2_LR_LorongL2LRPOV2", "none" },
        { "Lorong_L2_LR_LorongL2LRPOV2", "Lobby_L2_LobbyL2POV2", "none", "none", "Kelas_L2_LR_KelasL2LRIFII3A", "Lorong_L2_LR_LorongL2LRPOV3", "Kelas_L2_LR_KelasL2LRIFII3A", "none", "none", "none" },
        { "Lorong_L2_LR_LorongL2LRPOV3", "none", "Tangga_L2_Small_LR_TanggaSmallPOV1V2", "none", "Kelas_L2_LR_KelasL2LRIFII3D", "Lorong_L2_LR_LorongL2LRPOV2", "Lorong_L2_LR_LorongL2LRPOV1", "none", "none", "none" },
        { "Lorong_L2_RL_LorongL2RLPOV1", "none", "none", "none", "none", "none", "Lorong_L2_RL_LorongL2RLPOV2", "none", "SpecialRoom_L2_RL_GudangArsip", "none" },
        { "Lorong_L2_RL_LorongL2RLPOV2", "Lobby_L2_LobbyL2POV3", "none", "none", "Lab_L2_RL_LabPojokL2", "Lorong_L2_RL_LorongL2RLPOV3", "Lorong_L2_RL_LorongL2RLPOV1", "none", "none", "none" },
        { "Lorong_L2_RL_LorongL2RLPOV3", "none", "none", "none", "Lorong_L2_RL_LorongL2RLPOV1", "Lorong_L2_RL_LorongL2RLPOV2", "Lab_L2_RL_LabGeoInfor", "none", "SpecialRoom_L2_RL_GudangArsip", "none" },
        { "Lorong_L2_RR_LorongL2RRPOV1", "none", "none", "none", "none", "none", "Lorong_L2_RR_LorongL2RRPOV3", "none", "Lorong_L2_RR_LorongL2RRPOV2", "none" },
        { "Lorong_L2_RR_LorongL2RRPOV2", "Lobby_L2_LobbyL2POV4", "none", "none", "Lorong_L2_RR_LorongL2RRPOV1", "Lorong_L2_RR_LorongL2RRPOV3", "Kelas_L2_RR_KelasL2RRPattII2A", "none", "none", "none" },
        { "Lorong_L2_RR_LorongL2RRPOV3", "none", "Tangga_L2_Small_RR_TanggaSmallPOV1V2", "none", "Kelas_L2_RR_KelasL2RRPattII2D", "Lorong_L2_RR_LorongL2RRPOV2", "Lorong_L2_RR_LorongL2RRPOV1", "none", "none", "none" },

        { "RUKM_L2_RUKMKSL", "none", "Lobby_L2_LobbyL2POV4", "Lorong_L2_RR_LorongL2RRPOV2", "none", "none", "none", "Tangga_L2_Large_TanggaLargePOV1V2", "none", "none" },
        { "RUKM_L2_RUKMAlkhawarizmi1", "none", "none", "Tangga_L2_Large_TanggaLargePOV2V2", "none", "none", "none", "Lorong_L2_LL_LorongL2LLPOV2", "Lobby_L2_LobbyL2POV1", "none" },

        { "SpecialRoom_L2_RL_GudangArsip", "Lorong_L2_RL_LorongL2RLPOV1", "none", "Lorong_L2_RL_LorongL2RLPOV3", "none", "none", "none", "none", "none", "none" },

        { "Tangga_L2_Large_TanggaLargePOV1V2", "Lobby_L2_LobbyL2", "none", "RUKM_L2_RUKMKSL", "none", "Tangga_L3_Large_TanggaLargePOV2V2", "none", "Tangga_L2_Large_TanggaLargePOV2V2", "none", "none" },
        { "Tangga_L2_Large_TanggaLargePOV2V2", "Lobby_L2_LobbyL2", "none", "Tangga_L2_Large_TanggaLargePOV1V2", "none", "Tangga_L1_Large_TanggaLargePOV1V2", "none", "RUKM_L2_RUKMAlkhawarizmi1", "none", "none" },
        { "Tangga_L2_Small_LL_TanggaSmallPOV1V2", "Lorong_L2_LL_LorongL2LLPOV3", "none", "Tangga_L2_Small_LL_TanggaSmallPOV2V2", "none", "Tangga_L3_Small_LL_TanggaSmallPOV2V2", "none", "none", "none", "none" },
        { "Tangga_L2_Small_LL_TanggaSmallPOV2V2", "Lorong_L2_LL_LorongL2LLPOV3", "none", "none", "none", "Tangga_L1_Small_LL_TanggaSmallPOV1V2", "none", "Tangga_L2_Small_LL_TanggaSmallPOV1V2", "none", "none" },
        { "Tangga_L2_Small_LR_TanggaSmallPOV1V2", "Lorong_L2_LR_LorongL2LRPOV3", "none", "none", "none", "Tangga_L3_Small_LR_TanggaSmallPOV2V2", "none", "Tangga_L2_Small_LR_TanggaSmallPOV2V2", "none", "none" },
        { "Tangga_L2_Small_LR_TanggaSmallPOV2V2", "Lorong_L2_LR_LorongL2LRPOV3", "none", "Tangga_L2_Small_LR_TanggaSmallPOV1V2", "none", "Tangga_L1_Small_LR_TanggaSmallPOV1V2", "none", "none", "none", "none" },
        { "Tangga_L2_Small_RR_TanggaSmallPOV1V2", "Lorong_L2_RR_LorongL2RRPOV3", "none", "none", "none", "Tangga_L3_Small_RR_TanggaSmallPOV2V2", "none", "Tangga_L2_Small_RR_TanggaSmallPOV2V2", "none", "none" },
        { "Tangga_L2_Small_RR_TanggaSmallPOV2V2", "Lorong_L2_RR_LorongL2RRPOV3", "none", "Tangga_L2_Small_RR_TanggaSmallPOV1V2", "none", "Tangga_L1_Small_RR_TanggaSmallPOV1V2", "none", "none", "none", "none" },

        // lantai 3
        { "KamarMandi_L3_KamarMandiFemale", "none", "Lobby_L3_LobbyL3POV3", "none", "none", "KamarMandi_L3_POV1KamarMandiFemale", "none", "none", "Lobby_L3_LobbyL3POV4", "none" },
        { "KamarMandi_L3_POV1KamarMandiFemale", "KamarMandi_L3_KamarMandiFemale", "none", "none", "none", "none", "none", "KamarMandi_L3_POV2KamarMandiFemale", "none", "none" },
        { "KamarMandi_L3_POV2KamarMandiFemale", "none", "none", "none", "none", "none", "KamarMandi_L3_POV1KamarMandiFemale", "none", "none", "none" },
        { "KamarMandi_L3_KamarMandiMale", "none", "Lobby_L3_LobbyL3POV1", "none", "none", "KamarMandi_L3_POV1KamarMandiMale", "none", "none", "Lobby_L3_LobbyL3POV2", "none" },
        { "KamarMandi_L3_POV1KamarMandiMale", "none", "none", "none", "none", "KamarMandi_L3_KamarMandiMale", "none", "KamarMandi_L3_POV2KamarMandiMale", "none", "none" },
        { "KamarMandi_L3_POV2KamarMandiMale", "none", "none", "none", "none", "none", "none", "KamarMandi_L3_POV1KamarMandiMale", "none", "none" },

        { "Kelas_L3_LL_KelasL3LLPattIII1A", "Lorong_L3_LL_LorongL3LLPOV1", "none", "Lorong_L3_LL_LorongL3LLPOV2", "none", "none", "none", "Kelas_L3_LL_KelasL3LLPattIII1B", "none", "none" },
        { "Kelas_L3_LL_KelasL3LLPattIII1B", "Lorong_L3_LL_LorongL3LLPOV1", "none", "Kelas_L3_LL_KelasL3LLPattIII1A", "none", "none", "none", "Kelas_L3_LL_KelasL3LLPattIII1C", "none", "none" },
        { "Kelas_L3_LL_KelasL3LLPattIII1C", "Lorong_L3_LL_LorongL3LLPOV1", "none", "Kelas_L3_LL_KelasL3LLPattIII1B", "none", "none", "none", "Kelas_L3_LL_KelasL3LLPattIII1D", "none", "none" },
        { "Kelas_L3_LL_KelasL3LLPattIII1D", "Lorong_L3_LL_LorongL3LLPOV1", "none", "Kelas_L3_LL_KelasL3LLPattIII1C", "none", "none", "none", "Lorong_L3_LL_LorongL3LLPOV3", "none", "none" },
        { "Kelas_L3_LR_KelasL3LRIFIII3A", "Lorong_L3_LR_LorongL3LRPOV1", "none", "Kelas_L3_LR_KelasL3LRIFIII3B", "none", "Kelas_L3_LR_KelasL3LRIFIII3APOV1", "none", "Lorong_L3_LR_LorongL3LRPOV2", "none", "none" },
        { "Kelas_L3_LR_KelasL3LRIFIII3APOV1", "none", "none", "Kelas_L3_LR_KelasL3LRIFIII3A", "none", "none", "none", "Kelas_L3_LR_KelasL3LRIFIII3APOV2", "none", "none" },
        { "Kelas_L3_LR_KelasL3LRIFIII3APOV2", "none", "none", "none", "none", "none", "none", "Kelas_L3_LR_KelasL3LRIFIII3APOV1", "none", "none" },
        { "Kelas_L3_LR_KelasL3LRIFIII3B", "Lorong_L3_LR_LorongL3LRPOV1", "none", "Kelas_L3_LR_KelasL3LRIFIII3C", "none", "Kelas_L3_LR_KelasL3LRIFIII3BPOV1", "none", "Kelas_L3_LR_KelasL3LRIFIII3A", "none", "none" },
        { "Kelas_L3_LR_KelasL3LRIFIII3BPOV1", "none", "none", "Kelas_L3_LR_KelasL3LRIFIII3B", "none", "none", "none", "Kelas_L3_LR_KelasL3LRIFIII3BPOV2", "none", "none" },
        { "Kelas_L3_LR_KelasL3LRIFIII3BPOV2", "none", "none", "none", "none", "none", "none", "Kelas_L3_LR_KelasL3LRIFIII3BPOV1", "none", "none" },
        { "Kelas_L3_LR_KelasL3LRIFIII3C", "Lorong_L3_LR_LorongL3LRPOV1", "none", "Kelas_L3_LR_KelasL3LRIFIII3D", "none", "Kelas_L3_LR_KelasL3LRIFIII3CPOV1", "none", "Kelas_L3_LR_KelasL3LRIFIII3B", "none", "none" },
        { "Kelas_L3_LR_KelasL3LRIFIII3CPOV1", "Kelas_L3_LR_KelasL3LRIFIII3C", "none", "none", "none", "none", "none", "none", "none", "none" },
        { "Kelas_L3_LR_KelasL3LRIFIII3D", "Lorong_L3_LR_LorongL3LRPOV1", "none", "Lorong_L3_LR_LorongL3LRPOV3", "none", "Kelas_L3_LR_KelasL3LRIFIII3DPOV1", "none", "Kelas_L3_LR_KelasL3LRIFIII3C", "none", "none" },
        { "Kelas_L3_LR_KelasL3LRIFIII3DPOV1", "none", "none", "Kelas_L3_LR_KelasL3LRIFIII3D", "none", "none", "none", "none", "none", "none" },
        { "Kelas_L3_RR_KelasL3RRPattIII2A", "Lorong_L3_RR_LorongL3RRPOV2", "none", "Lorong_L3_RR_LorongL3RRPOV1", "none", "Kelas_L3_RR_KelasL3RRPattIII2B", "none", "none", "none", "none" },
        { "Kelas_L3_RR_KelasL3RRPattIII2B", "Lorong_L3_RR_LorongL3RRPOV1", "none", "Kelas_L3_RR_KelasL3RRPattIII2C", "none", "Kelas_L3_RR_KelasL3RRPattIII2BPOV1", "none", "Kelas_L3_RR_KelasL3RRPattIII2A", "none", "none" },
        { "Kelas_L3_RR_KelasL3RRPattIII2BPOV1", "none", "none", "none", "none", "none", "none", "Kelas_L3_RR_KelasL3RRPattIII2B", "none", "none" },
        { "Kelas_L3_RR_KelasL3RRPattIII2C", "Lorong_L3_RR_LorongL3RRPOV1", "none", "Lab_L3_RR_LabZettaByte", "none", "Kelas_L3_RR_KelasL3RRPattIII2CPOV1", "none", "Kelas_L3_RR_KelasL3RRPattIII2B", "none", "none" },
        { "Kelas_L3_RR_KelasL3RRPattIII2CPOV1", "none", "none", "Kelas_L3_RR_KelasL3RRPattIII2C", "none", "none", "none", "none", "none", "none" },

        { "Lab_L3_RR_LabZettaByte", "Lorong_L3_RR_LorongL3RRPOV1", "none", "Lorong_L3_RR_LorongL3RRPOV3", "none", "Lab_L3_RR_LabZettaBytePOV1", "none", "Kelas_L3_RR_KelasL3RRPattIII2C", "none", "none" },
        { "Lab_L3_RR_LabZettaBytePOV1", "none", "Lab_L3_RR_LabZettaByte", "none", "none", "none", "none", "none", "none", "none" },
        { "Lab_L3_RL_LabPemrograman", "Lorong_L3_RL_LorongL3RLPOV1", "none", "Lorong_L3_RL_LorongL3RLPOV2", "none", "Lab_L3_RL_LabPemrogramanPOV1", "none", "Lab_L3_RL_LabRancangBangun", "none", "none" },
        { "Lab_L3_RL_LabPemrogramanPOV1", "none", "none", "none", "Lab_L3_RL_LabPemrograman", "none", "none", "Lab_L3_RL_LabPemrogramanPOV2", "none", "none" },
        { "Lab_L3_RL_LabPemrogramanPOV2", "none", "none", "none", "none", "none", "none", "Lab_L3_RL_LabPemrogramanPOV1", "none", "none" },
        { "Lab_L3_RL_LabRancangBangun", "Lorong_L3_RL_LorongL3RLPOV1", "none", "Lab_L3_RL_LabPemrograman", "none", "Lab_L3_RL_LabRancangBangunPOV1", "none", "Lab_L3_RL_LabPengembangandanPengintegrasian", "none", "none" },
        { "Lab_L3_RL_LabRancangBangunPOV1", "none", "none", "none", "Lab_L3_RL_LabRancangBangun", "none", "none", "Lab_L3_RL_LabRancangBangunPOV2", "none", "none" },
        { "Lab_L3_RL_LabRancangBangunPOV2", "none", "none", "none", "none", "none", "none", "Lab_L3_RL_LabRancangBangunPOV1", "none", "none" },
        { "Lab_L3_RL_LabPengembangandanPengintegrasian", "Lorong_L3_RL_LorongL3RLPOV1", "none", "Lab_L3_RL_LabRancangBangun", "none", "Lab_L3_RL_LabPengembangandanPengintegrasianPOV1", "none", "Lorong_L3_RL_LorongL3RLPOV3", "none", "none" },
        { "Lab_L3_RL_LabPengembangandanPengintegrasianPOV1", "none", "none", "none", "Lab_L3_RL_LabPengembangandanPengintegrasian", "none", "none", "Lab_L3_RL_LabPengembangandanPengintegrasianPOV2", "none", "none" },
        { "Lab_L3_RL_LabPengembangandanPengintegrasianPOV2", "none", "none", "none", "none", "none", "none", "Lab_L3_RL_LabPengembangandanPengintegrasianPOV1", "none", "none" },

        { "Lobby_L3_LobbyL3", "SpecialRoom_L3_RTransitMTI", "none", "none", "Tangga_L3_Large_TanggaLargePOV2V2", "SpecialRoom_L3_RAsLabTI", "none", "none", "none", "none" },
        { "Lobby_L3_LobbyL3POV1", "SpecialRoom_L3_RAsLabTI", "none", "none", "Lorong_L3_LL_LorongL3LLPOV2", "KamarMandi_L3_KamarMandiMale", "Lobby_L2_LobbyL2POV2", "none", "Lobby_L3_LobbyL3POV4", "none" },
        { "Lobby_L3_LobbyL3POV2", "KamarMandi_L3_KamarMandiMale", "Lorong_L3_LR_LorongL3LRPOV2", "none", "none", "none", "Lobby_L3_LobbyL3POV3", "none", "Lobby_L3_LobbyL3POV1", "none" },
        { "Lobby_L3_LobbyL3POV3", "none", "none", "none", "Lorong_L3_RL_LorongL3RLPOV2", "KamarMandi_L3_KamarMandiFemale", "Lobby_L3_LobbyL3POV4", "none", "Lobby_L3_LobbyL3POV2", "none" },
        { "Lobby_L3_LobbyL3POV4", "KamarMandi_L3_KamarMandiFemale", "Lorong_L3_RR_LorongL3RRPOV2", "none", "none", "SpecialRoom_L3_RTransitMTI", "Lobby_L3_LobbyL3POV1", "none", "Lobby_L3_LobbyL3POV3", "none" },

        { "Lorong_L3_LL_LorongL3LLPOV1", "none", "none", "none", "none", "none", "Lorong_L3_LL_LorongL3LLPOV2", "none", "Lorong_L3_LL_LorongL3LLPOV3", "none" },
        { "Lorong_L3_LL_LorongL3LLPOV2", "Lobby_L3_LobbyL3POV1", "none", "none", "Kelas_L3_LL_KelasL3LLPattIII1A", "Lorong_L3_LL_LorongL3LLPOV3", "none", "none", "none", "none" },
        { "Lorong_L3_LL_LorongL3LLPOV3", "none", "none", "none", "Lorong_L3_LL_LorongL3LLPOV1", "Lorong_L3_LL_LorongL3LLPOV2", "Kelas_L3_LL_KelasL3LLPattIII1D", "none", "Tangga_L3_Small_LL_TanggaSmallPOV2V2", "none" },
        { "Lorong_L3_LR_LorongL3LRPOV1", "none", "none", "none", "none", "none", "Lorong_L3_LR_LorongL3LRPOV3", "none", "Lorong_L3_LR_LorongL3LRPOV2", "none" },
        { "Lorong_L3_LR_LorongL3LRPOV2", "Lobby_L3_LobbyL3POV2", "none", "none", "Kelas_L3_LR_KelasL3LRIFIII3A", "Lorong_L3_LR_LorongL3LRPOV3", "Kelas_L3_LR_KelasL3LRIFIII3A", "none", "none", "none" },
        { "Lorong_L3_LR_LorongL3LRPOV3", "none", "Tangga_L3_Small_LR_TanggaSmallPOV2V2", "none", "Kelas_L3_LR_KelasL3LRIFIII3D", "Lorong_L3_LR_LorongL3LRPOV2", "Lorong_L3_LR_LorongL3LRPOV1", "none", "none", "none" },
        { "Lorong_L3_RL_LorongL3RLPOV1", "none", "none", "none", "none", "none", "Lorong_L3_RL_LorongL3RLPOV2", "none", "SpecialRoom_L3_RL_GudangArsip", "none" },
        { "Lorong_L3_RL_LorongL3RLPOV2", "Lobby_L3_LobbyL3POV3", "none", "none", "Lab_L3_RL_LabPemrograman", "Lorong_L3_RL_LorongL3RLPOV3", "Lorong_L3_RL_LorongL3RLPOV1", "none", "none", "none" },
        { "Lorong_L3_RL_LorongL3RLPOV3", "none", "none", "none", "Lorong_L3_RL_LorongL3RLPOV1", "Lorong_L3_RL_LorongL3RLPOV2", "Lab_L3_RL_LabPengembangandanPengintegrasian", "none", "SpecialRoom_L3_RL_GudangArsip", "none" },
        { "Lorong_L3_RR_LorongL3RRPOV1", "none", "none", "none", "none", "none", "Lorong_L3_RR_LorongL3RRPOV3", "none", "Lorong_L3_RR_LorongL3RRPOV2", "none" },
        { "Lorong_L3_RR_LorongL3RRPOV2", "Lobby_L3_LobbyL3POV4", "none", "none", "Lorong_L3_RR_LorongL3RRPOV1", "Lorong_L3_RR_LorongL3RRPOV3", "Kelas_L3_RR_KelasL3RRPattIII2A", "none", "none", "none" },
        { "Lorong_L3_RR_LorongL3RRPOV3", "none", "Tangga_L3_Small_RR_TanggaSmallPOV2V2", "none", "Lab_L3_RR_LabZettaByte", "Lorong_L3_RR_LorongL3RRPOV2", "Lorong_L3_RR_LorongL3RRPOV1", "none", "none", "none" },

        { "SpecialRoom_L3_RTransitMTI", "none", "Lobby_L3_LobbyL3POV4", "Lorong_L3_RR_LorongL3RRPOV2", "none", "none", "none", "Tangga_L3_Large_TanggaLargePOV2V2", "none", "none" },
        { "SpecialRoom_L3_RAsLabTI", "none", "none", "Tangga_L3_Large_TanggaLargePOV2V2", "none", "none", "none", "Lorong_L3_LL_LorongL3LLPOV2", "Lobby_L3_LobbyL3POV1", "none" },
        { "SpecialRoom_L3_RL_GudangArsip", "Lorong_L3_RL_LorongL3RLPOV1", "none", "Lorong_L3_RL_LorongL3RLPOV3", "none", "none", "none", "none", "none", "none" },
    
        { "Tangga_L3_Large_TanggaLargePOV2V2", "Lobby_L3_LobbyL3", "none", "SpecialRoom_L3_RTransitMTI", "none", "Tangga_L2_Large_TanggaLargePOV1V2", "none", "SpecialRoom_L3_RAsLabTI", "none", "none" },
        { "Tangga_L3_Small_LL_TanggaSmallPOV2V2", "Lorong_L3_LL_LorongL3LLPOV3", "none", "none", "none", "Tangga_L2_Small_LL_TanggaSmallPOV1V2", "none", "none", "none", "none" },
        { "Tangga_L3_Small_LR_TanggaSmallPOV2V2", "Lorong_L3_LR_LorongL3LRPOV3", "none", "none", "none", "Tangga_L2_Small_LR_TanggaSmallPOV1V2", "none", "none", "none", "none" },
        { "Tangga_L3_Small_RR_TanggaSmallPOV2V2", "Lorong_L3_RR_LorongL3RRPOV3", "none", "none", "none", "Tangga_L2_Small_RR_TanggaSmallPOV1V2", "none", "none", "none", "none" },
    };
    private Image background, characterPortraitLeft, characterPortraitRight, textBox, nameBox, bgVN, bgMissionTransparent, bgMission, radar, bgStepInfo, bgScoreInfo, bgCurrLoc;
    private Button right, downRight, down, downLeft, left, upLeft, up, upRight, middle, next, skip, quit, mission;
    private TextMeshProUGUI naratorDialog, characterName, characterDialog, missionName, missionDesc, description, clue, missionClue, stepInfo, scoreInfo, currLoc, textRight, textDownRight, textDown, textDownLeft, textLeft, textUpLeft, textUp, textUpRight;
    private GameObject portalPrefab;
    private string isVN = "none";
    private bool isMissionTab = false;
    private int currentMission = -1;
    private int currentVN = -1;
    private int totalScore = 0;
    private int score = 0;
    private string predicate = "none";
    private string ending = "belum";
    private int step = 0;
    private AudioSource ambienceCampus, ambienceMedieval;
    private float disappearDelay = 5f;
    private string[,] visualNovelDialog = new string[,] {
        { "GUI_backgroundVN", "narator", "Sore itu, Jean dan Coral berjalan pulang menyusuri jalanan yang mereka kenal dengan baik. Kota Blizz, dengan segala sudut yang pernah mereka jelajahi, kini terasa terlalu kecil untuk menampung semangat petualangan mereka.", "none", "none", "no" },
        { "GUI_backgroundVN", "jean_neutral", "Sepertinya kita benar-benar sudah kehabisan tempat, Coral... Hutan? Gunung? Semuanya sudah kita taklukkan sejak kecil.", "jean_neutral", "coral_happy", "no" },
        { "GUI_backgroundVN", "coral_happy", "Yah, mungkin kita memang butuh istirahat, Jean. Tapi siapa tahu, petualangan baru akan segera menghampiri kita!", "jean_neutral", "coral_happy", "no" },
        { "GUI_backgroundVN", "narator", "Jean tertawa kecil, mencoba membayangkan kemungkinan itu. Namun, sebelum sempat mereka melangkah lebih jauh, sebuah kilauan biru muncul di depan mereka—muncul dari udara tipis, seperti sebuah keajaiban tak terduga.", "none", "none", "no" },
        { "GUI_backgroundVN", "jean_surprised", "Apa itu?!", "jean_surprised", "coral_surprised", "no" },
        { "GUI_backgroundVN", "coral_surprised", "Astaga... Itu... portal?", "jean_surprised", "coral_surprised", "no" },
        { "GUI_backgroundVN", "narator", "Tanpa peringatan, portal biru itu semakin mendekat, seolah menarik mereka ke dalam pusaran misterius. Tak ada waktu untuk berpikir. Dalam sekejap mata, tubuh mereka terserap ke dalam cahaya yang memukau.", "none", "none", "no" },
        { "GUI_backgroundVN", "narator", "Dunia yang mereka kenal berubah menjadi kegelapan. Perlahan, Jean membuka matanya... dan yang pertama kali ia sadari adalah betapa asingnya segalanya. Tubuhnya terasa berbeda, pakaiannya... pakaian abad pertengahan?", "none", "none", "no" },
        { "GUI_backgroundVN", "jean_medieval", "Apa... apa yang terjadi? Coral? Coral, bangun!", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "narator", "Jean mengguncang sahabatnya yang terbaring tak sadarkan diri di sebelahnya. Setelah beberapa saat, Coral membuka matanya, tapi yang ia tunjukkan bukanlah ekspresi lega.", "none", "none", "no" },
        { "GUI_backgroundVN", "coral_medieval", "Si-siapa kamu?! Jauhi aku!", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "jean_medieval", "Apa?! Coral, ini aku... Jean! Apa yang terjadi denganmu?", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "narator", "Dengan hati-hati, Jean menjelaskan semua hal yang hanya mereka berdua tahu. Cerita tentang petualangan mereka sejak kecil, rahasia kecil yang hanya Coral yang tahu.", "none", "none", "no" },
        { "GUI_backgroundVN", "jean_medieval", "Coral, tunggu! Ini aku, Jean!", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "coral_medieval", "Tidak mungkin! Kau bukan Jean! Jean tidak terlihat seperti itu!", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "jean_medieval", "Aku tahu ini aneh, tapi dengar aku. Aku bisa menjelaskan! Aku tahu segalanya tentangmu!", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "jean_medieval", "Ingat, kita bertemu di Sekolah Dasar saat aku jatuh dari sepeda. Kau yang membantuku berdiri.", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "coral_medieval", "Aku... bagaimana kau tahu itu?", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "jean_medieval", "Dan kita pernah sembunyi di hutan dekat rumahmu untuk menghindari keramaian kota saat festival. Itu rahasia kita, hanya kau dan aku yang tahu.", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "narator", "Perlahan, Coral mulai tenang, tapi masih ragu.", "none", "none", "no" },
        { "GUI_backgroundVN", "coral_medieval", "Tunggu... Jean? Tapi... wajahmu... Kamu berbeda!", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "jean_medieval", "Aku juga tidak tahu kenapa. Kita... kita berada di tempat yang asing. Dan pakaian ini... Aku tidak paham!", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "narator", "Saat ketegangan mereda, mereka mulai memerhatikan lingkungan sekitar. Jean dan Coral, yang sebelumnya mengenakan pakaian modern, kini mengenakan pakaian abad pertengahan. Dunia ini bukanlah Blizz yang mereka kenal.", "none", "none", "no" },
        { "GUI_backgroundVN", "coral_medieval", "Apa ini mimpi buruk atau... sesuatu yang lebih?", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "jean_medieval", "Kita harus mencari tahu apa yang terjadi. Ayo, kita cari orang lain.", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "narator", "Dengan penuh kebingungan, Jean dan Coral mulai berjalan menyusuri jalan tak dikenal. Tak jauh dari sana, seorang pemuda dengan pakaian serupa menyambut mereka.", "none", "none", "no" },
        { "GUI_backgroundVN", "asher", "Kalian terlihat seperti tersesat... Mungkin kalian ingin bertemu dengan Raja Lornz?", "asher", "jean_medieval", "no" },
        { "GUI_backgroundVN", "jean_medieval", "Raja... Lornz?", "asher", "jean_medieval", "no" },
        { "GUI_backgroundVN", "asher", "Ya. Dia mungkin tahu lebih banyak tentang kalian daripada kalian tahu tentang dirimu sendiri. Ikuti jalan ini, dan kalian akan sampai di tempat terbesar di kota ini, Universitas Pembangunan Nasional. Di sanalah Raja berada.", "asher", "jean_medieval", "no" },
        { "GUI_backgroundVN", "narator", "Jean dan Coral saling berpandangan, keraguan tergambar jelas di mata mereka. Tapi mereka tahu bahwa mencari Raja mungkin satu-satunya cara untuk memahami situasi ini... dan mungkin, untuk menemukan jalan pulang.", "none", "none", "no" },
        { "GUI_backgroundVN", "jean_medieval", "Baiklah. Ayo, Coral. Kita harus tetap bersama.", "jean_medieval", "coral_medieval", "no" },
        { "GUI_backgroundVN", "end", "none", "none", "none", "no" },
        { "Eksternal_ToGedungPattimura_Gerbang", "narator", "Jean dan Coral akhirnya tiba di gerbang megah Gedung Universitas Pembangunan Nasional. Meskipun suasana tempat ini tampak tenang, mereka tahu, petualangan baru di dunia yang asing sudah menanti mereka di balik gerbang ini.", "none", "none", "no" },
        { "Eksternal_ToGedungPattimura_Gerbang", "jean_medieval", "Akhirnya, kita sampai! Siap untuk menghadapi petualangan baru di dunia ini, Coral?", "jean_medieval", "coral_medieval", "no" },
        { "Eksternal_ToGedungPattimura_Gerbang", "coral_medieval", "Tentu saja, Jean! Kali ini, tempat ini mungkin menyimpan lebih banyak misteri dari yang kita bayangkan.", "jean_medieval", "coral_medieval", "no" },
        { "Eksternal_ToGedungPattimura_Gerbang", "narator", "Untuk memulai petualangan, kalian bisa bergerak dan menjelajahi setiap sudut universitas. Sentuh tombol abu-abu samar yang terletak di sekitar layar sesuai arah mata angin untuk memindahkan latar. Mulailah dengan menyentuh tombol di utara (north) untuk menjelajahi area pertama.", "none", "none", "no" },
        { "Eksternal_ToGedungPattimura_Gerbang", "end", "none", "none", "none", "no" },
        { "Eksternal_ToGedungPattimura_ParkirMotorPOV1", "narator", "Bagus! Sekarang, untuk terus menjelajah, kalian bisa menggunakan tombol-tombol arah lainnya—timur laut, selatan, barat daya, dan seterusnya. Setiap tombol akan membawa kalian ke area yang berbeda. Cobalah untuk memahami area di sekitar kalian dengan cermat.", "none", "none", "no" },
        { "Eksternal_ToGedungPattimura_ParkirMotorPOV1", "end", "none", "none", "none", "no" },
        { "Eksternal_ToGedungPattimura_ParkirMobil", "coral_medieval", "Jean, lihat... tempat itu, di sana! Gazebo tua, sepertinya terbuat dari kayu usang. Aku punya firasat, mungkin di sana kita akan menemukan sesuatu. Kau mau ikut? Aku tidak ingin pergi sendirian...", "jean_medieval", "coral_medieval", "no" },
        { "Eksternal_ToGedungPattimura_ParkirMobil", "jean_medieval", "Tentu saja, Coral. Jika ada petunjuk di sana, kita harus mencarinya bersama. Lagipula, aku tak akan membiarkanmu menghadapi ini sendirian. Ayo, kita temukan apa yang tersembunyi di balik gazebo itu.", "jean_medieval", "coral_medieval", "no" },
        { "Eksternal_ToGedungPattimura_ParkirMobil", "end", "none", "none", "none", "no" },
        { "SpecialRoom_LG_Gazebo1", "coral_medieval", "Jean... ada sesuatu di sini. Ini... secarik kertas. Tapi, isinya aneh. 'Carilah tempat yang biasanya ditempati oleh para pemegang kuasa di tempat ini. Di sana kamu akan menemukan petunjuk lain untukmu kembali ke tempatmu berasal.'... Apa maksudnya?", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_LG_Gazebo1", "coral_medieval", "Jean, ini... Baca ini. Mereka tahu! Mereka tahu kita bukan dari sini, bukan dari kota ini. Bagaimana mungkin? Siapa yang mengawasi kita?!", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_LG_Gazebo1", "jean_medieval", "Apa?! Bagaimana bisa seseorang mengetahui bahwa kita bukan dari Lornz? Ini bukan kebetulan. Ini terlalu berbahaya... Kita harus segera mencari tempat yang dimaksud sebelum terlambat.", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_LG_Gazebo1", "jean_medieval", "Aku akan simpan kertas ini, Coral. Kita tidak punya pilihan lain selain mengikuti petunjuknya. Ayo, kita cari tempat para pemegang kuasa. Semakin cepat kita temukan, semakin cepat kita bisa keluar dari sini.", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_LG_Gazebo1", "narator", "Misi baru telah ditemukan: 'Find Ruang Pemegang Kuasa.' Untuk melihat daftar lengkap misi yang tersedia, klik tombol di pojok kiri atas layar.", "none", "none", "no" },
        { "SpecialRoom_LG_Gazebo1", "end", "none", "none", "none", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "narator", "Setelah perjalanan panjang, Jean dan Coral tiba di Ruang Pemegang Kuasa. Namun, yang mengejutkan mereka, sosok pria yang mereka temui di awal kedatangan mereka di kota Lornz, Asher, berdiri di sana lagi.", "none", "none", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "jean_medieval", "Tunggu... Kau? Bagaimana bisa kita bertemu lagi? Apa yang sebenarnya terjadi di sini?", "jean_medieval", "asher", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "asher", "Ah, sepertinya pertemuan kedua ini tak terduga, ya? Tapi tak perlu khawatir, Jean. Kalian memang berada di tempat yang tepat. Kali ini, aku akan memperkenalkan diriku. Namaku Asher. Dan... yah, mungkin bisa dibilang aku yang membawa kalian ke sini.", "jean_medieval", "asher", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "jean_medieval", "Apa maksudmu? Kau yang mengarahkan kami ke tempat ini? Tapi kenapa?", "jean_medieval", "asher", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "asher", "Semua ini adalah bagian dari permainan yang lebih besar. Aku tidak menyesatkan kalian, hanya... mengarahkan ke tujuan yang tepat. Kalian sekarang berada di tempat di mana kebenaran akan terungkap.", "coral_medieval", "asher", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "coral_medieval", "Permainan? Apa yang kau bicarakan? Kami hanya mencari petunjuk untuk kembali ke tempat asal kami. Kau tidak sedang bermain dengan kami, kan?", "coral_medieval", "asher", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "coral_medieval", "Jean, ada yang tidak beres. Aku pikir kita perlu lebih hati-hati sekarang.", "coral_medieval", "jean_medieval", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "jean_medieval", "Tunggu, Asher... kertas yang kami temukan. Itu bagian dari rencanamu juga, bukan? Kau yang menaruhnya di sana?", "asher", "jean_medieval", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "asher", "Tentu saja. Aku meletakkannya di sana untuk memastikan kalian sampai ke sini. Di hadapan raja.", "asher", "rajaLornz", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "rajaLornz", "Diam kalian semua! Aku tidak membutuhkan penjelasan lagi. Kalian adalah mata-mata dari kerajaan musuhku! Tujuan kalian jelas—kalian datang untuk membunuhku!", "asher", "rajaLornz", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "rajaLornz", "Pengawal! Tangkap mereka! Masukkan ke dalam penjara. Mereka harus membayar mahal atas pengkhianatan ini!", "lyra", "rajaLornz", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "lyra", "Yang Mulia, tahan dulu! Mereka bukan mata-mata, apalagi pembunuh. Aku tahu siapa mereka. Mereka adalah... rekan kerjaku.", "lyra", "rajaLornz", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "lyra", "Mereka datang ke sini atas tugasku. Mereka tidak punya urusan dengan kerajaanku, apalagi mengkhianatimu.", "lyra", "rajaLornz", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "narator", "Raja Lornz, terkejut mendengar kata-kata Wanita tersebut, tampak merenung sejenak sebelum akhirnya pergi tanpa berkata-kata, meninggalkan Asher, Wanita itu, Jean, dan Coral.", "none", "none", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "asher", "Yang Mulia! Tunggu! Aku bisa menjelaskan semuanya! Jangan pergi!", "asher", "lyra", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "lyra", "Dengarkan aku. Ada portal tersembunyi di sini. Temukan portal itu, dan kalian akan kembali ke tempat asal kalian. Jangan buang waktu lagi, sebelum segalanya terlambat.", "asher", "lyra", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "narator", "Setelah memberikan petunjuk penting itu, Wanita itu berbalik dan beranjak pergi, meninggalkan Jean dan Coral yang kebingungan.", "none", "none", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "jean_medieval", "Tunggu! Siapa kau sebenarnya? Kenapa kau membantu kami?", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "coral_medieval", "Jean, aku rasa kita harus mempercayai apa yang dia katakan. Dia baru saja menyelamatkan kita dari penjara, dan itu cukup untuk membuktikan bahwa dia berada di pihak kita.", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "coral_medieval", "Kita tidak punya waktu lagi. Jika dia benar tentang portal itu, kita harus menemukannya sebelum kita benar-benar terjebak di sini.", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "narator", "Misi baru telah ditemukan: 'Trail of The Hidden Portal.' Untuk melihat daftar lengkap misi yang tersedia, klik tombol di pojok kiri atas layar.", "none", "none", "no" },
        { "SpecialRoom_LG_LL_RPengelolaJurusan", "end", "none", "none", "none", "no" },
        { "Lobby_L1_LobbyL1", "narator", "Jean dan Coral naik ke ujung tangga, dan di balik tembok, mereka melihat Asher berdiri, seolah sudah menunggu kehadiran mereka.", "none", "none", "no" },
        { "Lobby_L1_LobbyL1", "asher", "Oh, kalian akhirnya sampai juga. Aku tidak terkejut.", "asher", "jean_medieval", "no" },
        { "Lobby_L1_LobbyL1", "asher", "Ada tempat tersembunyi di dekat sini, sering digunakan oleh para Teknolog Agung untuk bersantai setelah eksperimen mereka. Portal yang kalian cari... ya, mungkin ada di sana, di samping ruang eksperimen itu. Tapi, terserah kalian ingin mencarinya atau tidak.", "asher", "jean_medieval", "no" },
        { "Lobby_L1_LobbyL1", "jean_medieval", "Kenapa kami harus percaya padamu lagi, setelah yang kau lakukan sebelumnya?", "asher", "jean_medieval", "no" },
        { "Lobby_L1_LobbyL1", "asher", "Percaya atau tidak, itu urusan kalian. Aku hanya memberitahu, karena... yah, aku kebetulan tahu.", "asher", "jean_medieval", "no" },
        { "Lobby_L1_LobbyL1", "narator", "Asher meninggalkan mereka dengan sikap acuh tak acuh, seperti biasa, tanpa menoleh sedikit pun ke arah Jean dan Coral.", "none", "none", "no" },
        { "Lobby_L1_LobbyL1", "coral_medieval", "Jean, aku tahu kita tidak bisa sepenuhnya mempercayai dia, tapi apa yang dia katakan... terdengar masuk akal. Aku pikir kita harus mempertimbangkan petunjuknya.", "coral_medieval", "jean_medieval", "no" },
        { "Lobby_L1_LobbyL1", "coral_medieval", "Bukan berarti aku percaya pada Asher, tapi tempat itu mungkin benar-benar ada. Kita bisa mencobanya.", "coral_medieval", "jean_medieval", "no" },
        { "Lobby_L1_LobbyL1", "jean_medieval", "Masuk akal? Menurutku ini hanya jebakan lain dari Asher. Kita sudah tertipu sekali, dan aku tidak akan jatuh ke perangkap yang sama lagi!", "coral_medieval", "jean_medieval", "no" },
        { "Lobby_L1_LobbyL1", "coral_medieval", "Jean, dengarkan aku. Aku tahu kau tidak mempercayainya, aku juga tidak. Tapi petunjuk ini... masuk akal. Portal itu mungkin benar-benar ada, dan kita tidak bisa mengabaikannya.", "coral_medieval", "jean_medieval", "no" },
        { "Lobby_L1_LobbyL1", "coral_medieval", "Tempat eksperimen sering memancarkan energi kuat, dan portal bisa terbentuk di sana. Kita hanya perlu mencobanya sekali saja. Jika ini jebakan, aku janji akan mengikuti perintahmu sepenuhnya. Tapi kalau tidak... kita mungkin menemukan jalan pulang.", "coral_medieval", "jean_medieval", "no" },
        { "Lobby_L1_LobbyL1", "jean_medieval", "Baik, satu kali saja. Tapi ingat, jika ini jebakan lagi, kau harus melakukan apa yang kukatakan. Deal?", "coral_medieval", "jean_medieval", "no" },
        { "Lobby_L1_LobbyL1", "coral_medieval", "Terdengar cukup adil bagiku. Deal!", "coral_medieval", "jean_medieval", "no" },
        { "Lobby_L1_LobbyL1", "narator", "Misi baru telah ditemukan: 'Find Ruang Teknolog Agung.' Untuk melihat daftar lengkap misi yang tersedia, klik tombol di pojok kiri atas layar.", "none", "none", "no" },
        { "Lobby_L1_LobbyL1", "end", "none", "none", "none", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "narator", "Jean dan Coral akhirnya tiba di ruangan yang mereka cari. Di sana, Raja Lornz bersandar dengan angkuh, dikelilingi para teknolog agung, sementara seorang wanita yang sebelumnya membantu mereka berdiri dengan tenang di sampingnya.", "none", "none", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "rajaLornz", "Apa yang membuat kalian berani datang ke tempatku?", "rajaLornz", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "jean_medieval", "A-aku... eh... kami hanya...", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Mereka ada di sini karena aku, Ayah.", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Aku yang mengirim mereka. Mereka punya urusan yang mendesak, dan tidak ada waktu lagi untuk bertele-tele.", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "narator", "Mata Raja Lornz menajam, tapi dengan sebuah gerakan tangan, dia mengisyaratkan para teknolog untuk meninggalkan ruangan tanpa sepatah kata pun. Mereka menghilang ke ruangan lain, membiarkan suasana semakin tegang.", "none", "none", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Jangan berdiri seperti itu. Duduklah. Kita tak punya banyak waktu. Aku akan menjelaskan semuanya.", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "narator", "Dengan ragu, Jean dan Coral duduk. Tatapan mereka tertuju pada Lyra, menunggu jawaban yang bisa meredakan ketegangan di hati mereka.", "none", "none", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Namaku Lyra, putri dari istri pertama Raja Lornz... ibuku meninggal saat aku masih kecil. Asher, pria yang kalian temui, adalah putra dari istri keduanya.", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "narator", "Jean menatap Lyra dengan kecurigaan yang jelas, namun Coral tetap tenang meskipun pikirannya bergejolak, penuh dengan pertanyaan yang tak terjawab.", "none", "none", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Asher selalu haus kekuasaan. Ketika kalian dijebak di hadapan ayahku, itu bukan kebetulan. Itu rencananya, untuk membuat dirinya terlihat penting di mata ayah.", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Dia tahu bahwa ayahku menginginkan aliansi dengan kerajaan Potran yang kaya akan sumber daya pangan. Sebagai imbalan, kami akan memberikan tekstil. Asher melihat ini sebagai peluang emas.", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Aku yang seharusnya memimpin ekspedisi ini, tapi Asher ingin menguasainya. Dia menjebak kalian untuk mendapatkan perhatian ayah dan mengambil alih proyek tersebut.", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "jean_medieval", "Jadi, kami hanya pion dalam rencananya untuk mendapatkan kekuasaan? Kenapa kau membantu kami saat itu? Apa yang sebenarnya kau inginkan?", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Aku tidak mengharapkan apa-apa dari kalian.", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Tapi sejak ibu Asher datang, segalanya berubah. Ayahku... dia menjadi berbeda. Lebih dingin, lebih kejam. Semua yang dianggap ancaman langsung dihukum tanpa ampun.", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Sejak itu, siapa pun yang datang tanpa izin dianggap sebagai penyusup. Dan kalian... termasuk di dalamnya.", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "jean_medieval", "Penyusup? Kami tidak punya niat apa pun selain menemukan jalan pulang!", "lyra", "jean_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Itu peraturan baru, Jean. Siapa pun yang melangkah tanpa undangan dianggap berbahaya.", "lyra", "coral_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "coral_medieval", "Kalau begitu, kenapa Asher mengarahkan kami ke sini? Apa benar itu perintahmu? Mengapa dia mendengarkanmu?", "lyra", "coral_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Benar. Aku yang menyuruhnya. Aku tahu Asher jarang mendapat proyek penting, jadi aku berbicara dengan ayah, dan memintanya memberi kesempatan pada Asher. Aku bilang, aku butuh istirahat.", "lyra", "coral_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Raja setuju. Itulah mengapa Asher mengikuti instruksiku. Bukan karena hormat, tapi karena dia melihat peluang.", "lyra", "coral_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "narator", "Jean dan Coral mulai meragukan segala sesuatu yang mereka pikir mereka tahu, tapi perlahan-lahan mereka mulai mempercayai kata-kata Lyra.", "none", "none", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Kalian harus segera pergi. Waktu kita hampir habis. Jika ayah mengetahui yang sebenarnya... dan Asher... dia berbahaya. Kalian tidak bisa memprediksi apa yang akan dia lakukan.", "lyra", "coral_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "lyra", "Aku melihat kilatan cahaya biru di lantai dua. Mungkin itu jalan keluar kalian. Cepat, sebelum semuanya terlambat.", "lyra", "coral_medieval", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "narator", "Mendengar kata-kata itu, Jean dan Coral tak menunggu lagi. Mereka berlari menuju tempat yang disebutkan, dengan hati yang penuh kecemasan dan harapan.", "none", "none", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "narator", "Misi baru telah ditemukan: 'Find The Hidden Blue Flash.' Untuk melihat daftar lengkap misi yang tersedia, klik tombol di pojok kiri atas layar.", "none", "none", "no" },
        { "Lab_L1_RL_LabPojokL1POV1", "end", "none", "none", "none", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "narator", "Jean dan Coral akhirnya menemukan kilatan cahaya biru itu, memancar samar dari dalam sebuah ruangan yang terkunci dan tampak menyimpan banyak rahasia.", "none", "none", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "jean_medieval", "Coral... aku mendengar suara aneh di dalam sini. Lihat, cahaya biru itu muncul lagi, dari celah di pintu.", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "coral_medieval", "Ya... aku juga melihatnya. Mungkin itu adalah portal yang selama ini kita cari Jean...", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "narator", "Asher, yang tengah bersantai, melihat Jean dan Coral. Kecurigaan menghampirinya saat dia menangkap kilatan cahaya dari balik pintu yang tertutup rapat.", "none", "none", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "asher", "Apa itu... Kilatan cahaya? Mereka pasti menemukan sesuatu yang seharusnya tidak mereka lihat.", "jean_medieval", "asher", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "narator", "Dengan kekuatannya, Asher membuka pintu secara tiba-tiba, menyingkap portal bercahaya biru di dalam ruangan.", "none", "none", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "jean_medieval", "Coral! Pintu ini... terbuka dengan sendirinya. Dan portal itu...", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "coral_medieval", "Jean, kita menemukannya, portal untuk kita pulang... Tapi, ini sangat aneh... Mengapa pintunya terbuka sendiri?", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "narator", "Tiba-tiba, Raja Lornz muncul bersama para pengawalnya. Wajahnya penuh amarah saat melihat pintu terbuka dan portal bersinar di dalam.", "none", "none", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "rajaLornz", "BERANI-BERANINYA KALIAN membuka ruangan ini tanpa seizinku! Ini wilayah yang hanya boleh diakses oleh keluarga kerajaan!", "rajaLornz", "asher", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "narator", "Jean dan Coral membeku, tidak siap menghadapi amarah Raja.", "none", "none", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "asher", "Yang Mulia, apakah Anda memerlukan sesuatu dari ruangan ini?", "rajaLornz", "asher", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "rajaLornz", "Ya! Aku membutuhkan beberapa serpihan penting untuk penelitianku. Dan mereka pasti berencana mencurinya!", "rajaLornz", "asher", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "asher", "Mereka tampaknya mencoba mengambil sesuatu, Yang Mulia. Mungkin kita perlu mendengar penjelasan mereka.", "jean_medieval", "asher", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "jean_medieval", "Kami tidak mencuri apa pun! Pintu itu... tiba-tiba terbuka, kami hanya kebingungan!", "jean_medieval", "rajaLornz", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "rajaLornz", "MASIH BERANI MENJAWAB!? Pengawal, BUNUH MEREKA!", "asher", "rajaLornz", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "asher", "Tunggu, Yang Mulia! Bukankah hanya keluarga kerajaan yang bisa membuka pintu ini? Mereka tidak mungkin melakukan ini. Mungkin lebih bijak untuk mendengar penjelasan mereka.", "asher", "coral_medieval", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "coral_medieval", "Kami... Kami tersesat. Pintu itu terbuka dengan sendirinya. Kami benar-benar tidak berniat jahat.", "asher", "coral_medieval", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "narator", "Asher, tanpa disadari siapa pun, memindahkan portal dengan kekuatannya, menyembunyikannya dari pandangan.", "none", "none", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "asher", "Sudah cukup. Kalian berdua pergi saja sekarang, sebelum Yang Mulia semakin murka.", "asher", "coral_medieval", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "narator", "Jean melirik ke dalam ruangan dan terkejut. Portal itu... hilang. Meskipun kebingungan, Jean dan Coral memutuskan untuk pergi, mengikuti saran Asher.", "none", "none", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "narator", "Raja Lornz dan pengawalnya memasuki ruangan, mengambil apa yang mereka butuhkan sebelum kembali ke tempat penelitian mereka. Sebelum meninggalkan tempat itu, Asher mengunci pintu dan menyelipkan secarik kertas di depan Jean dan Coral.", "none", "none", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "narator", "setelah meninggalkan mereka, Jean dan Coral kembali ke ruangan itu, berdiri di depan pintu ruangan itu yang telah terkunci. Kilatan cahaya biru yang mereka lihat sebelumnya sudah tidak terlihat lagi.", "none", "none", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "jean_medieval", "Coral... Portalnya... hilang.", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "coral_medieval", "Ya, aku tahu, cahaya biru itu juga tidak ada lagi. Tapi lihat... Ada kertas yang ditinggalkan Asher.", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "jean_medieval", "Tertulis di sini: 'Jika kalian benar-benar ingin menemukan portal itu lagi, kalian harus mencariku di lantai 3. Tapi ingat, tidak semua yang hilang bisa ditemukan. Mungkin lebih baik kalian berhenti sebelum terlambat... Selamat berburu!'", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "jean_medieval", "Asher... Dia pasti ada di balik semua ini. Kita harus menemukannya, Coral.", "jean_medieval", "coral_medieval", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "narator", "Misi baru telah ditemukan: 'Whispers of the Third Floor.' Untuk melihat daftar lengkap misi yang tersedia, klik tombol di pojok kiri atas layar.", "none", "none", "no" },
        { "SpecialRoom_L2_RL_GudangArsip", "end", "none", "none", "none", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Oh, selamat... akhirnya kalian sampai di sini. Tapi jangan terlalu bangga. Menemukan aku tidak berarti kalian menang, kan?", "asher", "jean_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Santai saja, jangan tegang. Duduklah di kursi itu. Kita punya banyak waktu untuk... berbincang.", "asher", "jean_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "jean_medieval", "Cukup, Asher. Hentikan permainan konyol ini. Katakan saja apa yang sebenarnya kau inginkan.", "asher", "jean_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Apa yang kuinginkan? Sangat sederhana. Aku ingin kalian pergi. Tempat ini bukan untuk orang sepertimu. Oh, dan satu hal lagi... kekuatan kalian sangat menarik perhatianku.", "asher", "coral_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "coral_medieval", "Kekuatan? Apa maksudmu? Kami bahkan tidak tahu kekuatan apa yang kau bicarakan.", "asher", "coral_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Belum sadar, ya? Kalian sudah melihatnya sendiri. Pintu yang terbuka begitu saja, portal yang menghilang... Itu semua ulahku. Telekinesis dan teleportasi. Kekuatan milikku.", "asher", "jean_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "jean_medieval", "Jadi... kau memang yang memindahkan portal itu? Dan kau juga yang membuka pintu itu sehingga kami hampir celaka di depan Raja Lornz? Tapi... kekuatan apa yang kau incar dari kami?", "asher", "jean_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Oh, mari kita tidak berpura-pura bodoh di sini. Siapa yang menyelamatkan kalian dari amukan raja? Aku, kan? Jadi, begini... berikan aku artefak kuno itu. Itu sumber kekuatan kalian.", "asher", "jean_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "jean_medieval", "Artefak kuno? Apa yang kau bicarakan? Kami tidak punya artefak semacam itu.", "coral_medieval", "jean_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "coral_medieval", "Omong kosong, Asher. Cukup, katakan saja di mana portal itu sekarang! Kami hanya ingin pulang.", "coral_medieval", "asher", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Oh, jangan terburu-buru. Aku tidak akan mengatakan apa-apa sebelum kalian menyerahkan kekuatan kalian.", "jean_medieval", "asher", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "jean_medieval", "Coral, apa yang harus kita lakukan? Kita bahkan tidak tahu apa yang dia maksud dengan artefak dan kekuatan itu.", "jean_medieval", "coral_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "coral_medieval", "Mungkin... kita ikuti saja alurnya dulu. Ingat apa yang Lyra katakan? Asher selalu berpikir untuk dirinya sendiri. Ayo tanya lebih lanjut, mungkin kita bisa menggali maksud sebenarnya.", "jean_medieval", "coral_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "jean_medieval", "Mungkin kau benar. Tapi... bagaimana kalau setelah kita menyerahkan 'kekuatan' itu, dia tidak menepati janjinya? Aku tidak yakin kita bisa mempercayainya.", "jean_medieval", "coral_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "coral_medieval", "Jean, kita tidak punya pilihan lain. Asher satu-satunya yang tahu tentang portal itu. Kalau kita tidak melakukannya, kita akan terjebak di sini selamanya. Kita harus coba.", "jean_medieval", "coral_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "jean_medieval", "Baiklah... Asher, jelaskan. Kekuatan apa yang kau bicarakan, dan bagaimana kami bisa menyerahkannya padamu?", "jean_medieval", "asher", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Keputusan yang bijak. Coral, kau memiliki telepati dan kemampuan regenerasi. Kau bisa membaca pikiran orang lain dan menyembuhkan diri sendiri.", "jean_medieval", "asher", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Jean, kau punya psikometri dan kekuatan super. Kau bisa memanipulasi benda yang pernah kau sentuh, dan tubuhmu jauh lebih kuat daripada manusia biasa.", "jean_medieval", "asher", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Kalian bisa menyerahkan kekuatan itu dengan mencabut artefak kuno di lengan kanan kalian—sebuah silinder kecil. Ambil dan berikan padaku.", "jean_medieval", "asher", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "narator", "Jean dan Coral, tanpa pilihan lain, menuruti perintah Asher. Mereka mencabut artefak kuno yang tersembunyi di lengan kanan mereka dan menyerahkannya. Asher tersenyum penuh kemenangan saat ia memasang artefak itu di lengannya sendiri.", "none", "none", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Ahhh... Kekuatan ini... Luar biasa. Ini lebih dari yang pernah kubayangkan.", "asher", "coral_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "coral_medieval", "Sekarang, katakan... di mana portal itu?", "asher", "coral_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Portal itu ada di lantai dasar, ruang yang bernama 'The Chamber of Service'. Tapi tidak akan mudah menemukannya. Ia tersembunyi jauh di dalam, kalian harus mencarinya sendiri.", "asher", "coral_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "asher", "Cepat temukan portal itu... dan keluar dari sini. Terima kasih atas kekuatan kalian. Oh, satu hal lagi... hati-hati dengan Lyra. Dia tidak sebaik yang kalian kira.", "asher", "coral_medieval", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "narator", "Tanpa menunggu lebih lama, Asher menghilang dengan kekuatan teleportasinya. Jean dan Coral hanya bisa saling berpandangan, menyadari bahwa mereka kini sendirian dan harus segera menemukan portal tersebut sebelum terlambat.", "none", "none", "no" },
        { "Lab_L3_RR_LabZettaBytePOV1", "end", "none", "none", "none", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "narator", "Dalam perjalanan menuju portal, Jean dan Coral tiba-tiba berhadapan dengan Lyra di tengah jalan.", "none", "none", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "lyra", "Darimana kalian datang, dan... apa yang kalian lakukan di sini?", "lyra", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "jean_medieval", "Kami baru saja bertemu Asher. Dia bilang portalnya ada di lantai dasar... dan kami menyerahkan artefak kuno padanya sebagai gantinya.", "lyra", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "lyra", "Jadi, kalian sudah tahu letaknya... Bagus. Tapi, kalian baik-baik saja, kan? Asher... tidak melakukan apa-apa yang mencurigakan?", "lyra", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "jean_medieval", "Kami baik-baik saja. Tidak ada yang aneh. Ngomong-ngomong, kau tahu lebih banyak tentang lokasi pastinya?", "lyra", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "lyra", "Hmm... kalau dari apa yang aku dengar, portal itu seharusnya ada di lorong kiri. Cobalah ke sana. Aku... harus pergi. Ada tugas mendesak dari Raja.", "lyra", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "narator", "Lyra segera meninggalkan mereka tanpa banyak bicara. Namun, sebelum Jean dan Coral sempat melanjutkan perjalanan, Coral merasakan sesuatu yang ganjil.", "none", "none", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "coral_medieval", "Jean, ada yang tidak beres...", "coral_medieval", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "jean_medieval", "Tidak beres? Apa maksudmu?", "coral_medieval", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "coral_medieval", "Asher bilang, Lyra... tidak sebaik yang kita kira. Dan sekarang dia memberitahu kita lokasi portal tanpa sedikit pun berniat mengantar kita. Dia terlihat... tergesa-gesa.", "coral_medieval", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "jean_medieval", "Dia mungkin memang sedang sibuk, Coral. Tidak semuanya harus mencurigakan. Lagipula, sejak awal Lyra selalu berada di pihak kita.", "coral_medieval", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "coral_medieval", "Aku tahu dia sudah membantu kita sebelumnya, tapi kali ini rasanya berbeda. Seperti... ini bukan Lyra yang biasanya.", "coral_medieval", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "jean_medieval", "Coral, kau terlalu banyak berpikir. Kita harus bergerak. Jika kita terus berdiam di sini, kita tidak akan pernah sampai di portal. Lebih baik kita percaya saja padanya dan segera pergi.", "coral_medieval", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "coral_medieval", "Baiklah, Jean. Aku akan mengikutimu... Tapi ingat, aku sudah memberi peringatan.", "coral_medieval", "jean_medieval", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "narator", "Keputusan kalian akan menentukan nasib Jean dan Coral. Pilihlah dengan hati-hati.", "none", "none", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "narator", "Misi baru telah ditemukan: 'The Choice.' Untuk melihat daftar lengkap misi yang tersedia, klik tombol di pojok kiri atas layar.", "none", "none", "no" },
        { "Tangga_LG_Large_TanggaLargePOV1V1", "end", "none", "none", "none", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "narator", "Jean memutuskan untuk mempercayai petunjuk Lyra. Namun, tak lama setelah mereka melangkah, bayangan besar muncul di hadapan mereka. Raja Lornz berdiri dengan angkuh, sementara di sisinya, Lyra tersenyum licik, tatapannya penuh kemenangan.", "none", "none", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "lyra", "Hahaha... sungguh konyol! Kalian benar-benar mempercayai setiap kata-kataku? Oh, kalian telah jatuh dengan sempurna ke dalam perangkapku! Kalian tidak lebih dari bidak-bidak tak berdaya dalam permainan yang jauh lebih besar dari apa yang bisa kalian pahami.", "lyra", "jean_medieval", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "lyra", "Dan sekarang... kalian akan menjadi bagian dari eksperimen yang telah direncanakan dengan cermat oleh Raja. Artefak yang kalian serahkan pada Asher? Itu hanyalah batu loncatan.", "lyra", "jean_medieval", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "lyra", "Semua ini hanya untuk memuluskan langkah kami. Segera, kami akan mengambilnya kembali... dan kalian berdua? Hanya pion malang yang akan dijadikan bahan uji coba.", "lyra", "jean_medieval", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "narator", "Jean dan Coral berdiri terpaku. Dunia di sekitar mereka terasa runtuh. Mata Jean melebar, hatinya dipenuhi sesal yang tak terlukiskan. Kepercayaan yang ia berikan pada Lyra kini terasa seperti belati tajam yang menancap di jantungnya.", "none", "none", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "jean_medieval", "Bagaimana... bisa? Lyra... kenapa kau melakukan ini? Kami mempercayaimu...", "lyra", "jean_medieval", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "lyra", "Percaya? Hahaha! Percaya hanya untuk orang bodoh, Jean. Kalian benar-benar tidak tahu apa yang sedang terjadi, bukan? Semua ini... sudah direncanakan sejak awal. Asher? Dia juga tidak lebih dari bidak dalam permainan ini. Sebenarnya, aku yang mengendalikan segalanya.", "lyra", "jean_medieval", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "narator", "Setiap kata yang keluar dari mulut Lyra semakin membuat Jean dan Coral terperosok dalam rasa ketidakberdayaan. Tidak ada lagi harapan, hanya kebohongan yang tersingkap satu demi satu.", "none", "none", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "jean_medieval", "Asher... dia juga... pionmu?", "lyra", "jean_medieval", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "lyra", "Oh, tentu saja. Dia pikir dia memegang kendali. Padahal sejak awal, aku yang memutar semua tali. Dan sekarang, kalian berdua akan bergabung dengannya.", "lyra", "jean_medieval", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "lyra", "Sebentar lagi, Raja akan mengambil apa yang menjadi miliknya. Kalian, Asher, dan kekuatan artefak itu... semuanya akan menjadi milik kami.", "lyra", "jean_medieval", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "narator", "Jean menelan ludah, matanya kini kosong. Rasanya seperti ditelan lautan kebingungan dan kesesalan. Coral pun terpaku, otaknya berusaha mencerna kenyataan yang begitu pahit.", "none", "none", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "jean_medieval", "Jadi... ini akhirnya? Kami... hanya pion dalam permainan besar ini? Kami tidak punya pilihan?", "lyra", "jean_medieval", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "lyra", "Pilihan? Hahaha! Kalian tak pernah punya pilihan. Setiap langkah yang kalian ambil sudah kuatur. Satu-satunya pilihan yang tersisa bagi kalian adalah menerima takdir kalian... sebagai kelinci percobaan Raja Lornz.", "lyra", "jean_medieval", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "narator", "Jean merasa dikhianati oleh takdir, seolah seluruh hidupnya telah diarahkan pada kehancuran ini. Lyra, orang yang selama ini mereka percayai, ternyata adalah dalang dari semua penderitaan mereka.", "none", "none", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "jean_medieval", "Coral... aku... menyesal. Kita tidak pernah punya kesempatan.", "coral_medieval", "jean_medieval", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "coral_medieval", "Jean... ini bukan salahmu. Kita... tidak pernah tahu.", "coral_medieval", "lyra", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "lyra", "Tentu saja kalian tidak tahu. Dan itulah yang membuat permainan ini semakin manis. Sekarang... bersiaplah. Petualangan kalian berakhir di sini.", "coral_medieval", "lyra", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "narator", "Tidak ada jalan keluar. Dunia Jean dan Coral runtuh seketika. Sesal dan kebingungan bercampur aduk dalam hati mereka. Mereka telah terjebak, dan permainan ini telah mencapai klimaksnya—dengan mereka sebagai korbannya.", "none", "none", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "narator", "BAD ENDING", "none", "none", "no" },
        { "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1", "end", "none", "none", "none", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "narator", "Jean akhirnya mempertimbangkan semua perkataan Coral dan Asher. Dia memutuskan untuk tidak mengikuti petunjuk Lyra dan memilih jalan memutar yang penuh risiko.", "none", "none", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "narator", "Setelah perjalanan panjang yang dilalui dengan hati-hati, mereka akhirnya menemukan portal yang akan membawa mereka pulang. Di sana, Asher menunggu dengan ekspresi penuh ketegangan.", "none", "none", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "asher", "Akhirnya kau datang. Lama juga mencarinya, sampai-sampai aku bosan menunggu.", "asher", "jean_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "jean_medieval", "Ah, sudahlah. Lokasi yang kau berikan juga tidak spesifik, jadi aku harus memutar otak untuk mencarinya. Omong-omong, tadi kami bertemu dengan Lyra, tapi... sepertinya ada yang aneh dengannya.", "asher", "jean_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "asher", "Seperti yang kukatakan, dia tidak sebaik yang kau kira. Semua orang yang datang ke tempat ini pada akhirnya hanya menjadi kelinci percobaan Raja.", "asher", "jean_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "asher", "Dan kau tahu? Lyra bukanlah putri Raja, dia adalah istri pertamanya. Aku... aku adalah putra dari istri keduanya, ibuku.", "asher", "jean_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "asher", "Dan kau tahu yang lebih mengerikan? Kakakku sendiri, putra dari Lyra dan Raja, juga dijadikan kelinci percobaan. Raja dan Lyra adalah monster sejati yag tak kenal ampun.", "asher", "jean_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "narator", "Mendengar pengakuan itu, Jean dan Coral tertegun, tercekik oleh rasa ngeri yang menyelimutinya. Kesadaran akan kekejaman Lyra dan Raja Lornz mulai menggerogoti jiwa mereka.", "none", "none", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "coral_medieval", "Syukurlah kita tidak terjebak dalam rencananya, Jean. Kita selamat dari permainan jahatnya.", "coral_medieval", "jean_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "jean_medieval", "Iya, tapi Asher, mengapa kau merampas kekuatan kami?", "asher", "jean_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "asher", "Sederhana! Aku bertekad menghentikan semua teror ini. Impian ibuku adalah mengembalikan perdamaian yang pernah ada. Dahulu, sebelum Raja Lornz, kerajaan ini damai.", "asher", "jean_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "asher", "Namun, segalanya hancur ketika Raja dan Lyra memegang kekuasaan. Ketika ibuku mencoba 'brainwash' Raja untuk kebaikan, Lyra menghabisinya.", "asher", "jean_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "asher", "Kini, kekuatan itu ada di tangannya—berkat teknologi busuk kerajaan ini. Itulah alasanku mengumpulkan artefak kuno, untuk melawan mereka.", "asher", "jean_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "jean_medieval", "Tapi, kenapa kau melawan sendirian? Kenapa tidak minta bantuan kami atau warga lainnya?", "asher", "jean_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "asher", "Warga? Mereka sudah terperosok dalam ilusi! Mereka tidak percaya padaku lagi. Dan kalian? Kalian hanya akan menjadi beban. Kalian bukan penduduk di sini. Kekuatan di tempat ini terlalu rumit untuk dipahami.", "asher", "coral_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "coral_medieval", "Hei, Asher! Jangan anggap kami lemah! Kami mampu bertahan hingga sejauh ini! Jika kami lemah, Lyra pasti sudah menguasai pikiran kami dari dulu! Berikan kembali kekuatan kami dan ajari kami cara menggunakannya!", "jean_medieval", "coral_medieval", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "jean_medieval", "Ya, kami siap membantumu, Asher.", "jean_medieval", "asher", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "asher", "Baiklah, ada syarat. Jika kalian tidak bisa mengikutiku, aku akan mengirim kalian kembali melalui portal ini, dan kesempatan kalian akan terlewatkan selamanya. Deal?", "jean_medieval", "asher", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "jean_medieval", "Deal.", "jean_medieval", "asher", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "narator", "Perjalanan mereka belum berakhir. Kini, mereka memahami siapa musuh yang sebenarnya. Pertarungan yang lebih besar menanti di depan. Tindakan mereka selanjutnya akan menentukan takdir seluruh kerajaan ini. To be continued...", "none", "none", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "narator", "TRUE ENDING", "none", "none", "no" },
        { "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1", "end", "none", "none", "none", "no" },
    };
    private string[,] missionList = new string[,] {
        {"Find Ruang Pemegang Kuasa", "Tempat ini seringkali tak tersentuh oleh jejak langkah biasa. Mereka yang berkuasa berkumpul di sini, menjaga keputusan-keputusan besar. Lantai di bawah kakimu mungkin memberi petunjuk, namun ingatlah, pemegang kuasa tidak menyukai cahaya. Carilah di antara bayang-bayang yang membayangi lantai terendah. Apa yang tersembunyi di bawah hiruk pikuk, namun tak terjangkau mata yang tergesa-gesa?", "Lantai ground, ruang dosen.", "5"},
        {"Trail of The Hidden Portal", "Tidak semua pintu bisa dilihat, dan tidak semua jalan bisa diikuti dengan mudah. Di suatu tempat di lantai pertama, jejak-jejak tak terlihat tertinggal bagi mereka yang bersedia mencari. Sebuah bisikan dari portal yang tersembunyi, hadir di mana ruang dan waktu tak bersinggungan. Carilah tempat di mana jarum jam berhenti berdetak, dan langkahmu akan menuntunmu lebih dekat.", "Lantai 1, lobby.", "9"},
        {"Find Ruang Teknolog Agung", "Ruang ini hanya disinggahi oleh mereka yang memiliki kekuatan di dunia teknologi, raja dan para ahli di bidang mereka. Ketenangan dan keagungan menyelimutinya. Di lantai pertama, ada ruangan yang seolah menghilang dari pandangan mereka yang tak tahu. Temukan tanda kekuasaan dan teknologi yang bersembunyi di balik tirai ilusi. Hanya mereka yang mengamati detail kecil yang akan menemukan ruang singgah ini.", "Lantai 1, laboratorium pojok.", "5"},
        {"Find The Hidden Blue Flash", "Ada cahaya biru yang memotong kegelapan, sebuah tanda dari sesuatu yang lebih besar di luar sana—sebuah portal. Kilatan ini tak terlihat oleh semua orang, hanya mereka yang bisa membaca rahasia di antara kedipan dan bisikan lantai kedua. Carilah petunjuk dari bayang-bayang yang berkilau sekilas, di tempat di mana cahaya dan kegelapan berdansa dalam harmoni yang misterius.", "Lantai 2, gudang arsip.", "13"},
        {"Whispers of the Third Floor", "Angin membawa bisikan, terdengar hanya oleh mereka yang sabar. Asher, seorang yang tersesat di antara dua dunia, menunggu di suatu sudut tersembunyi di lantai ketiga. Tapi ingat, bisikan hanya akan terdengar saat kau berhenti dan mendengarkan dengan hati-hati. Langkahkan kakimu perlahan, dan dengarkan dinding yang seolah bernyanyi dengan cerita masa lalu. Di antara gema waktu, jejak Asher akan muncul.", "Lantai 3, laboratorium Zettabyte.", "12"},
        {"The Choice", "Setiap jalan adalah pilihan, dan setiap pilihan memiliki harga. Di persimpangan takdir, kau akan berdiri di hadapan dua pintu. Satu akan menuntunmu menuju keselamatan, sementara yang lain membawa kehancuran. Tapi ingatlah, tidak ada jawaban yang pasti. Portal menunggu mereka yang berani mengambil langkah, tapi jalan mana yang kau pilih, itu adalah milikmu sepenuhnya. Dengarkan nalurimu, karena hanya ia yang akan membimbingmu di kegelapan.", "Pilihan player sendiri, di persimpangan yang penuh misteri, The Chamber of Service di ujung paling dalam.", "16_33"},
    };

    private void Awake() {
        background = GameObject.Find("Background").GetComponent<Image>();
        bgVN = GameObject.Find("BGVN").GetComponent<Image>();
        right = GameObject.Find("Right").GetComponent<Button>();
        downRight = GameObject.Find("DownRight").GetComponent<Button>();
        down = GameObject.Find("Down").GetComponent<Button>();
        downLeft = GameObject.Find("DownLeft").GetComponent<Button>();
        left = GameObject.Find("Left").GetComponent<Button>();
        upLeft = GameObject.Find("UpLeft").GetComponent<Button>();
        up = GameObject.Find("Up").GetComponent<Button>();
        upRight = GameObject.Find("UpRight").GetComponent<Button>();
        middle = GameObject.Find("Middle").GetComponent<Button>();
        next = GameObject.Find("Next").GetComponent<Button>();
        skip = GameObject.Find("Skip").GetComponent<Button>();
        characterPortraitLeft = GameObject.Find("CharacterPortraitLeft").GetComponent<Image>();
        characterPortraitRight = GameObject.Find("CharacterPortraitRight").GetComponent<Image>();
        textBox = GameObject.Find("TextBox").GetComponent<Image>();
        nameBox = GameObject.Find("NameBox").GetComponent<Image>();
        naratorDialog = GameObject.Find("NaratorDialog").GetComponent<TextMeshProUGUI>();
        characterName = GameObject.Find("CharacterName").GetComponent<TextMeshProUGUI>();
        characterDialog = GameObject.Find("CharacterDialog").GetComponent<TextMeshProUGUI>();
        portalPrefab = GameObject.Find("PortalPrefab");
        bgMissionTransparent = GameObject.Find("BGMissionTransparent").GetComponent<Image>();
        bgMission = GameObject.Find("BGMission").GetComponent<Image>();
        missionName = GameObject.Find("MissionName").GetComponent<TextMeshProUGUI>();
        missionDesc = GameObject.Find("MissionDesc").GetComponent<TextMeshProUGUI>();
        description = GameObject.Find("Description").GetComponent<TextMeshProUGUI>();
        clue = GameObject.Find("Clue").GetComponent<TextMeshProUGUI>();
        missionClue = GameObject.Find("MissionClue").GetComponent<TextMeshProUGUI>();
        quit = GameObject.Find("Quit").GetComponent<Button>();
        mission = GameObject.Find("Mission").GetComponent<Button>();
        stepInfo = GameObject.Find("StepInfo").GetComponent<TextMeshProUGUI>();
        scoreInfo = GameObject.Find("ScoreInfo").GetComponent<TextMeshProUGUI>();
        radar = GameObject.Find("Radar").GetComponent<Image>();
        ambienceCampus = GameObject.Find("AmbienceCampus").GetComponent<AudioSource>();
        ambienceMedieval = GameObject.Find("AmbienceMedieval").GetComponent<AudioSource>();
        bgStepInfo = GameObject.Find("BGStepInfo").GetComponent<Image>();
        bgScoreInfo = GameObject.Find("BGScoreInfo").GetComponent<Image>();
        bgCurrLoc = GameObject.Find("BGCurrLoc").GetComponent<Image>();
        currLoc = GameObject.Find("CurrLoc").GetComponent<TextMeshProUGUI>();
        textRight = right.GetComponentInChildren<TextMeshProUGUI>();
        textDownRight = downRight.GetComponentInChildren<TextMeshProUGUI>();
        textDown = down.GetComponentInChildren<TextMeshProUGUI>();
        textDownLeft = downLeft.GetComponentInChildren<TextMeshProUGUI>();
        textLeft = left.GetComponentInChildren<TextMeshProUGUI>();
        textUpLeft = upLeft.GetComponentInChildren<TextMeshProUGUI>();
        textUp = up.GetComponentInChildren<TextMeshProUGUI>();
        textUpRight = upRight.GetComponentInChildren<TextMeshProUGUI>();

        SetButtonActive();

        right.onClick.AddListener(() => ImageChanger("right"));
        downRight.onClick.AddListener(() => ImageChanger("downRight"));
        down.onClick.AddListener(() => ImageChanger("down"));
        downLeft.onClick.AddListener(() => ImageChanger("downLeft"));
        left.onClick.AddListener(() => ImageChanger("left"));
        upLeft.onClick.AddListener(() => ImageChanger("upLeft"));
        up.onClick.AddListener(() => ImageChanger("up"));
        upRight.onClick.AddListener(() => ImageChanger("upRight"));
        middle.onClick.AddListener(() => ImageChanger("middle"));
        next.onClick.AddListener(() => ImageChanger("next"));
        skip.onClick.AddListener(() => ImageChanger("skip"));
        quit.onClick.AddListener(() => QuitGame());
        mission.onClick.AddListener(() => MissionToggle());
    }

    private void Start() {
        portalPrefab.gameObject.SetActive(false);
        naratorDialog.gameObject.SetActive(true);
        characterPortraitLeft.gameObject.SetActive(false);
        characterPortraitRight.gameObject.SetActive(false);
        textBox.gameObject.SetActive(false);
        nameBox.gameObject.SetActive(false);
        characterName.gameObject.SetActive(false);
        characterDialog.gameObject.SetActive(false);
        bgVN.gameObject.SetActive(true);
        right.gameObject.SetActive(false);
        bgMissionTransparent.gameObject.SetActive(false);
        bgMission.gameObject.SetActive(false);
        missionName.gameObject.SetActive(false);
        missionDesc.gameObject.SetActive(false);
        description.gameObject.SetActive(false);
        clue.gameObject.SetActive(false);
        missionClue.gameObject.SetActive(false);
        quit.gameObject.SetActive(true);
        mission.gameObject.SetActive(true);
        stepInfo.gameObject.SetActive(false);
        scoreInfo.gameObject.SetActive(false);
        radar.gameObject.SetActive(false);
        bgScoreInfo.gameObject.SetActive(false);
        bgStepInfo.gameObject.SetActive(false);
        bgCurrLoc.gameObject.SetActive(false);
        currLoc.gameObject.SetActive(false);

        naratorDialog.text = visualNovelDialog[0, 2];

        visualNovelDialog[0, 5] = "yes";

        missionName.text = "no mission available";
        missionDesc.text = "No Mission Available";
        missionClue.text = "no mission available";

        ambienceMedieval.UnPause();
        ambienceCampus.Pause();
    }

    private void CurrLocToggle(){
        string currBG = GetCurrentBackgroundName();

        string[] pathComponents = StringSplitter(currBG, '_');

        currLoc.text = pathComponents[(pathComponents.Length - 1)];

        if (bgCurrLoc != null) bgCurrLoc.color = new Color(bgCurrLoc.color.r, bgCurrLoc.color.g, bgCurrLoc.color.b, (150f / 255f));
        if (currLoc != null) currLoc.color = new Color(currLoc.color.r, currLoc.color.g, currLoc.color.b, 1f);
        currLoc.gameObject.SetActive(true);
        bgCurrLoc.gameObject.SetActive(true);
    }

    private void MakeInvisible(){
        if (bgCurrLoc != null) bgCurrLoc.color = new Color(bgCurrLoc.color.r, bgCurrLoc.color.g, bgCurrLoc.color.b, 0f);

        if (currLoc != null) currLoc.color = new Color(currLoc.color.r, currLoc.color.g, currLoc.color.b, 0f);
    }

    private void SetButtonActive() {
        string currentBackground = GetCurrentBackgroundName();
        int jumlahBarisCampusMap = campusMap.GetLength(0);
        int jumlahKolomCampusMap = campusMap.GetLength(1);
        for (int i = 0; i < jumlahBarisCampusMap; i++){ /*untuk point and click nya*/
            if (campusMap[i, 0] == currentBackground){
                if ((campusMap[i, 1]) != "none"){
                    right.gameObject.SetActive(true);
                    
                    string nextBG = GetNextBackgroundName(currentBackground, 1);
                    string[] pathComponents = StringSplitter(nextBG, '_');

                    textRight.text = pathComponents[(pathComponents.Length - 1)];
                } else right.gameObject.SetActive(false);
                if ((campusMap[i, 2]) != "none"){
                    downRight.gameObject.SetActive(true);
                    
                    string nextBG = GetNextBackgroundName(currentBackground, 2);
                    string[] pathComponents = StringSplitter(nextBG, '_');

                    textDownRight.text = pathComponents[(pathComponents.Length - 1)];
                } else downRight.gameObject.SetActive(false);
                if ((campusMap[i, 3]) != "none"){
                    down.gameObject.SetActive(true);
                    
                    string nextBG = GetNextBackgroundName(currentBackground, 3);
                    string[] pathComponents = StringSplitter(nextBG, '_');

                    textDown.text = pathComponents[(pathComponents.Length - 1)];
                } else down.gameObject.SetActive(false);
                if ((campusMap[i, 4]) != "none"){
                    downLeft.gameObject.SetActive(true);
                    
                    string nextBG = GetNextBackgroundName(currentBackground, 4);
                    string[] pathComponents = StringSplitter(nextBG, '_');

                    textDownLeft.text = pathComponents[(pathComponents.Length - 1)];
                } else downLeft.gameObject.SetActive(false);
                if ((campusMap[i, 5]) != "none"){
                    left.gameObject.SetActive(true);
                    
                    string nextBG = GetNextBackgroundName(currentBackground, 5);
                    string[] pathComponents = StringSplitter(nextBG, '_');

                    textLeft.text = pathComponents[(pathComponents.Length - 1)];
                } else left.gameObject.SetActive(false);
                if ((campusMap[i, 6]) != "none"){
                    upLeft.gameObject.SetActive(true);
                    
                    string nextBG = GetNextBackgroundName(currentBackground, 6);
                    string[] pathComponents = StringSplitter(nextBG, '_');

                    textUpLeft.text = pathComponents[(pathComponents.Length - 1)];
                } else upLeft.gameObject.SetActive(false);
                if ((campusMap[i, 7]) != "none"){
                    up.gameObject.SetActive(true);
                    
                    string nextBG = GetNextBackgroundName(currentBackground, 7);
                    string[] pathComponents = StringSplitter(nextBG, '_');

                    textUp.text = pathComponents[(pathComponents.Length - 1)];
                } else up.gameObject.SetActive(false);
                if ((campusMap[i, 8]) != "none"){
                    upRight.gameObject.SetActive(true);
                    
                    string nextBG = GetNextBackgroundName(currentBackground, 8);
                    string[] pathComponents = StringSplitter(nextBG, '_');

                    textUpRight.text = pathComponents[(pathComponents.Length - 1)];
                } else upRight.gameObject.SetActive(false);
                if ((campusMap[i, 9]) != "none") middle.gameObject.SetActive(true);
                else middle.gameObject.SetActive(false);
            }
        }
        CurrLocToggle();
        Invoke("MakeInvisible", disappearDelay);
    }

    private string GetCurrentBackgroundName() {
        return background.sprite.name;
    }

    private int GetButtonIndex(string clickedButton) {
        if (clickedButton == "right") return 1;
        else if (clickedButton == "downRight") return 2;
        else if (clickedButton == "down") return 3;
        else if (clickedButton == "downLeft") return 4;
        else if (clickedButton == "left") return 5;
        else if (clickedButton == "upLeft") return 6;
        else if (clickedButton == "up") return 7;
        else if (clickedButton == "upRight") return 8;
        else if (clickedButton == "middle") return 9;
        return -1;
    }

    private string GetNextBackgroundName(string currentBackground, int clickedButtonIndex) {
        int jumlahBarisCampusMap = campusMap.GetLength(0);
        for (int i = 0; i < jumlahBarisCampusMap; i++){
            if (campusMap[i, 0] == currentBackground){
                return campusMap[i, clickedButtonIndex];
            }
        }
        return "none";
    }

    private string[] StringSplitter(string word, char splitter) {
        return word.Split(splitter);
    }

    private string BackgroundPathGenerator(string backgroundName) {
        string[] pathComponents = StringSplitter(backgroundName, '_');
        int pathLength = pathComponents.Length;
        string pathName = "";
        for (int i = 0; i < (pathLength - 1); i++){
            pathName += pathComponents[i] + "/";
        }
        return pathName + backgroundName;
    }

    private string GetCharacterName(string asetName) {
        string name = "";
        if ((asetName == "jean_surprised") || (asetName == "jean_neutral") || (asetName == "jean_medieval")) name = "Jean";
        else if ((asetName == "coral_happy") || (asetName == "coral_surprised") || (asetName == "coral_medieval")) name = "Coral";
        else if (asetName == "asher") name = "Asher";
        else if (asetName == "rajaLornz") name = "Raja Lornz";
        else if (asetName == "lyra") name = "Lyra";
        return name;
    }

    private void ImageChanger(string clickedButton) {

        string currentBackground = GetCurrentBackgroundName();
        VNDetector(currentBackground, clickedButton);

        if ((isVN == "habis") && (currentBackground == "GUI_backgroundVN")){
            if ((clickedButton == "next") || (clickedButton == "skip")) clickedButton = "right";
        } else if ((isVN == "habis") && (currentBackground != "GUI_backgroundVN")){
            if ((clickedButton == "next") || (clickedButton == "skip")){
                SetButtonActive();
                if ((currentMission == 0) || (currentMission == 1) || (currentMission == 2) || (currentMission == 3) || (currentMission == 4) || (currentMission == 5)) {
                    StepDisplay();
                    if ((currentVN == 5) || (currentVN == 6)){
                        scoreInfo.text = "Score = -\nTotal Score = " + totalScore + "\nPredicate = " + predicate;
                    } else {
                        PenentuScore();
                        scoreInfo.text = "Score = " + score + "\nTotal Score = " + totalScore;
                    }
                    scoreInfo.gameObject.SetActive(true);
                    bgScoreInfo.gameObject.SetActive(true);
                }
            }
        }

        int clickedButtonIndex = GetButtonIndex(clickedButton);
        if (clickedButtonIndex != -1){
            string nextBackgroundName = GetNextBackgroundName(currentBackground, clickedButtonIndex);

            string backgroundPath = BackgroundPathGenerator(nextBackgroundName);
            if (backgroundPath != "none"){
                Sprite newBackground = Resources.Load<Sprite>(backgroundPath);
                if (newBackground != null){
                    background.sprite = newBackground;

                    string lokalCurrentBackground = GetCurrentBackgroundName();
                    if ((currentMission == 0) || (currentMission == 1) || (currentMission == 2) || (currentMission == 3) || (currentMission == 4) || (currentMission == 5)) {
                        step++;
                        ClueHandler();
                    }
                    MissionRemover(lokalCurrentBackground);

                    clickedButton = "ganti";
                    VNDetector(lokalCurrentBackground, clickedButton);
                }
                else Debug.LogError("background not found : " + nextBackgroundName);
            } else Debug.Log("gada cuy...");

            if ((isVN == "habis") || (isVN == "gada")){
                SetButtonActive();
                if ((currentMission == 0) || (currentMission == 1) || (currentMission == 2) || (currentMission == 3) || (currentMission == 4) || (currentMission == 5)) {
                    StepDisplay();
                    if ((currentVN == 5) || (currentVN == 6)){
                        scoreInfo.text = "Score = -\nTotal Score = " + totalScore + "\nPredicate = " + predicate;
                    } else {
                        PenentuScore();
                        scoreInfo.text = "Score = " + score + "\nTotal Score = " + totalScore;
                    }
                    scoreInfo.gameObject.SetActive(true);
                    bgScoreInfo.gameObject.SetActive(true);
                }
            }
        } else Debug.Log("brarti yg dipencet itu yg next ama skip cuy");
    }

    private void VNDetector(string currentBackground, string clickedButton) {
        int jumlahBarisVisualNovelDialog = visualNovelDialog.GetLength(0);
        int startIndex = -1;
        int endIndex = -1;

        for (int i = 0; i < jumlahBarisVisualNovelDialog; i++){
            if ((visualNovelDialog[i, 0] == currentBackground) && (visualNovelDialog[i, 5] == "no")){
                startIndex = i; /*ngecek dialog VN nya, ada pa kaga. trus diambil index buat start dialognya*/
                break;
            }
        }
        for (int i = 0; i < jumlahBarisVisualNovelDialog; i++){
            // Jika background pada baris saat ini cocok dengan currentBackground
            if ((visualNovelDialog[i, 0] == currentBackground) && (visualNovelDialog[i, 1] == "end")) endIndex = i;  // Simpan indeks baris saat ini
            else if (visualNovelDialog[i, 0] != currentBackground && endIndex != -1) break; // stopnya disini cuy
        }

        if (currentVN == -1){
            /*yg dibuka adalah bg backgroundVN, Gerbang, ParkirMotorPOV1, ParkirMobil, Gazebo1, RPengelolaJurusan*/
            if ((currentBackground != "GUI_backgroundVN") &&
                (currentBackground != "Eksternal_ToGedungPattimura_Gerbang") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMotorPOV1") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMobil") &&
                (currentBackground != "SpecialRoom_LG_Gazebo1")){
                startIndex = -1;
            }
        } else if (currentVN == 0){
            /*yg dibuka adalah bg backgroundVN, Gerbang, ParkirMotorPOV1, ParkirMobil, Gazebo1, RPengelolaJurusan*/
            if ((currentBackground != "GUI_backgroundVN") &&
                (currentBackground != "Eksternal_ToGedungPattimura_Gerbang") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMotorPOV1") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMobil") &&
                (currentBackground != "SpecialRoom_LG_Gazebo1") &&
                (currentBackground != "SpecialRoom_LG_LL_RPengelolaJurusan")){
                startIndex = -1;
            }
        } else if (currentVN == 1){
            /*yg dibuka adalah bg backgroundVN, Gerbang, ParkirMotorPOV1, ParkirMobil, Gazebo1, RPengelolaJurusan*/
            /*yg dibuka adalah bg LobbyL1*/
            if ((currentBackground != "GUI_backgroundVN") &&
                (currentBackground != "Eksternal_ToGedungPattimura_Gerbang") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMotorPOV1") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMobil") &&
                (currentBackground != "SpecialRoom_LG_Gazebo1") &&
                (currentBackground != "SpecialRoom_LG_LL_RPengelolaJurusan") &&
                (currentBackground != "Lobby_L1_LobbyL1")){
                startIndex = -1;
            }
        } else if (currentVN == 2){
            /*yg dibuka adalah bg backgroundVN, Gerbang, ParkirMotorPOV1, ParkirMobil, Gazebo1, RPengelolaJurusan*/
            /*yg dibuka adalah bg LobbyL1*/
            /*yg dibuka adalah bg LabPojokL1*/
            if ((currentBackground != "GUI_backgroundVN") &&
                (currentBackground != "Eksternal_ToGedungPattimura_Gerbang") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMotorPOV1") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMobil") &&
                (currentBackground != "SpecialRoom_LG_Gazebo1") &&
                (currentBackground != "SpecialRoom_LG_LL_RPengelolaJurusan") &&
                (currentBackground != "Lobby_L1_LobbyL1") &&
                (currentBackground != "Lab_L1_RL_LabPojokL1POV1")){
                startIndex = -1;
            }
        } else if (currentVN == 3){
            /*yg dibuka adalah bg backgroundVN, Gerbang, ParkirMotorPOV1, ParkirMobil, Gazebo1, RPengelolaJurusan*/
            /*yg dibuka adalah bg LobbyL1*/
            /*yg dibuka adalah bg LabPojokL1*/
            /*yg dibuka adalah bg GudangArsip*/
            if ((currentBackground != "GUI_backgroundVN") &&
                (currentBackground != "Eksternal_ToGedungPattimura_Gerbang") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMotorPOV1") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMobil") &&
                (currentBackground != "SpecialRoom_LG_Gazebo1") &&
                (currentBackground != "SpecialRoom_LG_LL_RPengelolaJurusan") &&
                (currentBackground != "Lobby_L1_LobbyL1") &&
                (currentBackground != "Lab_L1_RL_LabPojokL1POV1") &&
                (currentBackground != "SpecialRoom_L2_RL_GudangArsip")){
                startIndex = -1;
            }
        } else if (currentVN == 4){
            /*yg dibuka adalah bg backgroundVN, Gerbang, ParkirMotorPOV1, ParkirMobil, Gazebo1, RPengelolaJurusan*/
            /*yg dibuka adalah bg LobbyL1*/
            /*yg dibuka adalah bg LabPojokL1*/
            /*yg dibuka adalah bg GudangArsip*/
            /*yg dibuka adalah bg LabZettaBytePOV1*/
            if ((currentBackground != "GUI_backgroundVN") &&
                (currentBackground != "Eksternal_ToGedungPattimura_Gerbang") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMotorPOV1") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMobil") &&
                (currentBackground != "SpecialRoom_LG_Gazebo1") &&
                (currentBackground != "SpecialRoom_LG_LL_RPengelolaJurusan") &&
                (currentBackground != "Lobby_L1_LobbyL1") &&
                (currentBackground != "Lab_L1_RL_LabPojokL1POV1") &&
                (currentBackground != "SpecialRoom_L2_RL_GudangArsip") &&
                (currentBackground != "Lab_L3_RR_LabZettaBytePOV1")){
                startIndex = -1;
            }
        } else if (currentVN == 5){
            /*yg dibuka adalah bg backgroundVN, Gerbang, ParkirMotorPOV1, ParkirMobil, Gazebo1, RPengelolaJurusan*/
            /*yg dibuka adalah bg LobbyL1*/
            /*yg dibuka adalah bg LabPojokL1*/
            /*yg dibuka adalah bg GudangArsip*/
            /*yg dibuka adalah bg LabZettaBytePOV1*/
            /*yg dibuka adalah bg TanggaLargePOV1V1*/
            if ((currentBackground != "GUI_backgroundVN") &&
                (currentBackground != "Eksternal_ToGedungPattimura_Gerbang") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMotorPOV1") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMobil") &&
                (currentBackground != "SpecialRoom_LG_Gazebo1") &&
                (currentBackground != "SpecialRoom_LG_LL_RPengelolaJurusan") &&
                (currentBackground != "Lobby_L1_LobbyL1") &&
                (currentBackground != "Lab_L1_RL_LabPojokL1POV1") &&
                (currentBackground != "SpecialRoom_L2_RL_GudangArsip") &&
                (currentBackground != "Lab_L3_RR_LabZettaBytePOV1") &&
                (currentBackground != "Tangga_LG_Large_TanggaLargePOV1V1")){
                startIndex = -1;
            }
        } else if (currentVN == 6){
            /*yg dibuka adalah bg backgroundVN, Gerbang, ParkirMotorPOV1, ParkirMobil, Gazebo1, RPengelolaJurusan*/
            /*yg dibuka adalah bg LobbyL1*/
            /*yg dibuka adalah bg LabPojokL1*/
            /*yg dibuka adalah bg GudangArsip*/
            /*yg dibuka adalah bg LabZettaBytePOV1*/
            /*yg dibuka adalah bg TanggaLargePOV1V1*/
            /*yg dibuka adalah bg WayToKantinLapanganFTI1POV1*/
            /*yg dibuka adalah bg KemahasiswaanFTIPOV1*/
            if ((currentBackground != "GUI_backgroundVN") &&
                (currentBackground != "Eksternal_ToGedungPattimura_Gerbang") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMotorPOV1") &&
                (currentBackground != "Eksternal_ToGedungPattimura_ParkirMobil") &&
                (currentBackground != "SpecialRoom_LG_Gazebo1") &&
                (currentBackground != "SpecialRoom_LG_LL_RPengelolaJurusan") &&
                (currentBackground != "Lobby_L1_LobbyL1") &&
                (currentBackground != "Lab_L1_RL_LabPojokL1POV1") &&
                (currentBackground != "SpecialRoom_L2_RL_GudangArsip") &&
                (currentBackground != "Lab_L3_RR_LabZettaBytePOV1") &&
                (currentBackground != "Tangga_LG_Large_TanggaLargePOV1V1") &&
                (currentBackground != "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1") &&
                (currentBackground != "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1")){
                startIndex = -1;
            }
        }

        if (currentVN == 6){
            if (currentBackground == "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1"){ /*bad ending*/
                for (int i = 206; i < 227; i++){ /*nge set skip buat ending satunya yaitu yg true*/
                    visualNovelDialog[i, 5] = "yes"; /*klo dah tampil ntar di set yes biar g muncul lagi*/
                }
            } else if (currentBackground == "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1"){ /*true ending*/
                for (int i = 185; i < 205; i++){
                    visualNovelDialog[i, 5] = "yes"; /*klo dah tampil ntar di set yes biar g muncul lagi*/
                }
            }
        }

        if (startIndex >= 0){
            isVN = "ada";

            ambienceCampus.Pause();
            ambienceMedieval.UnPause();

            if (clickedButton == "ganti") clickedButton = "next";
            if (clickedButton == "next"){
                if (startIndex < endIndex){ /*tampilin semua dialog VN nya*/
                    if (currentBackground != "GUI_backgroundVN"){
                        right.gameObject.SetActive(false);
                        downRight.gameObject.SetActive(false);
                        down.gameObject.SetActive(false);
                        downLeft.gameObject.SetActive(false);
                        left.gameObject.SetActive(false);
                        upLeft.gameObject.SetActive(false);
                        up.gameObject.SetActive(false);
                        upRight.gameObject.SetActive(false);
                        middle.gameObject.SetActive(false);
                        bgVN.gameObject.SetActive(true);
                    } else right.gameObject.SetActive(false);
                    next.gameObject.SetActive(true); /**kalo ketemu, ntar tombol next sama skip aktif*/
                    skip.gameObject.SetActive(true);
                    if ((startIndex == 4) || (startIndex == 5)) portalPrefab.gameObject.SetActive(true); /*pas portal muncul*/
                    else portalPrefab.gameObject.SetActive(false); /*balek ke semula diilangin portalnya*/
                    if ((startIndex == 6) || (startIndex == 7)){ /*pas portal nyerep jean coral, item semua*/
                        background.color = Color.black;
                        Color newColor = new Color(0f, 0f, 0f, 150f / 255f);
                        bgVN.color = newColor;
                        naratorDialog.color = Color.white;
                    } else { /*balek ke putih semua alias ke normal*/
                        background.color = Color.white;
                        Color newColor = new Color(1f, 1f, 1f, 150f / 255f);
                        bgVN.color = newColor;
                        naratorDialog.color = Color.black;
                    }
                    
                    if (visualNovelDialog[startIndex, 1] == "narator"){ /*kalo narator ntar yg aktif cuma yang naratorDialog*/
                        naratorDialog.gameObject.SetActive(true);
                        characterPortraitLeft.gameObject.SetActive(false);
                        characterPortraitRight.gameObject.SetActive(false);
                        textBox.gameObject.SetActive(false);
                        nameBox.gameObject.SetActive(false);
                        characterName.gameObject.SetActive(false);
                        characterDialog.gameObject.SetActive(false);
                        stepInfo.gameObject.SetActive(false);
                        scoreInfo.gameObject.SetActive(false);
                        bgStepInfo.gameObject.SetActive(false);
                        bgScoreInfo.gameObject.SetActive(false);
                        currLoc.gameObject.SetActive(false);
                        bgCurrLoc.gameObject.SetActive(false);

                        naratorDialog.text = visualNovelDialog[startIndex, 2]; /*nampilin dialognya si narator*/

                        visualNovelDialog[startIndex, 5] = "yes"; /*klo dah tampil ntar di set yes biar g muncul lagi*/
                    } else {
                        naratorDialog.gameObject.SetActive(false);
                        characterPortraitLeft.gameObject.SetActive(true);
                        characterPortraitRight.gameObject.SetActive(true);
                        textBox.gameObject.SetActive(true);
                        nameBox.gameObject.SetActive(true);
                        characterName.gameObject.SetActive(true);
                        characterDialog.gameObject.SetActive(true);
                        stepInfo.gameObject.SetActive(false);
                        scoreInfo.gameObject.SetActive(false);
                        bgStepInfo.gameObject.SetActive(false);
                        bgScoreInfo.gameObject.SetActive(false);
                        currLoc.gameObject.SetActive(false);
                        bgCurrLoc.gameObject.SetActive(false);

                        // Ambil warna saat ini
                        Color tempColor = characterPortraitLeft.color;

                        /*kode dibawah buat ngeset gambar portrait yang kiri*/

                        switch (visualNovelDialog[startIndex, 1]){ /*siapa karakter yg lagi ngomong?*/
                            case "jean_surprised": /*jean blom tele*/
                                switch (visualNovelDialog[startIndex, 3]){ /*aset kirinya sama ndak dengan yg lagi ngomong?*/
                                    case "jean_surprised":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Jean/jean_surprised");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "coral_surprised":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Coral/coral_surprised");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "coral_happy":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Coral/coral_happy");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 3]);
                                        break;
                                }
                                break;
                            case "jean_neutral": /*jean blom tele*/
                                switch (visualNovelDialog[startIndex, 3]){ /*aset kirinya sama ndak dengan yg lagi ngomong?*/
                                    case "jean_neutral":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Jean/jean_neutral");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "coral_surprised":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Coral/coral_surprised");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "coral_happy":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Coral/coral_happy");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 3]);
                                        break;
                                }
                                break;
                            case "jean_medieval": /*jean dah tele*/
                                switch (visualNovelDialog[startIndex, 3]){ /*aset kirinya sama ndak dengan yg lagi ngomong?*/
                                    case "jean_medieval":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Jean/jean_medieval");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "coral_medieval":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Coral/coral_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "asher":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Asher/asher");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "rajaLornz":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/RajaLornz/rajaLornz");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "lyra":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Lyra/lyra");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 3]);
                                        break;
                                }
                                break;
                            case "coral_surprised":
                                switch (visualNovelDialog[startIndex, 3]){ /*aset kirinya sama ndak dengan yg lagi ngomong?*/
                                    case "coral_surprised":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Coral/coral_surprised");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "jean_surprised":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Jean/jean_surprised");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "jean_neutral":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Jean/jean_neutral");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 3]);
                                        break;
                                }
                                break;
                            case "coral_happy":
                                switch (visualNovelDialog[startIndex, 3]){ /*aset kirinya sama ndak dengan yg lagi ngomong?*/
                                    case "coral_happy":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Coral/coral_happy");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "jean_surprised":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Jean/jean_surprised");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "jean_neutral":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Jean/jean_neutral");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 3]);
                                        break;
                                }
                                break;
                            case "coral_medieval":
                                switch (visualNovelDialog[startIndex, 3]){ /*aset kirinya sama ndak dengan yg lagi ngomong?*/
                                    case "coral_medieval":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Coral/coral_medieval");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "jean_medieval":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Jean/jean_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "asher":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Asher/asher");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "rajaLornz":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/RajaLornz/rajaLornz");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "lyra":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Lyra/lyra");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 3]);
                                        break;
                                }
                                break;
                            case "asher":
                                switch (visualNovelDialog[startIndex, 3]){ /*aset kirinya sama ndak dengan yg lagi ngomong?*/
                                    case "asher":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Asher/asher");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "coral_medieval":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Coral/coral_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "jean_medieval":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Jean/jean_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "rajaLornz":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/RajaLornz/rajaLornz");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "lyra":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Lyra/lyra");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 3]);
                                        break;
                                }
                                break;
                            case "rajaLornz":
                                switch (visualNovelDialog[startIndex, 3]){ /*aset kirinya sama ndak dengan yg lagi ngomong?*/
                                    case "rajaLornz":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/RajaLornz/rajaLornz");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "coral_medieval":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Coral/coral_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "jean_medieval":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Jean/jean_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "asher":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Asher/asher");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "lyra":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Lyra/lyra");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 3]);
                                        break;
                                }
                                break;
                            case "lyra":
                                switch (visualNovelDialog[startIndex, 3]){ /*aset kirinya sama ndak dengan yg lagi ngomong?*/
                                    case "lyra":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Lyra/lyra");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "coral_medieval":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Coral/coral_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "jean_medieval":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Jean/jean_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "asher":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/Asher/asher");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    case "rajaLornz":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitLeft.sprite = Resources.Load<Sprite>("Character/RajaLornz/rajaLornz");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitLeft.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 1]);
                                        break;
                                }
                                break;
                            default:
                                Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 1]);
                                break;
                        }

                        // Ambil warna saat ini
                        tempColor = characterPortraitRight.color;
                        
                        /*kode dibawah buat ngeset gambar portrait yg kanan*/

                        switch (visualNovelDialog[startIndex, 1]){ /*siapa karakter yg lagi ngomong?*/
                            case "jean_surprised": /*jean blom tele*/
                                switch (visualNovelDialog[startIndex, 4]){ /*aset kanannya sama ndak dengan yg lagi ngomong?*/
                                    case "jean_surprised":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Jean/jean_surprised");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "coral_surprised":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Coral/coral_surprised");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "coral_happy":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Coral/coral_happy");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 4]);
                                        break;
                                }
                                break;
                            case "jean_neutral": /*jean blom tele*/
                                switch (visualNovelDialog[startIndex, 4]){ /*aset kanannya sama ndak dengan yg lagi ngomong?*/
                                    case "jean_neutral":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Jean/jean_neutral");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "coral_surprised":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Coral/coral_surprised");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "coral_happy":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Coral/coral_happy");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 4]);
                                        break;
                                }
                                break;
                            case "jean_medieval": /*jean dah tele*/
                                switch (visualNovelDialog[startIndex, 4]){ /*aset kanannya sama ndak dengan yg lagi ngomong?*/
                                    case "jean_medieval":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Jean/jean_medieval");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "coral_medieval":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Coral/coral_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "asher":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Asher/asher");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "rajaLornz":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/RajaLornz/rajaLornz");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "lyra":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Lyra/lyra");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 4]);
                                        break;
                                }
                                break;
                            case "coral_surprised":
                                switch (visualNovelDialog[startIndex, 4]){ /*aset kanannya sama ndak dengan yg lagi ngomong?*/
                                    case "coral_surprised":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Coral/coral_surprised");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "jean_surprised":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Jean/jean_surprised");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "jean_neutral":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Jean/jean_neutral");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 4]);
                                        break;
                                }
                                break;
                            case "coral_happy":
                                switch (visualNovelDialog[startIndex, 4]){ /*aset kanannya sama ndak dengan yg lagi ngomong?*/
                                    case "coral_happy":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Coral/coral_happy");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "jean_surprised":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Jean/jean_surprised");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "jean_neutral":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Jean/jean_neutral");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 4]);
                                        break;
                                }
                                break;
                            case "coral_medieval":
                                switch (visualNovelDialog[startIndex, 4]){ /*aset kanannya sama ndak dengan yg lagi ngomong?*/
                                    case "coral_medieval":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Coral/coral_medieval");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "jean_medieval":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Jean/jean_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "asher":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Asher/asher");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "rajaLornz":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/RajaLornz/rajaLornz");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "lyra":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Lyra/lyra");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 4]);
                                        break;
                                }
                                break;
                            case "asher":
                                switch (visualNovelDialog[startIndex, 4]){ /*aset kanannya sama ndak dengan yg lagi ngomong?*/
                                    case "asher":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Asher/asher");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "coral_medieval":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Coral/coral_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "jean_medieval":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Jean/jean_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "rajaLornz":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/RajaLornz/rajaLornz");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "lyra":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Lyra/lyra");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 4]);
                                        break;
                                }
                                break;
                            case "rajaLornz":
                                switch (visualNovelDialog[startIndex, 4]){ /*aset kanannya sama ndak dengan yg lagi ngomong?*/
                                    case "rajaLornz":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/RajaLornz/rajaLornz");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "coral_medieval":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Coral/coral_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "jean_medieval":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Jean/jean_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "asher":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Asher/asher");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "lyra":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Lyra/lyra");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 4]);
                                        break;
                                }
                                break;
                            case "lyra":
                                switch (visualNovelDialog[startIndex, 4]){ /*aset kanannya sama ndak dengan yg lagi ngomong?*/
                                    case "lyra":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Lyra/lyra");
                                        tempColor.a = 255f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "coral_medieval":
                                        /*kalo sama maka tampilin gambarnya dulu baru set full ndak transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Coral/coral_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "jean_medieval":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Jean/jean_medieval");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "asher":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/Asher/asher");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    case "rajaLornz":
                                        /*kalo beda maka tampilin gambarnya dulu baru set transparent*/
                                        characterPortraitRight.sprite = Resources.Load<Sprite>("Character/RajaLornz/rajaLornz");
                                        tempColor.a = 150f / 255f;
                                        characterPortraitRight.color = tempColor;
                                        break;
                                    default:
                                        Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 1]);
                                        break;
                                }
                                break;
                            default:
                                Debug.Log("ndak ada cuy nama karakternya : " + visualNovelDialog[startIndex, 1]);
                                break;
                        }

                        characterDialog.text = visualNovelDialog[startIndex, 2]; /*buat nampilin dialognya*/

                        string namaKarakter = GetCharacterName(visualNovelDialog[startIndex, 1]);
                        if ((startIndex == 26) || (startIndex == 28)) namaKarakter = "Pemuda Misterius";
                        if ((startIndex == 59) || (startIndex == 60) || (startIndex == 63)) namaKarakter = "Wanita Misterius";
                        characterName.text = namaKarakter; /*buat nampilin nama karakternya*/

                        visualNovelDialog[startIndex, 5] = "yes"; /*klo dah tampil ntar di set yes biar g muncul lagi*/
                    }
                }
                if (startIndex == 46) currentVN = 0; /*limiter VN nya*/
                else if (startIndex == 68) currentVN = 1;
                else if (startIndex == 83) currentVN = 2;
                else if (startIndex == 111) currentVN = 3;
                else if (startIndex == 140) currentVN = 4;
                else if (startIndex == 166) currentVN = 5;
                else if (startIndex == 183) currentVN = 6;
                if ((startIndex == 46) || (startIndex == 68) || (startIndex == 83) || (startIndex == 111) || (startIndex == 140) || (startIndex == 183)) MissionSetter(startIndex);
            } else if (clickedButton == "skip"){
                for (int i = startIndex; i < endIndex; i++){
                    visualNovelDialog[i, 5] = "yes"; /*klo dah tampil ntar di set yes biar g muncul lagi*/
                    if (i == 46) currentVN = 0; /*limiter VN nya*/
                    else if (i == 68) currentVN = 1;
                    else if (i == 83) currentVN = 2;
                    else if (i == 111) currentVN = 3;
                    else if (i == 140) currentVN = 4;
                    else if (i == 166) currentVN = 5;
                    else if (i == 183) currentVN = 6;
                    if ((i == 46) || (i == 68) || (i == 83) || (i == 111) || (i == 140) || (i == 183)) MissionSetter(i);
                }
                startIndex = endIndex;
            }

            if (startIndex == endIndex){
                next.gameObject.SetActive(false); /**kalo ketemu, ntar tombol next sama skip aktif*/
                skip.gameObject.SetActive(false);
                naratorDialog.gameObject.SetActive(false);
                characterPortraitLeft.gameObject.SetActive(false);
                characterPortraitRight.gameObject.SetActive(false);
                textBox.gameObject.SetActive(false);
                nameBox.gameObject.SetActive(false);
                characterName.gameObject.SetActive(false);
                characterDialog.gameObject.SetActive(false);
                bgVN.gameObject.SetActive(false);
                portalPrefab.gameObject.SetActive(false);

                isVN = "habis";

                ambienceMedieval.Pause();
                ambienceCampus.UnPause();
            }
        } else {
            isVN = "gada";

            ambienceMedieval.Pause();
            ambienceCampus.UnPause();

            Debug.Log("ndak ketemu");
        }
    }

    private void MissionSetter(int index) {
        if (index == 46){
            currentMission = 0;
            missionName.text = missionList[currentMission, 0];
            missionDesc.text = missionList[currentMission, 1];
            missionClue.text = missionList[currentMission, 2];
        } else if (index == 68){
            currentMission = 1;
            missionName.text = missionList[currentMission, 0];
            missionDesc.text = missionList[currentMission, 1];
            missionClue.text = missionList[currentMission, 2];
        } else if (index == 83){
            currentMission = 2;
            missionName.text = missionList[currentMission, 0];
            missionDesc.text = missionList[currentMission, 1];
            missionClue.text = missionList[currentMission, 2];
        } else if (index == 111){
            currentMission = 3;
            missionName.text = missionList[currentMission, 0];
            missionDesc.text = missionList[currentMission, 1];
            missionClue.text = missionList[currentMission, 2];
        } else if (index == 140){
            currentMission = 4;
            missionName.text = missionList[currentMission, 0];
            missionDesc.text = missionList[currentMission, 1];
            missionClue.text = missionList[currentMission, 2];
        } else if (index == 183){
            currentMission = 5;
            missionName.text = missionList[currentMission, 0];
            missionDesc.text = missionList[currentMission, 1];
            missionClue.text = missionList[currentMission, 2];
        }
    }

    private void MissionRemover(string bgName) {
        if ((bgName == "SpecialRoom_LG_LL_RPengelolaJurusan") && (currentVN == 0)){
            missionName.text = "no mission available";
            missionDesc.text = "no mission available";
            missionClue.text = "no mission available";
            totalScore += score;
            // scoreInfo.text = "Score = " + score + "\nTotal Score = " + totalScore;
            step = 0;
        } else if ((bgName == "Lobby_L1_LobbyL1") && (currentVN == 1)){
            missionName.text = "no mission available";
            missionDesc.text = "no mission available";
            missionClue.text = "no mission available";
            totalScore += score;
            // scoreInfo.text = "Score = " + score + "\nTotal Score = " + totalScore;
            step = 0;
        } else if ((bgName == "Lab_L1_RL_LabPojokL1POV1") && (currentVN == 2)){
            missionName.text = "no mission available";
            missionDesc.text = "no mission available";
            missionClue.text = "no mission available";
            totalScore += score;
            // scoreInfo.text = "Score = " + score + "\nTotal Score = " + totalScore;
            step = 0;
        } else if ((bgName == "SpecialRoom_L2_RL_GudangArsip") && (currentVN == 3)){
            missionName.text = "no mission available";
            missionDesc.text = "no mission available";
            missionClue.text = "no mission available";
            totalScore += score;
            // scoreInfo.text = "Score = " + score + "\nTotal Score = " + totalScore;
            step = 0;
        } else if ((bgName == "Lab_L3_RR_LabZettaBytePOV1") && (currentVN == 4)){
            missionName.text = "no mission available";
            missionDesc.text = "no mission available";
            missionClue.text = "no mission available";
            totalScore += score;
            // scoreInfo.text = "Score = " + score + "\nTotal Score = " + totalScore;
            step = 0;
        } else if (((bgName == "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1") || (bgName == "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1")) && (currentVN == 6)){
            missionName.text = "no mission available";
            missionDesc.text = "no mission available";
            missionClue.text = "no mission available";

            int requiredStep = 0;
            string[] stepEnding = StringSplitter((missionList[5, 3]), '_');
            if (bgName == "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1"){
                requiredStep = int.Parse(stepEnding[0]);
            } else if (bgName == "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1"){
                requiredStep = int.Parse(stepEnding[1]);
            }
            if (step <= requiredStep) score = 100;
            else if ((step >= (requiredStep + 1)) && (step <= (requiredStep + 7))) score = 90;
            else if ((step >= (requiredStep + 8)) && (step <= (requiredStep + 14))) score = 80;
            else if ((step >= (requiredStep + 15)) && (step <= (requiredStep + 20))) score = 70;
            else if ((step >= (requiredStep + 21)) && (step <= (requiredStep + 25))) score = 60;
            else if (step >= (requiredStep + 26)) score = 50;

            if (ending != "jangan") totalScore += score;

            if (totalScore >= 450) predicate = "SSS";
            else if ((totalScore >= 400) && (totalScore <= 449)) predicate = "A";
            else if ((totalScore >= 350) && (totalScore <= 399)) predicate = "B";
            else if ((totalScore >= 300) && (totalScore <= 349)) predicate = "C";
            else if (totalScore <= 299) predicate = "E";

            step = 0;
            ending = "jangan";
        }
    }

    private void StepDisplay() {
        if (ending != "jangan"){
            if (currentVN == 0){
                stepInfo.text = "Step Required = " + int.Parse(missionList[0, 3]) + "\nStep = " + step;
            } else if (currentVN == 1){
                stepInfo.text = "Step Required = " + int.Parse(missionList[1, 3]) + "\nStep = " + step;
            } else if (currentVN == 2){
                stepInfo.text = "Step Required = " + int.Parse(missionList[2, 3]) + "\nStep = " + step;
            } else if (currentVN == 3){
                stepInfo.text = "Step Required = " + int.Parse(missionList[3, 3]) + "\nStep = " + step;
            } else if (currentVN == 4){
                stepInfo.text = "Step Required = " + int.Parse(missionList[4, 3]) + "\nStep = " + step;
            } else if ((currentVN == 5) || (currentVN == 6)){
                stepInfo.text = "Step Required = -\nStep = " + step;
            }
        } else {
            stepInfo.text = "Step Required = -\nStep = -";
        }

        stepInfo.gameObject.SetActive(true);
        bgStepInfo.gameObject.SetActive(true);
    }

    private void PenentuScore() {
        int requiredStep = 0;
        if (currentVN == 0) requiredStep = int.Parse(missionList[0, 3]);
        else if (currentVN == 1) requiredStep = int.Parse(missionList[1, 3]);
        else if (currentVN == 2) requiredStep = int.Parse(missionList[2, 3]);
        else if (currentVN == 3) requiredStep = int.Parse(missionList[3, 3]);
        else if (currentVN == 4) requiredStep = int.Parse(missionList[4, 3]);

        if ((currentVN != 5) && (currentVN != 6)){
            if (step <= requiredStep) score = 100;
            else if ((step >= (requiredStep + 1)) && (step <= (requiredStep + 7))) score = 90;
            else if ((step >= (requiredStep + 8)) && (step <= (requiredStep + 14))) score = 80;
            else if ((step >= (requiredStep + 15)) && (step <= (requiredStep + 20))) score = 70;
            else if ((step >= (requiredStep + 21)) && (step <= (requiredStep + 25))) score = 60;
            else if (step >= (requiredStep + 26)) score = 50;
        }

        Debug.Log("requredstep = " + requiredStep + ", score = " + score + ", currentvn = " + currentVN + ", currentmission = " + currentMission);
    }

    private void ClueHandler() {
        int requiredStep = 0;
        if (currentMission == 0) requiredStep = int.Parse(missionList[0, 3]);
        else if (currentMission == 1) requiredStep = int.Parse(missionList[1, 3]);
        else if (currentMission == 2) requiredStep = int.Parse(missionList[2, 3]);
        else if (currentMission == 3) requiredStep = int.Parse(missionList[3, 3]);
        else if (currentMission == 4) requiredStep = int.Parse(missionList[4, 3]);
        else if (currentMission == 5){
            string[] stepEnding = StringSplitter((missionList[5, 3]), '_');
            string lokalCurrentBackground = GetCurrentBackgroundName();
            if (lokalCurrentBackground == "Eksternal_ToKantinLapanganFTI_WayToKantinLapanganFTI1POV1"){
                requiredStep = int.Parse(stepEnding[0]);
            } else if (lokalCurrentBackground == "Eksternal_ToFTI_KemahasiswaanFTI_KemahasiswaanFTIPOV1"){
                requiredStep = int.Parse(stepEnding[1]);
            }
        }

        if (step < (requiredStep + 15)) radar.gameObject.SetActive(false);
        else if (step > (requiredStep + 15)) ToggleRadarClue();
    }

    private void ToggleRadarClue() {
        radar.gameObject.SetActive(true);
        Color merah = new Color(1f, 0f, 0f, 1f);
        Color kuning = new Color(1f, 1f, 0f, 1f);
        Color hijau = new Color(0f, 1f, 0f, 1f);

        string lokalCurrentBackground = GetCurrentBackgroundName();

        if (currentVN == 0){
            if ((lokalCurrentBackground == "SpecialRoom_LG_StudentLoungePOV1") || 
                (lokalCurrentBackground == "SpecialRoom_LG_StudentLoungePOV2") || 
                (lokalCurrentBackground == "SpecialRoom_LG_LL_GudangLG") || 
                (lokalCurrentBackground == "SpecialRoom_LG_LL_RDosenDanPengelolaJurusan") || 
                (lokalCurrentBackground == "SpecialRoom_LG_LL_RDosenPOV1") || 
                (lokalCurrentBackground == "SpecialRoom_LG_LL_RDosenPOV2") || 
                (lokalCurrentBackground == "SpecialRoom_LG_LL_WayToRDosen") || 
                (lokalCurrentBackground == "SpecialRoom_LG_LL_TU") || 
                (lokalCurrentBackground == "Lorong_LG_LL_LorongLGLLPOV1") || 
                (lokalCurrentBackground == "Lorong_LG_LL_LorongLGLLPOV2") || 
                (lokalCurrentBackground == "Lorong_LG_LL_LorongLGLLPOV3")){
                radar.color = hijau;
            } else if ((lokalCurrentBackground == "SpecialRoom_LG_Gazebo1") || 
                       (lokalCurrentBackground == "Lobby_LG_LobbyLG") || 
                       (lokalCurrentBackground == "Lobby_LG_LobbyLGPOV1") || 
                       (lokalCurrentBackground == "Lorong_LG_LR_LorongLGLRPOV1") || 
                       (lokalCurrentBackground == "Lorong_LG_LR_LorongLGLRPOV2") || 
                       (lokalCurrentBackground == "Lorong_LG_LR_LorongLGLRPOV3") || 
                       (lokalCurrentBackground == "Lobby_LG_LobbyLGPOV2")){
                radar.color = kuning;
            } else {
                radar.color = merah;
            }
        } else if (currentVN == 1){
            if ((lokalCurrentBackground == "Tangga_LG_Large_TanggaLargePOV1V1") || 
                (lokalCurrentBackground == "Tangga_L1_Large_TanggaLargePOV2V1") || 
                (lokalCurrentBackground == "RUKM_LG_RUKMAlkhawarizmi2") || 
                (lokalCurrentBackground == "RUKM_LG_RUKMITClub") || 
                (lokalCurrentBackground == "Lobby_LG_LobbyLGPOV2") || 
                (lokalCurrentBackground == "Lobby_LG_LobbyLGPOV3") || 
                (lokalCurrentBackground == "Lobby_L1_LobbyL1POV4") || 
                (lokalCurrentBackground == "Lorong_L1_RR_LorongL1RRPOV2") || 
                (lokalCurrentBackground == "Lobby_L1_LobbyL1POV1") || 
                (lokalCurrentBackground == "Lorong_L1_LL_LorongL1LLPOV2") || 
                (lokalCurrentBackground == "RUKM_L1_RUKMHimasisfo") || 
                (lokalCurrentBackground == "RUKM_L1_RUKMRUVY") || 
                (lokalCurrentBackground == "Tangga_L1_Large_TanggaLargePOV1V2")){
                radar.color = hijau;
            } else if ((lokalCurrentBackground == "Lobby_LG_LobbyLGPOV1") || 
                       (lokalCurrentBackground == "Lobby_LG_LobbyLGPOV4") || 
                       (lokalCurrentBackground == "Lobby_LG_LobbyLG") || 
                       (lokalCurrentBackground == "Lorong_LG_LL_LorongLGLLPOV2") || 
                       (lokalCurrentBackground == "Lorong_LG_LR_LorongLGLRPOV2") || 
                       (lokalCurrentBackground == "Lorong_LG_RL_LorongLGRLPOV2") || 
                       (lokalCurrentBackground == "Lorong_LG_RR_LorongLGRRPOV2") || 
                       (lokalCurrentBackground == "Tangga_L2_Large_TanggaLargePOV2V2")){
                radar.color = kuning;
            } else {
                radar.color = merah;
            }
        } else if (currentVN == 2){
            if ((lokalCurrentBackground == "Lab_L1_RL_LabPojokL1") || 
                (lokalCurrentBackground == "Lab_L1_RL_LabPojokL1POV2") || 
                (lokalCurrentBackground == "Lab_L1_RL_LabKomputasi") || 
                (lokalCurrentBackground == "Lab_L1_RL_LabKomputasiPOV2") || 
                (lokalCurrentBackground == "Lab_L1_RL_LabKomputasiPOV3") || 
                (lokalCurrentBackground == "Lab_L1_RL_LabKomputasiPOV1") || 
                (lokalCurrentBackground == "Lorong_L1_RL_LorongL1RLPOV2") || 
                (lokalCurrentBackground == "Lobby_L1_LobbyL1POV3") || 
                (lokalCurrentBackground == "Lobby_L1_LobbyL1POV4")){
                radar.color = hijau;
            } else if ((lokalCurrentBackground == "Lab_L1_RL_LabJaringan") || 
                       (lokalCurrentBackground == "Lab_L1_RL_LabJaringanPOV1") || 
                       (lokalCurrentBackground == "Lab_L1_RL_LabJaringanPOV2") || 
                       (lokalCurrentBackground == "Lab_L1_RL_LabJaringanPOV3") || 
                       (lokalCurrentBackground == "Lobby_L1_LobbyL1POV1") || 
                       (lokalCurrentBackground == "Lobby_L1_LobbyL1") || 
                       (lokalCurrentBackground == "Lobby_L1_LobbyL1POV2") || 
                       (lokalCurrentBackground == "Lorong_L1_LL_LorongL1LLPOV2") || 
                       (lokalCurrentBackground == "Lorong_L1_LR_LorongL1LRPOV2") || 
                       (lokalCurrentBackground == "Lorong_L1_RR_LorongL1RRPOV2") || 
                       (lokalCurrentBackground == "RUKM_L1_RUKMHimasisfo") || 
                       (lokalCurrentBackground == "RUKM_L1_RUKMRUVY") || 
                       (lokalCurrentBackground == "Lorong_L1_RL_LorongL1RLPOV1")){
                radar.color = kuning;
            } else {
                radar.color = merah;
            }
        } else if (currentVN == 3){
            if ((lokalCurrentBackground == "Lorong_L2_RL_LorongL2RLPOV3") || 
                (lokalCurrentBackground == "Lab_L2_RL_LabGeoInfor") || 
                (lokalCurrentBackground == "Lab_L2_RL_LabGeoInforPOV1") || 
                (lokalCurrentBackground == "Lab_L2_RL_LabGeoInforPOV2") || 
                (lokalCurrentBackground == "Lab_L2_RL_LabGeoInforPOV3") || 
                (lokalCurrentBackground == "Lab_L2_RL_LabMobile")){
                radar.color = hijau;
            } else if ((lokalCurrentBackground == "Lab_L2_RL_LabMobilePOV1") || 
                       (lokalCurrentBackground == "Lab_L2_RL_LabMobilePOV2") || 
                       (lokalCurrentBackground == "Lab_L2_RL_LabMobilePOV3") || 
                       (lokalCurrentBackground == "Lab_L2_RL_LabBasDat") || 
                       (lokalCurrentBackground == "Lab_L2_RL_LabBasDatPOV1") || 
                       (lokalCurrentBackground == "Lab_L2_RL_LabBasDatPOV2") || 
                       (lokalCurrentBackground == "Lab_L2_RL_LabBasDatPOV3") || 
                       (lokalCurrentBackground == "Lorong_L2_RL_LorongL2RLPOV2") || 
                       (lokalCurrentBackground == "Lobby_L2_LobbyL2POV3") || 
                       (lokalCurrentBackground == "Lorong_L2_RL_LorongL2RLPOV1")){
                radar.color = kuning;
            } else {
                radar.color = merah;
            }
        } else if (currentVN == 4){
            if ((lokalCurrentBackground == "Lorong_L3_RR_LorongL3RRPOV3") || 
                (lokalCurrentBackground == "Tangga_L3_Small_RR_TanggaSmallPOV2V2") || 
                (lokalCurrentBackground == "Kelas_L3_RR_KelasL3RRPattIII2C") || 
                (lokalCurrentBackground == "Kelas_L3_RR_KelasL3RRPattIII2CPOV1") || 
                (lokalCurrentBackground == "Kelas_L3_RR_KelasL3RRPattIII2B") || 
                (lokalCurrentBackground == "Tangga_L2_Small_RR_TanggaSmallPOV1V2")){
                radar.color = hijau;
            } else if ((lokalCurrentBackground == "Lorong_L3_RR_LorongL3RRPOV1") || 
                       (lokalCurrentBackground == "Tangga_L2_Small_RR_TanggaSmallPOV2V2") || 
                       (lokalCurrentBackground == "Kelas_L3_RR_KelasL3RRPattIII2BPOV1") || 
                       (lokalCurrentBackground == "Kelas_L3_RR_KelasL3RRPattIII2A") || 
                       (lokalCurrentBackground == "Lorong_L3_RR_LorongL3RRPOV2") || 
                       (lokalCurrentBackground == "Lorong_L2_RR_LorongL2RRPOV3") || 
                       (lokalCurrentBackground == "Lobby_L3_LobbyL3POV4")){
                radar.color = kuning;
            } else {
                radar.color = merah;
            }
        } else if (currentVN == 5){
            if ((lokalCurrentBackground == "Lobby_LG_LobbyLGPOV3") || 
                (lokalCurrentBackground == "Lobby_LG_LobbyLGPOV2") || 
                (lokalCurrentBackground == "Lorong_LG_LR_LorongLGLRPOV2") || 
                (lokalCurrentBackground == "Lorong_LG_RL_LorongLGRLPOV2") || 
                (lokalCurrentBackground == "RUKM_LG_RUKMAlkhawarizmi2") || 
                (lokalCurrentBackground == "RUKM_LG_RUKMITClub") || 
                (lokalCurrentBackground == "Tangga_L1_Large_TanggaLargePOV1V2") || 
                (lokalCurrentBackground == "Tangga_L1_Large_TanggaLargePOV2V1")){
                radar.color = hijau;
            } else if ((lokalCurrentBackground == "Lobby_LG_LobbyLGPOV1") || 
                       (lokalCurrentBackground == "Lobby_LG_LobbyLGPOV4") || 
                       (lokalCurrentBackground == "Tangga_L2_Large_TanggaLargePOV1V2") || 
                       (lokalCurrentBackground == "Tangga_L2_Large_TanggaLargePOV2V2") || 
                       (lokalCurrentBackground == "Lorong_LG_LL_LorongLGLLPOV2") || 
                       (lokalCurrentBackground == "Lorong_LG_RR_LorongLGRRPOV2") || 
                       (lokalCurrentBackground == "Lobby_LG_LobbyLG")){
                radar.color = kuning;
            } else {
                radar.color = merah;
            }
        }
    }

    private void MissionToggle() {
        isMissionTab = !isMissionTab;
        
        bgMissionTransparent.gameObject.SetActive(isMissionTab);
        bgMission.gameObject.SetActive(isMissionTab);
        missionName.gameObject.SetActive(isMissionTab);
        missionDesc.gameObject.SetActive(isMissionTab);
        missionClue.gameObject.SetActive(isMissionTab);
        clue.gameObject.SetActive(isMissionTab);
        description.gameObject.SetActive(isMissionTab);
    }

    private void QuitGame() {
        SceneManager.LoadScene("MainMenu");
    }
}