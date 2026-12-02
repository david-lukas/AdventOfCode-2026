using System.Runtime.CompilerServices;

internal static class Day2
{

    private static string waypoints = "roygbvroygbvroygbv";
    private static Dictionary<string,int> distances = new()
    {
        ["ro"] = 1,
        ["ry"] = 2,
        ["rg"] = 3,
        ["rb"] = 4,
        ["rv"] = 5,
        ["rr"] = 6,
        ["oy"] = 1,
        ["og"] = 2,
        ["ob"] = 3,
        ["ov"] = 4,
        ["or"] = 5,
        ["oo"] = 6,
        ["yg"] = 1,
        ["yb"] = 2,
        ["yv"] = 3,
        ["yr"] = 4,
        ["yo"] = 5,
        ["yy"] = 6,
        ["gb"] = 1,
        ["gv"] = 2,
        ["gr"] = 3,
        ["go"] = 4,
        ["gy"] = 5,
        ["gg"] = 6,
        ["bv"] = 1,
        ["br"] = 2,
        ["bo"] = 3,
        ["by"] = 4,
        ["bg"] = 5,
        ["bb"] = 6,
        ["vr"] = 1,
        ["vo"] = 2,
        ["vy"] = 3,
        ["vg"] = 4,
        ["vb"] = 5,
        ["vv"] = 6
    };

    private static string way = "";
    
    public static void Part1(string[] args)
    {
        ParseInput(args);

        char previous = 'r';
        int distance = 0;
        foreach (char current in way)
        {
            string line = $"{previous}{current}";

            distance += distances[line];

            previous = current;
        }

        Console.WriteLine(distance);
    }

    public static Dictionary<char,int> way2 = new()
    {
        ['r'] = 0,
        ['o'] = 0,
        ['y'] = 0,
        ['g'] = 0,
        ['b'] = 0,
        ['v'] = 0
    };

    public static void Part2(string[] args)
    {
        ParseInput2(args);
        string reversedWaypoints = "rvbgyo";
    
        Console.WriteLine(way);
        
        int fromPrevious = 6;
        int distance = 0;
        foreach (char c in reversedWaypoints)
        {
            if(way2[c] == 0)
            {
                fromPrevious--;
                continue;
            }

            int count = way2[c] - 1;

                
            distance += fromPrevious;
            fromPrevious = 5;
            distance += 6* count;
        }

        Console.WriteLine(distance);
    }

    public static void GenerateArray()
    {
        for (int i = 0; i < 6; i++)
        {
            for (int j = 1; j < 7; j++)
            {
                Console.WriteLine("[\"" + waypoints[i] + waypoints[i+j] + "\"] = " + j + ",");
            }
        }
    }

    

    private static void ParseInput(string[] args)
    {
        foreach (string line in File.ReadLines(args[0]))
        {
            if (line.Length > 0){
                way = line;
            }
            else break;
        }
    }

    private static void ParseInput2(string[] args)
    {
        foreach (string line in File.ReadLines(args[0]))
        {
            if(line.Length > 0)
            {
                way = line;
                
                foreach (char c in line)
                {
                    if("roygbv".Contains(c))
                    {
                        way2[c] = way2[c] + 1;
                    }
                }
            }
        }
    }
}
