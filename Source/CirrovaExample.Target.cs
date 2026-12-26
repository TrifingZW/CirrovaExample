using UnrealBuildTool;

public class CirrovaExampleTarget : TargetRules
{
	public CirrovaExampleTarget(TargetInfo target) : base(target)
	{
		Type = TargetType.Game;
		DefaultBuildSettings = BuildSettingsVersion.V8;
		IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_9;
		ExtraModuleNames.Add("CirrovaExample");
	}
}