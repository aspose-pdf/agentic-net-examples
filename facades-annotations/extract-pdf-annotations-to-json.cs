// Extract PDF Annotations to JSON Report
//
// Loads a PDF, iterates through each page's annotations, gathers details such as type, rectangle,
// title and contents, and writes the collected information to a formatted JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class AnnotationInfo
{
    public int PageNumber { get; set; }
    public string AnnotationType { get; set; } = string.Empty;
    public string Rectangle { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Contents { get; set; } = string.Empty;
}

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string jsonReportPath = "annotations_report.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF with Document – it provides page count and annotation access.
        List<AnnotationInfo> annotations = new List<AnnotationInfo>();
        using (Document doc = new Document(inputPdfPath))
        {
            int pageCount = doc.Pages.Count; // 1‑based indexing

            for (int i = 1; i <= pageCount; i++)
            {
                Page page = doc.Pages[i];
                foreach (Annotation annot in page.Annotations)
                {
                    // Title is defined only on markup‑type annotations (e.g., TextAnnotation).
                    string title = (annot as MarkupAnnotation)?.Title ?? string.Empty;

                    AnnotationInfo info = new AnnotationInfo
                    {
                        PageNumber = i,
                        AnnotationType = annot.AnnotationType.ToString(),
                        Rectangle = $"{annot.Rect.LLX},{annot.Rect.LLY},{annot.Rect.URX},{annot.Rect.URY}",
                        Title = title,
                        Contents = annot.Contents ?? string.Empty
                    };
                    annotations.Add(info);
                }
            }
        }

        // Serialize the collected annotation details to JSON.
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(annotations, jsonOptions);
        File.WriteAllText(jsonReportPath, json);

        Console.WriteLine($"Annotation report saved to '{jsonReportPath}'.");
    }
}
