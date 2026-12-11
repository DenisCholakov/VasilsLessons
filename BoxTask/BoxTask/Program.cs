using BoxTask.models;

double length = double.Parse(Console.ReadLine() ?? "0");
double width = double.Parse(Console.ReadLine() ?? "0");
double height = double.Parse(Console.ReadLine() ?? "0");

if (length <= 0)
{
    Console.WriteLine("Length cannot be zero or negative");
    return;
}

if (width <= 0)
{
    Console.WriteLine("Width cannot be zero or negative");
    return;
}

if (height <= 0)
{
    Console.WriteLine("Height cannot be zero or negative");
    return;
}

Box box = new Box(length, width, height);

Console.WriteLine($"Surface Area - {box.SurfaceArea():f2}");
Console.WriteLine($"Lateral Surface Area - {box.LateralSurfaceArea():f2}");
Console.WriteLine($"Volume - {box.Volume():f2}");