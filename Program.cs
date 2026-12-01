
using System.Collections.Immutable;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Xml;
if (args[0].Length > 0) {
    var dictionary = new Dictionary<int,int>();
    var keys = new List<int>();
    foreach (string line in File.ReadLines(args[0]))
    {
        if(line.Length > 0){
            var number = int.Parse(line);
            keys.Add(number);


            int count = 0;
            if (dictionary.TryGetValue(number, out count))
            {
                dictionary[number] = count + 1;
            }
            else
            {
                dictionary.Add(number,1);
            }    
        }
        else break;
    }


    Day1Part2(dictionary);

}
else
{
    Console.WriteLine("missing input");
}

void Day1Part1(Dictionary<int,int> dictionary)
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

void Day1Part2(Dictionary<int,int> dictionary)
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