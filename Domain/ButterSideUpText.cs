namespace CharmToast.Domain
{
	/// <summary>The sentence the player reads while holding the valuable, built from the settings in force.</summary>
	internal static class ButterSideUpText
	{
		internal static string Describe(bool blocksFallDamage)
		{
			return blocksFallDamage
				? "Long falls no longer make you tumble or hurt you."
				: "Long falls no longer make you tumble, but still hurt.";
		}
	}
}
