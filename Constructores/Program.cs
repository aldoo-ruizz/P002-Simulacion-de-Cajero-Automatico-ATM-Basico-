using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructores
{
    class Program
    {
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            bool entrar = loggin();
            if (entrar)
            {
                while (true)
                {
                    switch (Menu())
                    {
                        case EnumMenu.Consultar:
                            Console.WriteLine($"Tu saldo actual es: {acciones.Saldo()}");
                            break;

                        case EnumMenu.Depositar:
                            Console.Write("Ingresa la cantidad a depositar: ");
                            double dep = Convert.ToDouble(Console.ReadLine());
                            acciones.Depositar(dep);
                            break;

                        case EnumMenu.Retirar:
                            Console.WriteLine($"Saldo: {acciones.Saldo()}");
                            Console.Write("Ingresa la cantidad a retirar: ");
                            double ret = Convert.ToDouble(Console.ReadLine());
                            acciones.Retirar(ret);
                            Console.WriteLine($"Tu saldo actual es ${acciones.Saldo()}");
                            break;

                        case EnumMenu.Salir:
                            Console.WriteLine("Vuelva pronto");
                            return;
                    }
                }
            }
        }

        public enum EnumMenu
        {
            Consultar=1,Depositar,Retirar,Salir
        }

        public static EnumMenu Menu()
        {
            Console.WriteLine("1)Consultar");
            Console.WriteLine("2)Depositar");
            Console.WriteLine("3)Retirar");
            Console.WriteLine("4)Salir");

            EnumMenu opc=(EnumMenu)Convert.ToInt32(Console.ReadLine());
            return opc;
        }

        static bool loggin()
        {
            Console.WriteLine("Dame PIN");
            string pin = Console.ReadLine();
            if (pin=="123")
                return true;

            else return false;
        }
    }
    
}
