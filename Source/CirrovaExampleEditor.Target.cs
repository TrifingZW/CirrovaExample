using UnrealBuildTool;

public class CirrovaExampleEditorTarget : TargetRules
{
	public CirrovaExampleEditorTarget(TargetInfo target) : base(target)
	{
		Type = TargetType.Editor;
		DefaultBuildSettings = BuildSettingsVersion.V8;
		IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_9;
		ExtraModuleNames.Add("CirrovaExample");
	}
}