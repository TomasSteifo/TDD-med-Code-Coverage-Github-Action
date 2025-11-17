using TDD_med_Code_Coverage___Github_Action;

namespace Test
{
    [TestFixture]
    public class BankAccountDepositTests
    {
        [Test]
        public void Constructor_ValidInitialBalance_ShouldSetProperties()
        {
            var account = new BankAccount(100);

            Assert.That(account.Balance, Is.EqualTo(100));
        }

        [Test]
        public void Constructor_NoInitialBalance_ShouldDefaultToZero()
        {
            var account = new BankAccount();

            Assert.That(account.Balance, Is.EqualTo(0));
        }


        [Test]
        public void Constructor_NegativeInitialBalance_ShouldThrow()
        {
            Assert.Throws<ArgumentException>(() => new BankAccount(-50));
        }

        [Test]
        public void Deposit_PositiveAmount_ShouldIncreaseBalance()
        {
            var account = new BankAccount(100);

            account.Deposit(50);

            Assert.That(account.Balance, Is.EqualTo(150));
        }

        [Test]
        public void Deposit_ZeroAmount_ShouldThrow()
        {
            var account = new BankAccount(100);

            Assert.Throws<ArgumentException>(() => account.Deposit(0));
            Assert.That(account.Balance, Is.EqualTo(100));
        }

        [Test]
        public void Deposit_NegativeAmount_ShouldThrow()
        {
            var account = new BankAccount(100);

            Assert.Throws<ArgumentException>(() => account.Deposit(-25));
            Assert.That(account.Balance, Is.EqualTo(100));
        }

        [Test]
        public void Deposit_InvalidInput_ShouldThrow()
        {
            var account = new BankAccount(100);

            Assert.Throws<FormatException>(() => account.Deposit(int.Parse("invalid")));
            Assert.That(account.Balance, Is.EqualTo(100));
        }

        [Test]
        public void Deposit_DecimalAmount_ShouldIncreaseBalance()
        {
            var account = new BankAccount(100m);

            account.Deposit(12.50m);

            Assert.That(account.Balance, Is.EqualTo(112.50m));
        }

        [Test]
        public void Balance_AfterMultipleOperations_ShouldBeCorrect()
        {
            var account = new BankAccount(100);

            account.Deposit(50);  // 150
            account.Withdraw(30); // 120
            account.Deposit(10);  // 130

            Assert.That(account.Balance, Is.EqualTo(130));
        }
    }
}