// Load a PDF, get zoom factor from OpenAction when it is a GoToAction, write to ZoomInfo.txt, and
// save.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Actions live in the Annotations namespace

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string infoPath = "ZoomInfo.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                string zoomText;

                // If the document's OpenAction is a GoToAction, retrieve its zoom factor
                if (doc.OpenAction is GoToAction goTo && goTo.Destination != null)
                {
                    // Destination is an IAppointment; cast to a concrete type that exposes Zoom
                    if (goTo.Destination is XYZExplicitDestination xyzDest)
                    {
                        double zoom = xyzDest.Zoom;
                        zoomText = zoom != 0 ? zoom.ToString() : "Default (no explicit zoom)";
                    }
                    else
                    {
                        // Destination exists but does not contain explicit zoom information
                        zoomText = "Destination present but zoom not specified.";
                    }
                }
                else
                {
                    // No GoToAction with a destination found
                    zoomText = "No GoToAction with zoom found.";
                }

                // Write the zoom information to a text file
                File.WriteAllText(infoPath, zoomText);

                // Save the (unchanged) document
                doc.Save(outputPath);
            }

            Console.WriteLine($"Zoom information written to {infoPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
