using UnrealBuildTool;

public class CirrovaExample : ModuleRules
{
	public CirrovaExample(ReadOnlyTargetRules target) : base(target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(
			[
				"Core",
				"CoreUObject",
				"Engine",
				"InputCore",
				"EnhancedInput"
			]
		);
	}
}