// See https://aka.ms/new-console-template for more information
using DBFirst;
using Geometry;

Console.WriteLine("Hello, World!");

using (var gc = new GeometryContext())
{
    var r = new Rectangle() { Height = 3, Width = 2 };
    gc.Rectangles.Add(r);
    gc.SaveChanges();
    Console.WriteLine(gc.Rectangles.Count().ToString());
}

using (var sc = new StudentiContext())
{
    var s = sc.Students.First() as Student;
    Console.WriteLine(s.FullName);
}