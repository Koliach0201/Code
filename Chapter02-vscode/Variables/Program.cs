using System.Xml;

object height = 1.88; // хранение double в объекте
object name = "Amir"; // хранение string в объекте
Console.WriteLine($"{name} is {height} metres tall.");

//int lenght1 = name.Length; // Выдаст ошибку компиляции!
int length2 = ((string)name).Length; //сообщаем компилятору, что это строка
Console.WriteLine($"{name} has {length2} characters.");

// хранение строки в объекте dynamic, строка имеет свойство Lenght
dynamic something = "Ahmed";

// int не имеет свойства Length
// something = 12;

// массив любого типа имеет свойство Lenght
// something = new[] { 3, 5, 7 };

// компилируется, но может вызвать исключения во время выполнения, если вы позже сохраните тип данных, у которого нет свойства Lenght
Console.WriteLine($"Lenght is {something.Lenght}");
// int length = something.Length;

var population = 66_000_000; // 66 миллионов человек в Великобритании
var weight = 1.88;        // в килограммах
var price = 4.99M;       // в фунтах стерлингов
var fruit = "Apples";     // строки в двойных кавычках
var letter = 'Z';           // символы в одиночных кавычках
var happy = true;           // логическое значение - true или false

// удачное применение var, поскольку он избегает повторного типа, как показано во втором более подробном операторе
var xml1 = new XmlDocument();
XmlDocument xml2 = new XmlDocument();

// неудачное применение var, поскольку мы не можем определить тип, поэтому должны использовать конкретное объявление типа, как показано во втором операторе
var file1 = File.CreateText("something.txt");
StreamWriter file2 = File.CreateText("something2.txt");

XmlDocument xml3 = new(); // целевой тип выражения new (версия C# 9)

Person kim = new();
kim.BirthDate = new(1967, 12, 26); // вместо new DateTime(1967, 12, 26)

Console.WriteLine($"default(int) = {default(int)}");
Console.WriteLine($"default(bool) = {default(bool)}");
Console.WriteLine($"default(DateTime) = {default(DateTime)}");
Console.WriteLine($"default(string) = {default(string)}");

int number = 13;
Console.WriteLine($"number has been set to: {number}");
number = default;
Console.WriteLine($"number has been reset to its default: {number}");

// массивы
string[] names; // может ссылаться на любой по размеру массив строк

// выделение памяти для четырех строк в массиве
names = new string[4];

// хранение элементов с индексами позиций
names[0] = "Kate";
names[1] = "Jack";
names[2] = "Rebecca";
names[3] = "Tom";

// перебор имен
for (int i = 0; i < names.Length; i++)
{
    // вывести элемент в позиции индекса i
    Console.WriteLine(names[i]);
}

// альтернативный синтаксис для инициализации массива имен
string[] names2 = new[] { "Kate", "Jack", "Rebecca", "Tom" };


class Person 
{
    public DateTime BirthDate;
}