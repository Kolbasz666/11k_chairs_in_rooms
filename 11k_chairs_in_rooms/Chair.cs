using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11k_chairs_in_rooms;

public class Chair
{
    public int Height { get; set; }
    public string Color { get; set; }
    public string State { get; set; }
    public Chair(string[] data)
    {
        Height = int.Parse(data[0].Trim('c', 'm'));
        Color = data[1];
        State = data[2];
    }
    public override string ToString()
    {
        return $"Magasság: {Height} | szín: {Color} | állapot: {State}";
    }
}
