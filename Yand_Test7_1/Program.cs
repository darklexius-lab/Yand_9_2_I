using System.Xml.Linq;

string InTxt = Console.ReadLine();
InTxt = InTxt.Trim();
InTxt = InTxt.Replace("  ", " ");
int N = Int32.Parse(InTxt);
InTxt = Console.ReadLine();
SortedDictionary<char, int> world = new SortedDictionary<char, int>();
for (int i = 0; i < N; i++)
{
    if (!world.ContainsKey(InTxt[i]))
    { 
        world.Add(InTxt[i], 0);
    }
    world[InTxt[i]] += 1;
}

string OutTxt = "";
string midle="";
bool midlefind=false;

foreach (var (key, val) in world)
{


        if (val % 2 != 0&& midlefind==false) 
        {
            midlefind = true;
            midle += key;

        }
        if (val > 1)
        {
            int NN = val / 2;
            for (int i = 0; i < NN; i++)
            {

                OutTxt += key;
            }
        }

    
}
Console.Write(OutTxt);
Console.Write(midle);
for (int i = OutTxt.Length;i > 0; i--)
{
    Console.Write(OutTxt[i-1]);
}