#define UIMGUI_REMOVE_IMNODES
#define UIMGUI_REMOVE_IMPLOT


using ImGuiNET;
#if !UIMGUI_REMOVE_IMNODES
using imnodesNET;
#endif
#if !UIMGUI_REMOVE_IMPLOT
using ImPlotNET;
using System.Linq;
#endif
#if !UIMGUI_REMOVE_IMGUIZMO
using ImGuizmoNET;
#endif
using UnityEngine;

namespace UImGui
{
    public class GameCheat : MonoBehaviour
    {
        //private byte[] inputBuffer = new byte[1024]; // 256字节缓冲区
        //private string textCache = ""; // 用于显示的字符串
        private static int sun_buffer = 8888;
        public static bool noCdTime = false;
        public static bool allowRepeatPlant = false; // 允许格子重复种植植物
        public static bool zombie_atack_no_damage = false; // 僵尸打植物不扣血
        public static bool auto_pick_sun = false; // 自动拾取阳光
        public static bool short_sun_cd = false; // 短阳掉落光CD

        private void OnEnable()
        {
            UImGuiUtility.Layout += OnLayout;
        }

        private void OnDisable()
        {
            UImGuiUtility.Layout -= OnLayout;
        }

        private void OnLayout(UImGui uImGui)
        {
            if (ImGui.Begin("asdd"))
            {
                //---------------------------------阳光修改----------------------------------------
                ImGui.Text("当前阳光：");
                ImGui.SameLine();
                ImGui.Text(SunManager.Instance.SunPoint.ToString());
                ImGui.Text("修改阳光：");
                ImGui.SameLine();
                ImGui.SetNextItemWidth(250.0f);
                ImGui.InputInt("##sun", ref sun_buffer, 0, 0);
                ImGui.SameLine();
                ImGui.SameLine();
                //if (ImGui.Button("读取"))
                //{
                //    sun_buffer = SunManager.Instance.sunPoint;
                //}
                ImGui.SameLine();
                if (ImGui.Button("写入"))
                {
                    SunManager.Instance.SubSun(SunManager.Instance.SunPoint);
                    SunManager.Instance.AddSun(sun_buffer);
                }
                //-------------------------------无限CD-----------------------------------------------
                ImGui.Checkbox("植物无限CD", ref noCdTime);

                //-------------------------允许格子重复种植植物------------------------------------------
                ImGui.Checkbox("允许格子重复种植植物", ref allowRepeatPlant);
                //----------------------------僵尸打植物不扣血-----------------------------------
                ImGui.Checkbox("僵尸打植物不扣血", ref zombie_atack_no_damage);
                //----------------------------自动拾取阳光-----------------------------------
                ImGui.Checkbox("自动拾取阳光", ref auto_pick_sun);
                //----------------------------漫天阳光---------------------------------------
                ImGui.Checkbox("漫天阳光", ref short_sun_cd);
                ImGui.End();
            }
        }
    }
}

