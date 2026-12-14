using System;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WinTweaker.Common;
using WinTweaker.Engine;
using WinTweaker.Models;

namespace WinTweaker.ViewModels
{
    public class TweakCardViewModel : ObservableObject
    {
        private readonly TweakItem _model;
        private readonly TweakEngine _engine;
        private readonly Action _onStateChanged;

        private string _id;
        private string _name;
        private string _category;
        private string _group;
        private string _description;
        private TweakRisk _risk;
        private bool _requiresReboot;
        private TweakStatus _status;
        private bool _isChecked;
        private bool _isBusy;
        private string _statusMessage;
        private string _sourceLocation;
        private bool _isExpanded;
        private bool _isSelectedForBatch;
        private int _sourceIndex;
        private readonly Action _onSelectionChanged;
        private bool _isProtectedBySafeGuard;
        private string _safeGuardReason;

        public int SourceIndex
        {
            get { return this._sourceIndex; }
            set { this._sourceIndex = value; this.OnPropertyChanged("SourceIndex"); }
        }

        public TweakItem Model
        {
            get { return this._model; }
        }

        public string Id
        {
            get { return this._id; }
            set { this._id = value; this.OnPropertyChanged("Id"); }
        }

        public string Name
        {
            get { return this._name; }
            set { this._name = value; this.OnPropertyChanged("Name"); }
        }

        public string Category
        {
            get { return this._category; }
            set { this._category = value; this.OnPropertyChanged("Category"); }
        }

        public string Group
        {
            get { return this._group; }
            set { this._group = value; this.OnPropertyChanged("Group"); }
        }

        public string Description
        {
            get { return this._description; }
            set
            {
                this._description = value;
                this.OnPropertyChanged("Description");
                this.OnPropertyChanged("HasDescription");
                this.OnPropertyChanged("ExpandedDescription");
            }
        }

        public bool HasDescription
        {
            get { return !string.IsNullOrEmpty(this._description); }
        }

        public string ExpandedDescription
        {
            get
            {
                if (string.IsNullOrEmpty(this._description))
                {
                    return "Không có mô tả trong nguồn";
                }
                return this._description;
            }
        }

        public string SourceLocation
        {
            get { return this._sourceLocation; }
            set { this._sourceLocation = value; this.OnPropertyChanged("SourceLocation"); }
        }

        public bool IsExpanded
        {
            get { return this._isExpanded; }
            set { this._isExpanded = value; this.OnPropertyChanged("IsExpanded"); }
        }

        public bool IsSelectedForBatch
        {
            get { return this._isSelectedForBatch; }
            set
            {
                if (this._isSelectedForBatch != value)
                {
                    this._isSelectedForBatch = value;
                    this.OnPropertyChanged("IsSelectedForBatch");
                    if (this._onSelectionChanged != null) this._onSelectionChanged();
                }
            }
        }

        public string CategoryDisplayName
        {
            get
            {
                if (string.IsNullOrEmpty(this._category)) return "Hệ thống";
                switch (this._category.ToLowerInvariant())
                {
                    case "security": return "Bảo mật";
                    case "visibility": return "Trình duyệt tệp";
                    case "system": return "Hệ thống";
                    case "privacy": return "Quyền riêng tư";
                    case "network": return "Mạng";
                    case "nvidia": return "NVIDIA";
                    case "steam": return "Steam";
                    case "peripheral": return "Thiết bị ngoại vi";
                    case "power": return "Nguồn điện";
                    case "cleanup": return "Dọn dẹp";
                    case "affinities": return "Phân luồng CPU";
                    case "policies": return "Chính sách";
                    case "misc": return "Khác";
                    default: return this._category;
                }
            }
        }

        public bool NeedsReview
        {
            get { return this._model != null && this._model.needs_review; }
        }

        public bool IsSnapshotMode
        {
            get
            {
                if (this._model == null || this._model.registry == null) return false;
                for (int i = 0; i < this._model.registry.Count; i++)
                {
                    var r = this._model.registry[i];
                    if (r.revert == null || string.IsNullOrEmpty(r.revert.mode) || string.Equals(r.revert.mode, "snapshot", StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        public bool HasSnapshotRecord
        {
            get
            {
                if (this._engine != null && this._engine.StateManager != null && this._model != null)
                {
                    return this._engine.StateManager.HasSnapshot(this._model.id);
                }
                return false;
            }
        }

        public bool CanRevert
        {
            get
            {
                if (this._isBusy) return false;
                if (this.IsSnapshotMode && !this.HasSnapshotRecord)
                {
                    return false;
                }
                return true;
            }
        }

        public string RevertToolTip
        {
            get
            {
                if (this.IsSnapshotMode && !this.HasSnapshotRecord)
                {
                    return "Chưa có giá trị gốc được lưu";
                }
                return "Hoàn tác tinh chỉnh về trạng thái ban đầu";
            }
        }

        public string RegistryPath
        {
            get
            {
                if (this._model != null && this._model.registry != null && this._model.registry.Count > 0)
                {
                    RegistryActionItem act = this._model.registry[0];
                    return string.Format("{0}\\{1}", act.hive, act.path);
                }
                return "Không có dữ liệu";
            }
        }

        public string RegistryName
        {
            get
            {
                if (this._model != null && this._model.registry != null && this._model.registry.Count > 0)
                {
                    return this._model.registry[0].name;
                }
                return "Không có dữ liệu";
            }
        }

        public bool HasRegistryName
        {
            get
            {
                return !string.IsNullOrEmpty(this.RegistryName) && this.RegistryName != "Không có dữ liệu";
            }
        }

        public bool IsActionTweak
        {
            get
            {
                return (this._model != null && string.Equals(this._model.type, "action", StringComparison.OrdinalIgnoreCase))
                    || string.Equals(this._category, "cleanup", StringComparison.OrdinalIgnoreCase);
            }
        }

        public bool IsToggleTweak
        {
            get { return !this.IsActionTweak; }
        }

        public string ActionButtonText
        {
            get
            {
                return (this._status == TweakStatus.Enabled) ? "Áp dụng" : "Áp dụng";
            }
        }

        public string DetailsActionButtonText
        {
            get
            {
                if (this.IsActionTweak)
                {
                    return "Áp dụng";
                }
                return "Hoàn tác";
            }
        }

        public bool IsRecommended
        {
            get
            {
                if (this._model != null && this._model.presets != null)
                {
                    for (int i = 0; i < this._model.presets.Count; i++)
                    {
                        if (string.Equals(this._model.presets[i], "recommended", StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
        }

        public bool IsGamingOrLatencyPreset
        {
            get
            {
                if (this._model != null && this._model.presets != null)
                {
                    for (int i = 0; i < this._model.presets.Count; i++)
                    {
                        if (string.Equals(this._model.presets[i], "gaming", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(this._model.presets[i], "latency", StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
        }

        public bool IsProtectedBySafeGuard
        {
            get { return this._isProtectedBySafeGuard; }
        }

        public string SafeGuardReason
        {
            get { return this._safeGuardReason ?? ""; }
        }

        public bool CanToggle
        {
            get { return !this._isBusy && !this._isProtectedBySafeGuard; }
        }

        public void RefreshSafeGuardState()
        {
            bool engineGuard = (this._engine != null && this._engine.EnforceSafeGuard);
            string reason = null;
            bool isProt = engineGuard && SafeGuardPolicy.IsProtected(this._model, out reason);
            this._isProtectedBySafeGuard = isProt;
            this._safeGuardReason = reason ?? "";
            if (isProt && this._isSelectedForBatch)
            {
                this._isSelectedForBatch = false;
                this.OnPropertyChanged("IsSelectedForBatch");
            }
            this.OnPropertyChanged("IsProtectedBySafeGuard");
            this.OnPropertyChanged("SafeGuardReason");
            this.OnPropertyChanged("CanToggle");
        }

        public string RegistryApplyText
        {
            get
            {
                if (this.IsActionTweak)
                {
                    return "Thực thi dọn dẹp hệ thống";
                }
                if (this._model != null && this._model.registry != null && this._model.registry.Count > 0)
                {
                    RegistryActionItem act = this._model.registry[0];
                    string block = !string.IsNullOrEmpty(act.apply_block) ? act.apply_block : "Đã bật";
                    return string.Format("{0} (giá trị: {1})", block, act.apply);
                }
                return "Không có dữ liệu";
            }
        }

        public string RegistryRevertText
        {
            get
            {
                if (this.IsActionTweak)
                {
                    return "Thao tác một lần (không hoàn tác)";
                }
                if (this._model != null && this._model.registry != null && this._model.registry.Count > 0)
                {
                    RegistryActionItem act = this._model.registry[0];
                    if (act.revert != null)
                    {
                        if (act.revert.mode == "set")
                        {
                            return string.Format("Cố định (giá trị: {0})", act.revert.value);
                        }
                        if (act.revert.mode == "delete")
                        {
                            return "Xóa tham số";
                        }
                        return "Khôi phục từ ảnh chụp hệ thống";
                    }
                }
                return "Khôi phục từ ảnh chụp";
            }
        }

        public string LiveSystemValueText
        {
            get
            {
                if (this.IsActionTweak)
                {
                    return (this._status == TweakStatus.Enabled) ? "Đã dọn dẹp" : "Cần chạy";
                }

                // Hiển thị thực tế trạng thái tự khởi động Steam
                if (string.Equals(this._id, "steam-disable-autorun", StringComparison.OrdinalIgnoreCase))
                {
                    bool isDis = SteamConfigHelper.IsSteamAutoRunDisabled();
                    return isDis ? "1 (Đã tắt tự khởi động)" : "0 (Đang bật tự khởi động)";
                }

                // Hiển thị trạng thái lớp phủ Steam (Registry hoặc localconfig.vdf)
                if (string.Equals(this._id, "steam-disable-game-overlay", StringComparison.OrdinalIgnoreCase))
                {
                    if (this._engine != null && this._engine.Store != null && this._engine.Store.ValueExists("HKCU", @"Software\Valve\Steam", "EnableGameOverlay"))
                    {
                        object val = this._engine.Store.GetValue("HKCU", @"Software\Valve\Steam", "EnableGameOverlay");
                        if (val != null) return val.ToString();
                    }
                    int? vdfVal = SteamConfigHelper.GetGameOverlaySetting();
                    if (vdfVal.HasValue)
                    {
                        return vdfVal.Value == 0 ? "0 (Đã tắt trong Steam)" : "1 (Đang bật trong Steam)";
                    }
                    return "Chưa thiết lập (mặc định Steam)";
                }

                if (this._engine != null && this._model != null)
                {
                    return SpecialTweakExecutor.GetLiveDisplayValue(this._model, this._engine.Store, this._engine.IsRealMode);
                }
                return (this._status == TweakStatus.Enabled) ? "1 (Đang bật)" : "0 (Đã tắt)";
            }
        }

        public string RecommendedValueText
        {
            get
            {
                if (this.IsActionTweak) return "Thực thi 1 lần";
                if (this._model != null && this._model.registry != null && this._model.registry.Count > 0)
                {
                    var act = this._model.registry[0];
                    return act.apply != null ? act.apply.ToString() : "1";
                }
                return "1";
            }
        }

        public string OptimizationStatusText
        {
            get
            {
                if (this.IsActionTweak)
                {
                    return (this._status == TweakStatus.Enabled) ? "Đã dọn dẹp" : "Sẵn sàng chạy";
                }
                switch (this._status)
                {
                    case TweakStatus.Enabled: return "Tối ưu";
                    case TweakStatus.Disabled: return "Cần tối ưu";
                    case TweakStatus.PartiallyEnabled: return "Một phần";
                    case TweakStatus.Unavailable: return "Không có trên máy";
                    case TweakStatus.Executing: return "Đang áp dụng...";
                    default: return "Không rõ";
                }
            }
        }

        public string OptimizationStatusColor
        {
            get
            {
                if (this._status == TweakStatus.Enabled) return "#22C55E";
                if (this._status == TweakStatus.PartiallyEnabled) return "#F59E0B";
                if (this._status == TweakStatus.Unavailable) return "#64748B";
                return "#3B82F6";
            }
        }

        public string RebootRequirementText
        {
            get
            {
                if (this._requiresReboot) return "Cần khởi động lại PC";
                if (this.Category == "visibility" || this.Category == "appearance") return "Tức thì (hoặc khởi động lại Explorer)";
                return "Không cần (có hiệu lực ngay)";
            }
        }

        public string CompatibilityText
        {
            get
            {
                if (this._model != null && this._model.min_build.HasValue)
                {
                    if (this._model.min_build.Value >= 22000)
                    {
                        return string.Format("Windows 11 (bản dựng {0}+)", this._model.min_build.Value);
                    }
                    return string.Format("Windows 10/11 (bản dựng {0}+)", this._model.min_build.Value);
                }
                return "Windows 10 / Windows 11 (mọi bản dựng)";
            }
        }

        public string RollbackCapabilityText
        {
            get
            {
                if (this.IsActionTweak) return "Thao tác một lần (dọn tệp tạm)";
                if (this.HasSnapshotRecord) return "Đã lưu ảnh chụp • Có thể hoàn tác tức thì";
                return "Hỗ trợ hoàn tác về giá trị mặc định";
            }
        }

        public TweakRisk Risk
        {
            get { return this._risk; }
            set
            {
                this._risk = value;
                this.OnPropertyChanged("Risk");
                this.OnPropertyChanged("RiskText");
                this.OnPropertyChanged("RiskColor");
                this.OnPropertyChanged("ShowRiskBadge");
            }
        }

        public bool ShowRiskBadge
        {
            get { return this._risk == TweakRisk.Medium || this._risk == TweakRisk.High; }
        }

        public string RiskText
        {
            get
            {
                switch (this._risk)
                {
                    case TweakRisk.High: return "Rủi ro cao";
                    case TweakRisk.Medium: return "Rủi ro trung bình";
                    default: return "An toàn";
                }
            }
        }

        public string RiskColor
        {
            get
            {
                switch (this._risk)
                {
                    case TweakRisk.High: return "#EF4444";
                    case TweakRisk.Medium: return "#F59E0B";
                    default: return "#22C55E";
                }
            }
        }

        public bool RequiresReboot
        {
            get { return this._requiresReboot; }
            set { this._requiresReboot = value; this.OnPropertyChanged("RequiresReboot"); }
        }

        public TweakStatus Status
        {
            get { return this._status; }
            set
            {
                this._status = value;
                this._isChecked = (value == TweakStatus.Enabled);
                this._isBusy = (value == TweakStatus.Executing);
                this.OnPropertyChanged("Status");
                this.OnPropertyChanged("IsChecked");
                this.OnPropertyChanged("IsBusy");
                this.OnPropertyChanged("StatusBadgeText");
                this.OnPropertyChanged("StatusBadgeColor");
            }
        }

        public bool IsChecked
        {
            get { return this._isChecked; }
            set
            {
                if (this._isProtectedBySafeGuard)
                {
                    this.OnPropertyChanged("IsChecked");
                    return;
                }
                if (this._isChecked != value && !this._isBusy)
                {
                    this.ExecuteToggleAsync(value);
                }
            }
        }

        public bool IsBusy
        {
            get { return this._isBusy; }
            set
            {
                this._isBusy = value;
                this.OnPropertyChanged("IsBusy");
                this.OnPropertyChanged("CanToggle");
            }
        }

        public string StatusMessage
        {
            get { return this._statusMessage; }
            set { this._statusMessage = value; this.OnPropertyChanged("StatusMessage"); }
        }

        public string StatusBadgeText
        {
            get
            {
                if (this.IsActionTweak)
                {
                    switch (this._status)
                    {
                        case TweakStatus.Enabled: return "Đã dọn";
                        case TweakStatus.Disabled: return "Chờ dọn";
                        case TweakStatus.Executing: return "Đang dọn...";
                        default: return "Chờ dọn";
                    }
                }

                switch (this._status)
                {
                    case TweakStatus.Enabled: return "Đang bật";
                    case TweakStatus.Disabled: return "Đã tắt";
                    case TweakStatus.Executing: return "Đang áp dụng...";
                    case TweakStatus.PartiallyEnabled: return "Một phần";
                    default: return "Không rõ";
                }
            }
        }

        public string StatusBadgeColor
        {
            get
            {
                switch (this._status)
                {
                    case TweakStatus.Enabled: return "#22C55E";
                    case TweakStatus.Disabled: return "#8B8BA3";
                    case TweakStatus.Executing: return "#F59E0B";
                    default: return "#8B8BA3";
                }
            }
        }

        public ICommand ToggleCommand { get; private set; }
        public ICommand ToggleExpandCommand { get; private set; }
        public ICommand OpenDetailsCommand { get; private set; }
        public ICommand RevertTweakCommand { get; private set; }
        public ICommand ApplyTweakCommand { get; private set; }
        public ICommand ExecuteActionCommand { get; private set; }

        public TweakCardViewModel(TweakItem model, TweakEngine engine, Action onStateChanged, Action onSelectionChanged = null)
        {
            this._model = model;
            this._engine = engine;
            this._onStateChanged = onStateChanged;
            this._onSelectionChanged = onSelectionChanged;
            this._isExpanded = false;

            if (model != null)
            {
                this._id = model.id;
                this._name = model.name_ru;
                this._category = model.category;
                this._group = string.IsNullOrEmpty(model.group) ? "Cơ bản" : model.group;
                this._description = model.description_ru != null ? model.description_ru.Trim() : "";

                if (model.source != null)
                {
                    this._sourceLocation = string.Format("{0}:{1}-{2}", model.source.file, model.source.line_from, model.source.line_to);
                }

                if (string.Equals(model.risk, "high", StringComparison.OrdinalIgnoreCase))
                {
                    this._risk = TweakRisk.High;
                }
                else if (string.Equals(model.risk, "medium", StringComparison.OrdinalIgnoreCase))
                {
                    this._risk = TweakRisk.Medium;
                }
                else
                {
                    this._risk = TweakRisk.Low;
                }
            }

            this.ToggleCommand = new RelayCommand(this.OnToggleClicked);
            this.ToggleExpandCommand = new RelayCommand(this.OnToggleExpand);
            this.OpenDetailsCommand = new RelayCommand(this.OnOpenDetails);
            this.RevertTweakCommand = new RelayCommand(this.OnRevertTweak);
            this.ApplyTweakCommand = new RelayCommand(this.OnApplyTweak);
            this.ExecuteActionCommand = new RelayCommand(this.OnExecuteAction);
            this.RefreshSafeGuardState();
            this.RefreshFromEngine(false);
        }

        private void OnOpenDetails(object obj)
        {
            WinTweaker.UI.AxisDialogWindow.ShowTweakDetails(this);
        }

        public void ToggleExpand()
        {
            this.IsExpanded = !this.IsExpanded;
        }

        private void OnToggleExpand(object obj)
        {
            this.ToggleExpand();
        }

        private void OnApplyTweak(object obj)
        {
            if (this._isBusy || this._isProtectedBySafeGuard) return;
            if (!this._isChecked)
            {
                this.IsChecked = true;
            }
            else
            {
                this.ExecuteToggleAsync(true);
            }
        }

        private void OnRevertTweak(object obj)
        {
            if (this._isBusy) return;
            if (this._engine != null && this._model != null)
            {
                this.IsBusy = true;
                this.Status = TweakStatus.Executing;
                this.StatusMessage = "Đang hoàn tác về trạng thái gốc...";

                try
                {
                    bool ok = this._engine.Revert(this._model);
                    if (ok)
                    {
                        this.RefreshFromEngine();
                        this.StatusMessage = "Đã hoàn tác thành công";
                    }
                    else
                    {
                        this.RefreshFromEngine();
                        this.StatusMessage = "Lỗi khi hoàn tác tinh chỉnh";
                    }
                }
                catch (Exception ex)
                {
                    this.RefreshFromEngine();
                    this.StatusMessage = "Ngoại lệ: " + ex.Message;
                }
                finally
                {
                    this.IsBusy = false;
                }

                if (this._onStateChanged != null)
                {
                    this._onStateChanged();
                }
            }
        }

        public void RefreshFromEngine(bool notifyProperties = true)
        {
            TweakStatus resolved = TweakStatus.Disabled;
            if (this._engine != null && this._model != null)
            {
                resolved = this._engine.CheckStatus(this._model);
            }

            this.ApplyResolvedStatus(resolved, notifyProperties);
        }

        public void ApplyResolvedStatus(TweakStatus status, bool notifyProperties = true)
        {
            this._status = status;
            this._isChecked = (status == TweakStatus.Enabled);
            this._isBusy = (status == TweakStatus.Executing);
            this._statusMessage = (status == TweakStatus.Enabled)
                ? "Đang hoạt động trên hệ thống"
                : (status == TweakStatus.Unavailable ? "Không khả dụng trên máy này" : "Đang ở giá trị gốc của hệ thống");

            if (!notifyProperties) return;

            this.OnPropertyChanged("Status");
            this.OnPropertyChanged("IsChecked");
            this.OnPropertyChanged("IsBusy");
            this.OnPropertyChanged("CanToggle");
            this.OnPropertyChanged("StatusMessage");
            this.OnPropertyChanged("StatusBadgeText");
            this.OnPropertyChanged("StatusBadgeColor");
            this.OnPropertyChanged("CanRevert");
            this.OnPropertyChanged("RevertToolTip");
            this.OnPropertyChanged("HasSnapshotRecord");
            this.OnPropertyChanged("LiveSystemValueText");
            this.OnPropertyChanged("RecommendedValueText");
            this.OnPropertyChanged("OptimizationStatusText");
            this.OnPropertyChanged("OptimizationStatusColor");
            this.OnPropertyChanged("RebootRequirementText");
            this.OnPropertyChanged("CompatibilityText");
            this.OnPropertyChanged("RollbackCapabilityText");
        }

        public void RefreshStatus()
        {
            TweakStatus status = (this._engine != null && this._model != null)
                ? this._engine.CheckStatus(this._model)
                : TweakStatus.Disabled;
            this.ApplyResolvedStatus(status, true);
        }

        private void OnToggleClicked(object obj)
        {
            if (this.IsBusy) return;
            this.IsChecked = !this.IsChecked;
        }

        private async void ExecuteToggleAsync(bool targetState)
        {
            if (this._isBusy || this._isProtectedBySafeGuard) return;

            this.Status = TweakStatus.Executing;
            this.StatusMessage = targetState ? "Đang áp dụng..." : "Đang hoàn tác...";

            bool success = false;
            try
            {
                await Task.Delay(150);

                if (this._engine != null && this._model != null)
                {
                    if (targetState)
                    {
                        success = this._engine.Apply(this._model);
                    }
                    else
                    {
                        success = this._engine.Revert(this._model);
                    }
                }
                else
                {
                    success = true;
                }

                // Always re-read live OS state from Registry/Services so GUI matches reality
                this.RefreshFromEngine(true);

                if (success)
                {
                    this.StatusMessage = targetState ? "Đã áp dụng thành công" : "Đã hoàn tác thành công";
                }
                else
                {
                    this.StatusMessage = this._isProtectedBySafeGuard
                        ? "Đã khóa bởi Safe Gaming Mode"
                        : "Lỗi khi thực thi thao tác";
                }
            }
            catch (Exception ex)
            {
                this.RefreshFromEngine(true);
                this.StatusMessage = "Ngoại lệ: " + ex.Message;
            }

            if (this._onStateChanged != null)
            {
                this._onStateChanged();
            }
        }

        private async void OnExecuteAction(object obj)
        {
            if (this._isBusy) return;
            this.IsBusy = true;
            this.Status = TweakStatus.Executing;
            this.StatusMessage = "Đang dọn dẹp...";

            try
            {
                bool ok = await Task.Run(() =>
                {
                    if (this._engine != null && this._model != null)
                    {
                        return this._engine.Apply(this._model);
                    }
                    return true;
                });

                if (ok)
                {
                    this.Status = TweakStatus.Enabled;
                    this.StatusMessage = "Đã dọn dẹp thành công";
                }
                else
                {
                    this.Status = TweakStatus.Disabled;
                    this.StatusMessage = "Lỗi khi dọn dẹp";
                }
            }
            catch (Exception ex)
            {
                this.Status = TweakStatus.Disabled;
                this.StatusMessage = "Ngoại lệ: " + ex.Message;
            }
            finally
            {
                this.IsBusy = false;
                this.OnPropertyChanged("ActionButtonText");
                this.OnPropertyChanged("StatusBadgeText");
                this.OnPropertyChanged("LiveSystemValueText");
                this.OnPropertyChanged("OptimizationStatusText");
                this.OnPropertyChanged("OptimizationStatusColor");
            }

            if (this._onStateChanged != null)
            {
                this._onStateChanged();
            }
        }
    }
}
