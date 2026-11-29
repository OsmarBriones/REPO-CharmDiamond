using CharmDiamond.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmDiamond.Tests
{
	[TestClass]
	public class UnbreakableTextTests
	{
		[TestMethod]
		public void Describe_SaysWhatThePowerDoes()
		{
			Assert.AreEqual(
				"Valuables you hold in your hands take no damage.",
				UnbreakableText.Describe());
		}
	}
}
