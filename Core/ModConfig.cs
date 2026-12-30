#if ANDROID
using MonsterMusumeTDMod.Android;
#else
using BepInEx.Configuration;
#endif

namespace MonsterMusumeTDMod.Core;

public sealed class ModConfig
{
    private readonly ConfigFile _config;
    public ConfigEntry<bool> Enabled { get; }
    public ConfigEntry<bool> TranslateScenarios { get; }
    public ConfigEntry<bool> TranslateSubSkills { get; }
    public ConfigEntry<bool> TranslateNames { get; }
    public ConfigEntry<bool> TranslateUiTexts { get; }
    public ConfigEntry<bool> EnableUiSnapshotHotkey { get; }
    public ConfigEntry<bool> EnableUiPerformanceLog { get; }
    public ConfigEntry<bool> EnableUiPendingBudget { get; }
    public ConfigEntry<int> UiMaxProcessPerFrame { get; }
    public ConfigEntry<int> UiMaxBatchMilliseconds { get; }
    public ConfigEntry<bool> EnableUiUnderlayThrottle { get; }
    public ConfigEntry<int> UiUnderlayIntervalFrames { get; }
    public ConfigEntry<bool> EnableSubSkillScanHotkey { get; }
    public ConfigEntry<bool> EnableDownloadMonitor { get; }
    public ConfigEntry<bool> DownloadMonitorOnlyBundles { get; }
    public ConfigEntry<bool> SaveDownloadMonitorLog { get; }
    public ConfigEntry<string> Language { get; }
    public ConfigEntry<string> FontAssetPath { get; }
    public ConfigEntry<bool> EnableSpineMosaicReplacement { get; }
    public ConfigEntry<bool> HideR18DialogueBackground { get; }
    public ConfigEntry<bool> EnableR18WhiteTextOutline { get; }
    public ConfigEntry<bool> EnableR18ButtonTextOutline { get; }
    public ConfigEntry<bool> InheritGameFontStyle { get; }
    public ConfigEntry<bool> EnableSiblingUnderlayLayer { get; }
    public ConfigEntry<float> UiTextOutlineWidth { get; }
    public ConfigEntry<float> UiTextFaceDilate { get; }
    public ConfigEntry<bool> EnableTranslationAutoUpdate { get; }
    public ConfigEntry<bool> ManualSyncWithF6 { get; }
    public ConfigEntry<string> TranslationUpdateBaseUrl { get; }
    public ConfigEntry<string> TranslationAssetUpdateBaseUrl { get; }
    public ConfigEntry<int> TranslationUpdateTimeoutSeconds { get; }
    public ConfigEntry<int> TranslationUpdateConcurrentDownloads { get; }
    public ConfigEntry<string> TranslationUpdateProxyUrl { get; }
    public ConfigEntry<bool> TranslationUpdateDirectConnection { get; }

    public ModConfig(ConfigFile config)
    {
        _config = config;
        EnableUiPerformanceLog = config.Bind("Debug", "EnableUiPerformanceLog", false,
            "每5秒记录UI刷新请求、合并数量和处理耗时，用于排查切页卡顿");
        EnableUiPendingBudget = config.Bind(
            "Performance",
            "EnableUiPendingBudget",
            true,
            "限制每帧处理的待翻译文本数量和耗时，避免人物详情页切换时整帧冻结");
        UiMaxProcessPerFrame = config.Bind(
            "Performance",
            "UiMaxProcessPerFrame",
            6,
            "每帧最多处理多少个待翻译文本；4 更顺，6 平衡，0 表示不限制数量");
        UiMaxBatchMilliseconds = config.Bind(
            "Performance",
            "UiMaxBatchMilliseconds",
#if ANDROID
            15,
#else
            20,
#endif
            "单帧 UI 翻译批次的毫秒上限，超过后把剩余项目留到下一帧");
        EnableUiUnderlayThrottle = config.Bind(
            "Performance",
            "EnableUiUnderlayThrottle",
            true,
            "降低描边 underlay 的全量同步频率，减少翻页时的重复材质更新");
        UiUnderlayIntervalFrames = config.Bind(
            "Performance",
            "UiUnderlayIntervalFrames",
            3,
            "描边 underlay 全量同步的帧间隔；1 表示每帧同步");
        EnableDownloadMonitor = config.Bind(
            "Debug",
            "EnableDownloadMonitor",
            true,
            "监视游戏资源与网络下载请求，在后台输出下载消息与 URL 来源");
        DownloadMonitorOnlyBundles = config.Bind(
            "Debug",
            "DownloadMonitorOnlyBundles",
            false,
            "仅输出资源包 (.bundle / /aas/ / /resources/) 下载请求，忽略普通 API 请求");
        SaveDownloadMonitorLog = config.Bind(
            "Debug",
            "SaveDownloadMonitorLog",
            true,
            "将捕获到的下载请求同步追加写入插件目录下的 download_requests.log");
        Enabled = config.Bind("Translation", "Enabled", true, "启用运行时翻译");
        TranslateScenarios = config.Bind("Translation", "TranslateScenarios", true, "翻译剧情正文和剧情 Log");
        TranslateSubSkills = config.Bind("Translation", "TranslateSubSkills", true, "翻译副技能名称和说明");
        TranslateNames = config.Bind("Translation", "TranslateNames", true, "翻译剧情角色名称并替换名称字体");
        TranslateUiTexts = config.Bind("Translation", "TranslateUiTexts", true, "翻译 UICanvas 目录下 zh_Hans.json 中的手动 UI 文案");
        EnableUiSnapshotHotkey = config.Bind(
            "Debug",
            "EnableUiSnapshotHotkey",
            true,
            "按 F8 写入 ui_snapshot.tsv，并将当前未翻译日文追加到 missing.json");
        EnableSubSkillScanHotkey = config.Bind(
            "Debug",
            "EnableSubSkillScanHotkey",
            true,
            "按 F9 自动滚动副技能列表并写入 subskill_scan.tsv");
        Language = config.Bind("Translation", "Language", "zh_Hans", "翻译语言目录名");
        FontAssetPath = config.Bind("Translation.Font", "FontAssetPath", "", "剧情 TMP Font Asset 路径；留空不替换字体");
        EnableSpineMosaicReplacement = config.Bind(
            "Mosaic",
            "EnableSpineMosaicReplacement",
            true,
            "启用运行时 Spine 马赛克透明替换");
        HideR18DialogueBackground = config.Bind(
            "R18",
            "HideDialogueBackground",
            true,
            "在 _r18 剧情中隐藏对话框背景，保留文字和控制按钮");
        EnableR18WhiteTextOutline = config.Bind(
            "R18",
            "EnableWhiteTextOutline",
            true,
            "在 R18 剧情中为正文添加白色描边、为名称添加深棕色描边");
        EnableR18ButtonTextOutline = config.Bind(
            "R18",
            "EnableButtonTextOutline",
            true,
            "在 R18 剧情中为 Auto、Skip、Log 按钮文字添加 #544A4A 描边");
        InheritGameFontStyle = config.Bind(
            "Translation.UIAppearance",
            "InheritGameFontStyle",
            true,
            "让汉化文本自动沿用游戏原版 TMP 材质的描边开关、描边颜色/粗细、字重与投影样式（styles.json 规则仍可覆盖）");
        EnableSiblingUnderlayLayer = config.Bind(
            "Translation.UIAppearance",
            "EnableSiblingUnderlayLayer",
#if ANDROID
            false,
#else
            true,
#endif
            "是否为带投影的文本额外创建兄弟 __MMTDUnderlay 节点；安卓端默认关闭，改用 TMP 原生 UNDERLAY_ON 材质属性，避免改变父容器子物体数量导致特殊界面闪退或战斗卡顿");
        UiTextOutlineWidth = config.Bind(
            "Translation.UIAppearance",
            "UiTextOutlineWidth",
            0.3f,
            "UICanvas 汉化文本默认描边宽度（建议 0 至 1，当未沿用原版材质时生效）");
        UiTextFaceDilate = config.Bind(
            "Translation.UIAppearance",
            "UiTextFaceDilate",
            0.35f,
            "UICanvas 汉化字体增厚（建议 -1 至 1）");
        EnableTranslationAutoUpdate = config.Bind(
            "Translation.Update",
            "Enabled",
            true,
            "启动后在后台从翻译仓库同步新增、修改和已删除的受管文件");
        ManualSyncWithF6 = config.Bind(
            "Translation.Update",
            "ManualSyncWithF6",
            true,
            "按 F6 时同步 GitHub 翻译；关闭后 F6 仅重载本地文件");
        TranslationUpdateBaseUrl = config.Bind(
            "Translation.Update",
            "BaseUrl",
            "https://raw.githubusercontent.com/yu6096516-arch/momusu-zh/main/translations",
            "翻译文件与 manifest.json 所在的远程基础地址");
        TranslationAssetUpdateBaseUrl = config.Bind(
            "Translation.Update",
            "AssetBaseUrl",
            "https://raw.githubusercontent.com/Berumic/MonsterMusumeTDChineseTranslation/main/assets",
            "字体资源与 assets/manifest.json 所在的远程基础地址");
        TranslationUpdateTimeoutSeconds = config.Bind(
            "Translation.Update",
            "TimeoutSeconds",
            10,
            "网络请求连续无数据超时秒数（建议 3 至 60）；每次收到数据重置计时，单个请求总时长上限为 600 秒");
        TranslationUpdateProxyUrl = config.Bind(
            "Translation.Update", "ProxyUrl", "",
            "更新代理地址；留空使用系统代理。例：http://127.0.0.1:7890。DirectConnection=true 时忽略此项");
        TranslationUpdateConcurrentDownloads = config.Bind(
            "Translation.Update", "ConcurrentDownloads", 8,
            "同时下载的翻译文件数量（1 至 16，默认 8）；过高可能导致带宽竞争或服务器限流");
        TranslationUpdateDirectConnection = config.Bind(
            "Translation.Update", "DirectConnection", false,
            "启用后更新强制直连，不读取系统代理，也不使用 ProxyUrl；失败跳过本次更新，保留本地文件");
    }

    public void Reload() => _config.Reload();

    public void Save() => _config.Save();
}
