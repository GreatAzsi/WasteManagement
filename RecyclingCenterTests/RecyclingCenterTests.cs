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
        
    }
    
    
}
