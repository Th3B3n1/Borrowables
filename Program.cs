string[] titles = { "Star Wars - The Great Firewall", "Wars Star 3", "Fantastic", "Not so great"};
Random r = new Random();
List<IBorrowable> katalogus = new List<IBorrowable>();
katalogus.Add(new Book(titles[r.Next(0, titles.Length - 1)], "thingie", "11111"));
katalogus.Add(new DVD(titles[r.Next(0, titles.Length - 1)], new TimeOnly(r.Next(0, 12), r.Next(0, 60))));
katalogus.Add(new Newspaper(titles[r.Next(0, titles.Length - 1)], new DateOnly(r.Next(1900, 2023), 1, 1), r.Next(0, 60)));
Console.WriteLine("--- Catalogue ---");
for (int i = 0; i < katalogus.Count; i++)
{
	Console.WriteLine(katalogus[i].Name());
	Console.WriteLine(katalogus[i].BorrowableFor());
}
List<DVD> dvds = new List<DVD>();
for (int i = 0; i < 5; i++)
{
    dvds.Add(new DVD(titles[r.Next(0, titles.Length - 1)], new TimeOnly(r.Next(0, 12), r.Next(0, 60))));
}
Console.WriteLine("--- DVD ---");
for (int i = 0; i < dvds.Count; i++)
{
	Console.WriteLine(dvds[i].Name());
}
dvds.Sort();
Console.WriteLine("--- DVD (Sorted) ---");
for (int i = 0; i < dvds.Count; i++)
{
	Console.WriteLine(dvds[i].Name());
}