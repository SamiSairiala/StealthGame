// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class StealthSandbox : ModuleRules
{
	public StealthSandbox(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] { "Core", "CoreUObject", "Engine", "InputCore", "HeadMountedDisplay" });
	}
}
