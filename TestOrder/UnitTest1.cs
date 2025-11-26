using Moq;
using Xunit;
using pz_8;

namespace TestOrder
{
    public class UnitTest1
    {
        private readonly Mock<IDatabase> _mockDatabase;
        private readonly Mock<IEmailService> _mockEmailService;
        private readonly OrderProcessor _orderProcessor;
        public UnitTest1()
        {
            _mockDatabase = new Mock<IDatabase>();
            _mockEmailService = new Mock<IEmailService>();
            _orderProcessor = new OrderProcessor(_mockDatabase.Object, _mockEmailService.Object);
        }
        [Fact]
        public void ProcessOrder_WhenOrderIsNull_ThrowsArgumentNullException()
        {
            Order nullOrder = null;
            Assert.Throws<ArgumentNullException>(() => _orderProcessor.ProcessOrder(nullOrder));
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-50)]
        public void ProcessOrder_WhenTotalAmountZeroOrNegative_ReturnsFalseAndNoExternalCalls(decimal amount)
        {
            var order = new Order { Id = 1, CustomerEmail = "yandex@gmail.com", TotalAmount = amount };
            var result = _orderProcessor.ProcessOrder(order);
            Assert.False(result);
            _mockDatabase.VerifyNoOtherCalls();
            _mockEmailService.VerifyNoOtherCalls();
        }
        [Fact]
        public void ProcessOrder_WhenDatabaseNotConnected_ConnectsBeforeSaving()
        {
            var order = new Order { Id = 1, CustomerEmail = "virusgamers123231@gmail.com", TotalAmount = 50 };
            _mockDatabase.Setup(db => db.IsConnected).Returns(false);
            var result = _orderProcessor.ProcessOrder(order);
            _mockDatabase.Verify(db => db.Connect(), Times.Once);
            _mockDatabase.Verify(db => db.Save(order), Times.Once);
        }
        [Fact]
        public void ProcessOrder_WithValidOrder_SavesOrderAndMarksAsProcessed()
        {
            
            var order = new Order { Id = 1, CustomerEmail = "суперпупер@gmail.com", TotalAmount = 50 };
            _mockDatabase.Setup(db => db.IsConnected).Returns(true);
            var result = _orderProcessor.ProcessOrder(order);
            Assert.True(result);
            Assert.True(order.IsProcessed);
            _mockDatabase.Verify(db => db.Save(order), Times.Once);
        }
        [Theory]
        [InlineData(150, true)]  
        [InlineData(100, false)]  
        public void ProcessOrder_EmailSentOnlyWhenAmountOver100(decimal amount, bool shouldSendEmail)
        {
            var order = new Order { Id = 1, CustomerEmail = "тестова€почта@gmail.com", TotalAmount = amount };
            _mockDatabase.Setup(db => db.IsConnected).Returns(true);

            var result = _orderProcessor.ProcessOrder(order);

            if (shouldSendEmail)
            {
                _mockEmailService.Verify(es => es.SendOrderConfirmation(order.CustomerEmail, order.Id), Times.Once);
            }
            else
            {
                _mockEmailService.Verify(es => es.SendOrderConfirmation(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            }
        }
        [Fact]
        public void ProcessOrder_WhenDatabaseSaveFails_ReturnsFalseAndOrderNotProcessed()
        {
            var order = new Order { Id = 1, CustomerEmail = "почта@gmail.com", TotalAmount = 50 };
            _mockDatabase.Setup(db => db.IsConnected).Returns(true);
            _mockDatabase.Setup(db => db.Save(order)).Throws(new Exception("Database error"));
            var result = _orderProcessor.ProcessOrder(order);
            Assert.False(result);
            Assert.False(order.IsProcessed);
        }
        [Fact]
        public void ProcessOrder_WhenEmailServiceFails_ReturnsFalseAndOrderNotProcessed()
        {
            var order = new Order { Id = 1, CustomerEmail = "тестова€@gmail.com", TotalAmount = 150 };
            _mockDatabase.Setup(db => db.IsConnected).Returns(true);
            _mockEmailService.Setup(es => es.SendOrderConfirmation(It.IsAny<string>(), It.IsAny<int>()))
                .Throws(new Exception("Email service error"));
            var result = _orderProcessor.ProcessOrder(order);
            Assert.False(result);
            Assert.False(order.IsProcessed);
            _mockDatabase.Verify(db => db.Save(order), Times.Once);
        }
        [Fact]
        public void ProcessOrder_WhenDatabaseConnected_DoesNotCallConnect()
        {
            var order = new Order { Id = 1, CustomerEmail = "тест@gmail.com", TotalAmount = 75 };
            _mockDatabase.Setup(db => db.IsConnected).Returns(true);
            var result = _orderProcessor.ProcessOrder(order);
            _mockDatabase.Verify(db => db.Connect(), Times.Never);
            _mockDatabase.Verify(db => db.Save(order), Times.Once);
        }
    }
}
