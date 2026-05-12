using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aulaflexa11._05.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public static implicit operator List<object>(Cliente v)
        {
            throw new NotImplementedException();
        }
    }
}