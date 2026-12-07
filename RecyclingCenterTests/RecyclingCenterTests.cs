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
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 30);
            bool result = _center.AddDelivery(delivery);
            Assert.IsTrue(result);
           
        }
        [TestMethod]
        public void AddDelivery_InvalidDelivery_ReturnsFalse()
        {
            WasteDelivery delivery = new WasteDelivery("", WasteType.Paper, 30);
            bool result = _center.AddDelivery(delivery);
            Assert.IsFalse(result);
        }
        

    }
    
    
}
