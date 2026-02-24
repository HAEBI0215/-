using System;

namespace TetrisServer.Models
{
	public class MapUpdateMessage
	{
		public const int mapWidth = 10;
		public const int mapHeight = 20;
		public static int size =>  mapWidth * mapHeight;
		
		public string PlayerId { get; set; } = string.Empty;
		public bool[] Map { get; set; } = new bool[size];
	}
}