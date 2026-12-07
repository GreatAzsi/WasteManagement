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
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Glass, 0);
            Assert.IsFalse(delivery.IsValid());
        }
        [TestMethod]
        public void IsValid_WeightIs200_ReturnsTrue()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Glass, 200);
            Assert.IsTrue(delivery.IsValid());
        }
        [TestMethod]
        public void IsValid_EmptyHouseholdId_ReturnsFalse()
        {
            WasteDelivery delivery = new WasteDelivery("", WasteType.Glass, 30);
            Assert.IsFalse(delivery.IsValid());
        }
        [TestMethod]
        public void PricePerKg_Plastic_Returns30()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Plastic, 10);
            Assert.AreEqual(delivery.PricePerKg(), 30);
        }
        [TestMethod]
        public void PricePerKg_Electronic_Returns0()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Electronic, 10);
            Assert.AreEqual(delivery.PricePerKg(), 0);
        }
        [TestMethod]
        public void CalculateFee_WeightEqualsFreeLimit_ReturnsZero()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 50);
            int fee = delivery.CalculateFee();
            Assert.AreEqual(fee, 0);
        }
        [TestMethod]
        public void CalculateFee_PlasticAboveFreeLimit_ReturnsFeeForExtraKg()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Plastic, 60);
            int fee = delivery.CalculateFee();
            Assert.AreEqual(fee, 300); 
        }
        [TestMethod]
        public void CalculateFee_LowestKgWherePaid_ReturnsFeeForExtraPay()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 51);
            int fee = delivery.CalculateFee();
            Assert.AreEqual(fee, 20);
        }
        [TestMethod]
        public void CalculateFee_ElectronicAboveFreeLimit_ReturnsZero()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Electronic, 60);
            int fee = delivery.CalculateFee();
            Assert.AreEqual(fee, 0);
        }
    }
}
