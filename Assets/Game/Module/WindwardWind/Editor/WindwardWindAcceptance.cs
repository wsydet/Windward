using System;
using System.Collections.Generic;
using System.IO;
using Ember.Core.Editor;

namespace Game.WindwardWind.Editor
{
    /// <summary>产品风规则的纯数据回归；不代表 T01、碰撞触发或挥旗动作已接通。</summary>
    public static class WindwardWindAcceptance
    {
        #region 外部方法
        public static string Run()
        {
            if (!EmberProjectSetup.IsTemplateActive("platformer-2d")) throw new InvalidOperationException("需要正式 platformer-2d 消费项目。");
            var rows = new List<string>();
            void Check(bool value, string label)
            {
                if (!value) throw new InvalidOperationException(label);
                rows.Add("PASS " + label);
            }
            // 独立期望表来自已确认规格，不从被测实现生成。
            float[,] expected = { { 0, -5, 5, 0 }, { -8, -8, -3, -8 }, { 8, 3, 8, 8 }, { 0, -5, 5, 0 } };
            for (int strong = 0; strong < 4; strong++)
                for (int weak = 0; weak < 4; weak++)
                {
                    var contacts = new WindwardWindContacts();
                    if ((strong & 1) != 0) contacts.Register("SL", -1, true);
                    if ((strong & 2) != 0) contacts.Register("SR", 1, true);
                    if ((weak & 1) != 0) contacts.Register("WL", -1, false);
                    if ((weak & 2) != 0) contacts.Register("WR", 1, false);
                    Check(contacts.Evaluate() == expected[strong, weak], $"matrix strong={strong}, weak={weak}, velocity={expected[strong, weak]}");
                }
            var set = new WindwardWindContacts();
            var a = set.Register("A", 1, false); var b = set.Register("B", 1, false);
            Check(set.Count == 2 && set.Evaluate() == 5, "same direction does not stack speed");
            a.Dispose(); Check(set.Evaluate() == 5 && b.IsActive, "one exit preserves other source");
            b.SetStrength(true); Check(set.Evaluate() == 8, "strength changes in place");
            var replacement = set.Register("B", -1, false);
            b.Dispose(); Check(set.Count == 1 && replacement.IsActive && set.Evaluate() == -5, "old lease cannot remove replacement");
            replacement.SetStrength(true); Check(set.Evaluate(4, 8) == -8, "machine parameters remain explicit");
            replacement.SetStrength(false); Check(set.Evaluate(4, 8) == -4, "machine weak speed differs from player");
            set.Clear(); Check(!replacement.IsActive && set.Count == 0 && set.Evaluate() == 0, "scene cleanup invalidates contacts");
            var next = set.Register("B", 1, true); replacement.Dispose();
            Check(next.IsActive && set.Evaluate() == 8, "previous session lease cannot clear new source");
            next.Dispose(); next.Dispose(); Check(set.Count == 0, "release is idempotent");
            string status = "PASSED " + rows.Count + " pure-data assertions; no runtime wind or action integration claim";
            rows.Insert(0, status);
            Directory.CreateDirectory("docs/implementation/evidence");
            File.WriteAllLines("docs/implementation/evidence/s2-wind-matrix.txt", rows);
            return status;
        }
        #endregion
    }
}
