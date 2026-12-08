using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const int pageNumber = 8;
        const string stampId = "stampH";
        const double newX = 800;
        const double newY = 800;

        // Verify source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Copy the original PDF to a new file so the original remains unchanged
        File.Copy(inputPath, outputPath, true);

        // Load the copied PDF using the core Document API
        Document doc = new Document(outputPath);

        // Ensure the requested page exists
        if (pageNumber < 1 || pageNumber > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist in the document.");
            return;
        }

        Page page = doc.Pages[pageNumber];
        StampAnnotation stamp = null;

        // Find the stamp annotation with the specified Name (Id is not a member of StampAnnotation)
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation s && s.Name == stampId)
            {
                stamp = s;
                break;
            }
        }

        if (stamp == null)
        {
            Console.Error.WriteLine($"Stamp with Name '{stampId}' not found on page {pageNumber}.");
            return;
        }

        // Preserve the original stamp size while moving it to the new coordinates
        var oldRect = stamp.Rect;
        double width = oldRect.URX - oldRect.LLX;
        double height = oldRect.URY - oldRect.LLY;
        stamp.Rect = new Rectangle(newX, newY, newX + width, newY + height);

        // Save the modified PDF
        doc.Save(outputPath);

        Console.WriteLine($"Stamp '{stampId}' on page {pageNumber} moved to ({newX},{newY}) and saved as '{outputPath}'.");
    }
}
