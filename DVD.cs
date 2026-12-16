internal class DVD : IBorrowable, IComparable
{
	private string title;
	private TimeOnly length;
	public DVD(string title, TimeOnly length)
	{
		this.title = title;
		this.length = length;
	}
	public TimeOnly GetLength()
	{
		return this.length;
	}

	public String Name()
	{
		return new String(this.title + " (" + this.length + " perc)");
	}
	public int BorrowableFor()
	{
		return 7;
	}
	public int CompareTo(object? obj)
	{
		DVD? dvd = obj as DVD;
		return this.length.CompareTo(dvd?.GetLength());
	}
}