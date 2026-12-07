using WasteManagement;

namespace RecyclingCenterTests
{
    [TestClass]
    public sealed class RecyclingCenterTests
    {

        private RecyclingCenter _center;
        [TestInitialize]
        public void Init()
        {
            RecyclingCenter center = new RecyclingCenter();
            _center = center;

        }
        [TestMethod]
        public void DeliveryCount_NewCenter_ReturnsZero()
        {
            Assert.AreEqual(_center.DeliveryCount(), 0);
        }
        [TestMethod]
        public void AddDelivery_ValidDelivery_ReturnsTrue()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 40);
            _center.AddDelivery(delivery);
            Assert.AreEqual(_center.DeliveryCount(), 1);
           
        }
        [TestMethod]
        public void AddDelivery_InvalidDelivery_ReturnsFalse()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 0);
           _center.AddDelivery(delivery);
            Assert.AreEqual(_center.DeliveryCount(), 0);
        }
        [TestMethod]
        public void AddDelivery_TotalReachesYearlyLimit_ReturnsTrue()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 200);
            _center.AddDelivery(delivery);
            WasteDelivery delivery2 = new WasteDelivery("H-001", WasteType.Glass, 100);
            bool result = _center.AddDelivery(delivery2);
            Assert.IsTrue(delivery2.IsValid() == result);
        }
        [TestMethod]
        public void AddDelivery_TotalExceedsYearlyLimit_ReturnsFalse()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 200);
            _center.AddDelivery(delivery);
            WasteDelivery delivery2 = new WasteDelivery("H-001", WasteType.Glass, 101);
            bool result = _center.AddDelivery(delivery2);
            Assert.IsFalse(delivery2.IsValid() == result);
        }
        [TestMethod]
        public void HeaviestDelivery_NoDeliveries_ReturnsNull()
        {
            WasteDelivery heaviest = _center.HeaviestDelivery();
            Assert.IsNull(heaviest);
        }
        [TestMethod]
        public void HeaviestDelivery_ThreeDeliveries_ReturnsHeaviest()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 100);
            _center.AddDelivery(delivery);
            WasteDelivery delivery2 = new WasteDelivery("H-002", WasteType.Plastic, 75);
            _center.AddDelivery(delivery2);
            WasteDelivery delivery3 = new WasteDelivery("H-003", WasteType.Glass, 101);
            _center.AddDelivery(delivery3);
            WasteDelivery heaviest = _center.HeaviestDelivery();
            Assert.AreEqual(heaviest.HouseholdId, "H-003");
            Assert.AreEqual(heaviest.WeightKg, 101);
        }
       

        [TestMethod]
        public void TotalWeight_HouseholdWithoutDeliveries_ReturnsZero()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 40);
            _center.AddDelivery(delivery);

            Assert.AreEqual(0, _center.TotalWeight("H-999"));
        }

        [TestMethod]
        public void TotalWeightByType_NoDeliveryOfType_ReturnsZero()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 40);
            _center.AddDelivery(delivery);

            Assert.AreEqual(0, _center.TotalWeightByType(WasteType.Metal));
        }

        [TestMethod]
        public void TotalFee_TwoHouseholds_SumsOnlyRequestedHouseholdFees()
        {
            WasteDelivery delivery1 = new WasteDelivery("H-001", WasteType.Plastic, 60);
            _center.AddDelivery(delivery1);
            WasteDelivery delivery2 = new WasteDelivery("H-001", WasteType.Paper, 40);
            _center.AddDelivery(delivery2);
            WasteDelivery delivery3 = new WasteDelivery("H-002", WasteType.Metal, 100);
            _center.AddDelivery(delivery3);
            Assert.AreEqual(300, _center.TotalFee("H-001"));
        }


    }
    
    
}
