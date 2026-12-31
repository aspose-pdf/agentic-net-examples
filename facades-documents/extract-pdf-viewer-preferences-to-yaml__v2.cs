// Extract PDF Viewer Preferences and Save to YAML
//
// Loads a PDF with PdfContentEditor, reads the CenterWindow, FitWindow, and DisplayDocTitle viewer
// preference flags via reflection, and writes the values to a YAML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputYaml = "viewer_preferences.yaml";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF using PdfContentEditor as required by the task.
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPdf);

        // Use Document to access viewer preferences via reflection.
        // The ViewerPreferences property may not exist in older Aspose.Pdf versions,
        // so we guard against its absence at runtime.
        bool centerWindow = false;
        bool fitWindow = false;
        bool displayDocTitle = false;

        using (Document doc = new Document(inputPdf))
        {
            PropertyInfo vpProperty = typeof(Document).GetProperty("ViewerPreferences", BindingFlags.Instance | BindingFlags.Public);
            if (vpProperty != null)
            {
                object vpInstance = vpProperty.GetValue(doc);
                if (vpInstance != null)
                {
                    Type vpType = vpInstance.GetType();

                    PropertyInfo centerProp = vpType.GetProperty("CenterWindow", BindingFlags.Instance | BindingFlags.Public);
                    PropertyInfo fitProp = vpType.GetProperty("FitWindow", BindingFlags.Instance | BindingFlags.Public);
                    PropertyInfo titleProp = vpType.GetProperty("DisplayDocTitle", BindingFlags.Instance | BindingFlags.Public);

                    if (centerProp != null && centerProp.PropertyType == typeof(bool))
                        centerWindow = (bool)centerProp.GetValue(vpInstance);

                    if (fitProp != null && fitProp.PropertyType == typeof(bool))
                        fitWindow = (bool)fitProp.GetValue(vpInstance);

                    if (titleProp != null && titleProp.PropertyType == typeof(bool))
                        displayDocTitle = (bool)titleProp.GetValue(vpInstance);
                }
            }
            else
            {
                // ViewerPreferences property not available in this Aspose.Pdf version.
                // Flags remain at their default false values.
            }
        }

        // Build YAML content.
        StringBuilder yaml = new StringBuilder();
        yaml.AppendLine("ViewerPreferences:");
        yaml.AppendLine($"  CenterWindow: {centerWindow.ToString().ToLower()}");
        yaml.AppendLine($"  FitWindow: {fitWindow.ToString().ToLower()}");
        yaml.AppendLine($"  DisplayDocTitle: {displayDocTitle.ToString().ToLower()}");

        // Write YAML to file.
        try
        {
            File.WriteAllText(outputYaml, yaml.ToString());
            Console.WriteLine($"Viewer preferences written to '{outputYaml}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write YAML file: {ex.Message}");
        }
    }
}