namespace Libiada.Web.Models;

// "Item" properties are here to prevent old calculation tasks from breaking
public record SimilarityMatrixEntry(int FirstSubsequenceIndex, int SecondSubsequenceIndex, double Difference, int? Item1 = default, int? Item2 = default, double? Item3 = default);
