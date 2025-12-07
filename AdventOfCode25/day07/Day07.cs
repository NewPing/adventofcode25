using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode25.day07
{
    public class Day07
    {
        public Day07()
        {
            var input = File.ReadAllLines(@"day07/exampleInput.txt");
            var arr = new List<List<MapTypes>>();
            foreach (var line in input)
            {
                var arrLine = new List<MapTypes>();
                foreach (var character in line){
                    switch (character)
                    {
                        case '^':
                            arrLine.Add(MapTypes.Splitter);
                            break;
                        case 'S':
                            arrLine.Add(MapTypes.Beam);
                            break;
                        default:
                            arrLine.Add(MapTypes.Empty);
                            break;
                    }
                }
                arr.Add(arrLine);
            }

            //Console.WriteLine(File.ReadAllText(@"day07/exampleInput.txt").Count(x => x == '^'));

            //printMap(arr);

            // preprocessing end
            Part1(arr);

            //printMap(arr);

            Part2(arr);
        }

        private void printMap(List<List<MapTypes>>  arr)
        {
            foreach (var line in arr)
            {
                foreach (var c in line)
                {
                    switch (c)
                    {
                        case MapTypes.Beam:
                            Console.Write("|");
                            break;
                        case MapTypes.Splitter:
                            Console.Write("^");
                            break;
                        default:
                            Console.Write(".");
                            break;
                    }
                }
                Console.WriteLine();
            }
        }

        private void Part1(List<List<MapTypes>> map)
        {
            var counter = 0;
            for (var i = 1; i < map.Count; i++)
            {
                var previousLine = map[i - 1];
                var currentLine = map[i];

                for (int c = 0; c < currentLine.Count; c++)
                {
                    if(previousLine[c] == MapTypes.Beam)
                    {
                        if (currentLine[c] == MapTypes.Empty)
                        {
                            currentLine[c] = MapTypes.Beam;
                        }
                        else if (currentLine[c] == MapTypes.Splitter)
                        {
                            currentLine[c + 1] = MapTypes.Beam;
                            currentLine[c - 1] = MapTypes.Beam;
                            counter++; 
                        }
                        else
                        {
                            //counter--;
                        }
                    }

                }
            }
            Console.WriteLine("Split Count: " + counter);
        }

        private void Part2(List<List<MapTypes>> map)
        {
            var counter = 1;
            for (var i = 1; i < map.Count; i++)
            {
                var previousLine = map[i - 1];
                var currentLine = map[i];

                for (int c = 0; c < currentLine.Count; c++)
                {
                    if (previousLine[c] == MapTypes.Beam)
                    {
                        if (currentLine[c] == MapTypes.Empty)
                        {
                            currentLine[c] = MapTypes.Beam;
                        }
                        else if (currentLine[c] == MapTypes.Splitter)
                        {
                            currentLine[c + 1] = MapTypes.Beam;
                            currentLine[c - 1] = MapTypes.Beam;
                            counter = counter*2;
                        }
                        else
                        {
                            //counter--;
                        }
                    }

                }
            }
            Console.WriteLine("Split Count: " + counter);
        }

    }

    public enum MapTypes
    {
        Empty,
        Splitter,
        Beam
    }
}
