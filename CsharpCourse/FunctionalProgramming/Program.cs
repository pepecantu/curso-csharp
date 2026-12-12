using System.Threading.Channels;

Operation mySum = Functions.Sum;

Console.WriteLine(mySum(2, 3));
mySum = Functions.Mul;
Console.WriteLine(  mySum(2,3));

Console.WriteLine("\n-------------------------\n");

Show cw = Console.WriteLine;cw += Functions.ConsoleShow;
cw("Hola Mundo");

Console.WriteLine("\n-------------------------\n");

Functions.Some("Juan", "Guevara", cw);

#region Action
Console.WriteLine("\n-------------------------\n");

string hi = "Hola";
Action<string> ShowMessage = Console.WriteLine;
Action<String, string> showMessage2 = (a, b) => 
{
    Console.WriteLine($" {hi} {a} {b}");    
};

Action<string, string, string> showMessage3 = (a, b, c) => Console.WriteLine( $" {hi} {a} {b} {c}" );

showMessage2("José A.", "Cantú M");
showMessage3("José A.", "Cantú M.", "Deeloper");

Console.WriteLine("\n-------------------------\n");

Functions.SomeAction("José A.", "Cantú M.", (a) =>
    {
    Console.WriteLine("soy una expresión lamdba " + a);
    });
Console.WriteLine("\n-------------------------\n");


Functions.SomeAction("José A", "Cantú M", ShowMessage);

#endregion

#region Func

Func<int> numberRandom = () => new Random().Next(0, 100);
Func<int,int> numberRandomLimit = (limit) => new Random().Next(0, limit);

Console.WriteLine(numberRandom());
Console.WriteLine(numberRandomLimit(10000));

#endregion

#region Predicate

Console.WriteLine("\n-------------------------\n");

Predicate<string> hasSpaceOrA = (word) => word.Contains(" ") || word.ToUpper().Contains("A");
Console.WriteLine(hasSpaceOrA("beer"));
Console.WriteLine(hasSpaceOrA("Pa ti to"));

Console.WriteLine("\n-------------------------\n");

var words = new List<string>()
{
    "beer",
    "patito",
    "sandia",
    "hola mundo",
    "c#"
};
var wordsNew = words.FindAll(hasSpaceOrA);
foreach (var w in wordsNew) Console.WriteLine(w);

Console.WriteLine("\n-------------------------\n");

var wordsNew2 = words.FindAll(w => !hasSpaceOrA(w) );
foreach (var w in wordsNew2) Console.WriteLine(w);

#endregion


#region Delegados
delegate int Operation(int a, int b);
public delegate void Show(string message);
public delegate void Show2(string message, string message2);
#endregion

public class Functions
{
    public static int Sum(int x, int y) => x + y;
    public static int Mul(int num1, int num2) => num1 * num2;

    public static void ConsoleShow(string m) => Console.WriteLine(m.ToUpper());

    public static void Some(string name, string lastName, Show fn)
    {
        Console.WriteLine("Hago algo al inicio");
        fn($"Hola {name} {lastName}");
        Console.WriteLine("Hago algo al final");
    }
    
    public static void SomeAction(string name, string lastName, Action<string> fn)
    {
        Console.WriteLine("Hago algo al inicio");
        fn($"Hola {name} {lastName}");
        Console.WriteLine("Hago algo al final");
    }
}
