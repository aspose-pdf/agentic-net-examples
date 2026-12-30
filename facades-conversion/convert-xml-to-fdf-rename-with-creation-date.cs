// Convert XML to FDF and Rename with Creation Date
//
// Demonstrates using Aspose.Pdf's FormDataConverter to transform an XML file into an FDF file and
// then renames the output file to include the original XML's creation timestamp.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for the input XML and the intermediate FDF file
        const string xmlPath = "input.xml";
        const string fdfPath = "output.fdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Convert XML to FDF using FormDataConverter
        // ConvertXmlToFdf is a static method, so call it on the type directly.
        using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read))
        using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Create, FileAccess.Write))
        {
            FormDataConverter.ConvertXmlToFdf(xmlStream, fdfStream);
        }

        // Retrieve the creation date of the original XML file
        DateTime creationDate = File.GetCreationTime(xmlPath);
        string dateSuffix = creationDate.ToString("yyyyMMdd_HHmmss");

        // Build the new filename that includes the creation date
        string directory = Path.GetDirectoryName(fdfPath) ?? string.Empty;
        string baseName = Path.GetFileNameWithoutExtension(fdfPath);
        string newFileName = $"{baseName}_{dateSuffix}.fdf";
        string newPath = Path.Combine(directory, newFileName);

        // Rename (move) the FDF file to the new name
        try
        {
            File.Move(fdfPath, newPath);
            Console.WriteLine($"FDF file created and renamed to: {newPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error renaming FDF file: {ex.Message}");
        }
    }
}
