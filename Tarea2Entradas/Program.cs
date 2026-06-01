using System;

class Program
{
    static void Main()
    {
        int factura, localidad, cantidadEntradas;

        string cedula, nombre;

        double precioEntrada = 0;
        double subtotal, cargosServicio, totalPagar;

        string nombreLocalidad = "";

        // Contadores
        int cantSol = 0;
        int cantSombra = 0;
        int cantPreferencial = 0;

        // Acumuladores
        double acumSol = 0;
        double acumSombra = 0;
        double acumPreferencial = 0;

        string continuar;

        do
        {
            Console.WriteLine("VENTA DE ENTRADAS");
            Console.WriteLine("COSTA RICA VS MEXICO");
            Console.WriteLine("ESTADIO NACIONAL - 05 DE NOVIEMBRE 2018");
            

            Console.Write("Numero de Factura: ");
            factura = int.Parse(Console.ReadLine());

            Console.Write("Cedula: ");
            cedula = Console.ReadLine();

            Console.Write("Nombre del Comprador: ");
            nombre = Console.ReadLine();

            Console.WriteLine("\nLocalidades");
            Console.WriteLine("1- Sol Norte/Sur (CRC 10,500)");
            Console.WriteLine("2- Sombra Este/Oeste (CRC 20,500)");
            Console.WriteLine("3- Preferencial (CRC 25,500)");
            Console.Write("Seleccione una localidad: ");
            localidad = int.Parse(Console.ReadLine());

            while (localidad < 1 || localidad > 3)
            {
                Console.Write("Localidad invalida. Digite nuevamente: ");
                localidad = int.Parse(Console.ReadLine());
            }

            Console.Write("Cantidad de entradas (1 a 4): ");
            cantidadEntradas = int.Parse(Console.ReadLine());

            while (cantidadEntradas < 1 || cantidadEntradas > 4)
            {
                Console.Write("Cantidad invalida. Digite de 1 a 4: ");
                cantidadEntradas = int.Parse(Console.ReadLine());
            }

            if (localidad == 1)
            {
                precioEntrada = 10500;
                nombreLocalidad = "Sol Norte/Sur";

                cantSol += cantidadEntradas;
                acumSol += cantidadEntradas * precioEntrada;
            }
            else if (localidad == 2)
            {
                precioEntrada = 20500;
                nombreLocalidad = "Sombra Este/Oeste";

                cantSombra += cantidadEntradas;
                acumSombra += cantidadEntradas * precioEntrada;
            }
            else
            {
                precioEntrada = 25500;
                nombreLocalidad = "Preferencial";

                cantPreferencial += cantidadEntradas;
                acumPreferencial += cantidadEntradas * precioEntrada;
            }

            subtotal = cantidadEntradas * precioEntrada;

            cargosServicio = cantidadEntradas * 1000;

            totalPagar = subtotal + cargosServicio;

            Console.WriteLine("\n FACTURA ");
            Console.WriteLine("Numero de Factura: " + factura);
            Console.WriteLine("Cedula: " + cedula);
            Console.WriteLine("Nombre Comprador: " + nombre);
            Console.WriteLine("Localidad: " + nombreLocalidad);
            Console.WriteLine("Cantidad de Entradas: " + cantidadEntradas);
            Console.WriteLine("Subtotal:  CRC " + subtotal);
            Console.WriteLine("Cargos por Servicio:  CRC " + cargosServicio);
            Console.WriteLine("Total a Pagar:  CRC " + totalPagar);

            Console.Write("\nDesea registrar otra venta? (S/N): ");
            continuar = Console.ReadLine().ToUpper();

            Console.WriteLine();

        } while (continuar == "S");

        Console.WriteLine("ESTADISTICAS");

        Console.WriteLine("Cantidad Entradas Localidad Sol Norte/Sur: " + cantSol);
        Console.WriteLine("Acumulado Dinero Localidad Sol Norte/Sur: CRC " + acumSol);

        Console.WriteLine();

        Console.WriteLine("Cantidad Entradas Localidad Sombra Este/Oeste: " + cantSombra);
        Console.WriteLine("Acumulado Dinero Localidad Sombra Este/Oeste: CRC " + acumSombra);

        Console.WriteLine();

        Console.WriteLine("Cantidad Entradas Localidad Preferencial: " + cantPreferencial);
        Console.WriteLine("Acumulado Dinero Localidad Preferencial: CRC " + acumPreferencial);
    }
}