namespace WasteManagement.tests
{
    [TestClass]
    public sealed class WasteDeliveryTests
    {
        [TestInitialize]
        public void TestInitialize()
        {
            
        }
        [TestMethod]
        public void Constructor_ValidData_SetsProperties()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 30);
            Assert.AreEqual(delivery.HouseholdId, "H-001");
            Assert.AreEqual(delivery.Type, WasteType.Paper);
            Assert.AreEqual(delivery.WeightKg, 30);
        }
        [TestMethod]
        public void IsValid_WeightIsZero_ReturnsFalse()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 0);
            Assert.IsFalse(delivery.IsValid());
        }
        [TestMethod]
        public void IsValid_WeightIs200_ReturnsTrue()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 200);
            Assert.IsTrue(delivery.IsValid());
        }
        [TestMethod]
        public void IsValid_EmptyHouseholdId_ReturnsFalse()
        {
            WasteDelivery delivery = new WasteDelivery("", WasteType.Paper, 30);
            Assert.IsFalse(delivery.IsValid());
        }
    }
}
