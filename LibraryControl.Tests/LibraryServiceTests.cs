using LibraryControl.Core;
using Moq;
using NUnit.Framework;
using static System.Reflection.Metadata.BlobBuilder;

namespace LibraryControl.Tests;

[TestFixture]
public class LibraryServiceTests
{
    // Примерен тест. НЕ го изтривайте.
    [Test]
    public void CanBorrow_ZeroBooks_ReturnsTrue()
    {
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);

        bool result = library.CanBorrow(0);
      

        Assert.That(result, Is.True);
    }

    // Добавете тестовете от заданията:
    // 1. [TestCase] при 4, 5 и 6 заети книги.
    // 2. Assert.Throws при -1 заети книги.
    // 3. Setup / Returns: дневна ставка 0.50m за "STUDENT".
    // 4. Verify / Times.Once за валидно закъснение.
    // 5. Verify / Times.Never и It.IsAny<string>() при 0 дни.
    [TestCase(4, true)]
    [TestCase(5, false)]
    [TestCase(6, false)]
    public void CanBorrow(int currentLoans, bool expected)
    {
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);

        bool result = library.CanBorrow(currentLoans);


        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void CanBorrow_Negative()
    {

        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => library.CanBorrow(-1));
    }
    [Test]
    public void CalculatelFine_Student()
    {
        var rateMock = new Mock<IDailyRateService>();

        rateMock.Setup(x => x.GetDailyRate("STUDENT"))
            .Returns(0.50m);

        var library = new LibraryService(rateMock.Object);

    
        decimal result = library.CalculateFine(4, "STUDENT");

    
        Assert.That(result, Is.EqualTo(2.00m));


    }

    [Test]
    public void CalculateFine_Once()
    {
  
        var rateMock = new Mock<IDailyRateService>();

        rateMock.Setup(x => x.GetDailyRate("STUDENT"))
            .Returns(0.50m);

        var library = new LibraryService(rateMock.Object);


        library.CalculateFine(4, "STUDENT");

        rateMock.Verify(
            x => x.GetDailyRate("STUDENT"),
            Times.Once());
    }
    [Test]
   
    public void Calculate_NoLate()
    {
   
        var rateMock = new Mock<IDailyRateService>();

        var library = new LibraryService(rateMock.Object);

  
        library.CalculateFine(0, "STUDENT");

        rateMock.Verify(
            x => x.GetDailyRate(It.IsAny<string>()),
            Times.Never());
    }

    
}
