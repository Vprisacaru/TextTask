using System;
using System.Linq;

enum TextCase
{
    Upper,
    Lower
}

static class TextTools
{
    public static string Modify(string input, TextCase? mode = null)
    {
        if (input == null) return null;
        return mode switch
        {
            TextCase.Upper => input.ToUpperInvariant(),
            TextCase.Lower => input.ToLowerInvariant(),
            _ => input
        };
    }

    public static string[] Modify(TextCase? mode = null, params string[] inputs)
    {
        if (inputs == null) return null;
        return inputs.Select(s => Modify(s, mode)).ToArray();
    }

    public static bool TryModify(string input, out string result, TextCase? mode = null)
    {
        result = Modify(input, mode);
        return mode.HasValue;
    }
}

class Program
{
    static void Main()
    {
        var a = TextTools.Modify("Buna");                     
        var b = TextTools.Modify("Buna", TextCase.Upper);     
        var c = TextTools.Modify("Buna", TextCase.Lower);     

        var many = TextTools.Modify(TextCase.Lower, "A", "B", "C"); 

        Console.WriteLine($"a: {a}");
        Console.WriteLine($"b: {b}");
        Console.WriteLine($"c: {c}");
        Console.WriteLine("many: [" + string.Join(", ", many) + "]");

        if (TextTools.TryModify("Test", out var rez, TextCase.Upper))

            Console.WriteLine($"TryModify s-a aplicat modificarea: {rez}");
        else
            Console.WriteLine("TryModify: nu s-a aplicat modificarea");

        if (TextTools.TryModify("AltText", out var rez2))
            Console.WriteLine($"TryModify OK (ar fi trebuit să nu intre aici): {rez2}");
        else
            Console.WriteLine($"TryModify fără mod: {rez2} (returnează originalul)");
    }
}
