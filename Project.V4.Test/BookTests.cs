using Tyuiu.YuschenkovDP.Sprint7.Project.V4.Lib;

namespace Tyuiu.YuschenkovDP.Sprint7.Project.V4.Test;

[TestClass]
public class BookTests
{
    [TestMethod]
    public void CheckFile()
    {
        List<string[]> books = BookCsv.Load("Books.csv");
        Assert.AreEqual("Мастер и Маргарита", books[0][1]);
        Assert.AreEqual(680.5, BookService.Price(books[0]));
        Assert.AreEqual("03.12.2026", books[0][4]);
    }

    [TestMethod]
    public void CheckSearchAndSort()
    {
        List<string[]> books = BookCsv.Load("Books.csv");
        List<string[]> result = BookService.Find(books, "ПУШК", 0);
        BookService.Sort(result, 2);
        Assert.AreEqual("Евгений Онегин", result[0][1]);
        Assert.AreEqual("Капитанская дочка", result[1][1]);
    }

    [TestMethod]
    public void CheckLoans()
    {
        List<string[]> books = BookCsv.Load("Books.csv");
        List<string[]> issued = BookService.Find(books, "маргарита", 2);
        List<string[]> available = BookService.Find(books, "отцы", 1);
        Assert.AreEqual("Иван Петров", issued[0][3]);
        Assert.AreEqual("Отцы и дети", available[0][1]);
        Assert.AreEqual(0, BookService.Find(books, "отцы", 2).Count);
    }

    [TestMethod]
    public void CheckStatistics()
    {
        List<string[]> books = BookCsv.Load("Books.csv");
        double[] result = BookService.Statistics(BookService.Find(books, "Пушкин", 0));
        Assert.AreEqual(875, result[0]);
        Assert.AreEqual(437.5, result[1]);
        Assert.AreEqual(350, result[2]);
        Assert.AreEqual(525, result[3]);
    }
}
