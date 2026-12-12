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
using ExamClock.Mvvm;
using ExamClock.Views;
using ExamClock.Views.UserControls;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using TimeSync;

namespace ExamClock.ViewModels
{
    public class ControlConfigViewModel : ViewModelBase
    {
        public Action CloseWindow { get; set; }
        public ICommand CloseWindowCommand
        {
            get => new RelayCommand(execute =>
            {
                CloseWindow?.Invoke();
            });
        }

        private readonly SolidColorBrush _redBrush = new SolidColorBrush(Color.FromRgb(255, 44, 44));
        private readonly SolidColorBrush _blueBrush = new SolidColorBrush(Color.FromRgb(44, 142, 255));

        public bool IsKeyLoaded => KeyManager.Loaded;
        public string IsKeyLoadedString => IsKeyLoaded ? "已装载" : "未装载";
        public SolidColorBrush IsKeyLoadedBrush => IsKeyLoaded ? _blueBrush : _redBrush;

        public bool Permission
        {
            get => Configuration.AllowControl;
            set
            {
                if (value == Configuration.AllowControl) return;

                if (value)
                {
                    if (!KeyManager.Loaded)
                    {
                        MessageBox.Show("无法授权！请确保密钥文件存在且有效！");
                        return;
                    }
                    (Application.Current as App).IsClientResponderEnabled = true;
                }
                else
                {
                    (Application.Current as App).IsClientResponderEnabled = false;
                }

                Configuration.AllowControl = value;
                Configuration.SaveConfig();
                OnPropertyChanged(nameof(PermissionString));
                OnPropertyChanged(nameof(PermissionBrush));
            }
        }
        public string PermissionString => Permission ? "完全" : "未授权";
        public SolidColorBrush PermissionBrush => Permission ? _blueBrush : _redBrush;

        public string TargetIp
        {
            get => Configuration.TimeSyncIp == "" ? "未设置" : Configuration.TimeSyncIp;
            set
            {
                if (value == Configuration.TimeSyncIp) return;

                Configuration.TimeSyncIp = value;
                Configuration.SaveConfig();
                OnPropertyChanged();
            }
        }
        public SolidColorBrush TargetIPBrush => _blueBrush;

        public string TimeGettingResult
        {
            get => _timeGettingResult;
            set
            {
                if (value == _timeGettingResult) return;
                _timeGettingResult = value;
                OnPropertyChanged();
            }
        }
        private string _timeGettingResult = "";

        public ICommand PermissionSwitchCommand => new RelayCommand(execute =>
        {
            Permission = !Permission;
        });

        public ICommand SetIpCommand => new RelayCommand(execute =>
        {
            new UserInputWindow((input) =>
            {
                if (input.Trim() == string.Empty)
                {
                    TargetIp = "";
                    return null;
                }
                if (IPAddress.TryParse(input, out _))
                {
                    TargetIp = input;
                    return null;
                }
                else
                {
                    return "请输入正确的IP地址！";
                }
            }, "请输入目标IP地址", TargetIp == "未设置" ? "" : TargetIp).ShowDialog();
        });

        public ICommand TryGetTimeCommand => new RelayCommand(async execute =>
        {
            var targetIp = IPAddress.TryParse(Configuration.TimeSyncIp, out var ip) ? ip : null;
            if (targetIp == null)
            {
                TimeGettingResult = "IP无效";
                return;
            }

            TimeGettingResult = "正在获取";
            var keeper = await TryGetTimeKeeper(Configuration.TimeSyncPort, Configuration.RoomNumber, targetIp);
            if (keeper == null) TimeGettingResult = "失败";
            else TimeGettingResult = $"成功";
        });

        public bool IsTryGetTimeEnabled
        {
            get => _isTryGetTimeEnabled;
            set
            {
                if (value == _isTryGetTimeEnabled) return;
                _isTryGetTimeEnabled = value;
                OnPropertyChanged();
            }
        }
        private bool _isTryGetTimeEnabled = true;

        private async Task<TimeKeeper> TryGetTimeKeeper(int timeSyncPort, ushort roomNumber, IPAddress targetIp)
        {
            IsTryGetTimeEnabled = false;
            DispatcherTimer timer = new DispatcherTimer()
            {
                Interval = TimeSpan.FromSeconds(2)
            };
            timer.Tick += (s, e) =>
            {
                IsTryGetTimeEnabled = true;
                timer.Stop();
                timer = null;
            };
            timer.Start();
            try
            {
                var requester = new TimeSyncRequester(timeSyncPort);
                var keeper = await requester.UnicastAndGetTimeKeeperAsync(targetIp, timeSyncPort, roomNumber);
                return keeper;
            }
            catch
            {
                return null;
            }
        }
    }
}
