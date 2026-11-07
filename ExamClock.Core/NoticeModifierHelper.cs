/*
 * Copyright(C) 2025 Zachary Cao (CaozyDevp)
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/


using ExamClock.Core.Enums;
using System;
using System.Collections.Generic;

namespace ExamClock.Core
{
    public class NoticeModifierHelper
    {
        public static string GetModifiersString(List<NoticeModifier> modifiers)
        {
            string str = "";
            for (int i = 0; i < modifiers.Count; i++)
            {
                str += GetModifierString(modifiers[i]);
                if (i < modifiers.Count - 1)
                {
                    str += "/";
                }
            }
            return str;
        }

        public static string GetModifierString(NoticeModifier modifier)
        {
            switch (modifier)
            {
                case NoticeModifier.NoStartingNotice:
                    return "-S";
                case NoticeModifier.NoEndingNotice:
                    return "-E";
                case NoticeModifier.NoBeforeEndingNotice:
                    return "-B";
                default:
                    return "";
            }
        }

        public static List<NoticeModifier> GetModifiersFromString(string modifiersString)
        {
            var modifiers = new List<NoticeModifier>();
            if (string.IsNullOrWhiteSpace(modifiersString))
            {
                return modifiers;
            }
            foreach (var modifier in modifiersString.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries))
            {
                switch (modifier.Trim())
                {
                    case "-S":
                        modifiers.Add(NoticeModifier.NoStartingNotice);
                        break;
                    case "-E":
                        modifiers.Add(NoticeModifier.NoEndingNotice);
                        break;
                    case "-B":
                        modifiers.Add(NoticeModifier.NoBeforeEndingNotice);
                        break;
                    default:
                        continue;
                }
            }
            return modifiers;
        }
    }
}
