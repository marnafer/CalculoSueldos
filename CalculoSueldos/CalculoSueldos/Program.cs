using System.Collections.Generic;
using System.Xml;

class Program
{
    static void Main(string[] args)
    {
        List<string> nombres = new List<string>();
        List<double> sueldos = new List<double>();

        bool mostrarMenu = true;

        while (mostrarMenu)
        {
            Console.Clear();
            Console.WriteLine("\n\n\n\n\n\t\t\t\t\t────────── Menú Principal ──────────");
            Console.WriteLine("\n\t\t\t\t\t1. Cargar datos de empleados");
            Console.WriteLine("\n\t\t\t\t\t2. Calcular promedio de sueldos");
            Console.WriteLine("\n\t\t\t\t\t3. Calcular mayor sueldo");
            Console.WriteLine("\n\t\t\t\t\t4. Buscar empleados");
            Console.WriteLine("\n\t\t\t\t\t5. Salir");
            Console.Write("\n\t\t\t\t\tSelecciona una opción: ");

            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    CargarDatos(nombres, sueldos);
                    Console.WriteLine("Datos cargados correctamente, presione cualquier tecla para volver al menu: ");
                    Console.ReadKey();
                    break;
                case "2":
                    double promedio = CalcularPromedio(sueldos);
                    Console.WriteLine("Sueldo promedio = $" + promedio);
                    Console.WriteLine("Presione cualquier tecla para volver al menu: ");
                    Console.ReadKey();
                    break;
                case "3":
                    int indiceMaximo = ObtenerIndiceMayorSueldo(sueldos);
                    Console.WriteLine("Mayor sueldo: " + nombres[indiceMaximo] + " ($" + sueldos[indiceMaximo] + ")");
                    Console.WriteLine("Presione cualquier tecla para volver al menu: ");
                    Console.ReadKey();
                    break;
                case "4":
                    Console.WriteLine("Nombre a buscar: ");
                    string nombreBuscado = Console.ReadLine() ?? "";
                    int indice = BuscarEmpleados(nombres, nombreBuscado);
                    if (indice != -1)
                    {
                        Console.WriteLine("Encontrado: "
                            + nombres[indice] +
                            " - Sueldo: $"
                            + sueldos[indice]);
                    }
                    else
                    {
                        Console.WriteLine("No se ha encontrado.");
                    }
                    Console.WriteLine("Presione cualquier tecla para volver al menu: ");
                    Console.ReadKey();
                    break;
                case "5":
                    mostrarMenu = false;
                    break;

                default:
                    Console.WriteLine("Ingrese una opcion valida (1 - 5)");
                    break;

            }

        }


        static void CargarDatos(List<string> nombres, List<double> sueldos)
        {
            Console.Clear();
            Console.Write("¿Cuántos empleados desea cargar? ");
            int cantidad;
            while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
            {
                Console.Write("Entrada inválida, ingrese un número mayor a cero: ");
            }

            for (int i = 0; i < cantidad; i++)
            {
                Console.Clear();
                Console.WriteLine($"Nombre del empleado {i + 1}:");
                string nombre = (Console.ReadLine() ?? "");
                int invalido;
                while (string.IsNullOrWhiteSpace(nombre) || int.TryParse(nombre, out invalido))
                {
                    Console.Write($"La entrada '{nombre}' es inválida, ingrese un nombre válido: ");
                    nombre = (Console.ReadLine() ?? "");
                }
                nombres.Add(nombre); // Agregar a la lista

                Console.WriteLine($"Sueldo del empleado {i + 1}:");
                double sueldo;
                while (!double.TryParse(Console.ReadLine(), out sueldo) || sueldo <= 0)
                {
                    Console.Write("Entrada inválida, ingrese un número mayor a cero: ");
                }
                sueldos.Add(sueldo); // Agregar a la lista
            }
        }


        static double CalcularPromedio(List<double>sueldos)
        {
            Console.Clear();
            double suma = 0;
            for (int i = 0; i < sueldos.Count; i++)
            {
                suma += sueldos[i];
            }
            return suma / sueldos.Count;
        }

        static int BuscarEmpleados(List<string> nombres, string nombreBuscado)
        {
            Console.Clear();
            for (int i = 0; i < nombres.Count; i++)
            {
                if (nombres[i].ToLower() == nombreBuscado.ToLower())
                {
                    return i;
                }
            }
            return -1; //no encontrado
        }

        static int ObtenerIndiceMayorSueldo(List<double> sueldos)
        {
            Console.Clear();
            int IndiceMaximo = 0;
            for (int i = 1; i < sueldos.Count; i++)
            {
                if (sueldos[i] > sueldos[IndiceMaximo])
                {
                    IndiceMaximo = i;
                }
            }
            return IndiceMaximo;
        }
    }
}