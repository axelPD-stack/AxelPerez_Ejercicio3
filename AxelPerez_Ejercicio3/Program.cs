Console.WriteLine("Cliente");
Console.WriteLine("1.Estudiante");
Console.WriteLine("2.Docente");
Console.WriteLine("3.Administrativo");
Console.WriteLine("4.Externo");

int Cliente=int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese monto");
double monto=double.Parse(Console.ReadLine());

Console.WriteLine("Metodo de Pago");
Console.WriteLine("1.Efectivo");
Console.WriteLine("2.Tarjeta");
Console.WriteLine("3.Transferencia");

int metodo=int.Parse(Console.ReadLine());


Console.WriteLine("¿Tiene cupón? (S/N)");
string cupon = Console.ReadLine();

string codigo = "";
double descuento = 0;

if (cupon == "S")
{
    Console.WriteLine("Ingrese código:");
    codigo = Console.ReadLine();
}


