using CharmToast.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmToast.Tests
{
	[TestClass]
	public class ButterSideUpTextTests
	{
		[TestMethod]
		public void Describe_UsesTheSettingsInForce1()
		{
			Assert.AreEqual(
				"Long falls no longer make you tumble or hurt you.",
				ButterSideUpText.Describe(true));
		}

		[TestMethod]
		public void Describe_UsesTheSettingsInForce2()
		{
			Assert.AreEqual(
				"Long falls no longer make you tumble, but still hurt.",
				ButterSideUpText.Describe(false));
		}
	}
}
