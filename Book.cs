internal class Book : IBorrowable
{
	private string title;
	private string author;
	private string isbn;
	public Book(string title, string author, string isbn)
	{
		this.title = title;
		this.author = author;
		this.isbn = isbn;
	}
	public String Name()
	{
		return new String(this.author + " - " + this.title);
	}
	public int BorrowableFor()
	{
		return 14;
	}
}