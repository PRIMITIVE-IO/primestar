using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PrimeStar;

public abstract class Cheese
{
    public abstract string toString();
}

public class Program : Cheese
{
    //children are ordered so that the least d
    List<CObject> children;



    Program(PrimeStarParser.ProgramContext pc)
    {
        List<CObject> tempChildren = new List<CObject>();

        
        foreach (var obj in pc.@object())
        {
            tempChildren.Add(new CObject(obj));
        }


    }
}

public class CObject : Cheese
{
    List<CFd> children;
    string ID;
    public override string toString()
    {
        string ret = "Object:" + ID + ";\n";
        foreach (var child in children)
        {
            ret += child.toString();
        }
        ret += "/Object;\n";
        return ret;
    }

    public CObject(PrimeStarParser.ObjectContext context)
    {
        ID = context.ID().GetText();
    }
}

public class CFd : Cheese
{

}

class PSExt : PrimeStarBaseListener
{
    string outputString = "";
   
    string currentFunctionName = "";
    SortedDictionary<string, string> functionDeps = new SortedDictionary<string, string>();

    
    public override void EnterObject(PrimeStarParser.ObjectContext context) 
    {
        outputString += "Object:" + context.ID().GetText() + ";\n";
        outputString += "Nucleus:;\n";
    }
    
    public override void ExitObject(PrimeStarParser.ObjectContext context) 
    {
        outputString += "/Object;\n";
    }

    public override void EnterFunctionDecl(PrimeStarParser.FunctionDeclContext context) 
    {
        currentFunctionName = context.ID().GetText();
    }
    
    public override void ExitFunctionDecl(PrimeStarParser.FunctionDeclContext context) 
    {
        
    }
    
}

class Program
{
    static void Main(string[] args)
    {


    }
}
