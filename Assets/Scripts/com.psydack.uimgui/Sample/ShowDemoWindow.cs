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
    public class ShowDemoWindow : MonoBehaviour
    {
        //private byte[] inputBuffer = new byte[1024]; // 256字节缓冲区
        //private string textCache = ""; // 用于显示的字符串
        private int sun_buffer;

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
                ImGui.Text("阳光：");
                ImGui.SameLine();
                ImGui.InputInt("##sun", ref sun_buffer);
                ImGui.Text("当前值：" + sun_buffer);
                ImGui.SameLine();
                if (ImGui.Button("读取"))
                {
                    
                }
                ImGui.SameLine();
                if (ImGui.Button("写入"))
                {

                }
                ImGui.End();
            }
        }
    }
}

