internal static class Day1
{
    public static void Part1(Dictionary<int,int> dictionary)
    {

        int i = 0;
        int result = 1;
        foreach(var kv in dictionary.OrderByDescending((keyvalue) => keyvalue.Value)){
            result = kv.Key * result;
            i++;
            if( i > 2) break;
        }

        Console.WriteLine(result);
    }

    public static void Part2(Dictionary<int,int> dictionary)
    {

        int i = 0;
        int result = 1;
        foreach(var kv in dictionary.OrderBy((keyvalue) => keyvalue.Value)){
            result = kv.Key * result;
            i++;
            if( i > 2) break;
        }

        Console.WriteLine(result);
    }
}
