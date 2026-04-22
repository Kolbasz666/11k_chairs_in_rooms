using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11k_chairs_in_rooms;

public class Room
{
    public int Capacity { get; set; }
    public string Name { get; set; }
    public List<Chair> Chairs { get; set; }
    public Room()
    {
        Chairs = new List<Chair>();
    }
    public override string ToString()
    {
        return $"Szoba neve: {Name} | kapacitás: {Capacity} | székek: \n{String.Join('\n',Chairs)}";
    }
}
