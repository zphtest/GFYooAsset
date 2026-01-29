using GameFramework;
using UnityEngine;
using UnityGameFramework.Runtime;

namespace GameFrameworkScripts
{
    /// <summary>
    /// Game Framework 集成测试脚本
    /// 使用说明：
    /// 1. 在 Unity 场景中创建一个空的 GameObject
    /// 2. 添加 BaseComponent 组件（菜单：Game Framework/Base）
    /// 3. 将此脚本添加到同一个 GameObject 上
    /// 4. 运行场景，查看 Console 窗口的输出
    /// </summary>
    public class GFTest : MonoBehaviour
    {
        private void Start()
        {
            // 使用 Debug.Log 确保能看到输出
            Debug.Log("=== Game Framework 集成测试开始 ===");

            // 尝试获取 BaseComponent
            var baseComponent = FindObjectOfType<BaseComponent>();
            if (baseComponent != null)
            {
                Debug.Log("✓ BaseComponent 获取成功！Game Framework 已正确集成");
                Debug.Log($"Unity 版本: {Application.unityVersion}");
                Debug.Log($"平台: {Application.platform}");
                Debug.Log($"游戏速度: {baseComponent.GameSpeed}");

                // 测试 GF 日志系统（现在 BaseComponent 已初始化，应该可以工作）
                Log.Info("Game Framework 日志系统测试");
                Log.Warning("这是一条警告信息");
                Log.Error("这是一条错误信息");
            }
            else
            {
                Debug.LogError("✗ BaseComponent 获取失败！");
                Debug.LogError("请按以下步骤操作：");
                Debug.LogError("1. 在 Hierarchy 中创建一个空的 GameObject");
                Debug.LogError("2. 命名为 'GameFramework'");
                Debug.LogError("3. 添加组件：Add Component → Game Framework → Base");
                Debug.LogError("4. 将此脚本添加到同一个 GameObject 上");
            }

            Debug.Log("=== Game Framework 集成测试结束 ===");
        }
    }
}
