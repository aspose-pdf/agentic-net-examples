// Export Installed System Fonts to CSV
//
// Retrieves all installed system font families, joins their names into a comma‑separated string,
// and writes the result to a Fonts.csv file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Drawing.Text; // For accessing installed system fonts

class Program
{
    static void Main()
    {
        // Retrieve all installed system font families
        var installedFonts = new InstalledFontCollection();
        var fontNames = installedFonts.Families.Select(f => f.Name);

        // Create a single CSV line with comma‑separated font names
        string csvContent = string.Join(",", fontNames);

        // Write the CSV content to "Fonts.csv" in the current directory
        File.WriteAllText("Fonts.csv", csvContent);

        Console.WriteLine("Font list exported to Fonts.csv");
    }
}