using System.Reflection;
using FrooxEngine;
using HarmonyLib;
using ResoniteModLoader;
using SkyFrost.Base;

namespace QuietChatClient;
//More info on creating mods can be found https://github.com/resonite-modding-group/ResoniteModLoader/wiki/Creating-Mods
public class QuietChatClient : ResoniteMod {
	internal const string VERSION_CONSTANT = "1.0.0"; //Changing the version here updates it in all locations needed
	public override string Name => "QuietChatClient";
	public override string Author => "Noble";
	public override string Version => VERSION_CONSTANT;
	public override string Link => "https://github.com/noblereign/ResoniteQuietChatClient/";

	private static ModConfiguration? Config;

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<bool> Enabled = new("Enabled", "Enables the mod, pretty self-explanatory.", () => true);

	public override void OnEngineInit() {
		Config = GetConfiguration();
		Config!.Save(true);

		Harmony harmony = new("dog.glacier.QuietChatClient");
		harmony.PatchAll(Assembly.GetExecutingAssembly());
	}

	[HarmonyPatch(typeof(NotificationPanel), "ContactStatusUpdated")]
	class NotificationPanel_ContactStatusUpdated_Patch {
		static bool Prefix(ContactData contact) {
			return contact.CurrentStatus.SessionType != UserSessionType.ChatClient || (!Config?.GetValue(Enabled) ?? true);
		}
	}
}
