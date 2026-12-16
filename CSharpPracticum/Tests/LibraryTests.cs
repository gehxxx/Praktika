using CSharpPracticum.LibraryDemo;
using Xunit;
namespace CSharpPracticum.Tests;
public sealed class LibraryTests {
 [Fact] public void BorrowMarksBookUnavailable(){var l=new Library();var r=new Reader("A");var b=new Book("T","W");l.Borrow(r,b);Assert.False(b.IsAvailable);Assert.Contains(b,r.BorrowedBooks);}
 [Fact] public void ReturnMarksBookAvailable(){var l=new Library();var r=new Reader("A");var b=new Book("T","W");l.Borrow(r,b);l.Return(r,b);Assert.True(b.IsAvailable);Assert.Empty(r.BorrowedBooks);}
 [Fact] public void CannotBorrowUnavailableBook(){var l=new Library();var r1=new Reader("A");var r2=new Reader("B");var b=new Book("T","W");l.Borrow(r1,b);Assert.Throws<InvalidOperationException>(()=>l.Borrow(r2,b));}
 [Fact] public void ReaderCannotBorrowMoreThanThreeBooks(){var l=new Library();var r=new Reader("A");for(int i=0;i<3;i++)l.Borrow(r,new Book($"T{i}","W"));Assert.Throws<InvalidOperationException>(()=>l.Borrow(r,new Book("T4","W")));}
 [Fact] public void CannotReturnBookNotBorrowedByReader(){var l=new Library();Assert.Throws<InvalidOperationException>(()=>l.Return(new Reader("A"),new Book("T","W")));}
}
