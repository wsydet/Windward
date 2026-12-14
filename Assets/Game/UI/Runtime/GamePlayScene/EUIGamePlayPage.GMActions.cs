#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using Ember.Core;

namespace Game.UI
{
    /// <summary>玩法内常用操作统一交给 GM 控制中心；HUD 只保留状态提示。</summary>
    public partial class EUIGamePlayPage
    {
        #region 内部参数
        private IDisposable _gmActions;
        private bool GameplayReady =>
            !_playerOperation &&
            GameLauncher.Instance != null &&
            GameLauncher.Instance.Fsm.Is<GameplayState>();
        #endregion
        #region 内部方法
        private void RegisterGMActions()
        {
            if (!Ember.BuildPipeline.EmberDevelopmentPolicy.IsEnabled || _gmActions != null) return;
            _gmActions = GMActionRegistry.Register(new GamePlayActionProvider(this));
        }
        private void UnregisterGMActions()
        {
            _gmActions?.Dispose();
            _gmActions = null;
        }
        #endregion
        #region 内部类型
        private sealed class GamePlayActionProvider : IGMActionProvider
        {
            private readonly EUIGamePlayPage _page;
            public IReadOnlyList<GMActionDescriptor> Actions { get; }
            internal GamePlayActionProvider(EUIGamePlayPage page)
            {
                _page = page;
                Actions = new[]
                {
                    new GMActionDescriptor { Key = "windward.gameplay.save", Group = "2 Windward", Order = 0, Title = "保存进度", Icon = "grid", IsAvailable = () => _page.GameplayReady, Execute = () => _page.SaveProgress() },
                    new GMActionDescriptor { Key = "windward.gameplay.save-exit", Group = "2 Windward", Order = 1, Title = "保存并退出", Icon = "exit", IsAvailable = () => _page.GameplayReady, Execute = () => _page.SaveAndExit() },
                    new GMActionDescriptor { Key = "windward.gameplay.respawn", Group = "2 Windward", Order = 2, Title = "恢复到存档点", Icon = "reset", IsAvailable = () => _page.GameplayReady, Execute = () => _page.Respawn() },
                    new GMActionDescriptor { Key = "windward.gameplay.back", Group = "2 Windward", Order = 3, Title = "返回主菜单", Icon = "power", IsAvailable = () => _page.GameplayReady, Execute = () => _page.BackToMenu() },
                    new GMActionDescriptor { Key = "windward.gameplay.settings", Group = "2 Windward", Order = 4, Title = "游戏设置", Icon = "log", IsAvailable = () => _page.GameplayReady, Execute = () => _page.OpenPlayerSettings() }
                };
            }
        }
        #endregion
    }
}
#else
namespace Game.UI
{
    public partial class EUIGamePlayPage
    {
        private void RegisterGMActions() { }
        private void UnregisterGMActions() { }
    }
}
#endif
