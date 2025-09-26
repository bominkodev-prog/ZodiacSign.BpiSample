// ZodiacModels.cs
using Newtonsoft.Json;
using System.Collections.Generic;

public class ZodiacSignSummary
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? MyanmarMonth { get; set; }

    public string? Dates { get; set; }
}

public class ZodiacDetail
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? MyanmarMonth { get; set; }
    public string? Dates { get; set; }
    public string? Element { get; set; }
    public string? LifePurpose { get; set; }
    public string? Loyal { get; set; }
    public string? Angry { get; set; }
    public string? Character { get; set; }
    public List<Trait> Traits { get; set; }
}

public class Trait
{
    public string Name { get; set; }

  
    public int Percentage { get; set; }
}