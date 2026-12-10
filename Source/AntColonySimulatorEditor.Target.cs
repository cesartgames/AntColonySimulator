using UnrealBuildTool;
using System.Collections.Generic;

public class AntColonySimulatorEditorTarget : TargetRules
{
    public AntColonySimulatorEditorTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Editor;
        DefaultBuildSettings = BuildSettingsVersion.V7;
        IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
        ExtraModuleNames.Add("AntColonySimulator");
    }
}
