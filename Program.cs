using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAMEN_DIAGNOSTICO___FUND.ALGORIT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opción_p, opción_t, metodo_p;
            double precio = 0, descuento = 0, recargo = 0, total= 0;

            // ELECCIÓN DEL PRODUCTO
            Console.WriteLine("========= TIENDA DE JUGOS =========");
            Console.WriteLine("[1]. Jugo de Naranja");
            Console.WriteLine("[2]. Jugo de Fresas");
            Console.WriteLine("[3]. Jugo de Lúcuma");
            Console.WriteLine("[4]. Jugo de Papaya");
            Console.WriteLine("[5]. Jugo Surtido");
            Console.WriteLine("[6]. Jugo de Piña");
            Console.Write("Seleccione el producto [1-6]: ");
            opción_p = int.Parse(Console.ReadLine());

            Console.Clear(); // LIMPIAR PANTALLA

            // ELECCIÓN DEL TAMAÑO
            Console.WriteLine("========= TAMAÑOS DISPONIBLES =========");
            Console.WriteLine("[1]. Large");
            Console.WriteLine("[2]. Medium");
            Console.WriteLine("[3]. Small");
            Console.Write("Seleccione el tamaño [1-3]: ");
            opción_t = int.Parse(Console.ReadLine());

            // ASIGNACIÓN DE PRECIO SEGÚN EL PRODUCTO Y TAMAÑO ESCOGIDOS
            switch (opción_p) 
            {
                case 1: // JUGO DE NARANJA
                    if (opción_t == 1) precio = 15.20;
                    else if (opción_t == 2) precio = 12.00;
                    else precio = 10.50; break;
                case 2: //JUGO DE FRESAS
                    if (opción_t == 1) precio = 17.00;
                    else if (opción_t == 2) precio = 13.70;
                    else precio = 11.50; break;
                case 3: // JUGO LÚCUMA
                    if (opción_t == 1) precio = 14.20;
                    else if (opción_t == 2) precio = 11.50;
                    else precio = 9.70;  break;
                case 4: // JUGO DE PAPAYA
                    if (opción_t == 1) precio = 10.00;
                    else if (opción_t == 2) precio = 8.50;
                    else precio = 6.50;  break;
                case 5: // JUGO SURTIDO
                    if (opción_t == 1) precio = 20.00;
                    else if (opción_t == 2) precio = 17.00;
                    else precio = 15.00; break;
                case 6: // JUGO DE PIÑA
                    if (opción_t == 1) precio = 11.50;
                    else if (opción_t == 2) precio = 9.40;
                    else precio = 7.20;  break;
                default:
                    Console.WriteLine("Opción del producto no valido");
                    return;
            }
            Console.Clear();
            Console.WriteLine("Elección del producto y tamaño seleccionados");
            Console.WriteLine("Precio base S/ " + precio.ToString("(0.00)"));

            // SELECCIÓN DEL METODO DE PAGO
            Console.WriteLine("Método de pago:");
            Console.WriteLine("[1]. Efectivo (10% de descuento)");
            Console.WriteLine("[2]. Electrónico (5% de recargo)");
            Console.Write("Seleccione el método de pago [1-2]: ");
            metodo_p = int.Parse(Console.ReadLine());
            if (metodo_p == 1)
            {
                descuento = precio * 0.10;
                total = precio - descuento;
            }
            else if (metodo_p == 2)
            {
                recargo = precio * 0.05;
                total = precio + recargo;
            }
            else
            {
                Console.WriteLine("Método de pago no valido");
                return;
            }
            Console.Clear();

            // BOLETA DE FACTURACIÓN
            Console.WriteLine("========= BOLETA =========");
            Console.WriteLine("Precio del jugo: S/ " + precio.ToString("0.00"));
            if (metodo_p == 1) // MEDIO DE PAGO CON EFECTIVO
            {
                Console.WriteLine("Descuento aplicado es S/ " + descuento.ToString("0.00"));
            }
            else if (metodo_p == 2) // MEDIO DE PAGO ELECTRÓNICO
            {
                Console.WriteLine("Recargo aplicado es S/ " + recargo.ToString("0.00"));
            }
            Console.WriteLine("TOTAL A PAGAR: S/ " + total.ToString("0.00"));
            Console.WriteLine("==========================");
            Console.ReadKey();
        }
    }
}