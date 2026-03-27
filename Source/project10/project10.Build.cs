// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class project10 : ModuleRules
{
	public project10(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate",
			"AespaSynkLog"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"project10",
			"project10/Variant_Platforming",
			"project10/Variant_Platforming/Animation",
			"project10/Variant_Combat",
			"project10/Variant_Combat/AI",
			"project10/Variant_Combat/Animation",
			"project10/Variant_Combat/Gameplay",
			"project10/Variant_Combat/Interfaces",
			"project10/Variant_Combat/UI",
			"project10/Variant_SideScrolling",
			"project10/Variant_SideScrolling/AI",
			"project10/Variant_SideScrolling/Gameplay",
			"project10/Variant_SideScrolling/Interfaces",
			"project10/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
