using System;
using System.Linq;
using Newtonsoft.Json;

public class FastaSequence
{
    public string Header { get; set; }

    public string Sequence { get; set; }

    public int Length => Sequence?.Length ?? 0;

    public int A => Sequence?.Count(c => c == 'A' || c == 'a') ?? 0;
    public int T => Sequence?.Count(c => c == 'T' || c == 't') ?? 0;
    public int G => Sequence?.Count(c => c == 'G' || c == 'g') ?? 0;
    public int C => Sequence?.Count(c => c == 'C' || c == 'c') ?? 0;

    public double GCContent => Length == 0 ? 0 : Math.Round((double)(G + C) / Length * 100, 2);

    public int Codons => Length / 3;

    public override string ToString()
    {
        return $"{Header} (Długość: {Length})";
    }
}