namespace CrashLogAnalyzer;

public static class Urls
{
    private static readonly string _raidcoreDiscordUrl = "https://discord.gg/raidcore";
    private static readonly string _knoxArcdpsProblemSolvingUrl = "https://codimd.knox.moe/s/7i-MmOub5";
    private static readonly string _raidcoreArcdpsTroubleshootingUrl = "https://raidcore.gg/gw2/guides/tools/arcdps/troubleshooting";
    private static readonly string _raidcoreNexusTroubleshootingUrl = "https://raidcore.gg/gw2/guides/tools/nexus/troubleshooting";
    private static readonly string _crashLogAnalyzerGitHubUrl = "https://github.com/Linkaaaaa/CrashLogAnalyzer";
    private static readonly string _arcDPSWebsiteUrl = "https://www.deltaconnected.com/arcdps/";
    private static readonly string _eliteInsightsDiscordUrl = "https://discord.gg/T4kSbKJ5Sf";
    private static readonly string _raidcoreWebsiteUrl = "https://raidcore.gg/";
    private static readonly string _addonSetupDebuggerUrl = "https://github.com/cheahjs/gw2-addon-setup-debug";
    private static readonly string _legacyLoaderUrl = "https://jscheah.me/arcdps-legacy-loader/";

    public static readonly (string md, string url) RaidcoreDiscord = ($"[Raidcore Discord]({_raidcoreDiscordUrl})", _raidcoreDiscordUrl);
    public static readonly (string md, string url) KnoxArcDPSProblemSolving = ($"[ArcDPS Problem Solving (Knox CodiMD)]({_knoxArcdpsProblemSolvingUrl})", _knoxArcdpsProblemSolvingUrl);
    public static readonly (string md, string url) RaidcoreArcDPSTroubleshooting = ($"[ArcDPS Troubleshooting (Raidcore)]({_raidcoreArcdpsTroubleshootingUrl})", _raidcoreArcdpsTroubleshootingUrl);
    public static readonly (string md, string url) RaidcoreNexusTroubleshooting = ($"[Nexus Troubleshooting (Raidcore)]({_raidcoreNexusTroubleshootingUrl})", _raidcoreNexusTroubleshootingUrl);
    public static readonly (string md, string url) CrashLogAnalyzerGitHub = ($"[CrashLogAnalyzer GitHub]({_crashLogAnalyzerGitHubUrl})", _crashLogAnalyzerGitHubUrl);
    public static readonly (string md, string url) ArcDPSWebsite = ($"[ArcDPS Website]({_arcDPSWebsiteUrl})", _arcDPSWebsiteUrl);
    public static readonly (string md, string url) EliteInsightsDiscord = ($"[Elite Insights Discord]({_eliteInsightsDiscordUrl})", _eliteInsightsDiscordUrl);
    public static readonly (string md, string url) RaidcoreWebsite = ($"[Raidcore Website]({_raidcoreWebsiteUrl})", _raidcoreWebsiteUrl);
    public static readonly (string md, string url) AddonSetupDebugger = ($"[Addon Setup Debugger]({_addonSetupDebuggerUrl})", _addonSetupDebuggerUrl);
    public static readonly (string md, string url) LegacyLoader = ($"[ArcDPS Legacy Addons]({_legacyLoaderUrl})", _legacyLoaderUrl);
}