using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Labb3_Databaser
{
    public class Dice
    {
        private readonly int _numberOfDice;
        private readonly int _sidePerDice;
        private readonly int _modifier;
        public Dice(int numberOfDice, int sidePerDice, int modifier)
        {
            _numberOfDice = numberOfDice;
            _sidePerDice = sidePerDice;
            _modifier = modifier;
        }
        public int Throw()
        {
            int total = 0;
            for (int i = 0; i < _numberOfDice; i++)
            {
                total += RNG.Instance.Next(1, _sidePerDice + 1);
            }
            total += _modifier;
            return total;
        }
        public override string ToString()
        {
            return $"{_numberOfDice}d{_sidePerDice}+{_modifier}";
        }
    }
}