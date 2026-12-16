internal class Newspaper : IBorrowable
{
	private string title;
	private DateOnly releaseYear;
	private int releaseWeek;
	public Newspaper(string title, DateOnly releaseYear, int releaseWeek)
	{
		this.title = title;
		this.releaseYear = releaseYear;
		this.releaseWeek = releaseWeek;
	}
	public String Name()
	{
		return new String(this.title + " " + this.releaseYear.Year + "/" + this.releaseWeek);
	}
	public int BorrowableFor()
	{
		return 0;
	}
}