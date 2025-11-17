using TDD_med_Code_Coverage___Github_Action;

namespace Test
{
    [TestFixture]
    public class BankAccountWithdrawTests
    {
        private BankAccount _account;

        [SetUp]
        public void Setup()
        {
            _account = new BankAccount(100);
        }

        [Test]
        public void Withdraw_PositiveAmountWithinBalance_ShouldReduceBalance()
        {
            _account.Withdraw(40);
            Assert.That(_account.Balance, Is.EqualTo(60));
        }

        [Test]
        public void Withdraw_ZeroAmount_ShouldNotChangeBalance()
        {
            Assert.Throws<ArgumentException>(() => _account.Withdraw(0));            
            Assert.That(_account.Balance, Is.EqualTo(100));
        }

        [Test]
        public void Withdraw_NegativeAmount_ShouldNotChangeBalance()
        {
            Assert.Throws<ArgumentException>(() => _account.Withdraw(-10));
            Assert.That(_account.Balance, Is.EqualTo(100));
        }

        [Test]
        public void Withdraw_ExceedingBalance_ShouldThrowAndNotChangeBalance()
        {
            Assert.Throws<InvalidOperationException>(() => _account.Withdraw(200));
            Assert.That(_account.Balance, Is.EqualTo(100));
        }

        [Test]
        public void Withdraw_InvalidInput_ShouldThrow()
        {
            Assert.Throws<FormatException>(() => _account.Withdraw(int.Parse("invalid-value")));
        }

        [Test]
        public void Withdraw_ExactBalance_ShouldSetBalanceToZero()
        {
            _account = new BankAccount(100);

            _account.Withdraw(100);

            Assert.That(_account.Balance, Is.EqualTo(0));
        }

    }
}
