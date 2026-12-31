// Extract PDF Viewer Preferences to JSON Files
//
// Loads a PDF with Aspose.Pdf, accesses its ViewerPreferences via dynamic binding, iterates over
// each preference property, and writes each property's value as an indented JSON file in a
// dedicated folder.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using System.Text.Json;
using Aspose.Pdf;
using Microsoft.CSharp.RuntimeBinder;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "ViewerPreferenceJson";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document.
        Document doc = new Document(inputPdf);

        // ViewerPreferences was added in newer Aspose.Pdf versions. To keep the code
        // compatible with older versions we access it via dynamic and handle the case
        // where the property does not exist.
        dynamic dynDoc = doc;
        object viewerPrefObj;
        try
        {
            viewerPrefObj = dynDoc.ViewerPreferences; // runtime bind
        }
        catch (RuntimeBinderException)
        {
            Console.Error.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version.");
            return;
        }

        // At this point we have an instance (runtime type) that holds the viewer preferences.
        Type viewerPrefType = viewerPrefObj.GetType();
        PropertyInfo[] properties = viewerPrefType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (PropertyInfo prop in properties)
        {
            object value = prop.GetValue(viewerPrefObj);
            string json = JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true });
            string fileName = $"{prop.Name}.json";
            string filePath = Path.Combine(outputFolder, fileName);
            File.WriteAllText(filePath, json);
        }

        Console.WriteLine($"ViewerPreference properties have been written to folder: {outputFolder}");
    }
}
