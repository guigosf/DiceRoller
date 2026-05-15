using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1.Models
{
    public class Dado
    {
        public Dado()
        {
            NumeroDeLados = 6;
        }
        public Dado(int numero)
        {
            NumeroDeLados = numero;
        }
        private int NumeroSorteado { get; set; }
        private int NumeroDeLados { get; set; }

        public int SorteiaNumero()
        {
            //Sortear um número aleatório entre 1 e 6
            Random aleatorio = new Random();
            NumeroSorteado = aleatorio.Next(1, NumeroDeLados + 1);
            return NumeroSorteado;
        }
    }
}
