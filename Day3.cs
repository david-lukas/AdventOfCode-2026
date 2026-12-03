using System.CodeDom.Compiler;
using System.Dynamic;
using System.Runtime.CompilerServices;

internal static class Day3
{
    private static int width = 0;
    private static int height = 0;

    private static List<(int y, int x)> trees = new List<(int y, int x)>();
    public static void Part1(string[] args)
    {
        ParseInput(args);

        trees.Sort();
        
        int count = 0;
        foreach(var (tree1, index) in trees.Select((tree, index) => (tree, index)))
        {
            for(int indexOf2 = index + 1; indexOf2 < trees.Count; indexOf2++)
            {
                var tree2 = trees[indexOf2];

                if(tree2.y != tree1.y)
                {
                    break;
                }

                (int y, int x) tree3 = (tree1.y + (tree2.x - tree1.x),tree1.x);
                (int y, int x) tree4 = (tree3.y, tree2.x);

                if(trees.Contains(tree3) && trees.Contains(tree4))
                {
                    count++;
                }
            }
        }

        Console.Write(count);
    }


    public static void Part2(string[] args)
    {
        ParseInput(args);

        trees.Sort();

        int count = 0;
        foreach(var (tree1, index) in trees.Select((tree, index) => (tree, index)))
        {
            for(int indexOf2 = index + 1; indexOf2 < trees.Count; indexOf2++)
            {
                var tree2 = trees[indexOf2];

                if(tree2.x > tree1.x)
                {
                   (int y, int x) tree3 = (tree1.y + (tree2.x - tree1.x), tree1.x - (tree2.y - tree1.y));
                   (int y, int x) tree4 = (tree3.y + (tree2.y - tree1.y), tree3.x + (tree2.x - tree1.x));
                   
                    if(trees.Contains(tree3) && trees.Contains(tree4))
                    {
                        count++;
                    }
                }

                
            }
        }

        Console.Write(count);
    }

    

    private static void ParseInput(string[] args)
    {
        foreach (var (line,y) in File.ReadLines(args[0]).Select((line,index)=> (line, index)))
        {
            if (line.Length > 0){
                height++;
                width = 0;
                foreach(var (c, x) in line.Select((c, index) => (c,index)))
                {
                    if (c == '#')
                    {
                        width++;
                        trees.Add((y,x));
                    }
                    else if(c == '.')
                    {
                        width++;
                    }
                }
            }
            else break;
        }
    }
}
