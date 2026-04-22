using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11k_chairs_in_rooms;

public class FileManager
{
    public static Room ReadRoom(string fileName)
    {
		try
		{
			//List<Chair> chairs = new();
			Room oneRoom = new();
			foreach (string line in File.ReadAllLines(fileName, Encoding.UTF8))
			{
				string[] temp = line.Split(';', ':');
				if (temp.Length == 4) {
					oneRoom.Capacity = int.Parse(temp[1].Trim());
					oneRoom.Name = temp[3].Trim();
					//oneRoom.Chairs = new List<Chair>();
				}
				else if(temp.Length == 3)
				{
					oneRoom.Chairs.Add(new Chair(temp));
				}
			}
			return oneRoom;
		}
		catch (Exception err)
		{
            Console.WriteLine(err);
			return null;
		}
    }
}
