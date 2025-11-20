// See https://aka.ms/new-console-template for more information
bool isItTrue = false;

Run();
void Run()
{ 
    Console.WriteLine("Gi meg ditt første tall: ");
    var input1 = int.Parse(Console.ReadLine());
    Console.WriteLine("Gi meg ditt andre tall: ");
    var input2 = int.Parse(Console.ReadLine());
    var sum = input1 + input2;
    if (input1 == 30 || input2 == 30 || sum == 30)
    {     isItTrue = true;
        Console.WriteLine($"Du traff {sum} en av tallene var 30 eller summen ble 30 og gir oss {isItTrue}");

    }
    else
    {
        isItTrue = false;
        Console.WriteLine($"Prøv igjen din sum ble {sum} ingen av av tallene eller summen ble 30 og er da {isItTrue}" );
    }
}
